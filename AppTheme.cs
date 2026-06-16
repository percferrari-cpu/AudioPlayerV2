using System.Drawing;
namespace AudioPlayerV2
{
    public static class AppTheme
    {
        public static readonly Color BgDark       = Color.FromArgb(18,18,20);
        public static readonly Color BgCard       = Color.FromArgb(28,28,32);
        public static readonly Color BgMid        = Color.FromArgb(36,36,42);
        public static readonly Color BgInput      = Color.FromArgb(44,44,52);
        public static readonly Color BgInputFocus = Color.FromArgb(54,54,66);
        public static readonly Color BgHeader     = Color.FromArgb(22,22,26);
        public static readonly Color TextPrimary   = Color.FromArgb(245,245,250);
        public static readonly Color TextSecondary = Color.FromArgb(160,160,180);
        public static readonly Color TextHint      = Color.FromArgb(90,90,110);
        public static readonly Color TextMuted     = Color.FromArgb(65,65,80);
        public static readonly Color AccentBlue   = Color.FromArgb(10,132,255);
        public static readonly Color AccentGreen  = Color.FromArgb(48,209,88);
        public static readonly Color AccentRed    = Color.FromArgb(255,59,48);
        public static readonly Color AccentPurple = Color.FromArgb(191,90,242);
        public static readonly Color BtnNormal      = Color.FromArgb(58,58,70);
        public static readonly Color BtnHover       = Color.FromArgb(72,72,88);
        public static readonly Color BtnPress       = Color.FromArgb(44,44,56);
        public static readonly Color BtnSuccess     = Color.FromArgb(28,150,60);
        public static readonly Color BtnSuccHover   = Color.FromArgb(48,209,88);
        public static readonly Color BtnSuccPress   = Color.FromArgb(18,110,42);
        public static readonly Color BtnWarning     = Color.FromArgb(180,100,8);
        public static readonly Color BtnWarnHover   = Color.FromArgb(255,149,10);
        public static readonly Color BtnWarnPress   = Color.FromArgb(130,70,4);
        public static readonly Color BtnDanger      = Color.FromArgb(190,40,30);
        public static readonly Color BtnDangerHover = Color.FromArgb(255,59,48);
        public static readonly Color BtnDangerPress = Color.FromArgb(140,20,12);
        public static readonly Color BtnBlue        = Color.FromArgb(6,90,190);
        public static readonly Color BtnBlueHover   = Color.FromArgb(10,132,255);
        public static readonly Color BtnBluePress   = Color.FromArgb(4,65,150);
        public static readonly Color BtnPurple      = Color.FromArgb(130,55,180);
        public static readonly Color BtnPurpHover   = Color.FromArgb(191,90,242);
        public static readonly Color BtnPurpPress   = Color.FromArgb(90,30,140);
        public static readonly Color Border     = Color.FromArgb(55,55,68);
        public static readonly Color Separator  = Color.FromArgb(42,42,54);
        public static readonly Color ErrorRed   = Color.FromArgb(255,69,58);
        public const int FormW  = 1920;
        public const int FormH  = 1080;
        public const int TitleH = 50;
        public const int Radius = 12;
        public const int InputH = 42;
        public const int BtnH   = 44;
        public const int BtnHSm = 40;
        public const float FontLabel = 13f;
        public const float FontInput = 13f;
        public const float FontSmall = 11f;
        public const float FontXS    = 10f;
        public static Font Bold(float size)    => new Font("Segoe UI", size, FontStyle.Bold,    GraphicsUnit.Pixel);
        public static Font Medium(float size)  => new Font("Segoe UI", size, FontStyle.Bold,    GraphicsUnit.Pixel);
        public static Font Regular(float size) => new Font("Segoe UI", size, FontStyle.Regular, GraphicsUnit.Pixel);
        public static Font BoldSafe(float size)=> new Font("Segoe UI", size, FontStyle.Bold,    GraphicsUnit.Pixel);
    }
}
