using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SimpleScreenRecorder
{
    internal static class FluentPaint
    {
        internal static int Scale(Control control, int pixels) => (pixels * control.DeviceDpi + 48) / 96;

        internal static void Fill(Graphics graphics, Rectangle bounds, Color color)
        {
            using (var brush = new SolidBrush(color))
                graphics.FillRectangle(brush, bounds);
        }

        internal static void Surface(Graphics graphics, Rectangle bounds, int radius, Color fill, Color border)
        {
            if (bounds.Width < 2 || bounds.Height < 2)
                return;

            float diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height) - 1);
            float right = bounds.Right - 1;
            float bottom = bounds.Bottom - 1;
            using (var shape = new GraphicsPath())
            {
                shape.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                shape.AddArc(right - diameter, bounds.Top, diameter, diameter, 270, 90);
                shape.AddArc(right - diameter, bottom - diameter, diameter, diameter, 0, 90);
                shape.AddArc(bounds.Left, bottom - diameter, diameter, diameter, 90, 90);
                shape.CloseFigure();

                SmoothingMode smoothing = graphics.SmoothingMode;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var brush = new SolidBrush(fill))
                    graphics.FillPath(brush, shape);
                if (!border.IsEmpty)
                {
                    using (var pen = new Pen(border))
                        graphics.DrawPath(pen, shape);
                }
                graphics.SmoothingMode = smoothing;
            }
        }

        internal static Color Blend(Color from, Color to, int amount) => Color.FromArgb(
            (from.R * (100 - amount) + to.R * amount) / 100,
            (from.G * (100 - amount) + to.G * amount) / 100,
            (from.B * (100 - amount) + to.B * amount) / 100);

        internal static Color Border(Color surface, Color text) => Blend(surface, text, 16);
        internal static Color Muted(Color surface, Color text) => Blend(surface, text, 53);

        internal const TextFormatFlags Line = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
            TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
    }

    public class FluentSection : GroupBox
    {
        public FluentSection()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (SystemInformation.HighContrast)
                base.OnPaintBackground(e);
            else
                FluentPaint.Fill(e.Graphics, ClientRectangle, Parent?.BackColor ?? SystemColors.Control);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (SystemInformation.HighContrast)
            {
                base.OnPaint(e);
                return;
            }

            FluentPaint.Surface(e.Graphics, ClientRectangle, FluentPaint.Scale(this, 8), BackColor,
                FluentPaint.Blend(BackColor, ForeColor, 9));
        }
    }

    public class FluentButton : Button
    {
        private bool _pointerOver;
        private bool _pressed;

        public FluentButton()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (SystemInformation.HighContrast)
            {
                base.OnPaint(e);
                return;
            }

            Color parent = Parent?.BackColor ?? SystemColors.Control;
            FluentPaint.Fill(e.Graphics, ClientRectangle, parent);
            Color background = !Enabled ? FluentPaint.Blend(parent, BackColor, 38)
                : _pressed && _pointerOver ? FlatAppearance.MouseDownBackColor
                : _pointerOver ? FlatAppearance.MouseOverBackColor : BackColor;
            if (background.IsEmpty)
                background = BackColor;

            Color foreground = Enabled ? ForeColor : FluentPaint.Muted(background, Parent?.ForeColor ?? ForeColor);
            Color border = Enabled && FlatAppearance.BorderSize > 0 ? FlatAppearance.BorderColor : Color.Empty;
            if (Focused && ShowFocusCues)
                border = Parent?.ForeColor ?? ForeColor;

            FluentPaint.Surface(e.Graphics, ClientRectangle, FluentPaint.Scale(this, 6), background, border);
            if (Image != null)
            {
                int width = FluentPaint.Scale(this, Image.Width);
                int height = FluentPaint.Scale(this, Image.Height);
                e.Graphics.DrawImage(Image, (Width - width) / 2, (Height - height) / 2, width, height);
                return;
            }

            var label = Rectangle.Inflate(ClientRectangle, -FluentPaint.Scale(this, 5), 0);
            TextRenderer.DrawText(e.Graphics, Text, Font, label, foreground, FluentPaint.Line | TextFormatFlags.HorizontalCenter);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _pointerOver = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _pointerOver = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (!Capture)
            {
                _pressed = false;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            base.OnMouseUp(e);
            Invalidate();
        }
    }

    public class FluentChoiceBox : ComboBox
    {
        private int _logicalItemHeight;

        [DefaultValue(0)]
        public int LogicalDropDownWidth { get; set; }

        public FluentChoiceBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // The native control still handles focus, keyboard navigation, the popup, and accessibility.
            DrawField(e.Graphics);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (!DesignMode && DrawMode == DrawMode.OwnerDrawFixed)
            {
                if (_logicalItemHeight == 0)
                    _logicalItemHeight = ItemHeight;
                UpdateDpiMetrics(DeviceDpi);
            }
        }

        protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
        {
            base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
            if (_logicalItemHeight > 0 && DrawMode == DrawMode.OwnerDrawFixed)
                UpdateDpiMetrics(deviceDpiNew);
        }

        private void UpdateDpiMetrics(int dpi)
        {
            // The native owner-drawn row height is a device-pixel value.
            ItemHeight = (_logicalItemHeight * dpi + 48) / 96;
            Height = PreferredHeight;
            Invalidate();
        }

        protected override void OnDropDown(EventArgs e)
        {
            base.OnDropDown(e);
            int width = Math.Max(Width, FluentPaint.Scale(this, LogicalDropDownWidth));
            int chrome = FluentPaint.Scale(this, 36); // Item insets and scrollbar.
            foreach (object item in Items)
            {
                int textWidth = TextRenderer.MeasureText(GetItemText(item), Font, Size.Empty,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
                width = Math.Max(width, textWidth + chrome);
            }
            DropDownWidth = Math.Min(width, Screen.FromControl(this).WorkingArea.Width);
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnSelectedIndexChanged(EventArgs e) { base.OnSelectedIndexChanged(e); Invalidate(); }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            bool selected = (e.State & DrawItemState.Selected) != 0;
            bool field = (e.State & DrawItemState.ComboBoxEdit) != 0;
            bool contrast = SystemInformation.HighContrast;
            Color background = contrast ? (selected ? SystemColors.Highlight : SystemColors.Window)
                : selected && !field ? FluentPaint.Blend(BackColor, ForeColor, 15) : BackColor;
            Color foreground = contrast ? (selected ? SystemColors.HighlightText : SystemColors.WindowText) : ForeColor;
            FluentPaint.Fill(e.Graphics, e.Bounds, background);

            if (e.Index >= 0 && e.Index < Items.Count)
            {
                // Windows can redraw the selected text directly when focus changes.
                // Use the same bounds as the custom field paint in that case.
                var textBounds = field ? GetFieldTextBounds()
                    : Rectangle.Inflate(e.Bounds, -FluentPaint.Scale(this, 8), 0);
                TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, textBounds,
                    foreground, FluentPaint.Line | TextFormatFlags.NoPrefix);
            }
            if (!field)
                e.DrawFocusRectangle();
        }

        private void DrawField(Graphics graphics)
        {
            Color parent = Parent?.BackColor ?? SystemColors.Control;
            FluentPaint.Fill(graphics, ClientRectangle, parent);
            bool contrast = SystemInformation.HighContrast;
            Color background = contrast ? SystemColors.Window : Enabled ? BackColor : FluentPaint.Blend(parent, BackColor, 38);
            Color text = contrast ? (Enabled ? SystemColors.WindowText : SystemColors.GrayText)
                : Enabled ? ForeColor : FluentPaint.Muted(background, ForeColor);
            FluentPaint.Surface(graphics, ClientRectangle, FluentPaint.Scale(this, 5), background,
                contrast || (Focused && Enabled) ? text : FluentPaint.Border(background, text));

            if (SelectedIndex >= 0)
                TextRenderer.DrawText(graphics, GetItemText(SelectedItem), Font, GetFieldTextBounds(), text,
                    FluentPaint.Line | TextFormatFlags.NoPrefix);

            int x = Width - FluentPaint.Scale(this, 13);
            int y = Height / 2;
            int halfWidth = FluentPaint.Scale(this, 4);
            int halfHeight = FluentPaint.Scale(this, 2);
            SmoothingMode smoothing = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var chevron = new Pen(text, 1.15f * DeviceDpi / 96))
                graphics.DrawLines(chevron, new[] {
                    new Point(x - halfWidth, y - halfHeight), new Point(x, y + halfHeight),
                    new Point(x + halfWidth, y - halfHeight)
                });
            graphics.SmoothingMode = smoothing;
        }

        private Rectangle GetFieldTextBounds()
        {
            int inset = FluentPaint.Scale(this, 8);
            int chevronSpace = FluentPaint.Scale(this, 22);
            return new Rectangle(inset, 0, Math.Max(0, Width - inset - chevronSpace), Height);
        }
    }
}
