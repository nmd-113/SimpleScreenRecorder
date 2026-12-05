using ScreenRecorderLib;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SimpleScreenRecorder
{
    public partial class ScreenRecorder
    {
        private static readonly int[] OutputHeights = { 0, 720, 1080, 1440, 2160 };

        private bool UseFragmentedMp4 => comboBoxFileFormat.SelectedIndex == 1;

        private int SelectedOutputHeight => comboBoxResolution.SelectedIndex >= 0
            ? OutputHeights[comboBoxResolution.SelectedIndex] : 0;

        private VideoEncoderChoice SelectedEncoder => comboBoxEncoder.SelectedItem as VideoEncoderChoice;

        private bool IsHevcSelected => string.Equals(comboBoxCodec.SelectedItem as string,
            "H.265 (HEVC)", StringComparison.Ordinal);

        private void InitializeRecordingOutput(bool fragmented = false, int outputHeight = 0, string encoderId = null)
        {
            UpdateFileFormatChoices(fragmented);

            comboBoxResolution.Items.Clear();
            comboBoxResolution.Items.AddRange(OutputHeights.Select(height =>
                height == 0 ? "Original" : $"Up to {height}p").ToArray());
            comboBoxResolution.SelectedIndex = Math.Max(0, Array.IndexOf(OutputHeights, outputHeight));

            RefreshEncoderChoices(encoderId);
            comboBoxEncoder.DropDown += (sender, args) => RefreshEncoderChoices(SelectedEncoder?.Id);
            comboBoxCodec.SelectedIndexChanged += (sender, args) =>
            {
                UpdateFileFormatChoices(UseFragmentedMp4);
                RefreshEncoderChoices(null);
            };
            comboBoxResolution.SelectedIndexChanged += (sender, args) => UpdateOutputResolution();
            comboBoxMonitor.SelectedIndexChanged += (sender, args) => UpdateOutputResolution();
            UpdateOutputResolution();
        }

        private void UpdateFileFormatChoices(bool fragmented)
        {
            comboBoxFileFormat.Items.Clear();
            comboBoxFileFormat.Items.Add("MP4");
            // The Windows fragmented MP4 sink used by this recorder rejects HEVC.
            if (!IsHevcSelected)
                comboBoxFileFormat.Items.Add("Fragmented MP4");
            comboBoxFileFormat.SelectedIndex = fragmented && comboBoxFileFormat.Items.Count > 1 ? 1 : 0;
        }

        private void RefreshEncoderChoices(string selectedId)
        {
            var choices = VideoEncoderDiscovery.GetChoices(IsHevcSelected);
            VideoEncoderChoice selected = choices.FirstOrDefault(choice =>
                string.Equals(choice.Id, selectedId, StringComparison.OrdinalIgnoreCase));
            if (selected == null && !string.IsNullOrEmpty(selectedId))
            {
                selected = VideoEncoderChoice.Unavailable(selectedId);
                choices.Add(selected);
            }

            comboBoxEncoder.BeginUpdate();
            try
            {
                comboBoxEncoder.Items.Clear();
                comboBoxEncoder.Items.AddRange(choices.ToArray());
                comboBoxEncoder.SelectedItem = selected ?? choices[0];
            }
            finally
            {
                comboBoxEncoder.EndUpdate();
            }
        }

        private void UpdateOutputResolution()
        {
            Rectangle captureBounds;
            if (_selectedRecordingRegion.HasValue)
            {
                Screen screen = GetSelectedAreaScreen();
                captureBounds = screen == null ? Rectangle.Empty
                    : Rectangle.Intersect(_selectedRecordingRegion.Value, screen.Bounds);
            }
            else
            {
                string deviceName = (comboBoxMonitor.SelectedItem as CaptureDevice)?.SourceName;
                Screen screen = Array.Find(Screen.AllScreens, candidate => DeviceIdEquals(candidate.DeviceName, deviceName));
                captureBounds = screen?.Bounds ?? Rectangle.Empty;
            }

            Size size = GetOutputSize(captureBounds.Size, SelectedOutputHeight);
            outputResolutionLabel.Text = size.IsEmpty ? string.Empty : $"{size.Width} × {size.Height}";
        }

        private static Size GetOutputSize(Size input, int heightLimit)
        {
            if (input.Width < 2 || input.Height < 2)
                return Size.Empty;

            int width = input.Width;
            int height = input.Height;
            if (heightLimit > 0)
            {
                int widthLimit = heightLimit * 16 / 9;
                if (width > widthLimit || height > heightLimit)
                {
                    if ((long)width * heightLimit > (long)height * widthLimit)
                    {
                        height = (int)((long)height * widthLimit / width);
                        width = widthLimit;
                    }
                    else
                    {
                        width = (int)((long)width * heightLimit / height);
                        height = heightLimit;
                    }
                }
            }

            // Media Foundation's video formats use an even frame size for 4:2:0 encoding.
            return new Size(Math.Max(2, width & ~1), Math.Max(2, height & ~1));
        }

        private void ApplyEncoderChoice(VideoEncoderOptions options, RecordingSession session)
        {
            VideoEncoderChoice selected = SelectedEncoder;
            if (selected == null)
                return;

            bool automatic = string.IsNullOrEmpty(selected.Id);
            var choices = VideoEncoderDiscovery.GetChoices(IsHevcSelected, automatic, out bool canRankHardware);
            if (automatic)
            {
                // Where per-adapter discovery is unavailable, preserve Windows' ability to use hardware.
                if (!canRankHardware)
                    return;

                options.EncoderCandidates = choices.Skip(1).Select(candidate => new VideoEncoderSelection
                {
                    Clsid = candidate.Clsid,
                    AdapterLuid = candidate.AdapterLuid,
                    HardwareUrl = candidate.HardwareUrl
                }).ToArray();
                return;
            }

            // Resolve a saved identity again so a device change can't replace an explicit choice.
            VideoEncoderChoice current = choices.FirstOrDefault(candidate =>
                string.Equals(candidate.Id, selected.Id, StringComparison.OrdinalIgnoreCase));
            if (current == null)
                throw new InvalidOperationException("The selected encoder is unavailable. Select another encoder or choose Automatic.");

            options.EncoderClsid = current.Clsid;
            options.EncoderAdapterLuid = current.AdapterLuid;
            options.EncoderHardwareUrl = current.HardwareUrl;
            session.EncoderName = current.DisplayName;
        }
    }
}
