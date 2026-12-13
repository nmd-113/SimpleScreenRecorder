# Rebuilding the bundled recording library

SimpleScreenRecorder embeds an x64 build of ScreenRecorderLib. The source revision is
[ScreenRecorderLib v6.5.1](https://github.com/sskodje/ScreenRecorderLib/tree/042537b2153e1bf202f53c96ab478ec3d4eca030).
The checked-in patch adds explicit Media Foundation video encoder selection and
an audio-only WAV mode that reuses the WASAPI capture and mixing code.
It also fixes startup failure handling, silent packets, and endpoint changes
in WASAPI. An unavailable explicitly selected microphone is never replaced
with the default microphone.

Use Visual Studio 2022 with the Desktop development with C++ workload, the v143
C++/CLI and ATL components, the .NET Framework 4.8 Developer Pack, and Windows SDK
10.0.26100.0. Run the following in a Visual Studio Developer PowerShell, initially
in the SimpleScreenRecorder checkout. The native source checkout must be a new
directory outside this project.

```powershell
$recorder = (Get-Location).Path
$source = 'C:\src\ScreenRecorderLib-6.5.1'
$revision = '042537b2153e1bf202f53c96ab478ec3d4eca030'

git clone --branch v6.5.1 --depth 1 https://github.com/sskodje/ScreenRecorderLib.git $source
if ($LASTEXITCODE -ne 0) { throw 'Cloning ScreenRecorderLib failed.' }
if ((git -C $source rev-parse HEAD) -ne $revision) { throw 'Unexpected ScreenRecorderLib revision.' }

$patch = Join-Path $recorder 'native\ScreenRecorderLib-6.5.1-encoders.patch'
git -C $source apply --check $patch
if ($LASTEXITCODE -ne 0) { throw 'The encoder patch does not apply.' }
git -C $source apply $patch
if ($LASTEXITCODE -ne 0) { throw 'Applying the encoder patch failed.' }

msbuild (Join-Path $source 'ScreenRecorderLib\ScreenRecorderLib.vcxproj') /m /v:minimal /p:Configuration=Release /p:Platform=x64 /p:WindowsTargetPlatformVersion=10.0.26100.0 "/p:SolutionDir=$source\"
if ($LASTEXITCODE -ne 0) { throw 'The native build failed.' }

Copy-Item -LiteralPath (Join-Path $source 'ScreenRecorderLib\bin\x64\Release\ScreenRecorderLib.dll') -Destination (Join-Path $recorder 'Resources\ScreenRecorderLib.dll')
```

Build SimpleScreenRecorder in x64 Release after replacing the resource. The EXE
continues to contain the recording library and uses the installed Windows
Media Foundation components and GPU drivers.
