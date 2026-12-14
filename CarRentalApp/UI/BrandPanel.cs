using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CarRentalApp.UI
{
    /// <summary>Giriş ve kayıt ekranlarının solundaki görselli alan.</summary>
    public class BrandPanel : Panel
    {
        private const int PlateHeight = 124;

        public BrandPanel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Ink;
            Dock = DockStyle.Left;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            var area = new Rectangle(0, 0, Width, Height - PlateHeight);

            DrawPattern(g, area);

            using (var ink = new SolidBrush(Theme.Ink))
            {
                g.FillRectangle(ink, 0, area.Bottom, Width, PlateHeight);
            }

            const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.WordBreak;
            TextRenderer.DrawText(g, "Araç Kiralama", Theme.Title, new Point(28, area.Bottom + 26), Color.White, flags);
            TextRenderer.DrawText(g, "Araçları inceleyin, kiralayın, iade edin.", Theme.Body,
                new Rectangle(29, area.Bottom + 64, Width - 56, 48), Theme.OnInkMuted, flags);
        }

        /// <summary>Beyaz üçgen yüzeyler üzerine yer yer kesilen bronz altıgen çizgiler çizer.</summary>
        private static void DrawPattern(Graphics g, Rectangle area)
        {
            const float side = 46F;
            float rowHeight = side * (float)Math.Sqrt(3) / 2;
            int rows = (int)(area.Height / rowHeight) + 3;
            int cols = (int)(area.Width / side) + 4;

            // Üçgen ızgaranın köşesi; tek satırlar yarım kenar kayık
            Func<int, int, PointF> corner = (row, col) =>
                new PointF((col - 1 + (row & 1) * 0.5F) * side, (row - 1) * rowHeight);

            var oldClip = g.Clip;
            g.SetClip(area);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var seam = new Pen(Color.FromArgb(222, 225, 229)))
            {
                for (int row = 0; row < rows; row++)
                {
                    int shift = row & 1;
                    for (int col = 0; col < cols; col++)
                    {
                        DrawFacet(g, seam, Noise(row, col, 1),
                            corner(row, col), corner(row, col + 1), corner(row + 1, col + shift));
                        DrawFacet(g, seam, Noise(row, col, 2),
                            corner(row, col + 1), corner(row + 1, col + shift), corner(row + 1, col + shift + 1));
                    }
                }
            }

            using (var bronze = new Pen(Color.FromArgb(176, 116, 58), 4F))
            using (var shine = new Pen(Color.FromArgb(214, 164, 110), 1.2F))
            {
                bronze.StartCap = bronze.EndCap = LineCap.Round;

                for (int row = 0; row < rows; row++)
                {
                    for (int col = 0; col < cols; col++)
                    {
                        // Altıgen merkezleri: her üç köşeden biri, satır satır kayarak
                        int axial = col - row / 2;
                        if ((((axial - row) % 3) + 3) % 3 != 0) continue;

                        var center = corner(row, col);
                        for (int i = 0; i < 6; i++)
                        {
                            var p = HexCorner(center, side, i);
                            var q = HexCorner(center, side, i + 1);

                            // Ortak kenar iki altıgende de aynı sonucu versin diye orta noktadan hesapla
                            int mx = (int)Math.Round((p.X + q.X) * 2 / side);
                            int my = (int)Math.Round((p.Y + q.Y) * 2 / rowHeight);
                            if (Noise(mx, my, 3) < 0.34) continue;

                            g.DrawLine(bronze, p, q);
                            g.DrawLine(shine, p.X - 0.8F, p.Y - 0.8F, q.X - 0.8F, q.Y - 0.8F);
                        }
                    }
                }
            }

            g.SmoothingMode = SmoothingMode.Default;
            g.Clip = oldClip;
        }

        private static void DrawFacet(Graphics g, Pen seam, double noise, params PointF[] points)
        {
            int shade = 234 + (int)(noise * 20);
            using (var brush = new SolidBrush(Color.FromArgb(shade, shade + 1, Math.Min(255, shade + 2))))
            {
                g.FillPolygon(brush, points);
            }
            g.DrawPolygon(seam, points);
        }

        private static PointF HexCorner(PointF center, float side, int index)
        {
            double angle = Math.PI / 3 * index;
            return new PointF(center.X + side * (float)Math.Cos(angle), center.Y + side * (float)Math.Sin(angle));
        }

        /// <summary>Her çizimde aynı kalan 0-1 arası değer; desen pencere yenilenince değişmez.</summary>
        private static double Noise(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1442695041);
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xFFFF) / 65535.0;
            }
        }
    }
}
