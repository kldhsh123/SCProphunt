using Exiled.API.Features;
using Exiled.API.Features.Toys;
using MEC;
using NVorbis;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using VoiceChat.Codec;
using VoiceChat.Codec.Enums;

namespace SCProphunt
{
    public class SoundHandler
    {
        private const int SampleRate = 48000;
        private const int FrameSize = 480; // 10ms at 48kHz
        private const double FrameDurationSeconds = 0.01;
        private const int MaxFramesPerTick = 5;

        private sealed class ActiveAudio
        {
            public Speaker Speaker;
            public CoroutineHandle Coroutine;
            public Player FollowPlayer;
            public bool StopRequested;
        }

        private static readonly List<ActiveAudio> ActiveAudios = new List<ActiveAudio>();
        private static byte _nextControllerId = 1;

        private static byte AllocateControllerId()
        {
            byte id = _nextControllerId++;
            if (_nextControllerId == 0)
            {
                _nextControllerId = 1;
            }
            return id;
        }

        public static void PlayAudio(string audioFile, byte volume, bool loop, string soundName, Vector3 position, float dur = 0, Player followPlayer = null)
        {
            if (!SCProphunt.Instance.Config.EnableAudio) return;

            try
            {
                string path = Path.Combine(Path.Combine(Paths.Configs, "ProphuntSounds"), audioFile);
                if (!File.Exists(path))
                {
                    Log.Warn($"[SCProphunt] Audio file not found: {path}");
                    return;
                }

                bool isSpatial = position != Vector3.zero || followPlayer != null;
                Vector3 spawnPos = followPlayer != null ? followPlayer.Position : position;
                Speaker speaker = Speaker.Create(spawnPos, null, null, true);
                speaker.ControllerId = AllocateControllerId();
                speaker.IsSpatial = isSpatial;
                speaker.Volume = Mathf.Clamp01(volume / 100f);

                if (isSpatial)
                {
                    speaker.MinDistance = 1f;
                    speaker.MaxDistance = 25f;
                }
                else
                {
                    // SpeakerToyPlaybackBase culls by MaxDistance even when IsSpatial is false.
                    speaker.MinDistance = 5000f;
                    speaker.MaxDistance = 5000f;
                }

                ActiveAudio active = new ActiveAudio
                {
                    Speaker = speaker,
                    FollowPlayer = followPlayer,
                    StopRequested = false
                };

                active.Coroutine = Timing.RunCoroutine(StreamOggAudio(active, path, loop, dur));
                ActiveAudios.Add(active);

                Log.Debug($"Playing sound {path} ({soundName}) via SpeakerToy (ControllerId={speaker.ControllerId}, Spatial={isSpatial})");
            }
            catch (Exception e)
            {
                Log.Error($"Error playing audio '{audioFile}': {e}");
            }
        }

        public static void StopAudio()
        {
            foreach (ActiveAudio active in ActiveAudios.ToArray())
            {
                active.StopRequested = true;
                if (active.Coroutine.IsRunning)
                {
                    Timing.KillCoroutines(active.Coroutine);
                }

                if (active.Speaker != null)
                {
                    try
                    {
                        active.Speaker.Destroy();
                    }
                    catch (Exception e)
                    {
                        Log.Debug($"Ignore speaker destroy error: {e.Message}");
                    }
                }
            }

            ActiveAudios.Clear();
        }

        private static IEnumerator<float> StreamOggAudio(ActiveAudio active, string path, bool loop, float durationLimit)
        {
            VorbisReader reader = null;
            OpusEncoder encoder = null;

            try
            {
                reader = new VorbisReader(path);
                encoder = new OpusEncoder(OpusApplicationType.Audio);

                int channels = Math.Max(1, reader.Channels);
                if (reader.SampleRate != SampleRate)
                {
                    Log.Warn($"[SCProphunt] Audio '{path}' sample rate is {reader.SampleRate}Hz (expected {SampleRate}Hz); playback pitch/speed may differ.");
                }

                float[] readBuffer = new float[FrameSize * channels];
                float[] monoBuffer = new float[FrameSize];
                byte[] encodedBuffer = new byte[512];

                Stopwatch stopwatch = Stopwatch.StartNew();
                long framesSent = 0;

                while (!active.StopRequested && active.Speaker != null)
                {
                    if (active.FollowPlayer != null && active.FollowPlayer.IsConnected && active.FollowPlayer.IsAlive)
                    {
                        active.Speaker.Position = active.FollowPlayer.Position;
                    }

                    if (durationLimit > 0f && stopwatch.Elapsed.TotalSeconds >= durationLimit)
                    {
                        break;
                    }

                    int sentThisTick = 0;
                    while (!active.StopRequested
                        && sentThisTick < MaxFramesPerTick
                        && stopwatch.Elapsed.TotalSeconds >= framesSent * FrameDurationSeconds)
                    {
                        int samplesRead = reader.ReadSamples(readBuffer, 0, readBuffer.Length);
                        if (samplesRead == 0)
                        {
                            if (loop)
                            {
                                reader.SamplePosition = 0;
                                samplesRead = reader.ReadSamples(readBuffer, 0, readBuffer.Length);
                                if (samplesRead == 0)
                                {
                                    active.StopRequested = true;
                                    break;
                                }
                            }
                            else
                            {
                                active.StopRequested = true;
                                break;
                            }
                        }

                        int monoSamples = samplesRead / channels;
                        if (channels == 1)
                        {
                            Array.Copy(readBuffer, monoBuffer, monoSamples);
                        }
                        else
                        {
                            for (int i = 0; i < monoSamples; i++)
                            {
                                float sum = 0f;
                                int baseIdx = i * channels;
                                for (int c = 0; c < channels; c++)
                                {
                                    sum += readBuffer[baseIdx + c];
                                }
                                monoBuffer[i] = sum / channels;
                            }
                        }

                        if (monoSamples < FrameSize)
                        {
                            Array.Clear(monoBuffer, monoSamples, FrameSize - monoSamples);
                        }

                        int encodedLen = encoder.Encode(monoBuffer, encodedBuffer, FrameSize);
                        if (encodedLen > 0)
                        {
                            active.Speaker.Play(encodedBuffer, encodedLen, null);
                        }

                        framesSent++;
                        sentThisTick++;
                    }

                    yield return Timing.WaitForOneFrame;
                }
            }
            finally
            {
                encoder?.Dispose();
                reader?.Dispose();

                ActiveAudios.Remove(active);
                if (active.Speaker != null)
                {
                    try
                    {
                        active.Speaker.Destroy();
                    }
                    catch (Exception)
                    {
                    }
                    active.Speaker = null;
                }
            }
        }
    }
}
