using System;

using Android.Media.Audiofx;
using Android.OS;

using Wave.GeneralStructedClasses;

namespace Wave.Code.Audio
{
    internal sealed class AudioEffectsController : IDisposable
    {
        private const float TargetGainFallbackDb = 0f;
        private const float MinLinearVolume = 0.12f;
        private const float MaxLinearVolume = 1.0f;
        private const float LimiterThresholdDb = -1.0f;
        private const float SafePeakCeilingLinear = 0.8912509f; // -1 dBFS

        private int _audioSessionId = -1;
        private EqualizerSettings _settings = new();
        private bool _constantVolumeEnabled;
        private bool _disposed;

        private DynamicsProcessing? _dynamics;
        private Equalizer? _legacyEq;
        private LoudnessEnhancer? _legacyEnhancer;

        public void AttachToSession(int audioSessionId)
        {
            if (audioSessionId <= 0) return;
            if (_audioSessionId == audioSessionId && (_dynamics != null || _legacyEq != null))
            {
                ApplyCurrentSettings();
                return;
            }

            ReleaseEffects();
            _audioSessionId = audioSessionId;

            if (OperatingSystem.IsAndroidVersionAtLeast(28))
            {
                TryInitDynamicsProcessing(audioSessionId);
            }

            if (_dynamics == null)
            {
                TryInitLegacyEffects(audioSessionId);
            }

            ApplyCurrentSettings();
        }

        public void UpdateEqualizer(EqualizerSettings settings)
        {
            _settings = settings.Clone();
            ApplyCurrentSettings();
        }

        public void SetConstantVolumeEnabled(bool enabled)
        {
            _constantVolumeEnabled = enabled;
            ApplyCurrentSettings();
        }

        /// <summary>
        /// Вычисляет безопасный линейный коэффициент громкости MediaPlayer (0..1)
        /// с учётом серверного BS.1770 LUFS/gainDb, защиты от клиппинга (peakLinear)
        /// и независимого коэффициента дакинга (audio focus ducking).
        /// </summary>
        public float ComputeOutputVolume(StreamTrack? track, float duckMultiplier)
        {
            float baseGain = 1.0f;

            if (_constantVolumeEnabled && track != null)
            {
                double gainDb = track.GainDb ?? TargetGainFallbackDb;

                // Если сервер прислал peakLinear — не допускаем превышения -1 dBFS
                if (track.PeakLinear is double peak && peak > 0.0001)
                {
                    double maxSafeGainDb = 20.0 * Math.Log10(SafePeakCeilingLinear / peak);
                    if (gainDb > maxSafeGainDb)
                    {
                        gainDb = maxSafeGainDb;
                    }
                }

                // Ограничиваем ослабление до разумных рамок
                double clampedDb = Math.Clamp(gainDb, -18.0, 12.0);
                // Положительное усиление выполняем через MBC/Limiter или LoudnessEnhancer,
                // а линейную громкость MediaPlayer используем для точного ослабления.
                if (clampedDb < 0.0)
                {
                    baseGain = (float)Math.Clamp(Math.Pow(10.0, clampedDb / 20.0), MinLinearVolume, MaxLinearVolume);
                }
            }

            float finalVol = Math.Clamp(baseGain * Math.Clamp(duckMultiplier, 0f, 1f), 0f, 1f);
            return finalVol;
        }

        public void ApplyTrackLoudnessBoost(StreamTrack? track)
        {
            if (_disposed) return;

            double boostDb = 0.0;
            if (_constantVolumeEnabled && track != null)
            {
                double desiredDb = track.GainDb ?? 0.0;
                if (track.PeakLinear is double peak && peak > 0.0001)
                {
                    double maxSafeDb = 20.0 * Math.Log10(SafePeakCeilingLinear / peak);
                    desiredDb = Math.Min(desiredDb, maxSafeDb);
                }
                if (desiredDb > 0.0)
                {
                    boostDb = Math.Clamp(desiredDb, 0.0, 9.0);
                }
            }

            if (OperatingSystem.IsAndroidVersionAtLeast(28) && _dynamics != null)
            {
                try
                {
                    // Положительную компенсацию тихих треков безопасно подаём в лимитер/MBC,
                    // который гарантированно режет пики выше -1 dBFS.
                    var limiter = new DynamicsProcessing.Limiter(
                        inUse: true,
                        enabled: _constantVolumeEnabled,
                        linkGroup: 0,
                        attackTime: 2f,
                        releaseTime: 80f,
                        ratio: 10f,
                        threshold: LimiterThresholdDb,
                        postGain: (float)boostDb);
                    _dynamics.SetLimiterAllChannelsTo(limiter);
                }
                catch
                {
                    // ignore vendor HAL quirks
                }
            }
            else if (_legacyEnhancer != null)
            {
                try
                {
                    int millibels = (int)Math.Round(boostDb * 100.0);
                    _legacyEnhancer.SetTargetGain(Math.Clamp(millibels, 0, 900));
                    _legacyEnhancer.SetEnabled(_constantVolumeEnabled && millibels > 0);
                }
                catch
                {
                    // ignore
                }
            }
        }

        private void TryInitDynamicsProcessing(int audioSessionId)
        {
            if (!OperatingSystem.IsAndroidVersionAtLeast(28)) return;

            try
            {
                var config = new DynamicsProcessing.Config.Builder(
                        variant: 0, // VARIANT_FAVOR_FREQUENCY_RESOLUTION
                        channelCount: 2,
                        preEqInUse: true,
                        preEqBandCount: EqualizerSettings.BandCount,
                        mbcInUse: true,
                        mbcBandCount: 4,
                        postEqInUse: false,
                        postEqBandCount: 0,
                        limiterInUse: true)
                    .Build();

                var dp = new DynamicsProcessing(0, audioSessionId, config);

                // Настройка 5 полос эквалайзера
                for (int i = 0; i < EqualizerSettings.BandCount; i++)
                {
                    var band = new DynamicsProcessing.EqBand(
                        enabled: true,
                        cutoffFrequency: EqualizerSettings.BandFrequenciesHz[i],
                        gain: 0f);
                    dp.SetPreEqBandAllChannelsTo(i, band);
                }

                // Мягкий 4-полосный компрессор для выравнивания воспринимаемой громкости
                float[] mbcCutoffs = { 180f, 850f, 3500f, 16000f };
                for (int i = 0; i < mbcCutoffs.Length; i++)
                {
                    var mbcBand = new DynamicsProcessing.MbcBand(
                        enabled: false,
                        cutoffFrequency: mbcCutoffs[i],
                        attackTime: 18f,
                        releaseTime: 140f,
                        ratio: 2.2f,
                        threshold: -18f,
                        kneeWidth: 6f,
                        noiseGateThreshold: -60f,
                        expanderRatio: 1.0f,
                        preGain: 0f,
                        postGain: 1.5f);
                    dp.SetMbcBandAllChannelsTo(i, mbcBand);
                }

                // Кирпичный лимитер -1 dBFS для исключения клиппинга
                var limiter = new DynamicsProcessing.Limiter(
                    inUse: true,
                    enabled: false,
                    linkGroup: 0,
                    attackTime: 2f,
                    releaseTime: 80f,
                    ratio: 10f,
                    threshold: LimiterThresholdDb,
                    postGain: 0f);
                dp.SetLimiterAllChannelsTo(limiter);

                dp.SetEnabled(false);
                _dynamics = dp;
            }
            catch
            {
                _dynamics?.Release();
                _dynamics?.Dispose();
                _dynamics = null;
            }
        }

        private void TryInitLegacyEffects(int audioSessionId)
        {
            try
            {
                var eq = new Equalizer(0, audioSessionId);
                eq.SetEnabled(false);
                _legacyEq = eq;
            }
            catch
            {
                _legacyEq?.Release();
                _legacyEq?.Dispose();
                _legacyEq = null;
            }

            try
            {
                var le = new LoudnessEnhancer(audioSessionId);
                le.SetTargetGain(0);
                le.SetEnabled(false);
                _legacyEnhancer = le;
            }
            catch
            {
                _legacyEnhancer?.Release();
                _legacyEnhancer?.Dispose();
                _legacyEnhancer = null;
            }
        }

        private void ApplyCurrentSettings()
        {
            if (_disposed) return;

            bool anyActive = _settings.Enabled || _constantVolumeEnabled;

            if (OperatingSystem.IsAndroidVersionAtLeast(28) && _dynamics != null)
            {
                try
                {
                    for (int i = 0; i < EqualizerSettings.BandCount; i++)
                    {
                        float gain = _settings.Enabled && i < _settings.BandGainsDb.Length
                            ? Math.Clamp(_settings.BandGainsDb[i], -12f, 12f)
                            : 0f;
                        var band = new DynamicsProcessing.EqBand(
                            enabled: _settings.Enabled,
                            cutoffFrequency: EqualizerSettings.BandFrequenciesHz[i],
                            gain: gain);
                        _dynamics.SetPreEqBandAllChannelsTo(i, band);
                    }

                    float[] mbcCutoffs = { 180f, 850f, 3500f, 16000f };
                    for (int i = 0; i < mbcCutoffs.Length; i++)
                    {
                        var mbcBand = new DynamicsProcessing.MbcBand(
                            enabled: _constantVolumeEnabled,
                            cutoffFrequency: mbcCutoffs[i],
                            attackTime: 18f,
                            releaseTime: 140f,
                            ratio: 2.2f,
                            threshold: -18f,
                            kneeWidth: 6f,
                            noiseGateThreshold: -60f,
                            expanderRatio: 1.0f,
                            preGain: 0f,
                            postGain: _constantVolumeEnabled ? 1.5f : 0f);
                        _dynamics.SetMbcBandAllChannelsTo(i, mbcBand);
                    }

                    var limiter = new DynamicsProcessing.Limiter(
                        inUse: true,
                        enabled: _constantVolumeEnabled,
                        linkGroup: 0,
                        attackTime: 2f,
                        releaseTime: 80f,
                        ratio: 10f,
                        threshold: LimiterThresholdDb,
                        postGain: 0f);
                    _dynamics.SetLimiterAllChannelsTo(limiter);

                    _dynamics.SetEnabled(anyActive);
                }
                catch
                {
                    // ignore
                }
            }
            else if (_legacyEq != null)
            {
                try
                {
                    short bands = _legacyEq.NumberOfBands;
                    short[] range = _legacyEq.GetBandLevelRange() ?? new short[] { -1500, 1500 };
                    short minMb = range[0];
                    short maxMb = range[1];

                    for (short b = 0; b < bands; b++)
                    {
                        int mapped = bands <= 1
                            ? 2
                            : (int)Math.Round(b * (EqualizerSettings.BandCount - 1) / (double)(bands - 1));
                        mapped = Math.Clamp(mapped, 0, EqualizerSettings.BandCount - 1);

                        float gainDb = _settings.Enabled ? Math.Clamp(_settings.BandGainsDb[mapped], -12f, 12f) : 0f;
                        short levelMb = (short)Math.Clamp((int)Math.Round(gainDb * 100f), minMb, maxMb);
                        _legacyEq.SetBandLevel(b, levelMb);
                    }

                    _legacyEq.SetEnabled(_settings.Enabled);
                }
                catch
                {
                    // ignore
                }
            }
        }

        public void ReleaseEffects()
        {
            if (_dynamics != null)
            {
                try { _dynamics.SetEnabled(false); } catch { }
                try { _dynamics.Release(); } catch { }
                try { _dynamics.Dispose(); } catch { }
                _dynamics = null;
            }

            if (_legacyEq != null)
            {
                try { _legacyEq.SetEnabled(false); } catch { }
                try { _legacyEq.Release(); } catch { }
                try { _legacyEq.Dispose(); } catch { }
                _legacyEq = null;
            }

            if (_legacyEnhancer != null)
            {
                try { _legacyEnhancer.SetEnabled(false); } catch { }
                try { _legacyEnhancer.Release(); } catch { }
                try { _legacyEnhancer.Dispose(); } catch { }
                _legacyEnhancer = null;
            }

            _audioSessionId = -1;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            ReleaseEffects();
        }
    }
}