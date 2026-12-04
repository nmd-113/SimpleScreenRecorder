using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SimpleScreenRecorder
{
    public partial class ScreenRecorder : Form
    {
        #region Fields

        private string _videosFolder;
        private Rectangle? _selectedRecordingRegion;
        private string _selectedAreaDisplayDeviceName;
        private Rectangle? _selectedAreaDisplayBounds;
        private bool _isSelectingArea;
        private bool _isChoosingFolder;
        private Timer _flashTimer;
        private SelectedAreaOverlayForm _selectedAreaOverlay;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        #endregion

        #region Path Helpers

        private string ResolveOutputPath(string currentPathText)
        {
            if (string.IsNullOrWhiteSpace(currentPathText))
                throw new IOException("Choose a folder for the recording.");

            string directory = Path.GetFullPath(currentPathText);
            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException("The selected recording folder is unavailable: " + directory);

            string fileName = $"Recording_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.mp4";
            return Path.Combine(directory, fileName);
        }

        #endregion

        #region Quality / FPS Helpers

        private int GetBitrateByQuality(int qualityLevel)
        {
            switch (qualityLevel)
            {
                case 1: return 2_000_000;
                case 2: return 4_000_000;
                case 3: return 6_000_000;
                case 4: return 8_000_000;
                case 5: return 12_000_000;
                case 6: return 16_000_000;
                case 7: return 24_000_000;
                case 8: return 35_000_000;
                case 9: return 50_000_000;
                case 10: return 80_000_000;
                default: return 16_000_000;
            }
        }

        private int GetSelectedFrameRate()
        {
            switch (comboBoxFps.SelectedIndex)
            {
                case 0: return 15;
                case 2: return 60;
                case 3: return 120;
                default: return 30;
            }
        }

        private int GetFrameRateSelectionIndex(int frameRate)
        {
            if (frameRate >= 120)
                return 3;
            if (frameRate >= 60)
                return 2;
            if (frameRate <= 15)
                return 0;
            return 1;
        }

        #endregion

        #region Area Helpers

        private void UpdateAreaSelectionUi()
        {
            btnClearArea.Enabled = _captureState == CaptureState.Idle && _selectedRecordingRegion.HasValue;

            if (!_selectedRecordingRegion.HasValue)
                areaStatusLabel.Text = "Area: Full Display";
            else if (GetSelectedAreaScreen() == null)
                areaStatusLabel.Text = "Area: Reselect";
            else
                areaStatusLabel.Text = $"Area: {_selectedRecordingRegion.Value.Width}x{_selectedRecordingRegion.Value.Height}";

            UpdateSelectedAreaOverlay();
        }

        private void UpdateSelectedAreaOverlay()
        {
            if (!_runtimeInitialized || !IsHandleCreated)
                return;

            Screen currentScreen = _isSelectingArea || !Visible || WindowState == FormWindowState.Minimized
                ? null : GetSelectedAreaScreen();
            if (!_selectedRecordingRegion.HasValue || currentScreen == null)
            {
                HideSelectedAreaOverlay();
                return;
            }

            if (_selectedAreaOverlay == null || _selectedAreaOverlay.IsDisposed)
                _selectedAreaOverlay = new SelectedAreaOverlayForm();

            _selectedAreaOverlay.ShowFor(Rectangle.Intersect(_selectedRecordingRegion.Value, currentScreen.Bounds));
        }

        private void HideSelectedAreaOverlay()
        {
            if (_selectedAreaOverlay != null && !_selectedAreaOverlay.IsDisposed)
                _selectedAreaOverlay.Hide();
        }

        private void DisposeSelectedAreaOverlay()
        {
            if (_selectedAreaOverlay == null)
                return;

            _selectedAreaOverlay.Dispose();
            _selectedAreaOverlay = null;
        }

        #endregion

        #region UI Helpers

        private void SetControlsEnabled(bool enabled)
        {
            bool canUsePrimaryAction = enabled
                || _captureState == CaptureState.Recording || _captureState == CaptureState.Paused;
            bool canStop = _captureState == CaptureState.Preparing || _captureState == CaptureState.Countdown
                || _captureState == CaptureState.Starting || _captureState == CaptureState.Recording
                || _captureState == CaptureState.Paused;

            btnStart.Enabled = canUsePrimaryAction;
            btnStop.Enabled = canStop;
            btnSelectArea.Enabled = enabled;
            btnClearArea.Enabled = enabled && _selectedRecordingRegion.HasValue;
            btnBrowse.Enabled = enabled;
            comboBoxMic.Enabled = enabled;
            comboBoxMonitor.Enabled = enabled;
            comboBoxCodec.Enabled = enabled;
            comboBoxFps.Enabled = enabled;
            trackBarQuality.Enabled = enabled;
            cbrCheck.Enabled = enabled;
            vbrCheck.Enabled = enabled;
            countdownChkBox.Enabled = enabled;
            hideonrecordChkBox.Enabled = enabled;
            cbRecordSystemAudio.Enabled = enabled;
            lblStatus.ForeColor = enabled ? Color.White : Color.Red;

            if (startRecordingToolStripMenuItem != null)
                startRecordingToolStripMenuItem.Enabled = canUsePrimaryAction;

            if (stopRecordingToolStripMenuItem != null)
                stopRecordingToolStripMenuItem.Enabled = canStop;

            UpdatePrimaryActionUi();
        }

        private bool TryBeginInvoke(MethodInvoker callback)
        {
            if (callback == null || IsDisposed || Disposing || !IsHandleCreated)
                return false;

            try
            {
                BeginInvoke(callback);
                return true;
            }
            catch (InvalidOperationException)
            {
                // The form handle can be destroyed between the state check and BeginInvoke.
                return false;
            }
        }

        private void UpdatePrimaryActionUi()
        {
            string buttonText = "Start Recording (F9)";
            string menuText = "Start Recording";

            if (_captureState == CaptureState.Paused)
            {
                buttonText = "Resume Recording (F9)";
                menuText = "Resume Recording";
            }
            else if (_captureState == CaptureState.Recording)
            {
                buttonText = "Pause Recording (F9)";
                menuText = "Pause Recording";
            }

            btnStart.Text = buttonText;

            if (startRecordingToolStripMenuItem != null)
                startRecordingToolStripMenuItem.Text = menuText;
        }

        private void ShowPath()
        {
            OpenRecordingsFolder(txtPath.Text);
        }

        private void FlashLabel(Label label, bool enabled, int interval = 500)
        {
            _flashTimer?.Stop();
            label.ForeColor = enabled ? Color.Red : Color.White;
            if (!enabled)
                return;

            if (_flashTimer == null)
            {
                _flashTimer = new Timer(components);
                _flashTimer.Tick += (sender, args) =>
                    label.ForeColor = label.ForeColor == Color.Red ? Color.White : Color.Red;
            }
            _flashTimer.Interval = interval;
            _flashTimer.Start();
        }

        #endregion

        #region Basic UI Events

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            _isChoosingFolder = true;
            try
            {
                using (var dialog = new FolderBrowserDialog
                {
                    Description = "Select folder to save recordings",
                    SelectedPath = Directory.Exists(txtPath.Text) ? txtPath.Text : _videosFolder,
                    ShowNewFolderButton = true
                })
                {
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                        txtPath.Text = dialog.SelectedPath;
                }
            }
            finally
            {
                _isChoosingFolder = false;
            }
        }

        #endregion

        #region Area Selection

        private void BtnSelectArea_Click(object sender, EventArgs e)
        {
            Screen currentScreen = GetSelectedAreaScreen();
            Rectangle initialBounds = currentScreen == null
                ? GetDefaultSelectionBounds()
                : _selectedRecordingRegion.GetValueOrDefault();

            HideSelectedAreaOverlay();
            _isSelectingArea = true;
            try
            {
                using (var selector = new RegionSelectorForm(initialBounds))
                {
                    if (selector.ShowDialog(this) != DialogResult.OK)
                        return;

                    Rectangle selection = selector.SelectedBounds;
                    Screen target = FindAreaScreen(selection);
                    _selectedRecordingRegion = selection;
                    _selectedAreaDisplayDeviceName = target?.DeviceName;
                    _selectedAreaDisplayBounds = target?.Bounds;
                    _selectedAreaDisplayIdentity = target == null ? null : GetDisplayIdentity(target.DeviceName);
                    bool usable = GetSelectedAreaScreen() != null;
                    lblStatus.Text = usable ? "Status: Area selected." : "Status: Reselect an area on an active display.";
                }
            }
            finally
            {
                _isSelectingArea = false;
                UpdateAreaSelectionUi();
            }
        }

        private void BtnClearArea_Click(object sender, EventArgs e)
        {
            _selectedRecordingRegion = null;
            _selectedAreaDisplayDeviceName = null;
            _selectedAreaDisplayIdentity = null;
            _selectedAreaDisplayBounds = null;
            UpdateAreaSelectionUi();
            lblStatus.Text = "Status: Full display mode.";
        }

        private static Screen FindAreaScreen(Rectangle selection)
        {
            Screen bestScreen = null;
            long largestArea = 0;
            foreach (Screen screen in Screen.AllScreens)
            {
                Rectangle intersection = Rectangle.Intersect(selection, screen.Bounds);
                if (intersection.Width < MinRegionWidth || intersection.Height < MinRegionHeight)
                    continue;

                long area = (long)intersection.Width * intersection.Height;
                if (area > largestArea)
                {
                    largestArea = area;
                    bestScreen = screen;
                }
            }
            return bestScreen;
        }

        private Screen GetSelectedAreaScreen()
        {
            if (!_selectedAreaDisplayBounds.HasValue || string.IsNullOrEmpty(_selectedAreaDisplayIdentity))
                return null;

            foreach (Screen screen in Screen.AllScreens)
            {
                if (screen.Bounds == _selectedAreaDisplayBounds.Value
                    && DeviceIdEquals(screen.DeviceName, _selectedAreaDisplayDeviceName)
                    && DeviceIdEquals(GetDisplayIdentity(screen.DeviceName), _selectedAreaDisplayIdentity))
                    return screen;
            }
            return null;
        }

        private Rectangle GetDefaultSelectionBounds()
        {
            const int defaultWidth = 1280;
            const int defaultHeight = 720;

            string deviceName = GetSelectedDisplayDeviceName();
            Screen targetScreen = Array.Find(Screen.AllScreens, screen => DeviceIdEquals(screen.DeviceName, deviceName))
                ?? Screen.PrimaryScreen;
            Rectangle area = targetScreen?.WorkingArea ?? SystemInformation.VirtualScreen;
            int width = Math.Min(defaultWidth, area.Width);
            int height = Math.Min(defaultHeight, area.Height);
            int x = area.Left + (area.Width - width) / 2;
            int y = area.Top + (area.Height - height) / 2;
            return new Rectangle(x, y, width, height);
        }

        #endregion

        #region Window Chrome

        private void Handle_Window_Drag(object sender, MouseEventArgs e)
        {
            if (_runtimeInitialized && e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            UpdateSelectedAreaOverlay();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_runtimeInitialized)
            {
                CleanupRecordingForm();
                DisposeSelectedAreaOverlay();
            }
            base.OnFormClosed(e);
        }

        #endregion
    }
}
