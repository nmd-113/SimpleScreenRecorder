# Simple Screen Recorder

Simple Screen Recorder is a lightweight, portable Windows screen recorder.

Record a full display or a selected area, with Windows audio, microphone audio, or both.
Save your recordings as MP4 files and control recording with buttons, hotkeys, or the tray menu.

**[Download the latest release](https://github.com/nmd-113/SimpleScreenRecorder/releases/latest)**

![Simple Screen Recorder v1.1.0.6](docs/screenshot.png)

---

## What's new in v1.1.0.6

- Choose H.264 or H.265 and select a compatible GPU or CPU encoder, or let the app choose automatically.
- Record to standard MP4 or, with H.264, fragmented MP4. Keep the original capture size or cap it at up to 2160p.
- Switch between dark and light themes using the title bar. The app remembers your choice.
- Use the separate **Hide** and **Minimize** icons to choose where the window stays available. The refreshed layout also keeps dropdown text steady when focus changes.

## Main Features

- Record full display
- Record selected screen area
- Record Windows audio
- Record microphone audio
- Choose H.264 or H.265 video
- Select a compatible GPU or CPU encoder, or choose automatically
- Choose standard MP4 or fragmented MP4 and an output resolution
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
4. Choose video settings:
   - FPS
   - Quality
   - CBR or VBR
5. Choose what to record:
   - Choose a monitor to record its full display.
   - Click **Select Area** to record only part of the screen.
6. Under **Recording Output**, choose the codec, encoder, file format, and resolution.
7. Click **Start Recording** or press **F9**.
8. Click **Stop Recording** or press **F10**. Wait for the save to finish before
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

**MP4** is the default. With H.264, **Fragmented MP4** is also available and
saves video in fragments inside the `.mp4` container. **Original** keeps the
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

- Windows x64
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
- If an audio source cannot be confirmed at startup, the app shows a warning with the result.
- H.265 support depends on your PC/GPU.

---

## Build from Source

Use Visual Studio 2022 with the .NET Framework 4.8 Developer Pack. Open
`SimpleScreenRecorder.sln`, select **Release | x64**, and build.

The build generates `bin\x64\Release\SimpleScreenRecorder.exe`. The library,
license notices, and debugging symbols are embedded. Distribute this one EXE.
See [the native build instructions](native/README.md) to rebuild the bundled
recording library and its encoder selection patch.

Open `SimpleScreenRec.cs` and `RegionSelectorForm.cs` with **View Designer** to
edit the forms. The Designer uses Consolas. The app loads its embedded
JetBrains Mono at startup, along with device detection, settings, and hotkeys.

---

## License

The application is distributed under the [MIT License](LICENSE.txt).

Recording is powered by [ScreenRecorderLib 6.5.1](https://github.com/sskodje/ScreenRecorderLib),
licensed under [MIT](Resources/ScreenRecorderLib-LICENSE.txt). The embedded JetBrains
Mono font uses the [SIL Open Font License](Resources/JetBrainsMono-OFL.txt).
