using UnityEngine;
using System;

public static class WavUtility
{
    public static AudioClip ToAudioClip(byte[] wavFile, int offsetSamples, string name)
    {
        // 解析 WAV 头部
        int channels = BitConverter.ToInt16(wavFile, 22);
        int sampleRate = BitConverter.ToInt32(wavFile, 24);
        int bitsPerSample = BitConverter.ToInt16(wavFile, 34);

        // 找到数据块起始位置
        int dataChunkOffset = 12;
        while (!(wavFile[dataChunkOffset] == 'd' && wavFile[dataChunkOffset + 1] == 'a' && wavFile[dataChunkOffset + 2] == 't' && wavFile[dataChunkOffset + 3] == 'a'))
        {
            dataChunkOffset += 4;
            int chunkSize = BitConverter.ToInt32(wavFile, dataChunkOffset);
            dataChunkOffset += 4 + chunkSize;
        }
        int dataStartIndex = dataChunkOffset + 8;
        int dataSize = BitConverter.ToInt32(wavFile, dataChunkOffset + 4);

        // 只支持16位PCM
        if (bitsPerSample != 16)
        {
            Debug.LogError("只支持16位PCM WAV文件");
            return null;
        }

        int sampleCount = dataSize / (bitsPerSample / 8);
        float[] samples = new float[sampleCount];

        // 解析PCM数据
        for (int i = 0; i < sampleCount; i++)
        {
            int sampleIndex = dataStartIndex + i * 2;
            short sample = BitConverter.ToInt16(wavFile, sampleIndex);
            samples[i] = sample / 32768f;
        }

        AudioClip audioClip = AudioClip.Create(name, sampleCount / channels, channels, sampleRate, false);
        audioClip.SetData(samples, 0);
        return audioClip;
    }
}