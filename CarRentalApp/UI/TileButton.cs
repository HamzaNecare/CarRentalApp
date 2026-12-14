using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalApp.UI
{
    /// <summary>Ana menüdeki simge, başlık ve açıklamadan oluşan büyük düğme.</summary>
    public class TileButton : Button
    {
        private bool _hover;
        private string _description = "";
        private string _glyph = "";

        public TileButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            Font = Theme.TileTitle;
        }

        [DefaultValue("")]
        public string Description
        {
            get { return _description; }
            set { _description = value ?? ""; Invalidate(); }
        }

        /// <summary>Segoe MDL2 Assets yazı tipindeki simge karakteri.</summary>
        [DefaultValue("")]
        public string Glyph
        {
            get { return _glyph; }
            set { _glyph = value ?? ""; Invalidate(); }
        }

        protected override void OnMouseEnter(System.EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(System.EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            bool active = _hover || (Focused && ShowFocusCues);

            g.Clear(Theme.Surface);
            using (var pen = new Pen(active ? Theme.Bronze : Theme.Line, active ? 2 : 1))
            {
                int inset = active ? 1 : 0;
                g.DrawRectangle(pen, inset, inset, Width - 1 - inset, Height - 1 - inset);
            }

            const int pad = 24;
            const int textLeft = pad + 52;
            const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

            TextRenderer.DrawText(g, _glyph, Theme.Glyph, new Point(pad, pad + 1), Theme.Bronze, flags);
            TextRenderer.DrawText(g, Text, Font, new Point(textLeft, pad), Theme.Ink, flags);

            int top = pad + Font.Height + 6;
            TextRenderer.DrawText(g, _description, Theme.Body,
                new Rectangle(textLeft, top, Width - textLeft - pad, Height - top - 8),
                Theme.Muted, flags | TextFormatFlags.WordBreak);
        }
    }
}
