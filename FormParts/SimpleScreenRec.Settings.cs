using System;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SimpleScreenRecorder
{
    public partial class ScreenRecorder : Form
    {
        #region Load Settings

        private void LoadSettings()
        {
            try
            {
                // .NET stores user settings by application version. Import the
                // previous version only when this version has no saved settings.
                string settingsPath = ConfigurationManager.OpenExeConfiguration(
                    ConfigurationUserLevel.PerUserRoamingAndLocal).FilePath;
                if (!File.Exists(settingsPath))
                    Properties.Settings.Default.Upgrade();
            }
            catch (ConfigurationErrorsException ex)
            {
                Debug.WriteLine("Previous settings could not be upgraded: " + ex.Message);
            }

            string savedPath = Properties.Settings.Default.OutputPath;
            txtPath.Text = string.IsNullOrWhiteSpace(savedPath) ? _videosFolder : savedPath;

            hideonrecordChkBox.Checked = Properties.Settings.Default.HideOnRec;
            countdownChkBox.Checked = Properties.Settings.Default.CountdownEnabled;
            int quality = Properties.Settings.Default.VideoQuality;
            quality = Math.Min(trackBarQuality.Maximum, Math.Max(trackBarQuality.Minimum, quality));
            trackBarQuality.Value = quality;

            comboBoxFps.SelectedIndex = GetFrameRateSelectionIndex(Properties.Settings.Default.FrameRate);
            TrackBarQuality_Scroll(null, null);

            bool useVbr = Properties.Settings.Default.VBREnabled;
            vbrCheck.Checked = useVbr;
            cbrCheck.Checked = !useVbr;
            if (vbrCheck.Checked == cbrCheck.Checked)
            {
                vbrCheck.Checked = true;
                cbrCheck.Checked = false;
            }

            cbRecordSystemAudio.Checked = Properties.Settings.Default.SystemAudioEnabled;

            var settings = Properties.Settings.Default;
            string microphoneId = settings.MicrophoneDeviceId;
            if (string.IsNullOrEmpty(microphoneId))
                microphoneId = settings.MicSelectionIndex > 0 ? LegacyDeviceSelection : NoMicrophone;

            string displayId = settings.DisplayDeviceId;
            if (string.IsNullOrEmpty(displayId))
            {
                // A stored legacy index can refer to any monitor, including index zero.
                _ = settings.DisplaySelection;
                if (settings.PropertyValues[nameof(settings.DisplaySelection)]?.UsingDefaultValue == false)
                    displayId = LegacyDeviceSelection;
            }

            SelectDevice(comboBoxMic, microphoneId, "microphone");
            if (!string.IsNullOrEmpty(displayId))
                SelectDevice(comboBoxMonitor, displayId, "display");

            string savedCodec = Properties.Settings.Default.CodecSelection;
            if (comboBoxCodec.Items.Contains(savedCodec))
            {
                comboBoxCodec.SelectedItem = savedCodec;
            }
            else if (comboBoxCodec.Items.Contains("H.264 (AVC)"))
            {
                comboBoxCodec.SelectedItem = "H.264 (AVC)";
            }
            else
            {
                comboBoxCodec.SelectedIndex = 0;
            }

            LoadSelectedAreaSettings();
        }

        #endregion

        #region Save Settings

        private void SaveSettings()
        {
            Properties.Settings.Default.OutputPath = txtPath.Text;

            Properties.Settings.Default.VideoQuality = trackBarQuality.Value;
            Properties.Settings.Default.FrameRate = GetSelectedFrameRate();
            Properties.Settings.Default.SystemAudioEnabled = cbRecordSystemAudio.Checked;
            Properties.Settings.Default.MicrophoneDeviceId =
                (comboBoxMic.SelectedItem as CaptureDevice)?.Id ?? NoMicrophone;
            Properties.Settings.Default.DisplayDeviceId =
                (comboBoxMonitor.SelectedItem as CaptureDevice)?.Id ?? string.Empty;
            Properties.Settings.Default.CodecSelection = Convert.ToString(comboBoxCodec.SelectedItem);
            Properties.Settings.Default.EncoderSelection = SelectedEncoder?.Id ?? string.Empty;
            Properties.Settings.Default.RecordingFormat = SelectedFormat.Id;
            Properties.Settings.Default.FragmentedMp4 = SelectedFormat.Fragmented;
            Properties.Settings.Default.OutputResolution = SelectedOutputHeight;
            Properties.Settings.Default.UseLightTheme = _useLightTheme;
            Properties.Settings.Default.VBREnabled = vbrCheck.Checked;
            Properties.Settings.Default.HideOnRec = hideonrecordChkBox.Checked;
            Properties.Settings.Default.CountdownEnabled = countdownChkBox.Checked;
            SaveSelectedAreaSettings();

            Properties.Settings.Default.Save();
        }

        #endregion

        #region Settings Mapping Helpers

        private void LoadSelectedAreaSettings()
        {
            var settings = Properties.Settings.Default;
            if (settings.SelectedAreaEnabled)
            {
                _selectedRecordingRegion = new Rectangle(settings.SelectedAreaX, settings.SelectedAreaY,
                    settings.SelectedAreaWidth, settings.SelectedAreaHeight);
                _selectedAreaDisplayDeviceName = settings.SelectedAreaDisplayName;
                _selectedAreaDisplayIdentity = settings.SelectedAreaDisplayIdentity;
                _selectedAreaDisplayBounds = settings.SelectedAreaDisplayBounds;
                // Old selections have no associated display identity. Keep area mode
                // selected so Start requires a new selection or an explicit Clear.
            }

            UpdateAreaSelectionUi();
        }

        private void SaveSelectedAreaSettings()
        {
            var settings = Properties.Settings.Default;
            Rectangle area = _selectedRecordingRegion.GetValueOrDefault();
            settings.SelectedAreaEnabled = _selectedRecordingRegion.HasValue;
            settings.SelectedAreaX = area.X;
            settings.SelectedAreaY = area.Y;
            settings.SelectedAreaWidth = area.Width;
            settings.SelectedAreaHeight = area.Height;
            settings.SelectedAreaDisplayName = _selectedAreaDisplayDeviceName ?? string.Empty;
            settings.SelectedAreaDisplayIdentity = _selectedAreaDisplayIdentity ?? string.Empty;
            settings.SelectedAreaDisplayBounds = _selectedAreaDisplayBounds.GetValueOrDefault();
        }

        #endregion
    }
}
