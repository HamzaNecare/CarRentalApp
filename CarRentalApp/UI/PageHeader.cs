using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalApp.UI
{
    /// <summary>Pencerelerin üstündeki koyu başlık alanı.</summary>
    public class PageHeader : Panel
    {
        private string _title = "";
        private string _subtitle = "";

        public PageHeader()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Ink;
            Dock = DockStyle.Top;
            Height = 92;
        }

        [DefaultValue("")]
        public string Title
        {
            get { return _title; }
            set { _title = value ?? ""; Invalidate(); }
        }

        [DefaultValue("")]
        public string Subtitle
        {
            get { return _subtitle; }
            set { _subtitle = value ?? ""; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            const int left = 24;
            const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                                          TextFormatFlags.EndEllipsis;

            // Sağdaki düğmenin altına yazı girmesin
            int right = Width - left;
            foreach (Control c in Controls)
            {
                if (c.Visible) right = System.Math.Min(right, c.Left - 16);
            }

            int titleHeight = Theme.Title.Height;
            int top = (Height - titleHeight - 4 - Theme.Body.Height) / 2;

            TextRenderer.DrawText(e.Graphics, _title, Theme.Title,
                new Rectangle(left, top, right - left, titleHeight), Color.White, flags);
            TextRenderer.DrawText(e.Graphics, _subtitle, Theme.Body,
                new Rectangle(left + 1, top + titleHeight + 4, right - left, Theme.Body.Height),
                Theme.OnInkMuted, flags);
        }
    }
}
