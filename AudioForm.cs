using NAudio.Wave;
using NAudio.WaveFormRenderer;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AudioPlayerV2
{
    public partial class AudioForm : BaseForm
    {
        private readonly AudioEngine _engine = new();
        private CancellationTokenSource _waveCts = new();

        // Эквалайзерные контролы
        private TrackBar sldMid = null!;
        private Label lblMid = null!;

        // ── Плейлист ─────────────────────────────────────────────
        private ListBox playlistBox = null!;
        private RoundedButton? btnAddPlaylist, btnRemovePlaylist, btnShufflePlaylist;
        private List<string> playlist = new();
        private int currentTrackIndex = -1;
        private bool shuffleOn = false;
        private List<int> shuffleOrder = new();
        private int shufflePosition = 0;

        private static readonly string MusicFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "AudioPlayerMusicPlaylist");
        private static readonly string PlaylistPath = Path.Combine(MusicFolder, "playlist.m3u");

        public AudioForm()
        {
            InitializeComponent();
            lblFormTitle.Text = "Audio Player";
        }

        private void SetupEqualizer()
        {
            foreach (Control c in pnlSliders.Controls)
            {
                if (c is Label lbl &&
                    (lbl.Text.Contains("0.25x") || lbl.Text.Contains("4.0x") ||
                     lbl.Text.Contains("1.0x") || lbl.Text.Contains("st") ||
                     lbl.Text.Contains("-12") && !lbl.Text.Contains("Volume")))
                    c.Visible = false;
                if (c is Label hint && hint.Text.Contains("0%") && hint.Text.Contains("200%"))
                    hint.Visible = false;
            }

            lblVol.Text = "Volume: 100%";
            lblVol.Location = new Point(30, 18);
            lblVol.ForeColor = AppTheme.TextPrimary;
            lblVol.Font = AppTheme.Bold(AppTheme.FontSmall);
            lblVol.Visible = true;

            sldVol.Location = new Point(30, 48);
            sldVol.Size = new Size(440, 48);
            sldVol.Visible = true;

            int panelW = pnlSliders.Width;
            int eqLblX = 20;
            int eqLblW = 110;
            int resetW = 120;
            int resetX = panelW - resetW - 20;
            int available = resetX - (eqLblX + eqLblW) - 10;
            int slotW = available / 3;
            int sliderW = slotW - 80;
            int sliderY = 120;
            int lblNameY = 96;

            int x0 = eqLblX + eqLblW + 10;
            int x1 = x0 + slotW;
            int x2 = x1 + slotW;

            var lblEq = new Label
            {
                Text = "EQUALIZER",
                Font = AppTheme.Bold(AppTheme.FontSmall),
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent,
                Location = new Point(eqLblX, sliderY + 10),
                AutoSize = true
            };
            pnlSliders.Controls.Add(lblEq);

            (TrackBar sl, Label lbName, Label lbVal) MakeEqSlider(string name, int x)
            {
                var lName = new Label
                {
                    Text = name,
                    Font = AppTheme.Bold(AppTheme.FontSmall),
                    ForeColor = AppTheme.TextPrimary,
                    BackColor = Color.Transparent,
                    Location = new Point(x, lblNameY),
                    AutoSize = true
                };
                var track = new TrackBar
                {
                    Location = new Point(x, sliderY),
                    Size = new Size(sliderW, 48),
                    Minimum = -12,
                    Maximum = 12,
                    Value = 0,
                    TickFrequency = 4,
                    BackColor = AppTheme.BgHeader
                };
                var lVal = new Label
                {
                    Text = "0 dB",
                    Font = AppTheme.Bold(AppTheme.FontSmall),
                    ForeColor = Color.FromArgb(100, 160, 255),
                    BackColor = Color.Transparent,
                    Location = new Point(x + sliderW + 6, sliderY + 10),
                    AutoSize = true
                };
                pnlSliders.Controls.AddRange(new Control[] { lName, track, lVal });
                return (track, lName, lVal);
            }

            sldSpd.Minimum = -12; sldSpd.Maximum = 12; sldSpd.Value = 0; sldSpd.TickFrequency = 4;
            sldSpd.Location = new Point(x0, sliderY); sldSpd.Size = new Size(sliderW, 48);
            lblSpd.Text = "Bass"; lblSpd.Location = new Point(x0, lblNameY);
            var lblBassVal = new Label
            {
                Text = "0 dB",
                Font = AppTheme.Bold(AppTheme.FontSmall),
                ForeColor = Color.FromArgb(100, 160, 255),
                BackColor = Color.Transparent,
                Location = new Point(x0 + sliderW + 6, sliderY + 10),
                AutoSize = true
            };
            pnlSliders.Controls.Add(lblBassVal);
            sldSpd.Scroll += (_, __) => { _engine.BassGain = sldSpd.Value; lblBassVal.Text = $"{(sldSpd.Value >= 0 ? "+" : "")}{sldSpd.Value} dB"; };

            var (slMid, lbMidName, lbMidVal) = MakeEqSlider("Mid", x1);
            sldMid = slMid; lblMid = lbMidName;
            sldMid.Scroll += (_, __) => { _engine.MidGain = sldMid.Value; lbMidVal.Text = $"{(sldMid.Value >= 0 ? "+" : "")}{sldMid.Value} dB"; };

            sldPitch.Minimum = -12; sldPitch.Maximum = 12; sldPitch.Value = 0; sldPitch.TickFrequency = 4;
            sldPitch.Location = new Point(x2, sliderY); sldPitch.Size = new Size(sliderW, 48);
            lblPitch.Text = "Treble"; lblPitch.Location = new Point(x2, lblNameY);
            var lblTrebleVal = new Label
            {
                Text = "0 dB",
                Font = AppTheme.Bold(AppTheme.FontSmall),
                ForeColor = Color.FromArgb(100, 160, 255),
                BackColor = Color.Transparent,
                Location = new Point(x2 + sliderW + 6, sliderY + 10),
                AutoSize = true
            };
            pnlSliders.Controls.Add(lblTrebleVal);
            sldPitch.Scroll += (_, __) => { _engine.TrebleGain = sldPitch.Value; lblTrebleVal.Text = $"{(sldPitch.Value >= 0 ? "+" : "")}{sldPitch.Value} dB"; };

            var btnReset = new RoundedButton
            {
                Text = "Reset EQ",
                Font = AppTheme.Bold(AppTheme.FontSmall),
                BackColor = AppTheme.BtnNormal,
                ForeColor = Color.White,
                BorderRadius = AppTheme.Radius,
                Location = new Point(resetX, sliderY + 4),
                Size = new Size(resetW, 38),
                Cursor = Cursors.Hand
            };
            btnReset.Click += (_, __) =>
            {
                sldSpd.Value = 0; _engine.BassGain = 0; lblBassVal.Text = "0 dB";
                sldMid.Value = 0; _engine.MidGain = 0; lbMidVal.Text = "0 dB";
                sldPitch.Value = 0; _engine.TrebleGain = 0; lblTrebleVal.Text = "0 dB";
            };
            pnlSliders.Controls.Add(btnReset);
        }

        private void sldSpd_Scroll(object sender, EventArgs e) { }
        private void sldPitch_Scroll(object sender, EventArgs e) { }

        private void AudioForm_Load(object sender, EventArgs e)
        {
            _ = AnimationHelper.FadeIn(this);
            AnimationHelper.AddHover(btnOpen, AppTheme.BtnNormal, AppTheme.BtnHover, AppTheme.BtnPress);
            AnimationHelper.AddHover(btnPrev, AppTheme.BtnNormal, AppTheme.BtnHover, AppTheme.BtnPress);
            AnimationHelper.AddHover(btnPlay, AppTheme.BtnSuccess, AppTheme.BtnSuccHover, AppTheme.BtnSuccPress);
            AnimationHelper.AddHover(btnPause, AppTheme.BtnWarning, AppTheme.BtnWarnHover, AppTheme.BtnWarnPress);
            AnimationHelper.AddHover(btnNext, AppTheme.BtnNormal, AppTheme.BtnHover, AppTheme.BtnPress);
            AnimationHelper.AddHover(btnSave, AppTheme.BtnNormal, AppTheme.BtnHover, AppTheme.BtnPress);
            AnimationHelper.AddHover(btnMerge, AppTheme.BtnPurple, AppTheme.BtnPurpHover, AppTheme.BtnPurpPress);
            AnimationHelper.AddHover(btnExit, AppTheme.BtnDanger, AppTheme.BtnDangerHover, AppTheme.BtnDangerPress);

            SetupEqualizer();
            SetupPlaylistUI();
            LoadPlaylistFromFile();
            _engine.TrackEnded += OnTrackEnded;
            UpdateControls();
        }

        private void SetupPlaylistUI()
        {
            int sideW = pnlSide.Width;
            int margin = 8;

            var lblProp = pnlSide.Controls.OfType<Label>().FirstOrDefault(l => l.Text == "File Info");
            if (lblProp != null) lblProp.Location = new Point(16, 14);
            lstInfo.Location = new Point(0, 40);
            lstInfo.Size = new Size(sideW, 110);

            int y = 160;
            var lblPlaylist = new Label
            {
                Text = "PLAYLIST",
                Font = AppTheme.Bold(AppTheme.FontSmall),
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent,
                Location = new Point(16, y),
                AutoSize = true
            };
            pnlSide.Controls.Add(lblPlaylist);
            y += 24;

            int btnW = 70, btnH = 28;
            btnAddPlaylist = new RoundedButton { Text = "Add", Location = new Point(margin, y), Size = new Size(btnW, btnH), BackColor = AppTheme.BtnNormal, ForeColor = Color.White, BorderRadius = AppTheme.Radius };
            btnRemovePlaylist = new RoundedButton { Text = "Remove", Location = new Point(margin + btnW + 4, y), Size = new Size(btnW + 10, btnH), BackColor = AppTheme.BtnNormal, ForeColor = Color.White, BorderRadius = AppTheme.Radius };
            btnShufflePlaylist = new RoundedButton { Text = "Shuffle", Location = new Point(margin + 2 * (btnW + 4) + 10, y), Size = new Size(btnW + 10, btnH), BackColor = AppTheme.BtnNormal, ForeColor = Color.White, BorderRadius = AppTheme.Radius };

            btnAddPlaylist.Click += (_, _) => AddFiles();
            btnRemovePlaylist.Click += (_, _) => RemoveSelected();
            btnShufflePlaylist.Click += (_, _) => ToggleShuffle();

            pnlSide.Controls.AddRange(new Control[] { btnAddPlaylist, btnRemovePlaylist, btnShufflePlaylist });
            y += btnH + 8;

            playlistBox = new ListBox
            {
                Location = new Point(margin, y),
                Size = new Size(sideW - 2 * margin, pnlSide.Height - y - 8),
                BackColor = AppTheme.BgInput,
                ForeColor = AppTheme.TextPrimary,
                Font = AppTheme.Regular(11f),
                BorderStyle = BorderStyle.None
            };
            playlistBox.DoubleClick += (_, _) => PlaySelectedTrack();
            pnlSide.Controls.Add(playlistBox);
        }

        private void AddFiles()
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "Audio files|*.mp3;*.wav;*.flac;*.aac|All files|*.*",
                Multiselect = true
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            Directory.CreateDirectory(MusicFolder);
            foreach (var file in dlg.FileNames)
            {
                string dest = Path.Combine(MusicFolder, Path.GetFileName(file));
                if (!File.Exists(dest)) File.Copy(file, dest, true);
                if (!playlist.Contains(dest)) playlist.Add(dest);
            }
            RebuildShuffleOrder();
            RefreshPlaylistUI();
        }

        private void RemoveSelected()
        {
            if (playlistBox.SelectedIndex < 0) return;
            int idx = playlistBox.SelectedIndex;
            playlist.RemoveAt(idx);
            RebuildShuffleOrder();
            if (idx == currentTrackIndex) { _engine.Stop(); currentTrackIndex = -1; }
            RefreshPlaylistUI();
        }

        private void ToggleShuffle()
        {
            shuffleOn = !shuffleOn;
            btnShufflePlaylist!.BackColor = shuffleOn ? AppTheme.AccentGreen : AppTheme.BtnNormal;
            if (shuffleOn) RebuildShuffleOrder();
        }

        private void LoadPlaylistFromFile()
        {
            if (File.Exists(PlaylistPath))
                playlist = File.ReadAllLines(PlaylistPath).Where(File.Exists).ToList();
            else
            {
                Directory.CreateDirectory(MusicFolder);
                var files = Directory.GetFiles(MusicFolder, "*.mp3")
                    .Concat(Directory.GetFiles(MusicFolder, "*.wav"))
                    .Concat(Directory.GetFiles(MusicFolder, "*.flac"))
                    .Concat(Directory.GetFiles(MusicFolder, "*.aac")).ToList();
                playlist = files;
                SavePlaylistToFile();
            }
            RebuildShuffleOrder();
            RefreshPlaylistUI();
        }

        private void SavePlaylistToFile()
        {
            Directory.CreateDirectory(MusicFolder);
            File.WriteAllLines(PlaylistPath, playlist);
        }

        private void RebuildShuffleOrder()
        {
            var indices = Enumerable.Range(0, playlist.Count).ToList();
            if (shuffleOn)
            {
                var rng = new Random();
                indices = indices.OrderBy(_ => rng.Next()).ToList();
            }
            shuffleOrder = indices;
            shufflePosition = 0;
        }

        private int GetNextTrackIndex()
        {
            if (playlist.Count == 0) return -1;
            if (shuffleOn)
            {
                if (shufflePosition >= shuffleOrder.Count)
                {
                    RebuildShuffleOrder(); // начать новый раунд
                    if (shuffleOrder.Count == 0) return -1;
                }
                int idx = shuffleOrder[shufflePosition];
                shufflePosition++;
                return idx;
            }
            else
            {
                int next = currentTrackIndex + 1;
                if (next >= playlist.Count) next = 0; // обычный повтор по кругу
                return next;
            }
        }

        private async void PlayTrackAtIndex(int index)
        {
            if (index < 0 || index >= playlist.Count) return;
            currentTrackIndex = index;
            string path = playlist[index];
            _engine.Open(path);
            _engine.Play();
            RefreshPlaylistUI();
            UpdateTrackInfo(path);
            UpdateInfo();
            try { await RenderWaveformAsync(path); } catch { }
            timer1.Enabled = true;
            indicator.Visible = true;
            indicator.BringToFront();
            UpdateControls();
        }

        private void PlaySelectedTrack()
        {
            if (playlistBox.SelectedIndex >= 0)
            {
                // При ручном выборе трека сбрасываем shuffle order, чтобы не зацикливаться
                if (shuffleOn) RebuildShuffleOrder();
                PlayTrackAtIndex(playlistBox.SelectedIndex);
            }
        }

        private void PlayPrevious()
        {
            if (playlist.Count == 0) return;
            if (shuffleOn)
            {
                if (shufflePosition > 1) shufflePosition -= 2;
                else shufflePosition = shuffleOrder.Count - 1;
            }
            else
            {
                int prev = currentTrackIndex - 1;
                if (prev < 0) prev = playlist.Count - 1;
                currentTrackIndex = prev;
            }
            int idx = shuffleOn ? shuffleOrder[Math.Max(0, shufflePosition)] : currentTrackIndex;
            PlayTrackAtIndex(idx);
        }

        private void PlayNext()
        {
            if (playlist.Count == 0) return;
            int next = GetNextTrackIndex();
            if (next >= 0) PlayTrackAtIndex(next);
        }

        private void OnTrackEnded()
        {
            int next = GetNextTrackIndex();
            if (next >= 0) PlayTrackAtIndex(next);
            else { _engine.Stop(); currentTrackIndex = -1; RefreshPlaylistUI(); }
        }

        private void RefreshPlaylistUI()
        {
            playlistBox.DataSource = null;
            playlistBox.DataSource = playlist.Select(Path.GetFileName).ToList();
            if (currentTrackIndex >= 0 && currentTrackIndex < playlist.Count)
                playlistBox.SelectedIndex = currentTrackIndex;
        }

        private void UpdateTrackInfo(string filePath) => lblFile.Text = Path.GetFileNameWithoutExtension(filePath);

        // ── Обработчики кнопок управления ────────────────────────
        private async void btnOpen_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog { Filter = "Audio|*.mp3;*.wav;*.flac;*.aac|All files|*.*" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            _engine.Stop(); timer1.Enabled = false;
            SetStatus("Loading..."); btnOpen.Enabled = false;
            try
            {
                _engine.Open(dlg.FileName);
                lblFile.Text = Path.GetFileNameWithoutExtension(dlg.FileName);
                lblTime.Text = "0:00 / " + Fmt(_engine.TotalTime);
                trackPos.Value = 0; indicator.Visible = false;
                UpdateInfo();
                await RenderWaveformAsync(dlg.FileName);
                UpdateControls();
                SetStatus("Ready");
            }
            catch (Exception ex) { SetStatus("Error: " + ex.Message); }
            finally { btnOpen.Enabled = true; }
        }

        private void btnPrev_Click(object sender, EventArgs e) => PlayPrevious();
        private void btnNext_Click(object sender, EventArgs e) => PlayNext();

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (!_engine.HasTrack) return;
            if (_engine.IsPlaying) _engine.PlayFromStart();
            else _engine.Play();
            timer1.Enabled = true; indicator.Visible = true; indicator.BringToFront();
            UpdateControls();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (!_engine.HasTrack) return;
            if (_engine.IsPlaying) _engine.Pause();
            else _engine.Play();
            timer1.Enabled = _engine.IsPlaying;
            UpdateControls();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!_engine.HasTrack) return;
            using var dlg = new SaveFileDialog { Filter = "WAV|*.wav", FileName = Path.GetFileNameWithoutExtension(_engine.FilePath) + ".wav" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            SetStatus("Saving...");
            try { await _engine.ExportWavAsync(dlg.FileName); SetStatus("Saved ✓"); }
            catch (Exception ex) { SetStatus("Error: " + ex.Message); }
        }

        private async void btnMerge_Click(object sender, EventArgs e)
        {
            if (!_engine.HasTrack) return;
            using var dlg2 = new OpenFileDialog { Filter = "Audio|*.mp3;*.wav|All|*.*", Title = "Select second file" };
            if (dlg2.ShowDialog() != DialogResult.OK) return;
            string input = Microsoft.VisualBasic.Interaction.InputBox("Offset between tracks (seconds):", "Merge", "0");
            if (!double.TryParse(input.Replace(',', '.'), System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double offset)) offset = 0;
            using var save = new SaveFileDialog { Filter = "WAV|*.wav", FileName = "merged.wav" };
            if (save.ShowDialog() != DialogResult.OK) return;
            bool was = _engine.IsPlaying;
            if (was) _engine.Pause();
            SetStatus("Merging...");
            try { await _engine.MergeAsync(dlg2.FileName, offset, save.FileName); SetStatus("Merged: " + Path.GetFileName(save.FileName) + " ✓"); }
            catch (Exception ex) { SetStatus("Error: " + ex.Message); }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("[Yes] Sign out\n[No] Close app", "Exit",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (res == DialogResult.Yes) { _engine.Dispose(); timer1.Enabled = false; AnimationHelper.SwitchForms(this, new StartForm()); }
            else if (res == DialogResult.No) { _engine.Dispose(); Environment.Exit(0); }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!_engine.HasTrack) { timer1.Enabled = false; return; }
            if (_engine.CurrentTime >= _engine.TotalTime)
            {
                timer1.Enabled = false; indicator.Visible = false;
                trackPos.Value = 0;
                lblTime.Text = "0:00 / " + Fmt(_engine.TotalTime);
                UpdateControls();
                return;
            }
            double pos = _engine.Position;
            trackPos.Value = (int)(pos * 1000);
            lblTime.Text = Fmt(_engine.CurrentTime) + " / " + Fmt(_engine.TotalTime);
            if (pnlWave.Width > 0)
            {
                int ix = pnlWave.Left + (int)(pos * pnlWave.Width);
                indicator.Location = new Point(ix, pnlWave.Top);
                indicator.Size = new Size(2, pnlWave.Height);
                indicator.Visible = true; indicator.BringToFront();
            }
        }

        private void pnlWave_MouseDown(object sender, MouseEventArgs e)
        {
            if (!_engine.HasTrack || pnlWave.Width <= 0) return;
            _engine.Position = (double)e.X / pnlWave.Width;
        }

        private void trackPos_MouseDown(object sender, MouseEventArgs e)
        {
            if (!_engine.HasTrack || trackPos.Width <= 0) return;
            _engine.Position = (double)e.X / trackPos.Width;
        }

        private void sldVol_Scroll(object sender, EventArgs e)
        {
            _engine.Volume = sldVol.Value / 100f;
            lblVol.Text = $"Volume: {sldVol.Value}%";
        }

        private async Task RenderWaveformAsync(string filePath)
        {
            _waveCts.Cancel(); _waveCts = new CancellationTokenSource();
            var ct = _waveCts.Token;
            int wW = Math.Max(1, pnlWave.Width), wH = Math.Max(2, pnlWave.Height);
            Bitmap? bmp = null;
            try
            {
                await Task.Run(() =>
                {
                    if (ct.IsCancellationRequested) return;
                    var settings = new StandardWaveFormRendererSettings
                    {
                        Width = wW,
                        TopHeight = wH / 2,
                        BottomHeight = wH / 2,
                        BackgroundColor = Color.Transparent,
                        TopPeakPen = new Pen(Color.FromArgb(200, 200, 220), 1.5f),
                        BottomPeakPen = new Pen(Color.FromArgb(80, 80, 110), 1.5f)
                    };
                    using var r = new AudioFileReader(filePath);
                    var peakProvider = new MaxPeakProvider();
                    var baseImg = new WaveFormRenderer().Render(r, peakProvider, settings);
                    var final = new Bitmap(baseImg.Width, Math.Max(1, baseImg.Height));
                    using var g = Graphics.FromImage(final);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(AppTheme.BgMid);
                    g.DrawImage(baseImg, 0, 0);
                    using var pen = new Pen(Color.FromArgb(40, 255, 255, 255), 1f);
                    g.DrawLine(pen, 0, final.Height / 2, final.Width, final.Height / 2);
                    bmp = final;
                }, ct);
            }
            catch { bmp = null; }
            if (!ct.IsCancellationRequested && bmp != null)
            {
                pnlWave.BackgroundImage = bmp;
                pnlWave.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else pnlWave.BackgroundImage = null;
        }

        private void UpdateInfo()
        {
            if (_engine.Format == null) return;
            var f = _engine.Format; lstInfo.Items.Clear();
            void A(string k, string v) => lstInfo.Items.Add(new ListViewItem(new[] { k, v }));
            A("File", Path.GetFileName(_engine.FilePath));
            A("Sample Rate", $"{f.SampleRate} Hz");
            A("Channels", f.Channels == 1 ? "Mono" : "Stereo");
            A("Bit depth", $"{f.BitsPerSample} bit");
            A("Duration", Fmt(_engine.TotalTime));
            lstInfo.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
        }

        private void UpdateControls()
        {
            bool h = _engine.HasTrack;
            btnPlay.Enabled = h; btnPause.Enabled = h; btnSave.Enabled = h; btnMerge.Enabled = h;
            btnPrev.Enabled = playlist.Count > 0;
            btnNext.Enabled = playlist.Count > 0;
            btnPlay.Text = _engine.IsPlaying ? "Restart" : "Play";
            btnPause.Text = _engine.IsPlaying ? "Pause" : "Resume";
        }

        private void SetStatus(string msg) => lblStatus.Text = msg;

        private static string Fmt(TimeSpan t) =>
            t.TotalHours >= 1 ? $"{(int)t.TotalHours}:{t.Minutes:D2}:{t.Seconds:D2}" : $"{t.Minutes}:{t.Seconds:D2}";

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SavePlaylistToFile();
            _engine.Dispose();
            _waveCts.Cancel();
            base.OnFormClosing(e);
        }
    }
}