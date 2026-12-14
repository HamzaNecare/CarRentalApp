using System.Drawing;
using System.Windows.Forms;

namespace CarRentalApp.UI
{
    /// <summary>Seçili sekmesi bronz çizgiyle gösterilen düz sekme kontrolü.</summary>
    public class AppTabs : TabControl
    {
        public AppTabs()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(140, 42);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Theme.Surface);

            for (int i = 0; i < TabCount; i++)
            {
                var r = GetTabRect(i);
                bool selected = i == SelectedIndex;

                TextRenderer.DrawText(e.Graphics, TabPages[i].Text, Theme.BodyStrong, r,
                    selected ? Theme.Ink : Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                if (selected)
                {
                    using (var brush = new SolidBrush(Theme.Bronze))
                    {
                        e.Graphics.FillRectangle(brush, r.Left, r.Bottom - 3, r.Width, 3);
                    }
                    if (Focused && ShowFocusCues)
                    {
                        ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(r, -6, -8));
                    }
                }
            }
        }
    }
}
