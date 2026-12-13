using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace SimpleScreenRecorder
{
    public partial class ScreenRecorder : Form
    {
        private bool _runtimeInitialized;
        private bool _isAskingToClose;
        private bool _exitRequested;
        private bool _systemShutdownRequested;

        #region Constructor

        public ScreenRecorder()
        {
            InitializeComponent();
        }

        internal void InitializeRuntime()
        {
            if (_runtimeInitialized)
                return;

            _videosFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
            ApplyUiAppearance();

            appverLbl.Text = "by NaeTech  |  v" + Application.ProductVersion;
            notifyIcon.BalloonTipClicked += NotifyIcon_BalloonTipClicked;
            cbrCheck.CheckedChanged += CbrCheck_CheckedChanged;
            vbrCheck.CheckedChanged += VbrCheck_CheckedChanged;
            trackBarQuality.Scroll += TrackBarQuality_Scroll;
            FormClosing += ScreenRecorder_FormClosing;

            bool useLightTheme = false;
            bool fragmentedMp4 = false;
            int outputResolution = 0;
            string encoderId = null;
            string formatId = null;
            try
            {
                InitializeTrayRecordingIndicator();
                LoadAudioDevices();
                DetectMonitors();
                LoadSettings();
                var settings = Properties.Settings.Default;
                useLightTheme = settings.UseLightTheme;
                fragmentedMp4 = settings.FragmentedMp4;
                outputResolution = settings.OutputResolution;
                encoderId = settings.EncoderSelection;
                formatId = settings.RecordingFormat;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading settings or devices: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ApplyTheme(useLightTheme);
            InitializeRecordingOutput(fragmentedMp4, outputResolution, encoderId, formatId);

            if (string.IsNullOrWhiteSpace(txtPath.Text))
                txtPath.Text = _videosFolder;

            comboBoxMic.DropDown += (sender, args) => LoadAudioDevices();
            comboBoxMonitor.DropDown += (sender, args) => DetectMonitors();

            try
            {
                SystemEvents.DisplaySettingsChanged += RecordingDisplaySettingsChanged;
                Disposed += (sender, args) => SystemEvents.DisplaySettingsChanged -= RecordingDisplaySettingsChanged;
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine("Could not monitor display settings: " + ex.Message);
            }

            _runtimeInitialized = true;
            new WindowCorners(this);
            if (IsHandleCreated)
                InitializeRuntimeHandle();
        }

        #endregion

        #region Form Events

        private void CbrCheck_CheckedChanged(object sender, EventArgs e)
        {
            vbrCheck.Checked = !cbrCheck.Checked;
            TrackBarQuality_Scroll(sender, e);
        }

        private void VbrCheck_CheckedChanged(object sender, EventArgs e)
        {
            cbrCheck.Checked = !vbrCheck.Checked;
            TrackBarQuality_Scroll(sender, e);
        }

        private async void ScreenRecorder_FormClosing(object sender, FormClosingEventArgs e)
        {
            bool systemShutdown = e.CloseReason == CloseReason.WindowsShutDown
                || e.CloseReason == CloseReason.TaskManagerClosing;
            RecordingSession session = _recordingSession;
            if (session == null)
            {
                if (!systemShutdown)
                    _exitRequested = true;
                try
                {
                    SaveSettings();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Could not save settings: " + ex);
                    if (!systemShutdown && !_systemShutdownRequested)
                        MessageBox.Show(this, "Could not save settings:\n" + ex.Message,
                            "Settings Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            e.Cancel = true;
            if (systemShutdown)
            {
                if (_systemShutdownRequested)
                    return;

                // Save the capture, but skip or cancel conversion during a shutdown query.
                _systemShutdownRequested = true;
                session.ConversionCancellation.Cancel();
                RequestRecordingStop(session);
                await session.Finished.Task;
                _systemShutdownRequested = false;
                return;
            }

            if (_exitRequested || _isAskingToClose)
                return;

            if (!ConfirmExit("A recording is in progress or still saving. Stop and exit?"))
                return;

            _exitRequested = true;
            RequestRecordingStop(session);
            await session.Finished.Task;
            TryBeginInvoke(Close);
        }

        private bool ConfirmExit(string message)
        {
            _isAskingToClose = true;
            try
            {
                return MessageBox.Show(this, message, "Confirm Exit", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes;
            }
            finally
            {
                _isAskingToClose = false;
            }
        }

        #endregion

        #region Basic UI Events

        private void TrackBarQuality_Scroll(object sender, EventArgs e)
        {
            if (trackBarQuality == null || lblQualityValue == null)
                return;

            int level = trackBarQuality.Value;
            if (vbrCheck.Checked)
            {
                lblQualityValue.Text = $"Quality: Level {level} ({GetEncoderQuality(level)}%)";
                return;
            }

            string qualityName;
            switch (level)
            {
                case 1: qualityName = "Very Low (2 Mbps)"; break;
                case 2: qualityName = "Low (4 Mbps)"; break;
                case 3: qualityName = "Basic (6 Mbps)"; break;
                case 4: qualityName = "Standard (8 Mbps)"; break;
                case 5: qualityName = "Good (12 Mbps)"; break;
                case 6: qualityName = "Better (16 Mbps)"; break;
                case 7: qualityName = "High (24 Mbps)"; break;
                case 8: qualityName = "Very High (35 Mbps)"; break;
                case 9: qualityName = "Ultra (50 Mbps)"; break;
                case 10: qualityName = "Maximum (80 Mbps)"; break;
                default: qualityName = "Better (16 Mbps)"; break;
            }

            lblQualityValue.Text = "Quality: " + qualityName;
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            if (_recordingSession != null || ConfirmExit("Are you sure you want to exit?"))
                Close();
        }

        private void HideBtn_Click(object sender, EventArgs e)
        {
            HideToTray();
        }

        private void MinimizeBtn_Click(object sender, EventArgs e)
        {
            MinimizeApp();
        }

        #endregion

        // Visual Studio resolves Designer event handlers in the main form file when saving the form.

        private void Handle_Window_Drag(object sender, MouseEventArgs e)
        {
            if (_runtimeInitialized && e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void RecordingTimer_Tick(object sender, EventArgs e)
        {
            if (_recordingSession != null)
                lblRecordingTimer.Text = FormatRecordingTime(_recordingSession.Clock.Elapsed);
        }

        private void NotifyIcon_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            RestoreFromTray();
        }

        private void ShowCtxMenu_Click(object sender, EventArgs e)
        {
            RestoreFromTray();
        }

        private void ShowRecordingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPath();
        }

        private void OpenLastRecordingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenLastRecording();
        }

        private async void StartRecordingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await HandlePrimaryRecordingActionAsync(sender, e);
        }

        private async void StopRecordingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await StopRecording(sender, e);
        }

        private void ExitCtxMenu_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnClearArea_Click(object sender, EventArgs e)
        {
            ClearRecordingArea();
        }

        private void BtnSelectArea_Click(object sender, EventArgs e)
        {
            SelectRecordingArea();
        }

        private void ShowPath_Click(object sender, EventArgs e)
        {
            ShowPath();
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            BrowseRecordingFolder();
        }

        private async void BtnStart_Click(object sender, EventArgs e)
        {
            await HandlePrimaryRecordingActionAsync(sender, e);
        }

        private async void BtnStop_Click(object sender, EventArgs e)
        {
            await StopRecording(sender, e);
        }

        private void ThemeBtn_Click(object sender, EventArgs e)
        {
            ApplyTheme(!_useLightTheme);
        }
    }
}
