using System.Drawing;
using System.Windows.Forms;
namespace AudioPlayerV2
{
    public static class AnimationHelper
    {
        public static async Task FadeIn(Form form, float step = 0.07f)
        {
            if (form == null || form.IsDisposed) return;
            form.Opacity = 0;
            for (double op = 0; op < 1.0; op += step)
            {
                await Task.Delay(12);
                if (form == null || form.IsDisposed) return;
                form.Opacity = Math.Min(1.0, op);
            }
            if (!form.IsDisposed) form.Opacity = 1.0;
        }
        public static void SwitchForms(Form current, Form next)
        {
            next.Show();
            current.Hide();
        }
        public static void AddHover(Control ctrl, Color normal, Color hover, Color press)
        {
            ctrl.BackColor  = normal;
            ctrl.MouseEnter += (_, _) => { if (!ctrl.IsDisposed) ctrl.BackColor = hover; };
            ctrl.MouseLeave += (_, _) => { if (!ctrl.IsDisposed) ctrl.BackColor = normal; };
            ctrl.MouseDown  += (_, _) => { if (!ctrl.IsDisposed) ctrl.BackColor = press; };
            ctrl.MouseUp    += (_, _) => { if (!ctrl.IsDisposed) ctrl.BackColor = hover; };
        }
    }
}
