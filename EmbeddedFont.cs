using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SimpleScreenRecorder
{
    internal static class EmbeddedFont
    {
        private static readonly PrivateFontCollection FontCollection;
        private static readonly FontFamily UiFamily;
        private static readonly Dictionary<string, Font> FontCache = new Dictionary<string, Font>();
        private static IntPtr _fontData;
        private static IntPtr _gdiFontHandle;

        static EmbeddedFont()
        {
            try
            {
                FontCollection = new PrivateFontCollection();

                using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(
                    "SimpleScreenRecorder.Resources.JetBrainsMono-Regular.ttf"))
                {
                    if (stream == null)
                        throw new FileNotFoundException("Embedded JetBrains Mono font was not found.");

                    using (var buffer = new MemoryStream())
                    {
                        stream.CopyTo(buffer);
                        byte[] fontBytes = buffer.ToArray();
                        _fontData = Marshal.AllocCoTaskMem(fontBytes.Length);
                        Marshal.Copy(fontBytes, 0, _fontData, fontBytes.Length);

                        // WinForms controls commonly render through GDI. A PrivateFontCollection
                        // alone only makes this font available to GDI+, so GDI may substitute a
                        // different family for native controls such as buttons and combo boxes.
                        uint registeredFonts;
                        _gdiFontHandle = AddFontMemResourceEx(
                            _fontData, (uint)fontBytes.Length, IntPtr.Zero, out registeredFonts);
                        if (_gdiFontHandle == IntPtr.Zero || registeredFonts == 0)
                            throw new InvalidOperationException("JetBrains Mono could not be registered for WinForms controls.");

                        FontCollection.AddMemoryFont(_fontData, fontBytes.Length);
                    }
                }

                foreach (FontFamily family in FontCollection.Families)
                {
                    if (string.Equals(family.Name, "JetBrains Mono", StringComparison.OrdinalIgnoreCase))
                    {
                        UiFamily = family;
                        break;
                    }
                }

                if (UiFamily == null)
                    throw new InvalidOperationException("JetBrains Mono family could not be loaded.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Embedded JetBrains Mono could not be loaded: " + ex);

                FontCollection?.Dispose();
                if (_gdiFontHandle != IntPtr.Zero)
                {
                    RemoveFontMemResourceEx(_gdiFontHandle);
                    _gdiFontHandle = IntPtr.Zero;
                }

                if (_fontData != IntPtr.Zero)
                {
                    Marshal.FreeCoTaskMem(_fontData);
                    _fontData = IntPtr.Zero;
                }
            }
        }

        private static Font Create(float size, FontStyle style)
        {
            string key = size.ToString(System.Globalization.CultureInfo.InvariantCulture) + ":" + (int)style;
            if (!FontCache.TryGetValue(key, out Font font))
            {
                font = new Font(UiFamily, size, style, GraphicsUnit.Point);
                FontCache.Add(key, font);
            }

            return font;
        }

        internal static Font Resolve(Font font)
        {
            // Consolas is the designer's stock fallback for the bundled font.
            return UiFamily != null && string.Equals(font.FontFamily.Name, "Consolas", StringComparison.OrdinalIgnoreCase)
                ? Create(font.Size, font.Style)
                : font;
        }

        public static void Apply(Control control)
        {
            Font current = control.Font;
            Font resolved = Resolve(current);
            if (!ReferenceEquals(current, resolved))
                control.Font = resolved;

            foreach (Control child in control.Controls)
                Apply(child);
        }

        [DllImport("gdi32.dll", EntryPoint = "AddFontMemResourceEx", SetLastError = true)]
        private static extern IntPtr AddFontMemResourceEx(
            IntPtr fontData,
            uint fontDataSize,
            IntPtr reserved,
            out uint numberOfFonts);

        [DllImport("gdi32.dll", ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool RemoveFontMemResourceEx(IntPtr handle);
    }
}
