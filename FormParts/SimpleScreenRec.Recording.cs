using ScreenRecorderLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleScreenRecorder
{
    public partial class ScreenRecorder : Form
    {
        private enum CaptureState
        {
            Idle,
            Preparing,
            Countdown,
            Starting,
            Recording,
            Paused,
            Stopping,
            Finalizing
        }

        private sealed class RecordingSession
        {
            public readonly CancellationTokenSource StartupCancellation = new CancellationTokenSource();
            public readonly CancellationTokenSource ConversionCancellation = new CancellationTokenSource();
            public readonly TaskCompletionSource<RecordingOutcome> Terminal =
                new TaskCompletionSource<RecordingOutcome>(TaskCreationOptions.RunContinuationsAsynchronously);
            public readonly TaskCompletionSource<bool> Finished =
                new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            public readonly Stopwatch Clock = new Stopwatch();

            public Recorder Recorder;
            public RecordingFormat Format;
            public bool HasAudio;
            public RecordingAudioDiagnostics AudioDiagnostics;
            public bool IsArea;
            public bool ObservedFirstFrame;
            public bool StopRequested;
            public bool RecordReturned;
            public string AudioWarning;
            public int DisplayGeneration;
            public string DisplayDeviceName;
            public string DisplayWarning;
            public string EncoderName;
        }

        private sealed class RecordingOutcome
        {
            public RecordingOutcome(string filePath, string error = null)
            {
                FilePath = filePath;
                Error = error;
            }

            public string FilePath { get; }
            public string Error { get; }
            public bool FileAvailable { get; set; }
            public bool MediaVerified { get; set; }
        }

        private const int MinRegionWidth = 100;
        private const int MinRegionHeight = 100;
        private CaptureState _captureState;
        private RecordingSession _recordingSession;
        private bool _isShowingRecordingResult;
        private System.Windows.Forms.Timer _captureWaitWarningTimer;
        private int _displayGeneration;

        private async Task HandlePrimaryRecordingActionAsync(object sender, EventArgs e)
        {
            if (_isSelectingArea || _isChoosingFolder || _isAskingToClose || _exitRequested || _isShowingRecordingResult)
                return;

            switch (_captureState)
            {
                case CaptureState.Idle:
                    await RunRecordingSessionAsync();
                    break;
                case CaptureState.Recording:
                    SetRecorderPaused(true);
                    break;
                case CaptureState.Paused:
                    SetRecorderPaused(false);
                    break;
            }
        }

        private async Task RunRecordingSessionAsync()
        {
            var session = new RecordingSession
            {
                Format = SelectedFormat,
                IsArea = !SelectedFormat.AudioOnly && _selectedRecordingRegion.HasValue,
                DisplayGeneration = Volatile.Read(ref _displayGeneration)
            };
            _recordingSession = session;
            RecordingOutcome outcome = null;
            EventHandler<RecordingFailedEventArgs> onFailed = null;
            EventHandler<RecordingCompleteEventArgs> onComplete = null;
            EventHandler<RecordingStatusEventArgs> onStatus = null;
            string outputPath = null;
            string finalPath = null;

            try
            {
                SetCaptureState(CaptureState.Preparing);
                CancellationToken startup = session.StartupCancellation.Token;
                if (countdownChkBox.Checked)
                {
                    SetCaptureState(CaptureState.Countdown);
                    for (int seconds = 3; seconds > 0; seconds--)
                    {
                        lblStatus.Text = $"Status: Recording starts in {seconds}...";
                        await Task.Delay(TimeSpan.FromSeconds(1), startup);
                    }

                    SetCaptureState(CaptureState.Preparing);
                }

                startup.ThrowIfCancellationRequested();
                string outputFolder = txtPath.Text;
                finalPath = await Task.Run(() => ResolveOutputPath(outputFolder, session.Format.Extension), startup);
                outputPath = session.Format.RequiresConversion
                    ? Path.ChangeExtension(finalPath, session.Format.AudioOnly ? ".wav" : ".mp4")
                    : finalPath;
                startup.ThrowIfCancellationRequested();
                var options = BuildRecorderOptions(session);

                session.Recorder = await Task.Run(() => Recorder.CreateRecorder(options), startup);
                startup.ThrowIfCancellationRequested();

                onFailed = (sender, args) => session.Terminal.TrySetResult(
                    new RecordingOutcome(string.IsNullOrWhiteSpace(args.FilePath) ? outputPath : args.FilePath,
                        DescribeRecordingFailure(args.Error)));
                onComplete = (sender, args) => session.Terminal.TrySetResult(
                    new RecordingOutcome(string.IsNullOrWhiteSpace(args.FilePath) ? outputPath : args.FilePath));
                onStatus = (sender, args) => TryBeginInvoke(() =>
                {
                    if (session.EncoderName == null && !string.IsNullOrWhiteSpace(args.ActiveVideoEncoderName))
                        session.EncoderName = args.ActiveVideoEncoderName;
                    ApplyRecorderStatus(session, args.Status);
                });
                session.Recorder.OnRecordingFailed += onFailed;
                session.Recorder.OnRecordingComplete += onComplete;
                session.Recorder.OnStatusChanged += onStatus;

                SetCaptureState(CaptureState.Starting);
                if (!session.Format.AudioOnly)
                    VerifyCaptureDisplay(session);
                await Task.Run(() =>
                {
                    if (!session.Format.AudioOnly && session.DisplayGeneration != Volatile.Read(ref _displayGeneration))
                        throw new InvalidOperationException("The display configuration changed. Review the capture selection and start again.");
                    session.Recorder.Record(outputPath);
                }, startup);
                session.RecordReturned = true;

                if (session.StopRequested)
                    SendNativeStop(session);

                outcome = await session.Terminal.Task;
            }
            catch (OperationCanceledException) when (session.StartupCancellation.IsCancellationRequested)
            {
                // A stop before the native Record call started needs no file finalization.
            }
            catch (Exception ex)
            {
                outcome = new RecordingOutcome(outputPath, ex.Message);
            }
            finally
            {
                try
                {
                    if (session.Recorder != null)
                    {
                        SetCaptureState(CaptureState.Finalizing);
                        if (onFailed != null)
                            session.Recorder.OnRecordingFailed -= onFailed;
                        if (onComplete != null)
                            session.Recorder.OnRecordingComplete -= onComplete;
                        if (onStatus != null)
                            session.Recorder.OnStatusChanged -= onStatus;

                        // Native disposal can wait for the worker that invoked the terminal event.
                        await Task.Run(() => session.Recorder.Dispose());
                    }
                }
                catch (Exception ex)
                {
                    outcome = new RecordingOutcome(outcome?.FilePath,
                        JoinMessages(outcome?.Error, "Recorder cleanup failed: " + ex.Message));
                }
                finally
                {
                    try
                    {
                        if (session.AudioDiagnostics != null)
                        {
                            try
                            {
                                if (session.RecordReturned)
                                {
                                    session.AudioWarning = session.AudioDiagnostics.GetWarning();
                                }
                            }
                            finally
                            {
                                session.AudioDiagnostics.Dispose();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        session.AudioWarning = JoinMessages(session.AudioWarning,
                            "Could not verify recording audio: " + ex.Message);
                    }

                    try
                    {
                        if (outcome != null && !string.IsNullOrWhiteSpace(outcome.FilePath))
                        {
                            RecordingOutcome captured = outcome;
                            outcome = await Task.Run(() => FinalizeOutput(session, captured, finalPath));
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Could not verify the completed recording: " + ex.Message);
                        if (outcome != null)
                        {
                            outcome = new RecordingOutcome(outcome.FilePath,
                                JoinMessages(outcome.Error, "Could not finish saving the recording: " + ex.Message))
                            {
                                FileAvailable = File.Exists(outcome.FilePath),
                                MediaVerified = outcome.MediaVerified
                            };
                        }
                    }

                    session.StartupCancellation.Dispose();
                    session.ConversionCancellation.Dispose();
                    _recordingSession = null;
                    _isShowingRecordingResult = true;
                    try
                    {
                        SetCaptureState(CaptureState.Idle);
                        if (!string.IsNullOrWhiteSpace(session.DisplayWarning))
                            UpdateAreaSelectionUi();
                        ShowRecordingOutcome(outcome, JoinMessages(session.DisplayWarning, session.AudioWarning));
                    }
                    finally
                    {
                        _isShowingRecordingResult = false;
                        session.Finished.TrySetResult(true);
                    }
                }
            }
        }

        private void RecordingDisplaySettingsChanged(object sender, EventArgs e)
        {
            Interlocked.Increment(ref _displayGeneration);
            TryBeginInvoke(() =>
            {
                RecordingSession session = _recordingSession;
                if (session == null)
                {
                    if (!_isSelectingArea)
                        UpdateAreaSelectionUi();
                    return;
                }

                if (session.Format.AudioOnly || session.DisplayGeneration == Volatile.Read(ref _displayGeneration) ||
                    session.Terminal.Task.IsCompleted)
                    return;

                session.DisplayWarning = "The display configuration changed. Recording was stopped. Review the selected monitor or area before restarting.";
                RequestRecordingStop(session);
            });
        }

        private async Task StopRecording(object sender, EventArgs e)
        {
            RecordingSession session = _recordingSession;
            if (session == null || session.StopRequested || _captureState == CaptureState.Finalizing)
                return;

            RequestRecordingStop(session);
            await session.Finished.Task;
        }

        private void RequestRecordingStop(RecordingSession session)
        {
            if (_recordingSession != session || session.StopRequested ||
                session.Terminal.Task.IsCompleted || _captureState == CaptureState.Finalizing)
                return;

            session.StopRequested = true;
            SetCaptureState(CaptureState.Stopping);
            session.StartupCancellation.Cancel();
            if (session.RecordReturned)
                SendNativeStop(session);
        }

        private void SendNativeStop(RecordingSession session)
        {
            if (session.Terminal.Task.IsCompleted || session.Recorder.Status == RecorderStatus.Finishing)
                return;

            try
            {
                // Record can return while the native status is still Idle. Stop also
                // cancels that worker before its first frame, so Idle is not a guard.
                session.Recorder.Stop();
            }
            catch (Exception ex)
            {
                session.StopRequested = false;
                ApplyRecorderStatus(session, session.Recorder.Status);
                if (_captureState == CaptureState.Stopping)
                    SetCaptureState(CaptureState.Starting);

                MessageBox.Show(this, "Error stopping the recording:\n" + ex.Message,
                    "Recording Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetRecorderPaused(bool pause)
        {
            RecordingSession session = _recordingSession;
            if (session == null || !session.RecordReturned || session.StopRequested || session.Terminal.Task.IsCompleted)
                return;

            try
            {
                // Pause, Resume, and Stop are short recorder control calls, issued
                // on the UI thread. No worker can hold a reference across disposal.
                if (pause && session.Recorder.Status == RecorderStatus.Recording)
                    session.Recorder.Pause();
                else if (!pause && session.Recorder.Status == RecorderStatus.Paused)
                    session.Recorder.Resume();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not change the pause state:\n" + ex.Message,
                    "Recording Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyRecorderStatus(RecordingSession session, RecorderStatus status)
        {
            if (_recordingSession != session || _captureState == CaptureState.Finalizing)
                return;

            if (status == RecorderStatus.Finishing)
            {
                SetCaptureState(CaptureState.Finalizing);
                return;
            }

            if (session.StopRequested || session.Terminal.Task.IsCompleted)
                return;

            if (status == RecorderStatus.Paused)
            {
                SetCaptureState(CaptureState.Paused);
                return;
            }

            if (status != RecorderStatus.Recording)
                return;

            SetCaptureState(CaptureState.Recording);
            bool firstFrame = !session.ObservedFirstFrame;
            if (firstFrame)
            {
                session.ObservedFirstFrame = true;
                CheckRecordingAudio(session);
            }

            if (firstFrame && _captureState == CaptureState.Recording && hideonrecordChkBox.Checked)
                HideToTray();

            if (firstFrame && _captureState == CaptureState.Recording &&
                !string.IsNullOrWhiteSpace(session.AudioWarning))
            {
                lblStatus.Text = "Status: Recording, check audio";
                if (notifyIcon.Visible)
                {
                    notifyIcon.BalloonTipTitle = "Recording Audio";
                    notifyIcon.BalloonTipText = LimitBalloonText(session.AudioWarning);
                    notifyIcon.ShowBalloonTip(6000);
                }
            }
        }

        private void CheckRecordingAudio(RecordingSession session)
        {
            if (session.AudioDiagnostics == null)
                return;

            try
            {
                session.AudioWarning = session.AudioDiagnostics.GetWarning();
            }
            catch (Exception ex)
            {
                session.AudioWarning = "Could not verify recording audio: " + ex.Message;
            }
        }

        private void SetCaptureState(CaptureState state)
        {
            if (_captureState != state)
                UpdateCaptureWaitWarningTimer(state);
            _captureState = state;
            SetControlsEnabled(state == CaptureState.Idle);

            RecordingSession session = _recordingSession;
            if (state == CaptureState.Recording)
            {
                session.Clock.Start();
                recordingTimer.Start();
                StartTrayRecordingIndicator();
                lblStatus.Text = !string.IsNullOrWhiteSpace(session.AudioWarning)
                    ? "Status: Recording, check audio"
                    : session.EncoderName != null
                        ? "Recording Â· " + session.EncoderName
                        : session.IsArea ? "Status: Recording selected area..." : "Status: Recording...";
                toolTip.SetToolTip(lblStatus, session.EncoderName);
                FlashLabel(lblStatus, true);
                return;
            }

            session?.Clock.Stop();
            recordingTimer.Stop();
            FlashLabel(lblStatus, false);
            if (state == CaptureState.Paused)
                ShowPausedTrayIndicator();
            else
                StopTrayRecordingIndicator();

            switch (state)
            {
                case CaptureState.Idle:
                    toolTip.SetToolTip(lblStatus, null);
                    lblRecordingTimer.Text = "00:00:00";
                    lblStatus.Text = "Status: Idle";
                    break;
                case CaptureState.Preparing:
                    lblStatus.Text = "Status: Preparing...";
                    break;
                case CaptureState.Starting:
                    lblStatus.Text = "Status: Starting capture...";
                    break;
                case CaptureState.Paused:
                    lblRecordingTimer.Text = FormatRecordingTime(session.Clock.Elapsed);
                    lblStatus.Text = "Status: Paused";
                    break;
                case CaptureState.Stopping:
                    lblStatus.Text = "Status: Stopping...";
                    break;
                case CaptureState.Finalizing:
                    lblStatus.Text = "Status: Finalizing recording...";
                    break;
            }
        }

        private void UpdateCaptureWaitWarningTimer(CaptureState state)
        {
            _captureWaitWarningTimer?.Stop();
            if (state != CaptureState.Preparing && state != CaptureState.Starting &&
                state != CaptureState.Stopping && state != CaptureState.Finalizing)
                return;

            if (_captureWaitWarningTimer == null)
            {
                _captureWaitWarningTimer = new System.Windows.Forms.Timer(components) { Interval = 10000 };
                _captureWaitWarningTimer.Tick += (sender, args) =>
                {
                    _captureWaitWarningTimer.Stop();
                    switch (_captureState)
                    {
                        case CaptureState.Preparing:
                        case CaptureState.Starting:
                            lblStatus.Text = "Status: Startup is taking longer. F10 cancels.";
                            break;
                        case CaptureState.Stopping:
                            lblStatus.Text = "Status: Waiting for the recorder to stop...";
                            break;
                        case CaptureState.Finalizing:
                            lblStatus.Text = "Status: Still saving. Keep the app open.";
                            break;
                    }
                };
            }

            _captureWaitWarningTimer.Start();
        }

        private void ShowRecordingOutcome(RecordingOutcome outcome, string warningMessage)
        {
            if (outcome == null)
            {
                if (string.IsNullOrWhiteSpace(warningMessage))
                {
                    lblStatus.Text = "Status: Recording canceled";
                    return;
                }

                outcome = new RecordingOutcome(null, warningMessage);
                warningMessage = null;
            }

            string path = outcome.FilePath;
            bool exists = outcome.FileAvailable;
            string error = outcome.Error;
            if (!exists && string.IsNullOrWhiteSpace(error))
                error = "The recorder finished, but its output file could not be found.";
            if (exists && !outcome.MediaVerified)
                error = JoinMessages(error, "The file was written, but its media could not be verified.");

            if (exists)
            {
                _lastCompletedRecordingFile = path;
                _lastCompletedRecordingFolder = Path.GetDirectoryName(path);
                openLastRecordingToolStripMenuItem.Enabled = true;
            }

            bool failed = !string.IsNullOrWhiteSpace(error);
            bool warning = !string.IsNullOrWhiteSpace(warningMessage);
            string savedStatus = !outcome.MediaVerified ? "Saved file could not be verified" : "Saved with an error";
            lblStatus.Text = failed
                ? (exists ? "Status: " + savedStatus : "Status: Recording failed")
                : (warning ? "Status: Saved with a warning" : "Status: Saved");

            if (_systemShutdownRequested || (_exitRequested && !failed && !warning))
                return;

            string pathTitle = outcome.MediaVerified ? "Recording saved" : "Unverified output file";
            string pathMessage = exists ? pathTitle + ":\n" + path : null;
            string message = JoinMessages(JoinMessages(error, warningMessage), pathMessage);
            string title = failed ? "Recording Error" : warning ? "Recording Saved With Warning" : "Recording Complete";

            if (notifyIcon.Visible && !_exitRequested)
            {
                _isCompletionBalloonActive = exists;
                notifyIcon.BalloonTipTitle = title;
                // Keep a useful summary visible even when the path is too long for a balloon.
                notifyIcon.BalloonTipText = LimitBalloonText(message);
                notifyIcon.ShowBalloonTip(6000);
            }
            else
            {
                MessageBox.Show(this, message, title, MessageBoxButtons.OK,
                    failed ? MessageBoxIcon.Error : warning ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            }
        }

        private static string JoinMessages(string first, string second)
        {
            if (string.IsNullOrWhiteSpace(first))
                return second;
            if (string.IsNullOrWhiteSpace(second) || first == second)
                return first;
            return first + "\n\n" + second;
        }

        private static string LimitBalloonText(string message)
        {
            return message.Length > 255 ? message.Substring(0, 252) + "..." : message;
        }

        private static string DescribeRecordingFailure(string error)
        {
            if (string.IsNullOrWhiteSpace(error))
                return "The recorder reported a failure.";

            const string encoderInitializationError = "Selected video encoder could not be initialized";
            return error.IndexOf(encoderInitializationError, StringComparison.Ordinal) >= 0
                ? JoinMessages("Choose another encoder or change the resolution, FPS, or quality mode.", error)
                : error;
        }

        private RecorderOptions BuildRecorderOptions(RecordingSession session)
        {
            var options = session.Format.AudioOnly
                ? new RecorderOptions { OutputOptions = new OutputOptions { RecorderMode = RecorderMode.Audio } }
                : GetSelectedMonitorOptions(session);
            if (!TryGetSelectedMicrophoneDeviceId(out string microphone))
                throw new InvalidOperationException("The selected microphone is unavailable. Select it again or choose None.");

            bool systemAudio = cbRecordSystemAudio.Checked;
            bool useMicrophone = !string.IsNullOrWhiteSpace(microphone);
            session.HasAudio = useMicrophone || systemAudio;
            if (session.Format.AudioOnly && !session.HasAudio)
                throw new InvalidOperationException("Select a microphone or enable Windows Audio to record audio.");
            options.AudioOptions = new AudioOptions
            {
                IsAudioEnabled = useMicrophone || systemAudio,
                IsInputDeviceEnabled = useMicrophone,
                AudioInputDevice = microphone,
                IsOutputDeviceEnabled = systemAudio,
                Channels = AudioChannels.Stereo,
                Bitrate = AudioBitrate.bitrate_192kbps,
                InputVolume = 1.0f
            };

            session.AudioDiagnostics = RecordingAudioDiagnostics.Create(systemAudio, microphone);
            if (session.AudioDiagnostics != null)
                options.LogOptions = session.AudioDiagnostics.Options;

            if (session.Format.AudioOnly)
                return options;

            int qualityLevel = trackBarQuality.Value;
            options.VideoEncoderOptions = new VideoEncoderOptions
            {
                Framerate = GetSelectedFrameRate(),
                Bitrate = GetBitrateByQuality(qualityLevel),
                Quality = GetEncoderQuality(qualityLevel),
                IsFixedFramerate = true,
                IsHardwareEncodingEnabled = true,
                IsFragmentedMp4Enabled = session.Format.Fragmented,
                IsMp4FastStartEnabled = !session.Format.Fragmented,
                Encoder = GetVideoEncoder(Convert.ToString(comboBoxCodec.SelectedItem))
            };
            ApplyEncoderChoice(options.VideoEncoderOptions, session);
            return options;
        }

        private RecorderOptions GetSelectedMonitorOptions(RecordingSession session)
        {
            string deviceName;
            Rectangle? localRegion = null;
            if (_selectedRecordingRegion.HasValue)
            {
                Screen screen = GetSelectedAreaScreen();
                if (screen == null)
                    throw new InvalidOperationException("The selected area's monitor or its bounds changed. Select the area again.");
                deviceName = screen.DeviceName;

                Rectangle usableRegion = Rectangle.Intersect(_selectedRecordingRegion.Value, screen.Bounds);
                if (usableRegion.Width < MinRegionWidth || usableRegion.Height < MinRegionHeight)
                    throw new InvalidOperationException("The selected area is too small or outside its monitor. Select the area again.");

                usableRegion.Offset(-screen.Bounds.Left, -screen.Bounds.Top);
                localRegion = usableRegion;
            }
            else
            {
                deviceName = GetSelectedDisplayDeviceName();
            }

            var display = string.IsNullOrWhiteSpace(deviceName) ? null : Recorder.GetDisplays()?.FirstOrDefault(
                candidate => string.Equals(candidate.DeviceName, deviceName, StringComparison.OrdinalIgnoreCase));
            if (display == null)
            {
                string message = localRegion.HasValue
                    ? "The selected area's monitor is unavailable for capture. Select the area again."
                    : "The selected monitor is unavailable for capture. Select an active monitor.";
                throw new InvalidOperationException(message);
            }
            session.DisplayDeviceName = display.DeviceName;

            var source = new DisplayRecordingSource { DeviceName = display.DeviceName };
            if (localRegion.HasValue)
            {
                Rectangle region = localRegion.Value;
                source.SourceRect = new ScreenRect(region.Left, region.Top, region.Width, region.Height);
            }

            var outputOptions = new OutputOptions { RecorderMode = RecorderMode.Video };
            if (SelectedOutputHeight > 0)
            {
                Screen screen = Array.Find(Screen.AllScreens, candidate => DeviceIdEquals(candidate.DeviceName, display.DeviceName));
                Size input = localRegion?.Size ?? screen?.Bounds.Size ?? Size.Empty;
                Size size = GetOutputSize(input, SelectedOutputHeight);
                if (size.IsEmpty)
                    throw new InvalidOperationException("The selected display resolution is unavailable. Select an active monitor.");

                outputOptions.OutputFrameSize = new ScreenSize(size.Width, size.Height);
                // The assigned size already preserves the aspect ratio to the nearest even pixels.
                // Fill avoids undefined edge pixels caused by a second round of aspect rounding.
                outputOptions.Stretch = StretchMode.Fill;
            }

            return new RecorderOptions
            {
                SourceOptions = new SourceOptions
                {
                    RecordingSources = new List<RecordingSourceBase> { source }
                },
                OutputOptions = outputOptions
            };
        }

        private void VerifyCaptureDisplay(RecordingSession session)
        {
            string deviceName = session.IsArea ? GetSelectedAreaScreen()?.DeviceName : GetSelectedDisplayDeviceName();
            if (!string.Equals(session.DisplayDeviceName, deviceName, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The selected display changed. Review the capture selection and start again.");
        }

        private static int GetEncoderQuality(int level)
        {
            // Keep the existing default at 70 while giving all ten levels distinct values.
            return level <= 6 ? 10 + level * 10 : 70 + (level - 6) * 30 / 4;
        }

        private IVideoEncoder GetVideoEncoder(string selectedCodec)
        {
            if (selectedCodec == "H.265 (HEVC)")
            {
                return new H265VideoEncoder
                {
                    BitrateMode = vbrCheck.Checked ? H265BitrateControlMode.Quality : H265BitrateControlMode.CBR,
                    EncoderProfile = H265Profile.Main
                };
            }

            return new H264VideoEncoder
            {
                BitrateMode = vbrCheck.Checked ? H264BitrateControlMode.Quality : H264BitrateControlMode.CBR,
                EncoderProfile = H264Profile.Main
            };
        }

        private static string FormatRecordingTime(TimeSpan elapsed)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0:D2}:{1:D2}:{2:D2}",
                elapsed.Ticks / TimeSpan.TicksPerHour, elapsed.Minutes, elapsed.Seconds);
        }

    }
}
