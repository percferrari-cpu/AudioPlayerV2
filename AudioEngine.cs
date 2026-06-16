using NAudio.Wave;
using NAudio.Dsp;
using NAudio.Wave.SampleProviders;

namespace AudioPlayerV2
{
    public sealed class AudioEngine : IDisposable
    {
        private WaveOutEvent? _output;
        private AudioFileReader? _reader;
        private VolumeSampleProvider? _volume;
        private EqSampleProvider? _eq;
        private string? _filePath;
        private bool _disposed;
        private float _vol = 1f;
        private float _bassGain = 0f;
        private float _midGain = 0f;
        private float _trebleGain = 0f;

        // Событие окончания трека (вызывается при естественном завершении)
        public event Action? TrackEnded;

        public bool IsPlaying => _output?.PlaybackState == PlaybackState.Playing;
        public bool HasTrack => _reader != null;
        public string FilePath => _filePath ?? "";
        public WaveFormat? Format => _reader?.WaveFormat;
        public TimeSpan TotalTime => _reader?.TotalTime ?? TimeSpan.Zero;

        public TimeSpan CurrentTime
        {
            get => _reader?.CurrentTime ?? TimeSpan.Zero;
            set { if (_reader != null) _reader.CurrentTime = value; }
        }

        public double Position
        {
            get => _reader == null ? 0d : (double)_reader.Position / _reader.Length;
            set { if (_reader != null) _reader.Position = (long)(value * _reader.Length); }
        }

        public float Volume
        {
            get => _vol;
            set { _vol = Math.Clamp(value, 0f, 3f); if (_volume != null) _volume.Volume = _vol; }
        }

        public float BassGain
        {
            get => _bassGain;
            set { _bassGain = Math.Clamp(value, -12f, 12f); _eq?.SetBass(_bassGain); }
        }

        public float MidGain
        {
            get => _midGain;
            set { _midGain = Math.Clamp(value, -12f, 12f); _eq?.SetMid(_midGain); }
        }

        public float TrebleGain
        {
            get => _trebleGain;
            set { _trebleGain = Math.Clamp(value, -12f, 12f); _eq?.SetTreble(_trebleGain); }
        }

        public void Open(string path)
        {
            Stop();
            _filePath = path;
            _reader = new AudioFileReader(path);
            BuildChain();
        }

        private void BuildChain()
        {
            if (_reader == null) return;

            _eq = new EqSampleProvider(_reader, _bassGain, _midGain, _trebleGain);
            _volume = new VolumeSampleProvider(_eq) { Volume = _vol };
            _output = new WaveOutEvent { DesiredLatency = 100 };
            _output.Init(_volume);
            // Подписываемся на окончание воспроизведения
            _output.PlaybackStopped += (s, e) =>
            {
                if (_reader != null && _reader.CurrentTime >= _reader.TotalTime)
                    TrackEnded?.Invoke();
            };
        }

        public void Play()
        {
            if (_reader == null || _output == null) return;
            if (_output.PlaybackState != PlaybackState.Playing)
                _output.Play();
        }

        public void Pause() => _output?.Pause();

        public void PlayFromStart()
        {
            if (_reader == null) return;
            _output?.Stop();
            _output?.Dispose();
            _output = null;
            _reader.CurrentTime = TimeSpan.Zero;
            BuildChain();
            _output?.Play();
        }

        public void Stop()
        {
            _output?.Stop(); _output?.Dispose(); _output = null;
            _reader?.Dispose(); _reader = null;
            _volume = null; _eq = null;
        }

        public async Task ExportWavAsync(string outPath, IProgress<int>? progress = null)
        {
            if (_filePath == null) throw new InvalidOperationException("No track");
            var fp = _filePath;
            await Task.Run(() =>
            {
                using var r = new AudioFileReader(fp);
                WaveFileWriter.CreateWaveFile16(outPath, r);
                progress?.Report(100);
            });
        }

        public async Task MergeAsync(string secondPath, double offsetSec, string outPath,
            IProgress<int>? progress = null)
        {
            if (_filePath == null) throw new InvalidOperationException("No track");
            var fp = _filePath;
            await Task.Run(() =>
            {
                using var r1 = new AudioFileReader(fp);
                using var r2 = new AudioFileReader(secondPath);
                var fmt = r1.WaveFormat;
                ISampleProvider src2 = r2.WaveFormat.SampleRate != fmt.SampleRate
                    ? (ISampleProvider)new WdlResamplingSampleProvider(r2, fmt.SampleRate) : r2;
                src2 = new OffsetSampleProvider(src2) { DelayBy = TimeSpan.FromSeconds(offsetSec) };
                var outFmt = WaveFormat.CreateIeeeFloatWaveFormat(fmt.SampleRate, fmt.Channels);
                var mixer = new MixingSampleProvider(outFmt) { ReadFully = true };
                mixer.AddMixerInput((ISampleProvider)r1);
                mixer.AddMixerInput(src2);
                using var writer = new WaveFileWriter(outPath, outFmt);
                float[] buf = new float[fmt.SampleRate * fmt.Channels];
                long total = (long)((r1.TotalTime.TotalSeconds + offsetSec +
                                        r2.TotalTime.TotalSeconds) * fmt.SampleRate * fmt.Channels);
                long done = 0; int read;
                while ((read = mixer.Read(buf, 0, buf.Length)) > 0)
                {
                    writer.WriteSamples(buf, 0, read);
                    done += read;
                    progress?.Report(total > 0 ? (int)Math.Min(done * 99 / total, 99) : 50);
                }
                progress?.Report(100);
            });
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Stop();
        }
    }

    // ── Трёхполосный EQ — обновляет фильтры без остановки ────────
    public sealed class EqSampleProvider : ISampleProvider
    {
        private readonly ISampleProvider _source;
        private BiQuadFilter[] _bassFilters;
        private BiQuadFilter[] _midFilters;
        private BiQuadFilter[] _trebleFilters;
        private readonly int _channels;
        private readonly int _sampleRate;

        public WaveFormat WaveFormat => _source.WaveFormat;

        public EqSampleProvider(ISampleProvider source,
            float bassGainDb, float midGainDb, float trebleGainDb)
        {
            _source = source;
            _sampleRate = source.WaveFormat.SampleRate;
            _channels = source.WaveFormat.Channels;

            _bassFilters = MakeFilters(_sampleRate, _channels, 100f, bassGainDb);
            _midFilters = MakeFilters(_sampleRate, _channels, 1000f, midGainDb);
            _trebleFilters = MakeFilters(_sampleRate, _channels, 8000f, trebleGainDb);
        }

        private static BiQuadFilter[] MakeFilters(int rate, int ch, float freq, float gainDb)
        {
            var arr = new BiQuadFilter[ch];
            for (int i = 0; i < ch; i++)
                arr[i] = BiQuadFilter.PeakingEQ(rate, freq, 1.0f, gainDb);
            return arr;
        }

        private static void UpdateFilters(BiQuadFilter[] arr, int rate, float freq, float gainDb)
        {
            for (int i = 0; i < arr.Length; i++)
                arr[i] = BiQuadFilter.PeakingEQ(rate, freq, 1.0f, gainDb);
        }

        public void SetBass(float gainDb) => UpdateFilters(_bassFilters, _sampleRate, 100f, gainDb);
        public void SetMid(float gainDb) => UpdateFilters(_midFilters, _sampleRate, 1000f, gainDb);
        public void SetTreble(float gainDb) => UpdateFilters(_trebleFilters, _sampleRate, 8000f, gainDb);

        public int Read(float[] buffer, int offset, int count)
        {
            int read = _source.Read(buffer, offset, count);
            for (int i = 0; i < read; i++)
            {
                int ch = i % _channels;
                float s = buffer[offset + i];
                s = _bassFilters[ch].Transform(s);
                s = _midFilters[ch].Transform(s);
                s = _trebleFilters[ch].Transform(s);
                buffer[offset + i] = s;
            }
            return read;
        }
    }
}