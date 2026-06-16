using System.Drawing; using System.Drawing.Drawing2D; using System.Windows.Forms;
namespace AudioPlayerV2
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool d) { if(d&&components!=null)components.Dispose(); base.Dispose(d); }
        private void InitializeComponent()
        {
            this.Load += new EventHandler(FormLogin_Load);
            int cW=460,cH=400,cX=(AppTheme.FormW-cW)/2,cY=(AppTheme.FormH-cH)/2,bX=48,bW=cW-96;
            pnlCard = new Panel { Location=new Point(cX,cY), Size=new Size(cW,cH), BackColor=AppTheme.BgCard };
            pnlCard.Paint += (_,e) => { e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
                var r=new Rectangle(0,0,pnlCard.Width-1,pnlCard.Height-1);
                using var path=BaseForm.Rounded(r,20); using var br=new SolidBrush(AppTheme.BgCard); e.Graphics.FillPath(br,path);
                using var pen=new Pen(AppTheme.Border,1f); e.Graphics.DrawPath(pen,path); pnlCard.Region=new Region(path); };
            lblTitle=L("Sign In",AppTheme.Bold(24f),AppTheme.TextPrimary,bX,28,bW,40);
            lblSub=L("Enter your credentials",AppTheme.Regular(AppTheme.FontSmall),AppTheme.TextSecondary,bX,70,bW,22);
            lblUser=L("Username",AppTheme.Medium(AppTheme.FontSmall),AppTheme.TextSecondary,bX,108,bW,20);
            txtUser=T(bX,130,bW);
            lblPass=L("Password",AppTheme.Medium(AppTheme.FontSmall),AppTheme.TextSecondary,bX,186,bW,20);
            txtPass=T(bX,208,bW); txtPass.UseSystemPasswordChar=true;
            lblStatus=new Label{Text="",Font=AppTheme.Regular(AppTheme.FontSmall),ForeColor=AppTheme.ErrorRed,BackColor=Color.Transparent,Location=new Point(bX,260),Size=new Size(bW,22),TextAlign=ContentAlignment.MiddleCenter};
            btnLogin=new RoundedButton{Text="Sign In",BackColor=AppTheme.BtnBlue,ForeColor=Color.White,BorderRadius=AppTheme.Radius,Location=new Point(bX,290),Size=new Size(bW,AppTheme.BtnH),Font=AppTheme.Bold(AppTheme.FontLabel),Cursor=Cursors.Hand};
            btnLogin.Click+=new EventHandler(btnLogin_Click);
            btnBack=new RoundedButton{Text="← Back",BackColor=AppTheme.BgCard,ForeColor=AppTheme.TextSecondary,BorderRadius=AppTheme.Radius,Location=new Point(bX,346),Size=new Size(bW,34),Font=AppTheme.Regular(AppTheme.FontSmall),Cursor=Cursors.Hand};
            btnBack.Click+=new EventHandler(btnBack_Click);
            pnlCard.Controls.AddRange(new Control[]{lblTitle,lblSub,lblUser,txtUser,lblPass,txtPass,lblStatus,btnLogin,btnBack});
            Controls.Add(pnlCard);
        }
        static Label L(string t,Font f,Color c,int x,int y,int w,int h)=>new Label{Text=t,Font=f,ForeColor=c,BackColor=Color.Transparent,Location=new Point(x,y),Size=new Size(w,h)};
        static TextBox T(int x,int y,int w)=>new TextBox{Location=new Point(x,y),Size=new Size(w,AppTheme.InputH),Font=AppTheme.Regular(AppTheme.FontInput),BackColor=AppTheme.BgInput,ForeColor=AppTheme.TextPrimary,BorderStyle=BorderStyle.FixedSingle};
        private Panel pnlCard=null!; private Label lblTitle=null!,lblSub=null!,lblUser=null!,lblPass=null!,lblStatus=null!;
        private TextBox txtUser=null!,txtPass=null!; private RoundedButton btnLogin=null!,btnBack=null!;
    }
}
