# Simple Screen Recorder

Simple Screen Recorder is a lightweight, portable Windows screen recorder.

Record a full display or a selected area, with Windows audio, microphone audio, or both.
Save video as MP4, fragmented MP4, MKV, MOV, or AVI. Record audio on its own as
M4A (AAC), MP3, or WAV (PCM). Control recording with buttons, hotkeys, or the tray menu.

**[Download the latest release](https://github.com/nmd-113/SimpleScreenRecorder/releases/latest)**

![Simple Screen Recorder main window](docs/screenshot.png)

---

## What's new in v1.1.0.7

- Save video as MKV, MOV, or AVI using the existing video encoder. If conversion fails, the original MP4 is kept.
- Record Windows audio, a microphone, or both to M4A (AAC), MP3, or WAV (PCM) without screen capture. If audio conversion fails, the original WAV is kept.
- Improved per-monitor DPI scaling for the main window, dropdowns, and area selector. Windows 11 uses native rounded corners and Windows 10 uses a lightweight fallback.
- Improved audio device handling, recording finalization, and checks for incomplete MP4 files.

## Main Features

- Record full display
- Record selected screen area
- Record Windows audio
- Record microphone audio
- Choose H.264 or H.265 video
- Select a compatible GPU or CPU encoder, or choose automatically
- Choose a video or audio-only file format and an output resolution for video
- Switch between dark and light themes with the title-bar icon
- Choose 15, 30, 60, or 120 FPS
- Choose video quality level
- Use CBR or VBR recording mode
- Optional 3-second countdown
- Recording timer
- Tray controls
- Open last recording
- F9 / F10 hotkeys

---

## How to Use

Download `SimpleScreenRecorder.exe` from the [official GitHub releases](https://github.com/nmd-113/SimpleScreenRecorder/releases),
save it to a folder, and run it. No application installation or administrator
privileges are required. You only need the EXE and the runtimes listed under
[Requirements](#requirements).

To update, close the app and replace the EXE in the same folder, keeping the same
filename so your saved preferences can carry over. If an older build saved a
microphone, display, or area without a device identity, confirm that selection
again before recording.

1. Open **Simple Screen Recorder**.
2. Choose where recordings should be saved. If the folder becomes unavailable, choose it again before recording.
3. Choose your audio options:
   - Windows Audio
   - Microphone
4. Under **Recording Output**, choose the **File Format**. For video, choose
   the codec, encoder, and resolution, then set the FPS, quality, and CBR or VBR mode.
5. For video, choose a monitor to record its full display, or click **Select Area**
   to record only part of the screen.
6. Click **Start Recording** or press **F9**.
7. Click **Stop Recording** or press **F10**. Wait for the save to finish before
   closing the app. **F10** also cancels the optional countdown.

While recording, click **Pause Recording** or press **F9** to pause. Click
**Resume Recording** or press **F9** again to continue.

---

## Recording Part of the Screen

Click **Select Area**.

A transparent window will appear.

Move and resize it over the part of the screen you want to record.

Then:

- Press **Enter** to confirm
- Press **Esc** to cancel
- Double-click to confirm

Click **Clear** to return to full-display recording. If the selected display is
unavailable or its layout changes, select the area again before recording.

---

## Video Settings

### FPS

Choose:

- **15 FPS - Low**
- **30 FPS - Standard**
- **60 FPS - Smooth**
- **120 FPS - Very Smooth**

Higher FPS gives smoother video, but uses more system resources and creates larger files.

### Quality

The quality slider has 10 levels.

In CBR mode the slider sets the target bitrate. In VBR mode it sets the encoder
quality target, and file size depends on the content.

## Recording Output

Choose:

- **H.264** for best compatibility
- **H.265** for smaller files, if your PC supports it

**Automatic** tries to initialize encoders on the primary dedicated GPU, then
on integrated GPUs, then in software. Windows handles automatic selection when
GPU discovery is unavailable or returns no candidates. The dropdown lists
compatible encoders on the primary dedicated GPU, or on an integrated GPU when
the dedicated GPU has no matching encoder. Available CPU encoders appear by
name. If your chosen encoder fails to start, try a different encoder, frame
rate, resolution, or quality mode.

**MP4** is the default. **Fragmented MP4** and **AVI** are available with H.264.
**MKV** and **MOV** support H.264 and H.265. MKV, MOV, and AVI use the existing
video encoder and repackage its output without re-encoding. Player support for
H.264 and AAC in AVI varies. If repackaging fails, the original MP4 is kept.

Select **M4A (AAC)**, **MP3**, or **WAV (PCM)** in the same **File Format** dropdown
to record audio without capturing the display. Enable **Windows Audio**, select
a microphone, or use both. Video settings are disabled during audio-only capture.
If M4A or MP3 conversion fails, the original WAV is kept.
If Windows requests shutdown while a recording is active, the app attempts to
finish the original MP4 or WAV and skips or stops any format conversion.

For video, **Original** keeps the
capture size, adjusted to even pixel dimensions when needed. Presets run from
720p up to 2160p (3840 × 2160) and fit the display or selected area inside the
chosen size while keeping its aspect ratio and avoiding upscaling.

---

## Hotkeys

- **F9** = Start/Pause/Resume recording
- **F10** = Stop recording

If another app already uses these keys, Simple Screen Recorder will show a warning.

You can still use the buttons and tray menu.

---

## Tray Menu

**Hide** (`▾`) removes the window from the taskbar and keeps the tray icon.
**Minimize** (`—`) keeps both the taskbar entry and the tray icon. **Hide on record** uses Hide
automatically when recording starts.

To restore from the tray, double-click the tray icon or choose **Show**. Minimized
windows can also be restored from the taskbar.

You can:

- Show the app
- Start recording
- Pause recording
- Resume recording
- Stop recording
- Open recordings folder
- Open last recording
- Exit

---

## Requirements

- Windows 10 or Windows 11 (x64)
- .NET Framework 4.8
- The x64 Visual C++ runtime and Windows Media Foundation used by ScreenRecorderLib

These runtime prerequisites may already be present. Windows N/KN editions may need
the Media Feature Pack. The application does not install or update prerequisites.

---

## Antivirus Notice

Some antivirus products may flag the app. Download only from the
[official releases](https://github.com/nmd-113/SimpleScreenRecorder/releases) and keep
your antivirus protection enabled. If you receive a warning, check it with the
antivirus vendor before running the app.

---

## Notes

- Selected-area recording works best when the selected area is fully inside one monitor.
- If the selected area crosses multiple monitors, the app records the largest usable portion on one display.
- If Windows reports a display change during capture, the recorder stops and saves the current file.
- If the graphics device is lost while using a selected encoder, the app ends
  the recording and attempts to save the frames already captured.
- If an audio source cannot be confirmed at startup, the app shows a warning with the result.
- If a selected microphone is unavailable, the recorder leaves that input silent
  in video recordings or reports a startup error in audio-only mode.
- H.265 support depends on your PC/GPU.

---

## Build from Source

Use Visual Studio 2022 with the .NET Framework 4.8 Developer Pack. Open
`SimpleScreenRecorder.sln`, select **Release | x64**, and build.

The build generates `bin\x64\Release\SimpleScreenRecorder.exe`. The library,
license notices, and debugging symbols are embedded. Distribute this one EXE.
See [the native build instructions](native/README.md) to rebuild the bundled
recording library and its encoder selection patch.
See [the format tool build instructions](native/format-tool.md) for the bundled
FFmpeg and LAME sources and configuration.

Open `SimpleScreenRec.cs` and `RegionSelectorForm.cs` with **View Designer** to
edit the forms. The Designer uses Consolas. The app loads its embedded
JetBrains Mono at startup, along with device detection, settings, and hotkeys.

---

## License

The application is distributed under the [MIT License](LICENSE.txt).

Recording is powered by [ScreenRecorderLib 6.5.1](https://github.com/sskodje/ScreenRecorderLib),
licensed under [MIT](Resources/ScreenRecorderLib-LICENSE.txt). The embedded JetBrains
Mono font uses the [SIL Open Font License](Resources/JetBrainsMono-OFL.txt).
See the licenses for the bundled [FFmpeg format tool](Resources/FFmpeg-LGPL.txt)
and [LAME MP3 encoder](Resources/LAME-LICENSE.txt).

[![Download SimpleScreenRecorder](https://a.fsdn.com/con/app/sf-download-button)](https://sourceforge.net/projects/ssr-simple-screen-recorder/files/latest/download)
