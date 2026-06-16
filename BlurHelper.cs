using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace AudioPlayerV2
{
    public static class BlurHelper
    {
        [DllImport("user32.dll")]
        private static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);
        [StructLayout(LayoutKind.Sequential)]
        private struct WindowCompositionAttributeData { public int Attribute; public IntPtr Data; public int SizeOfData; }
        [StructLayout(LayoutKind.Sequential)]
        private struct AccentPolicy { public int AccentState; public int AccentFlags; public int GradientColor; public int AnimationId; }
        public static void Enable(Form form)
        {
            try
            {
                var accent = new AccentPolicy { AccentState = 3 };
                int sz = Marshal.SizeOf(accent);
                var ptr = Marshal.AllocHGlobal(sz);
                Marshal.StructureToPtr(accent, ptr, false);
                var data = new WindowCompositionAttributeData { Attribute=19, Data=ptr, SizeOfData=sz };
                SetWindowCompositionAttribute(form.Handle, ref data);
                Marshal.FreeHGlobal(ptr);
            }
            catch { }
        }
    }
}
