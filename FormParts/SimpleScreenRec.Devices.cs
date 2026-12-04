using ScreenRecorderLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SimpleScreenRecorder
{
    public partial class ScreenRecorder
    {
        private const string LegacyDeviceSelection = "(legacy selection)";
        private const string NoMicrophone = "(no microphone)";
        private string _selectedAreaDisplayIdentity;

        private sealed class CaptureDevice
        {
            public CaptureDevice(string id, string name, string sourceName = null)
            {
                Id = id;
                Name = name;
                SourceName = sourceName;
            }

            public string Id { get; }
            public string Name { get; }
            public string SourceName { get; }

            public override string ToString() => Name;
        }

        private static bool DeviceIdEquals(string left, string right) =>
            string.Equals(left, right, StringComparison.OrdinalIgnoreCase);

        private void LoadAudioDevices()
        {
            string selectedId = (comboBoxMic.SelectedItem as CaptureDevice)?.Id ?? NoMicrophone;
            var choices = new List<CaptureDevice> { new CaptureDevice(NoMicrophone, "None", string.Empty) };
            try
            {
                var devices = Recorder.GetSystemAudioDevices(AudioDeviceSource.InputDevices)
                    .Where(device => !string.IsNullOrEmpty(device.DeviceName))
                    .GroupBy(device => device.FriendlyName ?? "Microphone", StringComparer.CurrentCultureIgnoreCase);

                foreach (var group in devices)
                {
                    var endpoints = group.OrderBy(device => device.DeviceName, StringComparer.OrdinalIgnoreCase).ToList();
                    for (int i = 0; i < endpoints.Count; i++)
                    {
                        string name = endpoints.Count == 1 ? group.Key : $"{group.Key} ({i + 1})";
                        choices.Add(new CaptureDevice(endpoints[i].DeviceName, name, endpoints[i].DeviceName));
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Unable to enumerate microphones: " + ex);
            }

            UpdateDeviceChoices(comboBoxMic, choices, selectedId, "microphone");
        }

        private void DetectMonitors()
        {
            string selectedId = (comboBoxMonitor.SelectedItem as CaptureDevice)?.Id;
            var choices = new List<CaptureDevice>();
            try
            {
                string primary = Screen.PrimaryScreen?.DeviceName;
                foreach (var display in Recorder.GetDisplays())
                {
                    if (string.IsNullOrEmpty(display.DeviceName))
                        continue;

                    string name = $"{choices.Count + 1}. {display.FriendlyName}";
                    if (DeviceIdEquals(primary, display.DeviceName))
                        name += " *";

                    choices.Add(new CaptureDevice(GetDisplayIdentity(display.DeviceName), name, display.DeviceName));
                }

                if (string.IsNullOrEmpty(selectedId))
                    selectedId = choices.Find(choice => DeviceIdEquals(choice.SourceName, primary))?.Id;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Unable to enumerate displays: " + ex);
            }

            UpdateDeviceChoices(comboBoxMonitor, choices, selectedId, "display");
        }

        private static void UpdateDeviceChoices(ComboBox comboBox, List<CaptureDevice> choices, string selectedId, string kind)
        {
            comboBox.BeginUpdate();
            try
            {
                comboBox.Items.Clear();
                comboBox.Items.AddRange(choices.ToArray());
                SelectDevice(comboBox, selectedId, kind);
            }
            finally
            {
                comboBox.EndUpdate();
            }
        }

        private static void SelectDevice(ComboBox comboBox, string id, string kind)
        {
            if (string.IsNullOrEmpty(id))
            {
                comboBox.SelectedIndex = comboBox.Items.Count > 0 ? 0 : -1;
                return;
            }

            foreach (CaptureDevice choice in comboBox.Items)
            {
                if (DeviceIdEquals(choice.Id, id))
                {
                    comboBox.SelectedItem = choice;
                    return;
                }
            }

            string name = id == LegacyDeviceSelection
                ? $"Reselect the saved {kind}"
                : $"Selected {kind} is unavailable";
            var unavailable = new CaptureDevice(id, name);
            comboBox.Items.Add(unavailable);
            comboBox.SelectedItem = unavailable;
        }

        private bool TryGetSelectedMicrophoneDeviceId(out string deviceId)
        {
            LoadAudioDevices();
            deviceId = (comboBoxMic.SelectedItem as CaptureDevice)?.SourceName;
            return deviceId != null;
        }

        private string GetSelectedDisplayDeviceName()
        {
            DetectMonitors();
            return (comboBoxMonitor.SelectedItem as CaptureDevice)?.SourceName;
        }

        // DXGI and WinForms identify a desktop source by its GDI name. That alias
        // can be reassigned, so persist the associated monitor interface IDs when available.
        private static string GetDisplayIdentity(string deviceName)
        {
            const uint Active = 1;
            const uint GetDeviceInterfaceName = 1;
            var monitors = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            for (uint index = 0; ; index++)
            {
                var device = new DisplayDevice { Size = Marshal.SizeOf(typeof(DisplayDevice)) };
                if (!EnumDisplayDevices(deviceName, index, ref device, GetDeviceInterfaceName))
                    break;
                if ((device.StateFlags & Active) != 0 && !string.IsNullOrEmpty(device.DeviceId))
                    monitors.Add(device.DeviceId);
            }

            return monitors.Count == 0 ? deviceName : string.Join("|", monitors);
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DisplayDevice
        {
            public int Size;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string DeviceName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceString;
            public uint StateFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceId;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceKey;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EnumDisplayDevices(string device, uint deviceNumber,
            ref DisplayDevice displayDevice, uint flags);
    }
}
