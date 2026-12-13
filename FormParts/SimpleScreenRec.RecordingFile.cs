using System;
using System.Collections.Generic;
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
                    ulong sampleBytes = 0;
                    ulong mediaBytes = 0;
                    bool fragmentHasVideo = false;
                    bool hasVideoFragment = false;
                    bool fragmentPending = false;
                    long fragmentBytes = 0;
                    uint fragmentVideoTrack = 0;
                    var defaultSampleSizes = new Dictionary<uint, uint>();
                    while (stream.Position < stream.Length)
                    {
                        if (!TryReadMp4Box(reader, stream.Length, out uint type, out long end))
                            return false;

                        if (type == 0x66747970 && end - stream.Position >= 8) // ftyp
                            hasFileType = true;
                        else if (type == 0x6d646174) // mdat
                        {
                            long dataBytes = end - stream.Position;
                            mediaBytes += (ulong)dataBytes;
                            if (fragmentPending)
                            {
                                if (fragmentBytes == 0 || dataBytes < fragmentBytes)
                                    return false;
                                hasVideoFragment |= fragmentHasVideo;
                                fragmentPending = false;
                            }
                        }
                        else if (type == 0x6d6f6f76) // moov
                        {
                            long movieStart = stream.Position;
                            sampleBytes = Math.Max(sampleBytes, ReadMovieSampleBytes(reader, end));
                            stream.Position = movieStart;
                            fragmentVideoTrack = ReadFragmentedVideoTrack(reader, end);
                            stream.Position = movieStart;
                            ReadDefaultFragmentSampleSizes(reader, end, defaultSampleSizes);
                        }
                        else if (type == 0x6d6f6f66) // moof
                        {
                            if (fragmentPending || fragmentVideoTrack == 0 || !TryReadFragment(reader, end,
                                    fragmentVideoTrack, defaultSampleSizes, out fragmentHasVideo, out fragmentBytes))
                                return false;
                            fragmentPending = true;
                        }

                        stream.Position = end;
                    }
                    return hasFileType && !fragmentPending && (hasVideoFragment ||
                        (sampleBytes != 0 && mediaBytes >= sampleBytes));
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.WriteLine("Unable to verify the recording container: " + ex.Message);
                return false;
            }
        }

        private static ulong ReadMovieSampleBytes(BinaryReader reader, long movieEnd)
        {
            Stream stream = reader.BaseStream;
            bool hasVideo = false;
            ulong total = 0;
            while (TryReadMp4Box(reader, movieEnd, out uint type, out long trackEnd))
            {
                if (type == 0x7472616b // trak
                    && FindMp4Box(reader, trackEnd, 0x6d646961, out long mediaEnd)) // mdia
                {
                    long mediaStart = stream.Position;
                    uint handler = ReadMediaHandler(reader, mediaEnd);
                    if (handler == 0x76696465 || handler == 0x736f756e) // vide or soun
                    {
                        stream.Position = mediaStart;
                        ulong bytes = ReadTrackSampleBytes(reader, mediaEnd);
                        if (ulong.MaxValue - total < bytes)
                            return 0;
                        total += bytes;
                        hasVideo |= handler == 0x76696465 && bytes != 0;
                    }
                }

                stream.Position = trackEnd;
            }
            return hasVideo ? total : 0;
        }

        private static ulong ReadTrackSampleBytes(BinaryReader reader, long mediaEnd)
        {
            Stream stream = reader.BaseStream;
            if (!FindMp4Box(reader, mediaEnd, 0x6d696e66, out long infoEnd) // minf
                || !FindMp4Box(reader, infoEnd, 0x7374626c, out long tableEnd)) // stbl
                return 0;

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
                    {
                        if (sampleSize != 0)
                            return (ulong)sampleSize * sampleCount;
                        if (bytesAvailable < 4L * sampleCount)
                            return 0;

                        ulong total = 0;
                        for (uint i = 0; i < sampleCount; i++)
                            total += ReadMp4UInt32(reader);
                        return total;
                    }

                    uint fieldBits = sampleSize & 0xff;
                    if ((fieldBits != 4 && fieldBits != 8 && fieldBits != 16)
                        || bytesAvailable < ((long)fieldBits * sampleCount + 7) / 8)
                        return 0;

                    ulong compactTotal = 0;
                    if (fieldBits == 4)
                    {
                        for (uint i = 0; i < sampleCount / 2; i++)
                        {
                            byte packed = reader.ReadByte();
                            compactTotal += (uint)((packed >> 4) + (packed & 15));
                        }
                        if ((sampleCount & 1) != 0)
                            compactTotal += (uint)(reader.ReadByte() >> 4);
                    }
                    else
                    {
                        for (uint i = 0; i < sampleCount; i++)
                        {
                            uint value = reader.ReadByte();
                            compactTotal += fieldBits == 8 ? value : (value << 8) | reader.ReadByte();
                        }
                    }
                    return compactTotal;
                }

                stream.Position = end;
            }
            return 0;
        }

        private static uint ReadMediaHandler(BinaryReader reader, long mediaEnd)
        {
            Stream stream = reader.BaseStream;
            if (!FindMp4Box(reader, mediaEnd, 0x68646c72, out long handlerEnd) // hdlr
                || handlerEnd - stream.Position < 12)
                return 0;

            stream.Position += 8; // version, flags, and predefined field
            return ReadMp4UInt32(reader);
        }

        private static uint ReadFragmentedVideoTrack(BinaryReader reader, long movieEnd)
        {
            Stream stream = reader.BaseStream;
            while (TryReadMp4Box(reader, movieEnd, out uint type, out long trackEnd))
            {
                long trackStart = stream.Position;
                if (type == 0x7472616b // trak
                    && FindMp4Box(reader, trackEnd, 0x6d646961, out long mediaEnd) // mdia
                    && ReadMediaHandler(reader, mediaEnd) == 0x76696465) // vide
                {
                    stream.Position = trackStart;
                    if (FindMp4Box(reader, trackEnd, 0x746b6864, out long headerEnd) // tkhd
                        && headerEnd - stream.Position >= 4)
                    {
                        uint version = ReadMp4UInt32(reader) >> 24;
                        int timeFields = version == 0 ? 8 : 16;
                        if (version <= 1 && headerEnd - stream.Position >= timeFields + 4)
                        {
                            stream.Position += timeFields;
                            return ReadMp4UInt32(reader);
                        }
                    }
                }

                stream.Position = trackEnd;
            }
            return 0;
        }

        private static void ReadDefaultFragmentSampleSizes(BinaryReader reader, long movieEnd, Dictionary<uint, uint> sampleSizes)
        {
            Stream stream = reader.BaseStream;
            if (!FindMp4Box(reader, movieEnd, 0x6d766578, out long defaultsEnd)) // mvex
                return;

            while (TryReadMp4Box(reader, defaultsEnd, out uint type, out long end))
            {
                if (type == 0x74726578 && end - stream.Position >= 24) // trex
                {
                    stream.Position += 4; // version and flags
                    uint track = ReadMp4UInt32(reader);
                    stream.Position += 8; // description index and sample duration
                    sampleSizes[track] = ReadMp4UInt32(reader);
                }

                stream.Position = end;
            }
        }

        private static bool TryReadFragment(BinaryReader reader, long fragmentEnd, uint videoTrack,
            Dictionary<uint, uint> sampleSizes, out bool hasVideo, out long sampleBytes)
        {
            Stream stream = reader.BaseStream;
            hasVideo = false;
            sampleBytes = 0;
            while (TryReadMp4Box(reader, fragmentEnd, out uint type, out long trackEnd))
            {
                if (type == 0x74726166) // traf
                {
                    if (!FindMp4Box(reader, trackEnd, 0x74666864, out long headerEnd) // tfhd
                        || headerEnd - stream.Position < 8)
                        return false;
                    uint headerFlags = ReadMp4UInt32(reader);
                    uint track = ReadMp4UInt32(reader);
                    sampleSizes.TryGetValue(track, out uint defaultSize);
                    if ((headerFlags & 0x10) != 0) // default sample size present
                    {
                        int beforeSize = ((headerFlags & 1) != 0 ? 8 : 0)
                            + ((headerFlags & 2) != 0 ? 4 : 0) + ((headerFlags & 8) != 0 ? 4 : 0);
                        if (headerEnd - stream.Position < beforeSize + 4)
                            return false;
                        stream.Position += beforeSize;
                        defaultSize = ReadMp4UInt32(reader);
                    }
                    stream.Position = headerEnd;
                    if (!TryReadFragmentRuns(reader, trackEnd, defaultSize, out long trackBytes) ||
                        ((headerFlags & 0x010000) != 0 && trackBytes != 0) || stream.Length - sampleBytes < trackBytes)
                        return false;

                    sampleBytes += trackBytes;
                    hasVideo |= track == videoTrack && trackBytes > 0;
                }

                stream.Position = trackEnd;
            }
            return stream.Position == fragmentEnd;
        }

        private static bool TryReadFragmentRuns(BinaryReader reader, long trackEnd, uint defaultSize, out long sampleBytes)
        {
            Stream stream = reader.BaseStream;
            sampleBytes = 0;
            while (TryReadMp4Box(reader, trackEnd, out uint type, out long runEnd))
            {
                if (type == 0x7472756e) // trun
                {
                    if (runEnd - stream.Position < 8)
                        return false;
                    uint flags = ReadMp4UInt32(reader);
                    uint sampleCount = ReadMp4UInt32(reader);
                    int runBytes = ((flags & 1) != 0 ? 4 : 0) + ((flags & 4) != 0 ? 4 : 0);
                    int entryBytes = 0;
                    for (uint field = 0x100; field <= 0x800; field <<= 1)
                        if ((flags & field) != 0)
                            entryBytes += 4;

                    if ((flags >> 24) > 1 || runEnd - stream.Position < runBytes + (long)entryBytes * sampleCount)
                        return false;

                    long runSampleBytes;
                    if ((flags & 0x0200) != 0) // per-sample sizes present
                    {
                        int beforeSize = (flags & 0x0100) != 0 ? 4 : 0;
                        stream.Position += runBytes;
                        runSampleBytes = 0;
                        for (uint index = 0; index < sampleCount; index++)
                        {
                            stream.Position += beforeSize;
                            uint length = ReadMp4UInt32(reader);
                            if (stream.Length - runSampleBytes < length)
                                return false;
                            runSampleBytes += length;
                            stream.Position += entryBytes - beforeSize - 4;
                        }
                    }
                    else
                    {
                        if (sampleCount != 0 && defaultSize == 0)
                            return false;
                        ulong total = (ulong)defaultSize * sampleCount;
                        if (total > (ulong)stream.Length)
                            return false;
                        runSampleBytes = (long)total;
                    }
                    if (stream.Length - sampleBytes < runSampleBytes)
                        return false;
                    sampleBytes += runSampleBytes;
                }

                stream.Position = runEnd;
            }
            return stream.Position == trackEnd;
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
