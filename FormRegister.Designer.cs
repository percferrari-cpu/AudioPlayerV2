using System.Drawing; using System.Drawing.Drawing2D; using System.Windows.Forms;
namespace AudioPlayerV2
{
    partial class FormRegister
    {
        private System.ComponentModel.IContainer components=null;
        protected override void Dispose(bool d){if(d&&components!=null)components.Dispose();base.Dispose(d);}
        private void InitializeComponent()
        {
            this.Load+=new EventHandler(FormRegister_Load);
            int cW=480,cH=500,cX=(AppTheme.FormW-cW)/2,cY=(AppTheme.FormH-cH)/2,bX=48,bW=cW-96;
            pnlCard=new Panel{Location=new Point(cX,cY),Size=new Size(cW,cH),BackColor=AppTheme.BgCard};
            pnlCard.Paint+=(_,e)=>{e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;var r=new Rectangle(0,0,pnlCard.Width-1,pnlCard.Height-1);
                using var path=BaseForm.Rounded(r,20);using var br=new SolidBrush(AppTheme.BgCard);e.Graphics.FillPath(br,path);
                using var pen=new Pen(AppTheme.Border,1f);e.Graphics.DrawPath(pen,path);pnlCard.Region=new Region(path);};
            lblTitle=L("Create Account",AppTheme.Bold(24f),AppTheme.TextPrimary,bX,28,bW,40);
            lblSub=L("Fill in your details",AppTheme.Regular(AppTheme.FontSmall),AppTheme.TextSecondary,bX,70,bW,22);
            lblUser=L("Username",AppTheme.Medium(AppTheme.FontSmall),AppTheme.TextSecondary,bX,108,bW,20);
            txtUser=T(bX,130,bW);
            lblPass=L("Password",AppTheme.Medium(AppTheme.FontSmall),AppTheme.TextSecondary,bX,184,bW,20);
            txtPass=T(bX,206,bW);txtPass.UseSystemPasswordChar=true;
            pnlHints=new Panel{Location=new Point(bX,258),Size=new Size(bW,58),BackColor=AppTheme.BgMid};
            pnlHints.Paint+=(_,e)=>{e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;var r=new Rectangle(0,0,pnlHints.Width-1,pnlHints.Height-1);
                using var path=BaseForm.Rounded(r,8);using var br=new SolidBrush(AppTheme.BgMid);e.Graphics.FillPath(br,path);pnlHints.Region=new Region(path);};
            int hw=bW/2-8;
            lH1=HL("✗  Min 8 chars",8,6,hw);lH2=HL("✗  Uppercase",8,32,hw);
            lH3=HL("✗  Number",hw+16,6,hw);lH4=HL("✗  Special char",hw+16,32,hw);
            pnlHints.Controls.AddRange(new Control[]{lH1,lH2,lH3,lH4});
            lblStatus=new Label{Text="",Font=AppTheme.Regular(AppTheme.FontSmall),ForeColor=AppTheme.ErrorRed,BackColor=Color.Transparent,Location=new Point(bX,326),Size=new Size(bW,22),TextAlign=ContentAlignment.MiddleCenter};
            btnRegister=new RoundedButton{Text="Create Account",BackColor=AppTheme.BtnBlue,ForeColor=Color.White,BorderRadius=AppTheme.Radius,Location=new Point(bX,356),Size=new Size(bW,AppTheme.BtnH),Font=AppTheme.Bold(AppTheme.FontLabel),Cursor=Cursors.Hand};
            btnRegister.Click+=new EventHandler(btnRegister_Click);
            btnBack=new RoundedButton{Text="← Back",BackColor=AppTheme.BgCard,ForeColor=AppTheme.TextSecondary,BorderRadius=AppTheme.Radius,Location=new Point(bX,412),Size=new Size(bW,34),Font=AppTheme.Regular(AppTheme.FontSmall),Cursor=Cursors.Hand};
            btnBack.Click+=new EventHandler(btnBack_Click);
            pnlCard.Controls.AddRange(new Control[]{lblTitle,lblSub,lblUser,txtUser,lblPass,txtPass,pnlHints,lblStatus,btnRegister,btnBack});
            Controls.Add(pnlCard);
        }
        static Label L(string t,Font f,Color c,int x,int y,int w,int h)=>new Label{Text=t,Font=f,ForeColor=c,BackColor=Color.Transparent,Location=new Point(x,y),Size=new Size(w,h)};
        static Label HL(string t,int x,int y,int w)=>new Label{Text=t,Font=AppTheme.Regular(AppTheme.FontXS),ForeColor=AppTheme.TextHint,BackColor=Color.Transparent,Location=new Point(x,y),Size=new Size(w,18)};
        static TextBox T(int x,int y,int w)=>new TextBox{Location=new Point(x,y),Size=new Size(w,AppTheme.InputH),Font=AppTheme.Regular(AppTheme.FontInput),BackColor=AppTheme.BgInput,ForeColor=AppTheme.TextPrimary,BorderStyle=BorderStyle.FixedSingle};
        private Panel pnlCard=null!,pnlHints=null!; private Label lblTitle=null!,lblSub=null!,lblUser=null!,lblPass=null!,lblStatus=null!;
        private Label lH1=null!,lH2=null!,lH3=null!,lH4=null!; private TextBox txtUser=null!,txtPass=null!;
        private RoundedButton btnRegister=null!,btnBack=null!;
    }
}
