using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalApp.UI
{
    /// <summary>Salt okunur, satır seçmeli liste tablosu.</summary>
    public class AppGrid : DataGridView
    {
        private string _emptyText = "";

        public AppGrid()
        {
            DoubleBuffered = true;
            ReadOnly = true;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            MultiSelect = false;
            RowHeadersVisible = false;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            BackgroundColor = Theme.Surface;
            BorderStyle = BorderStyle.None;
            GridColor = Theme.Line;
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            EnableHeadersVisualStyles = false;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ColumnHeadersHeight = 42;
            RowTemplate.Height = 40;

            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Theme.GridHeader,
                ForeColor = Theme.Muted,
                SelectionBackColor = Theme.GridHeader,
                SelectionForeColor = Theme.Muted,
                Font = Theme.BodyStrong,
                Padding = new Padding(8, 0, 10, 0)
            };
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Theme.Surface,
                ForeColor = Theme.Ink,
                SelectionBackColor = Theme.BronzeTint,
                SelectionForeColor = Theme.Ink,
                Font = Theme.Body,
                Padding = new Padding(10, 0, 10, 0)
            };
        }

        /// <summary>Tabloda satır yokken gösterilen yazı.</summary>
        [DefaultValue("")]
        public string EmptyText
        {
            get { return _emptyText; }
            set { _emptyText = value ?? ""; Invalidate(); }
        }

        /// <summary>Veri bağlandıktan sonra sütun başlığını ve gerekirse biçimini ayarlar.</summary>
        public void SetColumn(string name, string header, string format = null, bool alignRight = false)
        {
            var column = Columns[name];
            column.HeaderText = header;
            if (format != null) column.DefaultCellStyle.Format = format;
            if (alignRight)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        protected override void OnColumnAdded(DataGridViewColumnEventArgs e)
        {
            // Bağlanan listeler sıralanamıyor; kapatınca sağa yaslı başlık da hizalı durur
            e.Column.SortMode = DataGridViewColumnSortMode.NotSortable;
            base.OnColumnAdded(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (RowCount > 0 || _emptyText.Length == 0) return;

            TextRenderer.DrawText(e.Graphics, _emptyText, Theme.Body,
                new Rectangle(0, ColumnHeadersHeight, Width, Height - ColumnHeadersHeight), Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }
    }
}
