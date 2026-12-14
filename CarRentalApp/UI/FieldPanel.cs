using System;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalApp.UI
{
    /// <summary>İçindeki metin kutusunu çerçeveler; kutu seçiliyken çerçeve bronz olur.</summary>
    public class FieldPanel : Panel
    {
        private const int SidePadding = 12;

        public FieldPanel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Surface;
            Cursor = Cursors.IBeam;
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            e.Control.Enter += (s, a) => Invalidate();
            e.Control.Leave += (s, a) => Invalidate();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (Controls.Count == 0) return;

            var child = Controls[0];
            // Sayı kutusu yazıyı üstten başlatır; kutuya değil yazı yüksekliğine göre ortala
            child.SetBounds(SidePadding, (Height - child.Font.Height) / 2,
                Width - 2 * SidePadding, 0, BoundsSpecified.Location | BoundsSpecified.Width);
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (Controls.Count > 0) Controls[0].Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            bool focused = ContainsFocus;
            using (var pen = new Pen(focused ? Theme.Bronze : Theme.Line, focused ? 2 : 1))
            {
                int inset = focused ? 1 : 0;
                e.Graphics.DrawRectangle(pen, inset, inset, Width - 1 - inset, Height - 1 - inset);
            }
        }
    }
}
