using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SimpleScreenRecorder
{
    internal sealed class WindowCorners
    {
        private const int CornerPreference = 33;
        private const int Round = 2;
        private const int LogicalRadius = 8;

        private readonly Form _form;
        private bool _useLegacyRegion;
        private bool _updatingRegion;
        private Size _regionSize;
        private int _regionDiameter;

        internal WindowCorners(Form form)
        {
            _form = form;
            form.HandleCreated += HandleCreated;
            form.HandleDestroyed += HandleDestroyed;
            form.Resize += UpdateRegion;
            form.DpiChanged += UpdateRegion;

            if (form.IsHandleCreated)
                HandleCreated(form, EventArgs.Empty);
        }

        private void HandleCreated(object sender, EventArgs e)
        {
            Version version = Environment.OSVersion.Version;
            if (version.Major != 10)
                return;

            if (version.Build >= 22000)
            {
                // Let DWM decide when to round, including snapped and maximized states.
                int preference = Round;
                DwmSetWindowAttribute(_form.Handle, CornerPreference, ref preference, sizeof(int));
                return;
            }

            _useLegacyRegion = true;
            UpdateRegion(sender, e);
        }

        private void HandleDestroyed(object sender, EventArgs e)
        {
            // Windows frees the region with its window handle.
            _useLegacyRegion = false;
            _regionSize = Size.Empty;
            _regionDiameter = 0;
        }

        private void UpdateRegion(object sender, EventArgs e)
        {
            if (!_useLegacyRegion || _updatingRegion || !_form.IsHandleCreated || _form.Disposing)
                return;

            // A window region uses outer window coordinates, including native resize borders.
            Size size = _form.Size;
            int diameter = Math.Min(2 * FluentPaint.Scale(_form, LogicalRadius), Math.Min(size.Width, size.Height));
            _updatingRegion = true;
            try
            {
                if (_form.WindowState != FormWindowState.Normal || diameter < 2)
                {
                    ClearRegion();
                    return;
                }

                if (size == _regionSize && diameter == _regionDiameter)
                    return;

                // Include the last pixel on the right and bottom straight edges.
                IntPtr region = CreateRoundRectRgn(0, 0, size.Width + 1, size.Height + 1, diameter, diameter);
                if (region != IntPtr.Zero)
                {
                    if (SetWindowRgn(_form.Handle, region, _form.Visible) != 0)
                    {
                        // SetWindowRgn transfers ownership only on success.
                        _regionSize = size;
                        _regionDiameter = diameter;
                        return;
                    }

                    DeleteObject(region);
                }

                ClearRegion();
            }
            finally
            {
                _updatingRegion = false;
            }
        }

        private void ClearRegion()
        {
            if (_regionDiameter != 0 && SetWindowRgn(_form.Handle, IntPtr.Zero, _form.Visible) != 0)
            {
                _regionSize = Size.Empty;
                _regionDiameter = 0;
            }
        }

        [DllImport("dwmapi.dll", ExactSpelling = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        [DllImport("gdi32.dll", ExactSpelling = true)]
        private static extern IntPtr CreateRoundRectRgn(int left, int top, int right, int bottom, int ellipseWidth, int ellipseHeight);

        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern int SetWindowRgn(IntPtr hwnd, IntPtr region, [MarshalAs(UnmanagedType.Bool)] bool redraw);

        [DllImport("gdi32.dll", ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DeleteObject(IntPtr handle);
    }
}
