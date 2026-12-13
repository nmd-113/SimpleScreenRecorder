using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleScreenRecorder
{
    public partial class ScreenRecorder
    {
        private bool _useLightTheme;

        private Color StatusTextColor => _useLightTheme
            ? Color.FromArgb(27, 27, 27)
            : Color.FromArgb(245, 245, 245);

        private Color RecordingStatusColor => _useLightTheme
            ? Color.FromArgb(161, 41, 54)
            : Color.FromArgb(255, 150, 152);

        private void ApplyUiAppearance()
        {
            EmbeddedFont.Apply(this);

            contextMenuStrip.Font = EmbeddedFont.Resolve(contextMenuStrip.Font);
            foreach (ToolStripItem item in contextMenuStrip.Items)
                item.Font = EmbeddedFont.Resolve(item.Font);
        }

        private void ApplyTheme(bool useLightTheme)
        {
            bool highlightRecording = lblStatus.ForeColor == RecordingStatusColor;
            _useLightTheme = useLightTheme;
            Color text = StatusTextColor;
            Color muted = useLightTheme ? Color.FromArgb(94, 94, 94) : Color.FromArgb(177, 177, 177);
            Color surface = useLightTheme ? Color.FromArgb(252, 252, 252) : Color.FromArgb(39, 39, 39);
            Color chrome = useLightTheme ? Color.FromArgb(241, 243, 246) : Color.FromArgb(31, 31, 31);
            Color topBarColor = useLightTheme ? Color.FromArgb(235, 238, 243) : Color.FromArgb(37, 39, 42);
            Color input = useLightTheme ? Color.White : Color.FromArgb(46, 46, 46);
            Color button = useLightTheme ? Color.FromArgb(250, 250, 250) : Color.FromArgb(50, 50, 50);
            Color hover = useLightTheme ? Color.FromArgb(230, 235, 241) : Color.FromArgb(60, 60, 60);
            Color pressed = useLightTheme ? Color.FromArgb(218, 228, 238) : Color.FromArgb(67, 67, 67);
            Color border = FluentPaint.Border(button, text);

            BackColor = chrome;
            ForeColor = text;
            topBar.BackColor = topBarColor;
            foreach (Control heading in new Control[] { appLogo, appName, appverLbl })
                heading.BackColor = topBarColor;
            appName.ForeColor = text;
            appverLbl.ForeColor = muted;
            Color sectionHeading = useLightTheme ? Color.FromArgb(78, 82, 88) : Color.FromArgb(200, 200, 200);
            foreach (Label heading in new[] { audioOptionsHeading, videoOptionsHeading, recordingOutputHeading, savePathHeading })
                heading.ForeColor = sectionHeading;

            foreach (GroupBox section in new[] { audioOptionsSection, videoOptionsSection, recordingOutputSection, savePathSection })
            {
                section.BackColor = surface;
                section.ForeColor = text;
                foreach (Control child in section.Controls)
                {
                    if (child is Label || child is CheckBox)
                        child.ForeColor = text;
                    else if (child is ComboBox || child is TextBox)
                    {
                        child.BackColor = input;
                        child.ForeColor = text;
                    }
                }
            }

            pathField.BackColor = input;
            pathField.ForeColor = text;
            txtPath.BackColor = input;
            txtPath.ForeColor = text;
            trackBarQuality.BackColor = surface;
            foreach (Control caption in new Control[] { areaStatusLabel, lblQualityValue, outputResolutionLabel, lblRecordingTimer })
                caption.ForeColor = muted;
            countdownChkBox.ForeColor = text;
            hideonrecordChkBox.ForeColor = text;
            statusSection.BackColor = surface;
            statusSection.ForeColor = text;
            lblStatus.BackColor = surface;
            lblStatus.ForeColor = highlightRecording ? RecordingStatusColor : text;
            lblRecordingTimer.BackColor = surface;

            foreach (Button action in new[] { btnSelectArea, btnClearArea, btnBrowse, showPath })
            {
                ApplyButtonColors(action, button, text, hover, pressed);
                action.FlatAppearance.BorderColor = border;
            }

            Color stopBackground = useLightTheme ? Color.FromArgb(200, 213, 229) : button;
            ApplyButtonColors(btnStop, stopBackground, text,
                useLightTheme ? FluentPaint.Blend(stopBackground, Color.Black, 5) : hover,
                useLightTheme ? FluentPaint.Blend(stopBackground, Color.Black, 10) : pressed);
            btnStop.FlatAppearance.BorderColor = useLightTheme ? FluentPaint.Border(stopBackground, text) : border;

            Color accent = useLightTheme ? Color.FromArgb(0, 100, 190) : Color.FromArgb(96, 205, 255);
            ApplyButtonColors(btnStart, accent, useLightTheme ? Color.White : Color.FromArgb(17, 26, 34),
                FluentPaint.Blend(accent, Color.White, 12), FluentPaint.Blend(accent, Color.Black, 10));

            foreach (Button action in new[] { themeBtn, minimizeBtn, hideBtn })
                ApplyButtonColors(action, topBarColor, text, hover, pressed);
            ApplyButtonColors(exitBtn, topBarColor, text, useLightTheme ? Color.FromArgb(244, 203, 210) : Color.FromArgb(170, 52, 70),
                useLightTheme ? Color.FromArgb(232, 173, 183) : Color.FromArgb(146, 41, 58));

            hideBtn.Image = useLightTheme ? LightChromeIcons.Hide : Properties.Resources.HideToTray;
            minimizeBtn.Image = useLightTheme ? LightChromeIcons.Minimize : Properties.Resources.Minimize;
            themeBtn.Text = useLightTheme ? "\u263E" : "\u2600";
            themeBtn.AccessibleName = useLightTheme ? "Switch to dark theme" : "Switch to light theme";
            toolTip.SetToolTip(themeBtn, themeBtn.AccessibleName);

            contextMenuStrip.BackColor = surface;
            contextMenuStrip.ForeColor = text;
            contextMenuStrip.Renderer = new ToolStripProfessionalRenderer(new MenuColors(surface, hover, border))
            {
                RoundedEdges = true
            };
        }

        private bool _windowFitPending;
        private bool _movingWindow;
        private Rectangle _fittedWorkArea;

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            FitMainWindow();
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            if (_runtimeInitialized && Visible && !_movingWindow &&
                Screen.FromControl(this).WorkingArea != _fittedWorkArea)
                QueueWindowFit();
        }

        protected override void OnResizeBegin(EventArgs e)
        {
            _movingWindow = true;
            base.OnResizeBegin(e);
        }

        protected override void OnResizeEnd(EventArgs e)
        {
            _movingWindow = false;
            base.OnResizeEnd(e);
            QueueWindowFit();
        }

        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            // Let WinForms finish scaling the children and positioning the window.
            QueueWindowFit();
        }

        private void QueueWindowFit()
        {
            if (!_runtimeInitialized || _movingWindow || _windowFitPending || !IsHandleCreated)
                return;

            _windowFitPending = TryBeginInvoke(() =>
            {
                _windowFitPending = false;
                if (!_movingWindow)
                    FitMainWindow();
            });
        }

        private void FitMainWindow()
        {
            if (!_runtimeInitialized || !Visible || WindowState != FormWindowState.Normal)
                return;

            _fittedWorkArea = Screen.FromControl(this).WorkingArea;
            Size available = _fittedWorkArea.Size;
            Point scroll = contentPanel.AutoScrollPosition;
            int width = audioOptionsSection.Right - scroll.X + FluentPaint.Scale(this, 20);
            int height = topBar.Height + statusSection.Bottom - scroll.Y + FluentPaint.Scale(this, 22);
            var size = new Size(Math.Min(width, available.Width), Math.Min(height, available.Height));
            if (ClientSize != size)
                ClientSize = size;
        }

        private static void ApplyButtonColors(Button button, Color background, Color foreground, Color hover, Color pressed)
        {
            button.BackColor = background;
            button.ForeColor = foreground;
            button.FlatAppearance.MouseOverBackColor = hover;
            button.FlatAppearance.MouseDownBackColor = pressed;
        }

        private static class LightChromeIcons
        {
            internal static readonly Image Hide = Recolor(Properties.Resources.HideToTray);
            internal static readonly Image Minimize = Recolor(Properties.Resources.Minimize);

            private static Image Recolor(Image icon)
            {
                var result = new Bitmap(icon);
                for (int y = 0; y < result.Height; y++)
                {
                    for (int x = 0; x < result.Width; x++)
                    {
                        int alpha = result.GetPixel(x, y).A;
                        result.SetPixel(x, y, Color.FromArgb(alpha, 34, 43, 55));
                    }
                }

                return result;
            }
        }

        private sealed class MenuColors : ProfessionalColorTable
        {
            private readonly Color _surface;
            private readonly Color _hover;
            private readonly Color _border;

            public MenuColors(Color surface, Color hover, Color border)
            {
                _surface = surface;
                _hover = hover;
                _border = border;
            }

            public override Color ToolStripDropDownBackground => _surface;
            public override Color MenuItemSelected => _hover;
            public override Color MenuItemBorder => _border;
            public override Color MenuBorder => _border;
        }
    }
}
