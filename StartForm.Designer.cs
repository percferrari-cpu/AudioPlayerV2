using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace AudioPlayerV2
{
    partial class StartForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool d) { if(d&&components!=null)components.Dispose(); base.Dispose(d); }
        private void InitializeComponent()
        {
            this.Load += new EventHandler(StartForm_Load);
            int cW=440,cH=400,cX=(AppTheme.FormW-cW)/2,cY=(AppTheme.FormH-cH)/2,bX=48,bW=cW-96;
            pnlCard = new Panel { Location=new Point(cX,cY), Size=new Size(cW,cH), BackColor=AppTheme.BgCard };
            pnlCard.Paint += (_, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var r = new Rectangle(0,0,pnlCard.Width-1,pnlCard.Height-1);
                using var path = BaseForm.Rounded(r,20);
                using var br = new SolidBrush(AppTheme.BgCard); e.Graphics.FillPath(br,path);
                using var pen = new Pen(AppTheme.Border,1f); e.Graphics.DrawPath(pen,path);
                pnlCard.Region = new Region(path); };
            lblIcon = new Label { Text="♫", Font=new Font("Segoe UI",52,FontStyle.Bold,GraphicsUnit.Pixel),
                ForeColor=AppTheme.AccentBlue, BackColor=Color.Transparent,
                TextAlign=ContentAlignment.MiddleCenter, Location=new Point(bX,30), Size=new Size(bW,80) };
            lblTitle = new Label { Text="Audio Player", Font=AppTheme.Bold(28f), ForeColor=AppTheme.TextPrimary,
                BackColor=Color.Transparent, TextAlign=ContentAlignment.MiddleCenter, Location=new Point(bX,118), Size=new Size(bW,42) };
            lblSub = new Label { Text="Cloud-powered music experience", Font=AppTheme.Regular(AppTheme.FontSmall),
                ForeColor=AppTheme.TextSecondary, BackColor=Color.Transparent,
                TextAlign=ContentAlignment.MiddleCenter, Location=new Point(bX,162), Size=new Size(bW,22) };
            var sep = new Panel { Location=new Point(bX,198), Size=new Size(bW,1), BackColor=AppTheme.Separator };
            btnLogin = new RoundedButton { Text="Sign In", Font=AppTheme.Bold(AppTheme.FontLabel), ForeColor=Color.White,
                BackColor=AppTheme.BtnBlue, BorderRadius=AppTheme.Radius,
                Location=new Point(bX,216), Size=new Size(bW,AppTheme.BtnH), Cursor=Cursors.Hand };
            btnLogin.Click += new EventHandler(btnLogin_Click);
            btnRegister = new RoundedButton { Text="Create Account", Font=AppTheme.Regular(AppTheme.FontLabel),
                ForeColor=AppTheme.TextPrimary, BackColor=AppTheme.BtnNormal, BorderRadius=AppTheme.Radius,
                Location=new Point(bX,272), Size=new Size(bW,AppTheme.BtnH), Cursor=Cursors.Hand };
            btnRegister.Click += new EventHandler(btnRegister_Click);
            btnExit = new RoundedButton { Text="Exit", Font=AppTheme.Regular(AppTheme.FontSmall),
                ForeColor=AppTheme.TextHint, BackColor=AppTheme.BgCard, BorderRadius=AppTheme.Radius,
                Location=new Point(bX,332), Size=new Size(bW,36), Cursor=Cursors.Hand };
            btnExit.Click += new EventHandler(btnExit_Click);
            lblVer = new Label { Text="v2.0  ·  .NET 8  ·  NAudio 2.2", Font=AppTheme.Regular(AppTheme.FontXS),
                ForeColor=AppTheme.TextMuted, BackColor=Color.Transparent,
                TextAlign=ContentAlignment.MiddleCenter, Location=new Point(bX,376), Size=new Size(bW,18) };
            pnlCard.Controls.AddRange(new Control[]{ lblIcon,lblTitle,lblSub,sep,btnLogin,btnRegister,btnExit,lblVer });
            Controls.Add(pnlCard);
        }
        private Panel pnlCard=null!; private Label lblIcon=null!,lblTitle=null!,lblSub=null!,lblVer=null!;
        private RoundedButton btnLogin=null!,btnRegister=null!,btnExit=null!;
    }
}
