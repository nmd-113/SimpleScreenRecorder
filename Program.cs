using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;

namespace SimpleScreenRecorder
{
    internal static class Program
    {
        private const string TempFolderPrefix = "SimpleScreenRecorder_DLLs_";
        private const string FormatToolName = "ffmpeg.exe";
        private const string WinFormsConfigName = "WinForms.config";
        private const string DllFileName = "ScreenRecorderLib.dll";
        private const string ResourceName = "SimpleScreenRecorder.Resources.ScreenRecorderLib.dll";
        private static readonly SecurityIdentifier SystemUser = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
        private static readonly Lazy<byte[]> FormatToolHash = new Lazy<byte[]>(() =>
        {
            using (var resource = OpenEmbeddedFormatTool())
                return ComputeHash(resource);
        });
        private static Assembly _recorderLibrary;

        internal static string RuntimeDirectory { get; private set; }

        [STAThread]
        static void Main()
        {
            Mutex mutex;
            SecurityIdentifier user;
            bool createdNew;
            try
            {
                using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
                    user = identity.User;
                mutex = new Mutex(true, @"Local\SimpleScreenRecorder_" + user.Value, out createdNew);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException
                || ex is SecurityException || ex is WaitHandleCannotBeOpenedException)
            {
                ShowStartupError(ex);
                return;
            }

            using (mutex)
            {
                if (!createdNew)
                    return;

                RunSingleInstance(user);
            }
        }

        private static void RunSingleInstance(SecurityIdentifier user)
        {
            FileStream dllFile = null;
            try
            {
                try
                {
                    RejectSidecarLibrary();
                    CleanupTempFolders(user);
                    RuntimeDirectory = CreatePrivateTempFolder(user);
                    ConfigureWinFormsDpi();
                    string dllPath = Path.Combine(RuntimeDirectory, DllFileName);

                    using (Stream resource = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName))
                    {
                        if (resource == null)
                            throw new FileNotFoundException("Embedded DLL not found: " + ResourceName);

                        byte[] expectedHash = ComputeHash(resource);
                        using (var output = new FileStream(dllPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                        {
                            resource.Position = 0;
                            resource.CopyTo(output);
                        }

                        // Keep the verified file locked against replacement for the
                        // lifetime of the app while permitting the Windows loader to read it.
                        dllFile = new FileStream(dllPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                        if (!expectedHash.SequenceEqual(ComputeHash(dllFile)))
                            throw new IOException("The extracted recording library failed its integrity check.");
                    }

                    _recorderLibrary = Assembly.LoadFrom(dllPath);
                    AppDomain.CurrentDomain.AssemblyResolve += ResolveRecorderLibrary;
                    VerifyRecorderBinding();
                }
                catch (Exception ex)
                {
                    ShowStartupError(ex);
                    return;
                }

                RunApplication();
            }
            finally
            {
                AppDomain.CurrentDomain.AssemblyResolve -= ResolveRecorderLibrary;
                dllFile?.Dispose();
                if (RuntimeDirectory != null)
                    DeleteRuntimeFolder(RuntimeDirectory);
            }
        }

        private static void RejectSidecarLibrary()
        {
            string sidecar = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DllFileName);
            try
            {
                File.GetAttributes(sidecar);
            }
            catch (FileNotFoundException)
            {
                return;
            }
            catch (DirectoryNotFoundException)
            {
                return;
            }

            throw new IOException($"Move {DllFileName} out of the application folder. This EXE contains its own recording library.");
        }

        private static void ConfigureWinFormsDpi()
        {
            // .NET Framework needs its WinForms DPI options before the first
            // WinForms call. Keep the config in the same private folder as the DLL.
            string path = Path.Combine(RuntimeDirectory, WinFormsConfigName);
            using (var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream(
                "SimpleScreenRecorder.Properties.WinForms.config"))
            using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                resource.CopyTo(file);

            AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE", path);
        }

        private static Assembly ResolveRecorderLibrary(object sender, ResolveEventArgs args)
        {
            return _recorderLibrary != null &&
                string.Equals(args.Name, _recorderLibrary.FullName, StringComparison.OrdinalIgnoreCase)
                ? _recorderLibrary : null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void VerifyRecorderBinding()
        {
            if (!ReferenceEquals(typeof(ScreenRecorderLib.Recorder).Assembly, _recorderLibrary))
                throw new FileLoadException("The recorder did not bind to the verified embedded library.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void RunApplication()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var form = new ScreenRecorder())
            {
                form.InitializeRuntime();
                Application.Run(form);
            }
        }

        private static void ShowStartupError(Exception exception)
        {
            Debug.WriteLine(exception);
            MessageBox.Show("The recorder could not start.\n\n" + exception.Message, "Simple Screen Recorder",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static string CreatePrivateTempFolder(SecurityIdentifier user)
        {
            var security = new DirectorySecurity();
            security.SetOwner(user);
            security.SetAccessRuleProtection(true, false);
            const InheritanceFlags inheritance = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
            security.AddAccessRule(new FileSystemAccessRule(user, FileSystemRights.FullControl,
                inheritance, PropagationFlags.None, AccessControlType.Allow));
            security.AddAccessRule(new FileSystemAccessRule(SystemUser, FileSystemRights.FullControl,
                inheritance, PropagationFlags.None, AccessControlType.Allow));

            string folder = Path.Combine(Path.GetTempPath(), TempFolderPrefix + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder, security);
            return folder;
        }

        internal static FileStream OpenFormatTool()
        {
            string path = Path.Combine(RuntimeDirectory, FormatToolName);
            byte[] expectedHash = FormatToolHash.Value;
            if (!File.Exists(path))
            {
                bool created = false;
                try
                {
                    using (var resource = OpenEmbeddedFormatTool())
                    using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        created = true;
                        resource.CopyTo(output);
                    }
                }
                catch
                {
                    if (created)
                    {
                        try { File.Delete(path); }
                        catch (Exception ex) when (IsFileAccessError(ex))
                        {
                            Debug.WriteLine("Partial format tool cleanup deferred: " + ex.Message);
                        }
                    }
                    throw;
                }
            }

            var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            try
            {
                if (!expectedHash.SequenceEqual(ComputeHash(file)))
                    throw new IOException("The extracted format tool failed its integrity check.");
                return file;
            }
            catch
            {
                file.Dispose();
                throw;
            }
        }

        private static GZipStream OpenEmbeddedFormatTool()
        {
            Stream resource = Assembly.GetExecutingAssembly().GetManifestResourceStream(
                "SimpleScreenRecorder.Resources.ffmpeg.exe.gz");
            if (resource == null)
                throw new IOException("The embedded format tool was not found.");
            return new GZipStream(resource, CompressionMode.Decompress);
        }

        private static byte[] ComputeHash(Stream stream)
        {
            using (var sha256 = SHA256.Create())
                return sha256.ComputeHash(stream);
        }

        private static bool IsPrivateRuntimeFolder(string folder, SecurityIdentifier user)
        {
            string suffix = Path.GetFileName(folder).Substring(TempFolderPrefix.Length);
            if (!Guid.TryParseExact(suffix, "N", out _) ||
                (File.GetAttributes(folder) & FileAttributes.ReparsePoint) != 0)
                return false;

            var security = Directory.GetAccessControl(folder);
            return user.Equals(security.GetOwner(typeof(SecurityIdentifier))) && security.AreAccessRulesProtected
                && security.GetAccessRules(true, true, typeof(SecurityIdentifier))
                    .OfType<FileSystemAccessRule>()
                    .All(rule => user.Equals(rule.IdentityReference) || SystemUser.Equals(rule.IdentityReference));
        }

        private static void CleanupTempFolders(SecurityIdentifier user)
        {
            try
            {
                foreach (string folder in Directory.EnumerateDirectories(Path.GetTempPath(), TempFolderPrefix + "*"))
                {
                    try
                    {
                        // Allow time for another session to finish creating and locking its DLL.
                        if (IsPrivateRuntimeFolder(folder, user) &&
                            Directory.GetLastWriteTimeUtc(folder) < DateTime.UtcNow.AddMinutes(-10))
                            DeleteRuntimeFolder(folder);
                    }
                    catch (Exception ex) when (IsFileAccessError(ex))
                    {
                        Debug.WriteLine("Temporary library cleanup skipped: " + ex.Message);
                    }
                }
            }
            catch (Exception ex) when (IsFileAccessError(ex))
            {
                Debug.WriteLine("Temporary library cleanup skipped: " + ex.Message);
            }
        }

        private static void DeleteRuntimeFolder(string folder)
        {
            try
            {
                string[] entries = Directory.GetFileSystemEntries(folder);
                foreach (string entry in entries)
                {
                    string name = Path.GetFileName(entry);
                    bool isLog = name.StartsWith("audio-", StringComparison.Ordinal)
                        && name.EndsWith(".log", StringComparison.Ordinal)
                        && Guid.TryParseExact(Path.GetFileNameWithoutExtension(name).Substring(6), "N", out _);
                    if ((!isLog && !string.Equals(name, DllFileName, StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(name, FormatToolName, StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(name, WinFormsConfigName, StringComparison.OrdinalIgnoreCase))
                        || (File.GetAttributes(entry) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
                        return;
                }

                string dllPath = Path.Combine(folder, DllFileName);
                if (File.Exists(dllPath))
                {
                    // A running process holds a read lock. A mapped image may remain
                    // locked after our read handle closes, until process exit.
                    using (new FileStream(dllPath, FileMode.Open, FileAccess.Read, FileShare.None))
                    {
                    }
                }

                foreach (string entry in entries)
                    File.Delete(entry);
                Directory.Delete(folder, false);
            }
            catch (Exception ex) when (IsFileAccessError(ex))
            {
                Debug.WriteLine("Temporary library cleanup deferred: " + ex.Message);
            }
        }

        private static bool IsFileAccessError(Exception exception) =>
            exception is IOException || exception is UnauthorizedAccessException || exception is SecurityException;
    }
}
