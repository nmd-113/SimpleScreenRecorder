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

            try
            {
                InitializeTrayRecordingIndicator();
                LoadAudioDevices();
                DetectMonitors();
                LoadSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading settings or devices: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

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

                // This notification only queries whether Windows can end the
                // session. Finish the MP4 without committing the app to exit.
                _systemShutdownRequested = true;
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
    }
}
