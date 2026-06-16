using System.Drawing;
using System.Windows.Forms;

namespace AudioPlayerV2
{
    partial class AudioForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool d)
        {
            if (d && components != null) components.Dispose();
            base.Dispose(d);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.Load += new EventHandler(AudioForm_Load);

            int fW = AppTheme.FormW, fH = AppTheme.FormH, tH = AppTheme.TitleH;
            int sideW = 360;
            int waveY = tH + 56;
            int waveH = 340;
            int waveW = fW - sideW;

            // ── Labels top ───────────────────────────────────────
            lblFile = new Label
            {
                Text = "No file selected",
                Font = AppTheme.Bold(14f),
                ForeColor = AppTheme.TextPrimary,
                BackColor = Color.Transparent,
                Location = new Point(20, tH + 12),
                Size = new Size(900, 32)
            };

            lblTime = new Label
            {
                Text = "0:00 / 0:00",
                Font = AppTheme.Regular(AppTheme.FontLabel),
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent,
                Location = new Point(940, tH + 12),
                Size = new Size(300, 32),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // ── Waveform panel ───────────────────────────────────
            pnlWave = new Panel
            {
                Location = new Point(0, waveY),
                Size = new Size(waveW, waveH),
                BackColor = AppTheme.BgMid,
                Cursor = Cursors.Hand
            };
            pnlWave.MouseDown += new MouseEventHandler(pnlWave_MouseDown);

            // ── Position indicator ───────────────────────────────
            indicator = new Panel
            {
                BackColor = Color.FromArgb(220, 255, 255, 255),
                Size = new Size(2, waveH),
                Visible = false
            };

            // ── Seek bar ─────────────────────────────────────────
            trackPos = new TrackBar
            {
                Location = new Point(0, waveY + waveH + 4),
                Size = new Size(waveW, 28),
                Minimum = 0,
                Maximum = 1000,
                TickStyle = TickStyle.None,
                BackColor = AppTheme.BgDark
            };
            ((System.ComponentModel.ISupportInitialize)trackPos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackPos).EndInit();
            trackPos.MouseDown += new MouseEventHandler(trackPos_MouseDown);

            // ── Status label ─────────────────────────────────────
            lblStatus = new Label
            {
                Text = "Open a file to start",
                Font = AppTheme.Regular(AppTheme.FontSmall),
                ForeColor = AppTheme.TextHint,
                BackColor = Color.Transparent,
                Location = new Point(20, waveY + waveH + 38),
                Size = new Size(600, 24)
            };

            // ── Controls panel ───────────────────────────────────
            pnlCtrl = new Panel
            {
                Location = new Point(0, waveY + waveH + 68),
                Size = new Size(waveW, 80),
                BackColor = AppTheme.BgCard
            };

            int bY = (80 - AppTheme.BtnH) / 2;
            int bx = 20;

            RoundedButton Btn(string text, Color bg, int w = 130)
            {
                var b = new RoundedButton
                {
                    Text = text,
                    BackColor = bg,
                    ForeColor = Color.White,
                    BorderRadius = AppTheme.Radius,
                    Location = new Point(bx, bY),
                    Size = new Size(w, AppTheme.BtnH),
                    Font = AppTheme.Bold(AppTheme.FontSmall),
                    Cursor = Cursors.Hand
                };
                pnlCtrl.Controls.Add(b);
                bx += w + 8;
                return b;
            }

            btnOpen = Btn("⏏  Open", AppTheme.BtnNormal);
            btnPrev = Btn("⏮  Previous", AppTheme.BtnNormal);
            btnPlay = Btn("▶  Play", AppTheme.BtnSuccess);
            btnPause = Btn("⏸  Pause", AppTheme.BtnWarning);
            btnNext = Btn("⏭  Next", AppTheme.BtnNormal);
            btnSave = Btn("💾  Save", AppTheme.BtnNormal);
            btnMerge = Btn("🔀  Merge", AppTheme.BtnPurple);

            btnExit = new RoundedButton
            {
                Text = "⏻  Exit",
                BackColor = AppTheme.BtnDanger,
                ForeColor = Color.White,
                BorderRadius = AppTheme.Radius,
                Location = new Point(waveW - 140, bY),
                Size = new Size(120, AppTheme.BtnH),
                Font = AppTheme.Bold(AppTheme.FontSmall),
                Cursor = Cursors.Hand
            };
            pnlCtrl.Controls.Add(btnExit);

            // Подписка событий
            btnOpen.Click += new EventHandler(btnOpen_Click);
            btnPrev.Click += new EventHandler(btnPrev_Click);
            btnPlay.Click += new EventHandler(btnPlay_Click);
            btnPause.Click += new EventHandler(btnPause_Click);
            btnNext.Click += new EventHandler(btnNext_Click);
            btnSave.Click += new EventHandler(btnSave_Click);
            btnMerge.Click += new EventHandler(btnMerge_Click);
            btnExit.Click += new EventHandler(btnExit_Click);

            // ── Sidebar ──────────────────────────────────────────
            pnlSide = new Panel
            {
                Location = new Point(waveW, tH),
                Size = new Size(sideW, fH - tH - 220),
                BackColor = AppTheme.BgCard
            };

            var lblProp = new Label
            {
                Text = "File Info",
                Font = AppTheme.Bold(AppTheme.FontSmall),
                ForeColor = AppTheme.TextSecondary,
                BackColor = Color.Transparent,
                Location = new Point(16, 14),
                Size = new Size(268, 24)
            };

            lstInfo = new ListView
            {
                Location = new Point(0, 46),
                Size = new Size(sideW, pnlSide.Height - 46),
                BackColor = AppTheme.BgCard,
                ForeColor = AppTheme.TextPrimary,
                Font = AppTheme.Regular(AppTheme.FontSmall),
                View = View.Details,
                FullRowSelect = true,
                GridLines = false,
                BorderStyle = BorderStyle.None,
                HeaderStyle = ColumnHeaderStyle.None
            };
            lstInfo.Columns.Add("P", 120);
            lstInfo.Columns.Add("V", 174);

            pnlSide.Controls.AddRange(new Control[] { lblProp, lstInfo });

            // ── Sliders panel ────────────────────────────────────
            pnlSliders = new Panel
            {
                Location = new Point(0, fH - 220),
                Size = new Size(fW, 220),
                BackColor = AppTheme.BgHeader
            };

            void AddSlider(ref TrackBar sl, ref Label lbl, string labelText,
                           int x, int min, int max, int val, EventHandler ev)
            {
                lbl = new Label
                {
                    Text = labelText,
                    Font = AppTheme.Bold(AppTheme.FontSmall),
                    ForeColor = AppTheme.TextPrimary,
                    BackColor = Color.Transparent,
                    Location = new Point(x, 18),
                    AutoSize = true
                };
                sl = new TrackBar
                {
                    Location = new Point(x, 48),
                    Size = new Size(440, 48),
                    Minimum = min,
                    Maximum = max,
                    Value = val,
                    TickFrequency = (max - min) / 8,
                    BackColor = AppTheme.BgHeader
                };
                ((System.ComponentModel.ISupportInitialize)sl).BeginInit();
                sl.Scroll += ev;
                ((System.ComponentModel.ISupportInitialize)sl).EndInit();
                pnlSliders.Controls.AddRange(new Control[] { lbl, sl });
            }

            AddSlider(ref sldVol, ref lblVol, "Volume: 100%", 30, 0, 200, 100, new EventHandler(sldVol_Scroll));
            AddSlider(ref sldSpd, ref lblSpd, "Speed: 1.00x", 510, 25, 400, 100, new EventHandler(sldSpd_Scroll));
            AddSlider(ref sldPitch, ref lblPitch, "Pitch: 0 st", 990, -12, 12, 0, new EventHandler(sldPitch_Scroll));

            void Hint(string t, int x) => pnlSliders.Controls.Add(new Label
            {
                Text = t,
                Font = AppTheme.Regular(AppTheme.FontXS),
                ForeColor = AppTheme.TextMuted,
                BackColor = Color.Transparent,
                Location = new Point(x, 102),
                AutoSize = true
            });
            Hint("0.25x    1.0x    4.0x", 510);
            Hint("-12      0      +12 st", 990);

            // ── Timer ────────────────────────────────────────────
            timer1 = new System.Windows.Forms.Timer(components) { Interval = 50 };
            timer1.Tick += new EventHandler(timer1_Tick);

            // ── Add to form ──────────────────────────────────────
            Controls.AddRange(new Control[]
            {
                lblFile, lblTime, pnlWave, indicator,
                trackPos, lblStatus, pnlCtrl, pnlSide, pnlSliders
            });
        }

        private Label lblFile = null!, lblTime = null!, lblStatus = null!;
        private Label lblVol = null!, lblSpd = null!, lblPitch = null!;
        private Panel pnlWave = null!, indicator = null!, pnlCtrl = null!;
        private Panel pnlSide = null!, pnlSliders = null!;
        private TrackBar trackPos = null!, sldVol = null!, sldSpd = null!, sldPitch = null!;
        private ListView lstInfo = null!;
        private RoundedButton btnOpen = null!, btnPrev = null!, btnPlay = null!, btnPause = null!;
        private RoundedButton btnNext = null!, btnSave = null!, btnMerge = null!, btnExit = null!;
        private System.Windows.Forms.Timer timer1 = null!;
    }
}