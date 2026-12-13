using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace SimpleScreenRecorder
{
    internal sealed class RecordingFormat
    {
        internal static readonly RecordingFormat Mp4 = new RecordingFormat("Mp4", "MP4", ".mp4");
        internal static readonly RecordingFormat[] All =
        {
            Mp4,
            new RecordingFormat("FragmentedMp4", "Fragmented MP4", ".mp4", supportsHevc: false),
            new RecordingFormat("Mkv", "MKV", ".mkv", muxer: "matroska"),
            new RecordingFormat("Mov", "MOV", ".mov", muxer: "mov"),
            new RecordingFormat("Avi", "AVI", ".avi", muxer: "avi", supportsHevc: false),
            new RecordingFormat("M4a", "M4A (AAC)", ".m4a", muxer: "ipod", audioCodec: "aac"),
            new RecordingFormat("Mp3", "MP3", ".mp3", muxer: "mp3", audioCodec: "libmp3lame"),
            new RecordingFormat("Wav", "WAV (PCM)", ".wav", audioCodec: "pcm_s16le")
        };

        private RecordingFormat(string id, string label, string extension, string muxer = null,
            string audioCodec = null, bool supportsHevc = true)
        {
            Id = id;
            Label = label;
            Extension = extension;
            Muxer = muxer;
            AudioCodec = audioCodec;
            SupportsHevc = supportsHevc;
        }

        internal string Id { get; }
        private string Label { get; }
        internal string Extension { get; }
        internal string Muxer { get; }
        internal string AudioCodec { get; }
        internal bool SupportsHevc { get; }
        internal bool AudioOnly => AudioCodec != null;
        internal bool Fragmented => Id == "FragmentedMp4";
        internal bool RequiresConversion => Muxer != null;
        public override string ToString() => Label;
    }

    public partial class ScreenRecorder
    {
        private static RecordingOutcome FinalizeOutput(RecordingSession session, RecordingOutcome captured, string finalPath)
        {
            captured.FileAvailable = File.Exists(captured.FilePath);
            captured.MediaVerified = captured.FileAvailable && (session.Format.AudioOnly
                ? HasFinalizedWave(captured.FilePath) : HasFinalizedVideo(captured.FilePath));
            if (!captured.MediaVerified || captured.Error != null || !session.Format.RequiresConversion)
                return captured;

            string temporary = finalPath + "." + Guid.NewGuid().ToString("N") + ".partial";
            bool ownsTemporary = false;
            CancellationToken cancellation = session.ConversionCancellation.Token;
            try
            {
                cancellation.ThrowIfCancellationRequested();
                string streamMap = session.Format.AudioOnly ? "-map 0:a:0"
                    : session.HasAudio ? "-map 0:v:0 -map 0:a:0" : "-map 0:v:0";
                string codec = session.Format.AudioOnly ? "-c:a " + session.Format.AudioCodec + " -b:a 192k"
                    : session.Format.Muxer == "avi" ? "-c copy -bsf:v h264_mp4toannexb -tag:v H264" : "-c copy";

                using (var original = File.Open(captured.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    using (new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.ReadWrite))
                    {
                        ownsTemporary = true;
                        RunFormatTool("-y -i " + QuoteMediaPath(captured.FilePath) + " " + streamMap + " " + codec
                            + " -f " + session.Format.Muxer + " " + QuoteMediaPath(temporary), cancellation);

                        // Read packets through the end without decoding video or audio.
                        // streamhash emits the empty MD5 for a declared track with no data.
                        string hashes = RunFormatTool("-i " + QuoteMediaPath(temporary) + " " + streamMap
                            + " -c copy -f streamhash -hash md5 -", cancellation);
                        int expected = !session.Format.AudioOnly && session.HasAudio ? 2 : 1;
                        string[] lines = hashes.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        if (lines.Length != expected || lines.Any(line =>
                            !line.Contains(",MD5=") || line.EndsWith("d41d8cd98f00b204e9800998ecf8427e", StringComparison.OrdinalIgnoreCase)))
                            throw new IOException("The converted file has an empty or missing media track.");
                    }

                    cancellation.ThrowIfCancellationRequested();
                    File.Move(temporary, finalPath);
                    ownsTemporary = false;
                }

                TryDeleteFormatFile(captured.FilePath);
                return new RecordingOutcome(finalPath) { FileAvailable = true, MediaVerified = true };
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                return new RecordingOutcome(captured.FilePath,
                    "Conversion was canceled for Windows shutdown. The original recording was kept.")
                {
                    FileAvailable = true,
                    MediaVerified = true
                };
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is Win32Exception)
            {
                return new RecordingOutcome(captured.FilePath,
                    "Could not save " + session.Format + ". The original recording was kept.\n" + ex.Message)
                {
                    FileAvailable = true,
                    MediaVerified = true
                };
            }
            finally
            {
                if (ownsTemporary)
                    TryDeleteFormatFile(temporary);
            }
        }

        private static bool HasFinalizedWave(string path)
        {
            // Validate the recorder's fixed PCM header, including the RF64 sizes.
            try
            {
                using (var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var reader = new BinaryReader(stream))
                {
                    if (stream.Length < 84)
                        return false;
                    uint signature = reader.ReadUInt32();
                    bool large = signature == 0x34364652; // RF64
                    if (!large && signature != 0x46464952) // RIFF
                        return false;
                    uint riffSize = reader.ReadUInt32();
                    if (reader.ReadUInt32() != 0x45564157 || // WAVE
                        reader.ReadUInt32() != (large ? 0x34367364 : 0x4b4e554a) || reader.ReadUInt32() != 28)
                        return false;
                    ulong riff64 = reader.ReadUInt64();
                    ulong data64 = reader.ReadUInt64();
                    ulong frames64 = reader.ReadUInt64();
                    if (reader.ReadUInt32() != 0 || reader.ReadUInt32() != 0x20746d66 || // fmt
                        reader.ReadUInt32() != 16 || reader.ReadUInt16() != 1 || reader.ReadUInt16() != 2 ||
                        reader.ReadUInt32() != 48000 || reader.ReadUInt32() != 192000 ||
                        reader.ReadUInt16() != 4 || reader.ReadUInt16() != 16 ||
                        reader.ReadUInt32() != 0x61746164) // data
                        return false;
                    uint dataSize = reader.ReadUInt32();
                    ulong payload = (ulong)(stream.Length - stream.Position);
                    return payload % 4 == 0 && (large
                        ? riffSize == uint.MaxValue && dataSize == uint.MaxValue && riff64 == (ulong)stream.Length - 8
                            && data64 == payload && frames64 == payload / 4
                        : riffSize == stream.Length - 8 && dataSize == payload);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.WriteLine("Unable to verify the audio file: " + ex.Message);
                return false;
            }
        }

        private static string RunFormatTool(string arguments, CancellationToken cancellation)
        {
            cancellation.ThrowIfCancellationRequested();
            using (var tool = Program.OpenFormatTool())
            using (var process = new Process())
            {
                process.StartInfo = new ProcessStartInfo(tool.Name, "-hide_banner -nostdin -loglevel error -xerror " + arguments)
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = Program.RuntimeDirectory,
                    RedirectStandardError = true,
                    RedirectStandardOutput = true
                };
                process.StartInfo.EnvironmentVariables["PATH"] = Environment.SystemDirectory;
                process.StartInfo.EnvironmentVariables.Remove("FFREPORT");
                var errors = new StringBuilder();
                process.ErrorDataReceived += (sender, args) =>
                {
                    if (args.Data != null && errors.Length < 1500)
                        errors.AppendLine(args.Data.Substring(0, Math.Min(args.Data.Length, 1500 - errors.Length)));
                };
                cancellation.ThrowIfCancellationRequested();
                if (!process.Start())
                    throw new IOException("The format tool could not be started.");
                process.BeginErrorReadLine();
                var output = process.StandardOutput.ReadToEndAsync();
                var elapsed = Stopwatch.StartNew();
                while (!process.WaitForExit(250))
                {
                    if (!cancellation.IsCancellationRequested && elapsed.Elapsed < TimeSpan.FromMinutes(30))
                        continue;

                    try { process.Kill(); }
                    catch (InvalidOperationException) when (process.HasExited) { }
                    process.WaitForExit(5000);
                    cancellation.ThrowIfCancellationRequested();
                    throw new IOException("The format conversion timed out.");
                }
                process.WaitForExit();
                cancellation.ThrowIfCancellationRequested();
                if (process.ExitCode != 0)
                    throw new IOException(errors.Length == 0 ? "The format tool reported an error." : errors.ToString().Trim());
                return output.GetAwaiter().GetResult();
            }
        }

        private static string QuoteMediaPath(string path) => "\"" + path + "\"";

        private static void TryDeleteFormatFile(string path)
        {
            try { File.Delete(path); }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.WriteLine("Could not remove a recording work file: " + ex.Message);
            }
        }
    }
}
