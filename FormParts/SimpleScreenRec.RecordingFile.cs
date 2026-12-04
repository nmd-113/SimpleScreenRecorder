using System;
using System.Diagnostics;
using System.IO;

namespace SimpleScreenRecorder
{
    public partial class ScreenRecorder
    {
        private static bool HasFinalizedVideo(string path)
        {
            try
            {
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var reader = new BinaryReader(stream))
                {
                    bool hasFileType = false;
                    bool hasVideo = false;
                    bool hasMediaData = false;
                    while (stream.Position < stream.Length)
                    {
                        if (!TryReadMp4Box(reader, stream.Length, out uint type, out long end))
                            return false;

                        if (type == 0x66747970 && end - stream.Position >= 8) // ftyp
                            hasFileType = true;
                        else if (type == 0x6d646174 && end > stream.Position) // mdat
                            hasMediaData = true;
                        else if (type == 0x6d6f6f76) // moov
                            hasVideo |= ContainsVideoTrack(reader, end);

                        stream.Position = end;
                    }
                    return hasFileType && hasVideo && hasMediaData;
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.WriteLine("Unable to verify the recording container: " + ex.Message);
                return false;
            }
        }

        private static bool ContainsVideoTrack(BinaryReader reader, long movieEnd)
        {
            Stream stream = reader.BaseStream;
            while (TryReadMp4Box(reader, movieEnd, out uint type, out long trackEnd))
            {
                if (type == 0x7472616b // trak
                    && FindMp4Box(reader, trackEnd, 0x6d646961, out long mediaEnd) // mdia
                    && ContainsVideoSamples(reader, mediaEnd))
                    return true;

                stream.Position = trackEnd;
            }
            return false;
        }

        private static bool ContainsVideoSamples(BinaryReader reader, long mediaEnd)
        {
            Stream stream = reader.BaseStream;
            long mediaStart = stream.Position;
            if (!FindMp4Box(reader, mediaEnd, 0x68646c72, out long handlerEnd) // hdlr
                || handlerEnd - stream.Position < 12)
                return false;

            stream.Position += 8; // version, flags, and predefined field
            if (ReadMp4UInt32(reader) != 0x76696465) // vide
                return false;

            stream.Position = mediaStart;
            if (!FindMp4Box(reader, mediaEnd, 0x6d696e66, out long infoEnd) // minf
                || !FindMp4Box(reader, infoEnd, 0x7374626c, out long tableEnd)) // stbl
                return false;

            while (TryReadMp4Box(reader, tableEnd, out uint type, out long end))
            {
                if ((type == 0x7374737a || type == 0x73747a32) // stsz or stz2
                    && end - stream.Position >= 12)
                {
                    stream.Position += 4; // version and flags
                    uint sampleSize = ReadMp4UInt32(reader);
                    uint sampleCount = ReadMp4UInt32(reader);
                    long bytesAvailable = end - stream.Position;
                    if (type == 0x7374737a)
                        return sampleCount > 0 && (sampleSize != 0 || bytesAvailable >= 4L * sampleCount);

                    uint fieldBits = sampleSize & 0xff;
                    return sampleCount > 0 && (fieldBits == 4 || fieldBits == 8 || fieldBits == 16)
                        && bytesAvailable >= ((long)fieldBits * sampleCount + 7) / 8;
                }

                stream.Position = end;
            }
            return false;
        }

        private static bool FindMp4Box(BinaryReader reader, long parentEnd, uint expectedType, out long end)
        {
            while (TryReadMp4Box(reader, parentEnd, out uint type, out end))
            {
                if (type == expectedType)
                    return true;
                reader.BaseStream.Position = end;
            }
            return false;
        }

        private static bool TryReadMp4Box(BinaryReader reader, long parentEnd, out uint type, out long end)
        {
            Stream stream = reader.BaseStream;
            long start = stream.Position;
            long remaining = parentEnd - start;
            end = 0;
            type = 0;
            if (remaining < 8)
                return false;

            ulong length = ReadMp4UInt32(reader);
            type = ReadMp4UInt32(reader);
            if (length == 1)
            {
                if (remaining < 16)
                    return false;
                length = ((ulong)ReadMp4UInt32(reader) << 32) | ReadMp4UInt32(reader);
            }
            else if (length == 0)
            {
                length = (ulong)remaining;
            }

            if (length < (ulong)(stream.Position - start) || length > (ulong)remaining)
                return false;

            end = start + (long)length;
            return true;
        }

        private static uint ReadMp4UInt32(BinaryReader reader)
        {
            return ((uint)reader.ReadByte() << 24) | ((uint)reader.ReadByte() << 16)
                | ((uint)reader.ReadByte() << 8) | reader.ReadByte();
        }
    }
}
