using ScreenRecorderLib;
using System;
using System.Diagnostics;
using System.IO;

namespace SimpleScreenRecorder
{
    public partial class ScreenRecorder
    {
        private sealed class RecordingAudioDiagnostics : IDisposable
        {
            private const string OutputStarted = "Started audio capture on AudioOutputDevice:";
            private const string InputStarted = "Started audio capture on AudioInputDevice:";
            private readonly bool _systemAudio;
            private readonly string _microphoneId;
            private readonly string _logPath;

            private RecordingAudioDiagnostics(bool systemAudio, string microphoneId)
            {
                _systemAudio = systemAudio;
                _microphoneId = microphoneId;
                _logPath = Path.Combine(Program.RuntimeDirectory, "audio-" + Guid.NewGuid().ToString("N") + ".log");
                Options = new LogOptions
                {
                    IsLogEnabled = true,
                    LogSeverityLevel = LogLevel.Info,
                    LogFilePath = _logPath
                };
            }

            public LogOptions Options { get; }

            public static RecordingAudioDiagnostics Create(bool systemAudio, string microphoneDeviceId)
            {
                return systemAudio || !string.IsNullOrEmpty(microphoneDeviceId)
                    ? new RecordingAudioDiagnostics(systemAudio, microphoneDeviceId) : null;
            }

            public string GetWarning()
            {
                bool startedOutput = false;
                bool startedInput = false;
                try
                {
                    using (var stream = new FileStream(_logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var reader = new StreamReader(stream))
                    {
                        // These are startup markers. Bound the read if the check is
                        // deferred until the end of a long recording.
                        for (int i = 0; i < 500; i++)
                        {
                            string line = reader.ReadLine();
                            if (line == null)
                                break;
                            int separator = line.IndexOf(" >> ", StringComparison.Ordinal);
                            if (separator < 0)
                                continue;
                            string message = line.Substring(separator + 4);
                            startedOutput |= message.StartsWith(OutputStarted, StringComparison.Ordinal);
                            startedInput |= message.StartsWith(InputStarted, StringComparison.Ordinal);
                        }
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    Debug.WriteLine("Unable to read audio startup diagnostics: " + ex.Message);
                    return "Audio startup could not be verified.";
                }

                bool missingOutput = _systemAudio && !startedOutput;
                bool missingInput = !string.IsNullOrEmpty(_microphoneId) && !startedInput;
                if (missingOutput && missingInput)
                    return "System audio and microphone startup could not be verified.";
                if (missingOutput)
                    return "System audio startup could not be verified.";
                if (missingInput)
                    return "Microphone startup could not be verified.";
                return null;
            }

            public void Dispose()
            {
                try
                {
                    File.Delete(_logPath);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    Debug.WriteLine("Audio diagnostics cleanup deferred: " + ex.Message);
                }
            }
        }
    }
}
