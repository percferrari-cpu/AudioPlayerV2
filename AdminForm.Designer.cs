using System.Drawing;
using System.Windows.Forms;

namespace AudioPlayerV2
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool d) { if (d && components != null) components.Dispose(); base.Dispose(d); }

        private void InitializeComponent()
        {
            this.Load += new EventHandler(AdminForm_Load);
            int fW = AppTheme.FormW, fH = AppTheme.FormH, tH = AppTheme.TitleH;

            pnlTop = new Panel { Location=new Point(0,tH), Size=new Size(fW,64), BackColor=AppTheme.BgHeader };
            lblWelcome = new Label { Text="", Font=AppTheme.Regular(AppTheme.FontLabel), ForeColor=AppTheme.TextSecondary,
                BackColor=Color.Transparent, Location=new Point(20,0), Size=new Size(700,64), TextAlign=ContentAlignment.MiddleLeft };
            btnLogout = Btn("Sign Out", AppTheme.BtnDanger, Color.White, fW-210,12,190,40);
            btnLogout.Click += new EventHandler(btnLogout_Click);
            pnlTop.Controls.AddRange(new Control[]{ lblWelcome, btnLogout });

            pnlStats = new Panel { Location=new Point(0,tH+64), Size=new Size(fW,38), BackColor=AppTheme.BgMid };
            lblStats = new Label { Text="", Font=AppTheme.Regular(AppTheme.FontSmall), ForeColor=AppTheme.TextSecondary,
                BackColor=Color.Transparent, Location=new Point(20,0), Size=new Size(fW-40,38), TextAlign=ContentAlignment.MiddleLeft };
            pnlStats.Controls.Add(lblStats);

            int sY = tH+102;
            pnlSearch = new Panel { Location=new Point(0,sY), Size=new Size(fW,54), BackColor=AppTheme.BgDark };
            var lblS = new Label { Text="Search:", Font=AppTheme.Medium(AppTheme.FontLabel), ForeColor=AppTheme.TextSecondary,
                BackColor=Color.Transparent, Location=new Point(20,14), AutoSize=true };
            txtSearch = new TextBox { Location=new Point(100,10), Size=new Size(360,AppTheme.InputH-8),
                Font=AppTheme.Regular(AppTheme.FontInput), BackColor=AppTheme.BgInput, ForeColor=AppTheme.TextPrimary, BorderStyle=BorderStyle.FixedSingle };
            txtSearch.TextChanged += new EventHandler(txtSearch_TextChanged);
            btnRefresh = Btn("Refresh", AppTheme.BtnBlue, Color.White, 476,8,130,38);
            btnRefresh.Click += new EventHandler(btnRefresh_Click);
            pnlSearch.Controls.AddRange(new Control[]{ lblS, txtSearch, btnRefresh });

            int gY=sY+54, gH=fH-gY-74;
            grid = new DataGridView { Location=new Point(0,gY), Size=new Size(fW,gH),
                AllowUserToAddRows=false, AllowUserToDeleteRows=false, ReadOnly=true,
                SelectionMode=DataGridViewSelectionMode.FullRowSelect, MultiSelect=false,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible=false, BorderStyle=BorderStyle.None,
                BackgroundColor=AppTheme.BgCard, GridColor=AppTheme.Separator,
                ColumnHeadersHeight=42, EnableHeadersVisualStyles=false };
            grid.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.BgHeader;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.TextSecondary;
            grid.ColumnHeadersDefaultCellStyle.Font      = AppTheme.Bold(AppTheme.FontSmall);
            grid.DefaultCellStyle.BackColor              = AppTheme.BgCard;
            grid.DefaultCellStyle.ForeColor              = AppTheme.TextPrimary;
            grid.DefaultCellStyle.Font                   = AppTheme.Regular(AppTheme.FontLabel);
            grid.DefaultCellStyle.SelectionBackColor     = AppTheme.BgInput;
            grid.DefaultCellStyle.SelectionForeColor     = AppTheme.TextPrimary;
            grid.AlternatingRowsDefaultCellStyle.BackColor = AppTheme.BgMid;
            grid.RowTemplate.Height = 38;
            grid.CellContentClick += new DataGridViewCellEventHandler(grid_CellContentClick);

            int aY = fH-74;
            pnlAct = new Panel { Location=new Point(0,aY), Size=new Size(fW,74), BackColor=AppTheme.BgHeader };
            int bY = (74-AppTheme.BtnHSm)/2, x=20;
            void Add(RoundedButton b, EventHandler h) { b.Location=new Point(x,bY); pnlAct.Controls.Add(b); b.Click+=h; x+=b.Width+10; }

            btnBan    = Btn("Ban",            AppTheme.BtnWarning,        Color.White, 0,0,140,AppTheme.BtnHSm);
            btnUnban  = Btn("Unban",          AppTheme.BtnSuccess,        Color.White, 0,0,140,AppTheme.BtnHSm);
            btnDelete = Btn("Delete",         AppTheme.BtnDanger,         Color.White, 0,0,120,AppTheme.BtnHSm);
            btnPromote= Btn("Promote to Admin",Color.FromArgb(28,90,180), Color.White, 0,0,180,AppTheme.BtnHSm);

            Add(btnBan,     new EventHandler(btnBan_Click));
            Add(btnUnban,   new EventHandler(btnUnban_Click));
            Add(btnDelete,  new EventHandler(btnDelete_Click));
            Add(btnPromote, new EventHandler(btnPromote_Click));

            txtPwd = new TextBox { Location=new Point(x,bY+2), Size=new Size(210,AppTheme.BtnHSm-4),
                Font=AppTheme.Regular(AppTheme.FontInput), BackColor=AppTheme.BgInput, ForeColor=AppTheme.TextHint, BorderStyle=BorderStyle.FixedSingle };
            x += 220;
            btnReset = Btn("Reset Password", AppTheme.BtnPurple, Color.White, 0,0,170,AppTheme.BtnHSm);
            btnReset.Location = new Point(x,bY);
            btnReset.Click   += new EventHandler(btnReset_Click);
            pnlAct.Controls.AddRange(new Control[]{ txtPwd, btnReset });

            Controls.AddRange(new Control[]{ pnlTop, pnlStats, pnlSearch, grid, pnlAct });
        }

        static RoundedButton Btn(string t, Color bg, Color fg, int x, int y, int w, int h)
            => new RoundedButton { Text=t, BackColor=bg, ForeColor=fg, BorderRadius=AppTheme.Radius,
                Location=new Point(x,y), Size=new Size(w,h), Font=AppTheme.Bold(AppTheme.FontSmall), Cursor=Cursors.Hand };

        private Panel pnlTop=null!, pnlStats=null!, pnlSearch=null!, pnlAct=null!;
        private Label lblWelcome=null!, lblStats=null!;
        private TextBox txtSearch=null!, txtPwd=null!;
        private DataGridView grid=null!;
        private RoundedButton btnBan=null!, btnUnban=null!, btnDelete=null!,
                              btnReset=null!, btnRefresh=null!, btnPromote=null!, btnLogout=null!;
    }
}
