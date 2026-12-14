using System.Drawing;

namespace CarRentalApp.UI
{
    /// <summary>Uygulamanın ortak renkleri ve yazı tipleri.</summary>
    internal static class Theme
    {
        public static readonly Color Ink = Color.FromArgb(31, 34, 38);
        public static readonly Color InkHover = Color.FromArgb(54, 59, 66);
        public static readonly Color Muted = Color.FromArgb(96, 103, 112);
        public static readonly Color OnInkMuted = Color.FromArgb(184, 190, 198);
        public static readonly Color Line = Color.FromArgb(214, 218, 223);
        public static readonly Color Canvas = Color.FromArgb(243, 244, 246);
        public static readonly Color GridHeader = Color.FromArgb(232, 235, 238);
        public static readonly Color Surface = Color.White;

        // Giriş görselindeki bronz çizgilerin rengi
        public static readonly Color Bronze = Color.FromArgb(154, 95, 40);
        public static readonly Color BronzeHover = Color.FromArgb(128, 77, 30);
        public static readonly Color BronzeTint = Color.FromArgb(248, 238, 227);

        public static readonly Color Danger = Color.FromArgb(176, 48, 40);
        public static readonly Color DangerTint = Color.FromArgb(251, 235, 233);
        public static readonly Color Success = Color.FromArgb(38, 115, 72);

        public static readonly Font Body = new Font("Segoe UI", 9.75F);
        public static readonly Font BodyStrong = new Font("Segoe UI Semibold", 9.75F);
        public static readonly Font TileTitle = new Font("Segoe UI Semibold", 13F);
        public static readonly Font Title = new Font("Segoe UI Semibold", 17F);
        public static readonly Font Glyph = new Font("Segoe MDL2 Assets", 20F);
    }
}
