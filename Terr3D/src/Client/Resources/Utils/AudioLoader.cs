using OpenTK.Audio.OpenAL;
using System.IO;
using Terr3D.Utils;

namespace Terr3D.Client.Resources;
//This entire file is AI-generated. I'm sure there are libraries out there for loading waveform files, or I could even tackle this on my own. But waveform parsing was not the focus of this project.
public static class AudioLoader
{
    public static int LoadWav(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Wav file not found: " + path);
        }

        using (var stream = File.OpenRead(path))
        using (var reader = new BinaryReader(stream))
        {
            // RIFF header
            string signature = new string(reader.ReadChars(4));
            if (signature != "RIFF")
                throw new NotSupportedException("Specified stream is not a wave file.");

            int riff_chunk_size = reader.ReadInt32();

            string format = new string(reader.ReadChars(4));
            if (format != "WAVE")
                throw new NotSupportedException("Specified stream is not a wave file.");

            int num_channels = 0;
            int sample_rate = 0;
            int bits_per_sample = 0;
            int audio_format = 0;
            byte[]? raw_data = null;

            while (reader.BaseStream.Position + 8 <= reader.BaseStream.Length)
            {
                string chunk_id = new string(reader.ReadChars(4));
                int chunk_size = reader.ReadInt32();

                if (chunk_id == "fmt ")
                {
                    long pos = reader.BaseStream.Position;
                    audio_format = reader.ReadInt16();
                    num_channels = reader.ReadInt16();
                    sample_rate = reader.ReadInt32();
                    int byte_rate = reader.ReadInt32();
                    int block_align = reader.ReadInt16();
                    bits_per_sample = reader.ReadInt16();

                    // Handle WAVE_FORMAT_EXTENSIBLE
                    if (audio_format == -2) // 0xFFFE
                    {
                        reader.BaseStream.Position = pos + 24;
                        audio_format = reader.ReadInt16();
                    }

                    // Skip remaining bytes in fmt chunk
                    reader.BaseStream.Position = pos + chunk_size;
                }
                else if (chunk_id == "data")
                {
                    raw_data = reader.ReadBytes(chunk_size);
                }
                else
                {
                    reader.BaseStream.Position += chunk_size;
                }

                if (chunk_size % 2 != 0 && reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    reader.ReadByte();
                }
            }

            if (raw_data == null)
                throw new Exception("WAV file contains no data chunk.");

            // Convert data if necessary (OpenAL works best with 16-bit PCM)
            byte[] processedData = ProcessAudioData(raw_data, audio_format, bits_per_sample, out int finalBits);

            int buffer = AL.GenBuffer();
            AL.BufferData<byte>(buffer, GetSoundFormat(num_channels, finalBits), processedData, sample_rate);

            return buffer;
        }
    }

    private static byte[] ProcessAudioData(byte[] rawData, int format, int bits, out int finalBits)
    {
        finalBits = bits;

        // format 1 = PCM, format 3 = IEEE Float
        if (format == 3 && bits == 32)
        {
            // Convert 32-bit float to 16-bit PCM
            finalBits = 16;
            int sampleCount = rawData.Length / 4;
            byte[] pcm16 = new byte[sampleCount * 2];
            for (int i = 0; i < sampleCount; i++)
            {
                float sample = BitConverter.ToSingle(rawData, i * 4);
                short pcmSample = (short)Math.Clamp(sample * 32767f, -32768f, 32767f);
                pcm16[i * 2] = (byte)(pcmSample & 0xFF);
                pcm16[i * 2 + 1] = (byte)((pcmSample >> 8) & 0xFF);
            }
            return pcm16;
        }
        
        if (format == 1 && bits == 24)
        {
            // Convert 24-bit PCM to 16-bit PCM
            finalBits = 16;
            int sampleCount = rawData.Length / 3;
            byte[] pcm16 = new byte[sampleCount * 2];
            for (int i = 0; i < sampleCount; i++)
            {
                // Read 3 bytes and convert to 16-bit
                int sample24 = (rawData[i * 3] << 8) | (rawData[i * 3 + 1] << 16) | (rawData[i * 3 + 2] << 24);
                short pcmSample = (short)(sample24 >> 16);
                pcm16[i * 2] = (byte)(pcmSample & 0xFF);
                pcm16[i * 2 + 1] = (byte)((pcmSample >> 8) & 0xFF);
            }
            return pcm16;
        }

        if (format != 1)
        {
            Diagnostics.Warn($"WAV format {format} might not play correctly (only PCM and Float32 are handled).");
        }

        return rawData;
    }

    private static ALFormat GetSoundFormat(int channels, int bits)
    {
        switch (channels)
        {
            case 1: return bits == 8 ? ALFormat.Mono8 : ALFormat.Mono16;
            case 2: return bits == 8 ? ALFormat.Stereo8 : ALFormat.Stereo16;
            default: throw new NotSupportedException("The specified sound format is not supported.");
        }
    }
}
