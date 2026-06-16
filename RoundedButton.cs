using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace AudioPlayerV2
{
    public class RoundedButton : Button
    {
        public int BorderRadius { get; set; } = AppTheme.Radius;
        public RoundedButton()
        {
            SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width-1, Height-1);
            using var path  = MakePath(rect, BorderRadius);
            using var brush = new SolidBrush(BackColor);
            g.FillPath(brush, path);
            if (!string.IsNullOrEmpty(Text))
            {
                var sf = new StringFormat { Alignment=StringAlignment.Center, LineAlignment=StringAlignment.Center };
                using var tb = new SolidBrush(ForeColor);
                g.DrawString(Text, Font, tb, new RectangleF(rect.X, rect.Y, rect.Width, rect.Height), sf);
            }
            Region = new Region(path);
        }
        public static GraphicsPath MakePath(Rectangle rect, int radius)
        {
            int r2=radius*2; var path=new GraphicsPath();
            path.AddArc(rect.X,        rect.Y,          r2,r2,180,90);
            path.AddArc(rect.Right-r2, rect.Y,          r2,r2,270,90);
            path.AddArc(rect.Right-r2, rect.Bottom-r2,  r2,r2,  0,90);
            path.AddArc(rect.X,        rect.Bottom-r2,  r2,r2, 90,90);
            path.CloseAllFigures(); return path;
        }
    }
}
