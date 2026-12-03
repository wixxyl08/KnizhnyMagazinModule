using System.Drawing;
using System.Windows.Forms;

namespace KnizhnyMagazinModule
{
    public static class Theme
    {
        public static readonly Color Accent = Color.FromArgb(93, 100, 51);
        public static readonly Color AccentHover = Color.FromArgb(110, 120, 60);
        public static readonly Color Secondary = Color.FromArgb(96, 105, 67);
        public static readonly Color Bg = Color.FromArgb(245, 245, 240);
        public static readonly Color PanelBg = Color.White;
        public static readonly Color Text = Color.FromArgb(51, 51, 51);
        public static readonly Color GridHeader = Color.FromArgb(96, 105, 67);
        public static readonly Color GridAltRow = Color.FromArgb(240, 242, 235);
        public static readonly Font BaseFont = new Font("Segoe UI", 10F);
        public static readonly Font TitleFont = new Font("Segoe UI", 11F, FontStyle.Bold);

        public static void ApplyForm(Form form)
        {
            form.BackColor = Bg;
            form.Font = BaseFont;
            form.ForeColor = Text;
        }

        public static void ApplyActionButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Accent;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.MouseOverBackColor = AccentHover;
        }

        public static void ApplySecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
            btn.BackColor = Color.White;
            btn.ForeColor = Text;
            btn.Font = new Font("Segoe UI", 10F);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 230, 230);
        }

        public static void ApplyGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = PanelBg;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(230, 230, 230);
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 32;
            dgv.Font = new Font("Segoe UI", 10F);
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 40;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 210, 180);
            dgv.DefaultCellStyle.SelectionForeColor = Text;
        }

        public static void ApplyTextBox(TextBox tb)
        {
            tb.Font = new Font("Segoe UI", 10F);
            tb.ForeColor = Text;
            tb.BackColor = Color.White;
            tb.BorderStyle = BorderStyle.FixedSingle;
        }

        public static void ApplyComboBox(ComboBox cb)
        {
            cb.Font = new Font("Segoe UI", 10F);
            cb.FlatStyle = FlatStyle.Flat;
            cb.BackColor = Color.White;
        }

        public static void ApplyLabel(Label lbl)
        {
            lbl.Font = new Font("Segoe UI", 10F);
            lbl.ForeColor = Text;
            lbl.BackColor = Color.Transparent;
        }
    }
}