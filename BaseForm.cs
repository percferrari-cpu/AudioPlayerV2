using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace AudioPlayerV2
{
    public class BaseForm : Form
    {
        protected Panel  pnlTitleBar  = null!;
        protected Label  lblFormTitle = null!;
        private   Button _btnClose    = null!;
        private   Button _btnMinimize = null!;
        private   Point  _dragOffset;
        public BaseForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            BackColor       = AppTheme.BgDark;
            ForeColor       = AppTheme.TextPrimary;
            Size            = new Size(AppTheme.FormW, AppTheme.FormH);
            StartPosition   = FormStartPosition.CenterScreen;
            DoubleBuffered  = true;
            Font            = AppTheme.Regular(AppTheme.FontLabel);
            BuildTitleBar();
            Load       += (_, _) => { ApplyRoundedCorners(); BlurHelper.Enable(this); };
            SizeChanged += (_, _) => ApplyRoundedCorners();
        }
        private void BuildTitleBar()
        {
            pnlTitleBar = new Panel { Dock=DockStyle.Top, Height=AppTheme.TitleH, BackColor=AppTheme.BgHeader };
            lblFormTitle = new Label { AutoSize=false, Dock=DockStyle.Fill, Text="",
                Font=AppTheme.Bold(AppTheme.FontLabel), ForeColor=AppTheme.TextPrimary,
                BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleLeft, Padding=new Padding(20,0,0,0) };
            var pnlMac = new Panel { Width=90, Height=AppTheme.TitleH, Dock=DockStyle.Left, BackColor=Color.Transparent };
            _btnClose    = MacBtn(Color.FromArgb(255,95,86));
            _btnMinimize = MacBtn(Color.FromArgb(255,189,46));
            var btnMax   = MacBtn(Color.FromArgb(39,201,63));
            _btnClose.Location    = new Point(12, (AppTheme.TitleH-14)/2);
            _btnMinimize.Location = new Point(36, (AppTheme.TitleH-14)/2);
            btnMax.Location       = new Point(60, (AppTheme.TitleH-14)/2);
            _btnClose.Click    += (_, _) => { Application.Exit(); Environment.Exit(0); };
            _btnMinimize.Click += (_, _) => WindowState = FormWindowState.Minimized;
            btnMax.Click       += (_, _) => WindowState = WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal : FormWindowState.Maximized;
            pnlMac.Controls.AddRange(new Control[] { _btnClose, _btnMinimize, btnMax });
            foreach (Control c in new Control[] { pnlTitleBar, lblFormTitle })
            { c.MouseDown += (s,e) => { if(e.Button==MouseButtons.Left) _dragOffset=e.Location; };
              c.MouseMove += (s,e) => { if(e.Button==MouseButtons.Left) Location=new Point(Location.X+e.X-_dragOffset.X,Location.Y+e.Y-_dragOffset.Y); }; }
            pnlTitleBar.Controls.Add(lblFormTitle);
            pnlTitleBar.Controls.Add(pnlMac);
            Controls.Add(pnlTitleBar);
        }
        private static Button MacBtn(Color color)
        {
            var b = new Button { Size=new Size(14,14), BackColor=color, FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand, Text="" };
            b.FlatAppearance.BorderSize = 0;
            b.Paint += (s,e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = RoundedButton.MakePath(new Rectangle(0,0,b.Width-1,b.Height-1),7);
                using var br = new SolidBrush(b.BackColor); e.Graphics.FillPath(br,path);
                b.Region = new Region(path); };
            return b;
        }
        private void ApplyRoundedCorners()
        {
            int r = AppTheme.Radius;
            var p = new GraphicsPath();
            p.AddArc(0,0,r*2,r*2,180,90); p.AddArc(Width-r*2,0,r*2,r*2,270,90);
            p.AddArc(Width-r*2,Height-r*2,r*2,r*2,0,90); p.AddArc(0,Height-r*2,r*2,r*2,90,90);
            p.CloseAllFigures(); Region = new Region(p);
        }
        public static GraphicsPath Rounded(Rectangle r, int radius)
        {
            int r2=radius*2; var p=new GraphicsPath();
            p.AddArc(r.X,r.Y,r2,r2,180,90); p.AddArc(r.Right-r2,r.Y,r2,r2,270,90);
            p.AddArc(r.Right-r2,r.Bottom-r2,r2,r2,0,90); p.AddArc(r.X,r.Bottom-r2,r2,r2,90,90);
            p.CloseAllFigures(); return p;
        }
    }
}
