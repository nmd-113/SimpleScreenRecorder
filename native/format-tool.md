# Rebuilding the bundled format tool

Simple Screen Recorder contains a compressed x64 FFmpeg executable. It is
extracted into the private runtime folder for conversion and verification. The
recorder does not use it to capture or encode video, and it does not need it
for MP4, fragmented MP4, or WAV.

The bundled build uses unmodified upstream sources:

| Component | Source archive | SHA-256 |
| --- | --- | --- |
| FFmpeg 8.1.1 | [ffmpeg-8.1.1.tar.xz](https://ffmpeg.org/releases/ffmpeg-8.1.1.tar.xz) | `b6863adde98898f42602017462871b5f6333e65aec803fdd7a6308639c52edf3` |
| LAME 3.100 | [lame-3.100.tar.gz](https://downloads.sourceforge.net/project/lame/lame/3.100/lame-3.100.tar.gz) | `ddfe36cab873794038ae2c1210557ad34857a4b6bdc515785d1da9e175b1da1e` |

See the [FFmpeg license](../Resources/FFmpeg-LGPL.txt) and
[LAME license](../Resources/LAME-LICENSE.txt).
The tool is a separate executable. The recorder launches it as a subprocess.

Extract the source archives side by side in a scratch directory with no spaces
in its path. Use Git Bash with [w64devkit x64 2.12.0](https://github.com/skeeto/w64devkit/releases/tag/v2.12.0)
on the path, after Git's Unix utilities. Set `MAKE_SHELL` to a space-free
Windows path for Git's `usr/bin/sh.exe`. Run these commands from the scratch
directory:

```sh
set -eu
export PATH="/usr/bin:/path/to/w64devkit/bin:$PATH"
MAKE_SHELL=C:/PROGRA~1/Git/usr/bin/sh.exe

cd lame-3.100
CC=gcc.exe AR=ar.exe RANLIB=ranlib.exe sh configure \
  --build=x86_64-w64-mingw32 --host=x86_64-w64-mingw32 \
  --prefix="$(cd .. && pwd)/deps" --disable-shared --enable-static \
  --disable-frontend --disable-decoder --disable-gtktest
make SHELL="$MAKE_SHELL" -j8
make SHELL="$MAKE_SHELL" install

cd ../ffmpeg-8.1.1
sh configure --target-os=mingw32 --cc=gcc.exe --ar=ar.exe --ranlib=ranlib.exe \
  --disable-autodetect --disable-network --disable-doc --disable-debug \
  --disable-x86asm --disable-everything --disable-ffplay --disable-ffprobe \
  --enable-small --enable-protocol=file,pipe \
  --enable-demuxer=mov,matroska,avi,wav,mp3 \
  --enable-muxer=mov,matroska,avi,mp3,ipod,streamhash \
  --enable-encoder=aac,libmp3lame --enable-decoder=pcm_s16le --enable-filter=aresample \
  --enable-parser=h264,hevc,aac,mpegaudio \
  --enable-bsf=h264_mp4toannexb,hevc_mp4toannexb,aac_adtstoasc \
  --enable-libmp3lame --extra-cflags="-I../deps/include" \
  --extra-ldflags="-L../deps/lib -static"
make SHELL="$MAKE_SHELL" V=1 -j12
gzip -n -9 -c ffmpeg.exe > /path/to/SimpleScreenRecorder/Resources/ffmpeg.exe.gz
```

Build Simple Screen Recorder in x64 Release to embed the replacement. Distribute
only the recorder EXE.
