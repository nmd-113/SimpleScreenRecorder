using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;

namespace SimpleScreenRecorder
{
    internal sealed class VideoEncoderChoice
    {
        internal VideoEncoderChoice(string id, string name, Guid clsid = default, long? adapterLuid = null,
            string hardwareUrl = null)
        {
            Id = id;
            DisplayName = name;
            Clsid = clsid;
            AdapterLuid = adapterLuid;
            HardwareUrl = hardwareUrl;
        }

        internal string Id { get; }
        internal string DisplayName { get; }
        internal Guid Clsid { get; }
        internal long? AdapterLuid { get; }
        internal string HardwareUrl { get; }

        internal static VideoEncoderChoice Unavailable(string id) => new VideoEncoderChoice(id, "Saved encoder unavailable");

        public override string ToString() => DisplayName;
    }

    internal static class VideoEncoderDiscovery
    {
        private static readonly Guid VideoEncoderCategory = new Guid("f79eac7d-e545-4387-bdee-d647d7bde42a");
        private static readonly Guid VideoType = new Guid("73646976-0000-0010-8000-00aa00389b71");
        private static readonly Guid H264Type = new Guid("34363248-0000-0010-8000-00aa00389b71");
        private static readonly Guid HevcType = new Guid("43564548-0000-0010-8000-00aa00389b71");
        private static readonly Guid AdapterLuidKey = new Guid("1d39518c-e220-4da8-a07f-ba172552d6b1");
        private static readonly Guid EncoderClsidKey = new Guid("6821c42b-65a4-4e82-99bc-9a88205ecd0c");
        private static readonly Guid EncoderNameKey = new Guid("314ffbae-5b41-4c95-9c19-4e7d586face3");
        private static readonly Guid HardwareUrlKey = new Guid("2fb866ac-b078-4942-ab6c-003d05cda674");
        private static readonly Guid AdapterFactoryId = new Guid("78ee5945-c36e-4b13-a669-005dd11c0f06");
        private static readonly Guid AdapterListId = new Guid("526c7776-40e9-459b-b711-f32ad76dfc28");
        private static readonly Guid AdapterId = new Guid("f0db4c7f-fe5a-42a2-bd62-f2a6cf6fc83e");
        private static readonly Guid D3D11Graphics = new Guid("8c47866b-7583-450d-f0f0-6bada895af4b");
        private static readonly Guid D3D12Graphics = new Guid("0c9ece4d-2f6e-4f01-8c96-e89e331b47b1");

        private const uint SoftwareEncoders = 0x01 | 0x02; // Synchronous and asynchronous software transforms.
        private const uint HardwareEncoders = 0x04;
        private const uint SortAndFilter = 0x40;
        private const uint MediaFoundationVersion = 0x00020070;

        internal static List<VideoEncoderChoice> GetChoices(bool hevc) => GetChoices(hevc, false, out _);

        internal static List<VideoEncoderChoice> GetChoices(bool hevc, bool includeIntegratedFallback,
            out bool canRankHardware)
        {
            canRankHardware = false;
            var choices = new List<VideoEncoderChoice> { new VideoEncoderChoice(string.Empty, "Automatic") };
            try
            {
                if (MFStartup(MediaFoundationVersion, 0) < 0)
                    return choices;
            }
            catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException)
            {
                Debug.WriteLine("Media Foundation encoder discovery is unavailable: " + ex.Message);
                return choices;
            }

            try
            {
                var output = new TransformType { Major = VideoType, Subtype = hevc ? HevcType : H264Type };
                try
                {
                    List<GpuAdapter> adapters = GetGpuAdapters(D3D11Graphics);
                    if (adapters.Count == 0)
                        adapters = GetGpuAdapters(D3D12Graphics);

                    // The dropdown offers the first usable GPU. Automatic also needs
                    // integrated candidates in case the discrete encoder cannot start.
                    GpuAdapter primary = adapters.FirstOrDefault(adapter => !adapter.Integrated);
                    AddEncoders(choices, output, primary, HardwareEncoders);
                    if (includeIntegratedFallback || choices.Count == 1)
                    {
                        foreach (GpuAdapter integrated in adapters.Where(adapter => adapter.Integrated))
                        {
                            AddEncoders(choices, output, integrated, HardwareEncoders);
                            if (!includeIntegratedFallback && choices.Count > 1)
                                break;
                        }
                    }
                    canRankHardware = adapters.Count > 0;
                }
                catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException)
                {
                    // Older Windows builds retain Automatic and software discovery.
                    Debug.WriteLine("Per-GPU encoder discovery is unavailable: " + ex.Message);
                }

                AddEncoders(choices, output, null, SoftwareEncoders);
                return choices;
            }
            finally
            {
                MFShutdown();
            }
        }

        private static void AddEncoders(List<VideoEncoderChoice> choices, TransformType output, GpuAdapter adapter, uint flags)
        {
            if (flags == HardwareEncoders && adapter == null)
                return;

            IntPtr attributes = IntPtr.Zero;
            IntPtr result = IntPtr.Zero;
            int count = 0;
            try
            {
                int hr;
                if (adapter == null)
                {
                    hr = MFTEnumEx(VideoEncoderCategory, flags | SortAndFilter, IntPtr.Zero, ref output, out result, out count);
                }
                else
                {
                    if (MFCreateAttributes(out attributes, 1) < 0)
                        return;
                    Guid key = AdapterLuidKey;
                    long luid = adapter.Luid;
                    if (GetMethod<SetBlob>(attributes, 26)(attributes, ref key, ref luid, sizeof(long)) < 0)
                        return;

                    hr = MFTEnum2(VideoEncoderCategory, flags | SortAndFilter, IntPtr.Zero, ref output, attributes,
                        out result, out count);
                }

                if (hr >= 0)
                {
                    for (int index = 0; index < count; index++)
                        AddEncoder(choices, Marshal.ReadIntPtr(result, index * IntPtr.Size), adapter);
                }
                else
                {
                    Debug.WriteLine($"Video encoder enumeration failed (0x{hr:X8}).");
                }
            }
            finally
            {
                if (result != IntPtr.Zero)
                {
                    for (int index = 0; index < count; index++)
                        Release(Marshal.ReadIntPtr(result, index * IntPtr.Size));
                    Marshal.FreeCoTaskMem(result);
                }
                Release(attributes);
            }
        }

        private static void AddEncoder(List<VideoEncoderChoice> choices, IntPtr activation, GpuAdapter adapter)
        {
            Guid clsidKey = EncoderClsidKey;
            if (activation == IntPtr.Zero || GetMethod<GetGuid>(activation, 10)(activation, ref clsidKey, out Guid clsid) < 0)
                return;

            string hardwareUrl = adapter == null ? null : ReadAttributeString(activation, HardwareUrlKey);
            string prefix = adapter == null ? "Software" : adapter.Integrated ? "Integrated GPU" : "Dedicated GPU";
            string id = adapter == null ? $"software|{clsid:D}" : $"gpu|{adapter.Identity}|{clsid:D}|{hardwareUrl}";
            if (choices.Any(choice => string.Equals(choice.Id, id, StringComparison.OrdinalIgnoreCase)))
                return;

            string name = ReadAttributeString(activation, EncoderNameKey);
            if (string.IsNullOrWhiteSpace(name))
                name = clsid.ToString("D");

            string displayName = $"{prefix} · {name}";
            string uniqueName = displayName;
            for (int duplicate = 2; choices.Any(choice => choice.DisplayName == uniqueName); duplicate++)
                uniqueName = $"{displayName} ({duplicate})";

            choices.Add(new VideoEncoderChoice(id, uniqueName, clsid, adapter?.Luid, hardwareUrl));
        }

        private static string ReadAttributeString(IntPtr activation, Guid key)
        {
            IntPtr value = IntPtr.Zero;
            try
            {
                int hr = GetMethod<GetAllocatedString>(activation, 13)(activation, ref key, out value, out uint length);
                return hr >= 0 && value != IntPtr.Zero && length > 0 && length <= int.MaxValue
                    ? Marshal.PtrToStringUni(value, (int)length) : null;
            }
            finally
            {
                Marshal.FreeCoTaskMem(value);
            }
        }

        private static List<GpuAdapter> GetGpuAdapters(Guid graphicsAttribute)
        {
            var adapters = new List<GpuAdapter>();
            IntPtr factory = IntPtr.Zero;
            IntPtr list = IntPtr.Zero;
            IntPtr propertyBuffer = IntPtr.Zero;
            try
            {
                Guid factoryId = AdapterFactoryId;
                Guid listId = AdapterListId;
                if (DXCoreCreateAdapterFactory(ref factoryId, out factory) < 0 ||
                    GetMethod<CreateAdapterList>(factory, 3)(factory, 1, ref graphicsAttribute, ref listId, out list) < 0)
                    return adapters;

                int highPerformance = 2;
                GetMethod<SortAdapterList>(list, 7)(list, 1, ref highPerformance);
                uint count = GetMethod<GetAdapterCount>(list, 4)(list);
                Guid adapterId = AdapterId;
                propertyBuffer = Marshal.AllocHGlobal(16);
                var hardwareId = new byte[16];
                var getAdapter = GetMethod<GetAdapter>(list, 3);
                for (uint index = 0; index < count; index++)
                {
                    IntPtr adapter = IntPtr.Zero;
                    try
                    {
                        if (getAdapter(list, index, ref adapterId, out adapter) < 0)
                            continue;

                        var getProperty = GetMethod<GetAdapterProperty>(adapter, 6);
                        if (getProperty(adapter, AdapterProperty.IsHardware, new UIntPtr(1), propertyBuffer) < 0 ||
                            Marshal.ReadByte(propertyBuffer) == 0 ||
                            getProperty(adapter, AdapterProperty.IsIntegrated, new UIntPtr(1), propertyBuffer) < 0)
                            continue;
                        bool integrated = Marshal.ReadByte(propertyBuffer) != 0;

                        if (getProperty(adapter, AdapterProperty.InstanceLuid, new UIntPtr(8), propertyBuffer) < 0)
                            continue;
                        long luid = Marshal.ReadInt64(propertyBuffer);

                        if (getProperty(adapter, AdapterProperty.HardwareId, new UIntPtr(16), propertyBuffer) < 0)
                            continue;
                        Marshal.Copy(propertyBuffer, hardwareId, 0, hardwareId.Length);
                        adapters.Add(new GpuAdapter(luid, integrated, Convert.ToBase64String(hardwareId)));
                    }
                    finally
                    {
                        Release(adapter);
                    }
                }
                return adapters;
            }
            finally
            {
                Marshal.FreeHGlobal(propertyBuffer);
                Release(list);
                Release(factory);
            }
        }

        // These slots follow the Windows SDK definitions of IMFAttributes and the DXCore interfaces.
        private static T GetMethod<T>(IntPtr instance, int slot) where T : class
        {
            IntPtr address = Marshal.ReadIntPtr(Marshal.ReadIntPtr(instance), slot * IntPtr.Size);
            return Marshal.GetDelegateForFunctionPointer(address, typeof(T)) as T;
        }

        private static void Release(IntPtr instance)
        {
            if (instance != IntPtr.Zero)
                Marshal.Release(instance);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct TransformType
        {
            public Guid Major;
            public Guid Subtype;
        }

        private enum AdapterProperty : uint
        {
            InstanceLuid = 0,
            HardwareId = 3,
            IsHardware = 11,
            IsIntegrated = 12
        }

        private sealed class GpuAdapter
        {
            internal GpuAdapter(long luid, bool integrated, string identity)
            {
                Luid = luid;
                Integrated = integrated;
                Identity = identity;
            }

            internal long Luid { get; }
            internal bool Integrated { get; }
            internal string Identity { get; }
        }

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int SetBlob(IntPtr instance, ref Guid key, ref long value, uint size);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int GetGuid(IntPtr instance, ref Guid key, out Guid value);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int GetAllocatedString(IntPtr instance, ref Guid key, out IntPtr value, out uint length);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int CreateAdapterList(IntPtr instance, uint attributeCount, ref Guid attribute, ref Guid iid, out IntPtr list);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int GetAdapter(IntPtr instance, uint index, ref Guid iid, out IntPtr adapter);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate uint GetAdapterCount(IntPtr instance);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int SortAdapterList(IntPtr instance, uint preferenceCount, ref int preference);
        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int GetAdapterProperty(IntPtr instance, AdapterProperty property, UIntPtr size, IntPtr value);

        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("mfplat.dll", ExactSpelling = true)]
        private static extern int MFStartup(uint version, uint flags);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("mfplat.dll", ExactSpelling = true)]
        private static extern int MFShutdown();
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("mfplat.dll", ExactSpelling = true)]
        private static extern int MFCreateAttributes(out IntPtr attributes, uint initialSize);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("mfplat.dll", ExactSpelling = true)]
        private static extern int MFTEnumEx(Guid category, uint flags, IntPtr inputType, ref TransformType outputType,
            out IntPtr activations, out int activationCount);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("mfplat.dll", ExactSpelling = true)]
        private static extern int MFTEnum2(Guid category, uint flags, IntPtr inputType, ref TransformType outputType,
            IntPtr attributes, out IntPtr activations, out int activationCount);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport("dxcore.dll", ExactSpelling = true)]
        private static extern int DXCoreCreateAdapterFactory(ref Guid iid, out IntPtr factory);
    }
}
