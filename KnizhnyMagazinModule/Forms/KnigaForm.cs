using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using KnizhnyMagazinModule.DataAccess;

namespace KnizhnyMagazinModule
{
    public class KnigaForm : Form
    {
        private int _idKnigi = 0;
        private TextBox txtNazvanie, txtAvtory, txtGod, txtIzdatelstvo, txtMesto, txtStranic, txtTsena;
        private ComboBox cmbZhanr;
        private Label lblError;
        private PictureBox picCover;
        private string _coverPath = "";

        public KnigaForm(int idKnigi = 0)
        {
            _idKnigi = idKnigi;
            BuildUi();
            LoadZhanry();
            if (_idKnigi > 0) LoadKniga();
        }

        private void BuildUi()
        {
            Theme.ApplyForm(this);
            Text = _idKnigi > 0 ? "Редактирование книги" : "Добавление книги";
            Size = new Size(720, 480);
            MinimumSize = new Size(620, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var mainTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(12, 12, 12, 12)
            };
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var leftPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 260));
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            leftPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            picCover = new PictureBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };
            leftPanel.Controls.Add(picCover, 0, 0);

            var btnCover = new Button { Text = "📷 Выбрать обложку", Dock = DockStyle.Fill };
            Theme.ApplySecondaryButton(btnCover);
            btnCover.Click += BtnCover_Click;
            leftPanel.Controls.Add(btnCover, 0, 1);

            var btnClearCover = new Button { Text = "Удалить обложку", Dock = DockStyle.Fill };
            Theme.ApplySecondaryButton(btnClearCover);
            btnClearCover.Click += (s, e) => { _coverPath = ""; picCover.Image = null; };
            leftPanel.Controls.Add(btnClearCover, 0, 2);

            mainTable.Controls.Add(leftPanel, 0, 0);

            var rightPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 10,
                Padding = new Padding(10, 0, 0, 0)
            };
            rightPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            rightPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 10; i++)
                rightPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));

            cmbZhanr = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            Theme.ApplyComboBox(cmbZhanr);
            AddField(rightPanel, "Жанр:", 0, cmbZhanr);

            txtNazvanie = new TextBox { Height = 30 };
            Theme.ApplyTextBox(txtNazvanie);
            AddField(rightPanel, "Название:", 1, txtNazvanie);

            txtAvtory = new TextBox { Height = 30 };
            Theme.ApplyTextBox(txtAvtory);
            AddField(rightPanel, "Автор(ы):", 2, txtAvtory);

            txtGod = new TextBox { Height = 30, Width = 120 };
            Theme.ApplyTextBox(txtGod);
            AddField(rightPanel, "Год издания:", 3, txtGod);

            txtIzdatelstvo = new TextBox { Height = 30 };
            Theme.ApplyTextBox(txtIzdatelstvo);
            AddField(rightPanel, "Издательство:", 4, txtIzdatelstvo);

            txtMesto = new TextBox { Height = 30 };
            Theme.ApplyTextBox(txtMesto);
            AddField(rightPanel, "Место издания:", 5, txtMesto);

            txtStranic = new TextBox { Height = 30, Width = 120 };
            Theme.ApplyTextBox(txtStranic);
            AddField(rightPanel, "Кол-во страниц:", 6, txtStranic);

            txtTsena = new TextBox { Height = 30, Width = 120 };
            Theme.ApplyTextBox(txtTsena);
            AddField(rightPanel, "Цена:", 7, txtTsena);

            rightPanel.Controls.Add(new Label(), 0, 8);
            lblError = new Label { ForeColor = Color.Red, Dock = DockStyle.Fill };
            rightPanel.Controls.Add(lblError, 1, 8);

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            var btnSave = new Button { Text = "Сохранить", Width = 130, Height = 34, Margin = new Padding(0, 4, 10, 0) };
            Theme.ApplyActionButton(btnSave);
            btnSave.Click += BtnSave_Click;
            btnPanel.Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Отмена", Width = 110, Height = 34 };
            Theme.ApplySecondaryButton(btnCancel);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnPanel.Controls.Add(btnCancel);

            rightPanel.Controls.Add(new Label(), 0, 9);
            rightPanel.Controls.Add(btnPanel, 1, 9);

            mainTable.Controls.Add(rightPanel, 1, 0);
            Controls.Add(mainTable);
        }

        private void AddField(TableLayoutPanel parent, string labelText, int row, Control control)
        {
            var lbl = new Label { Text = labelText, Dock = DockStyle.Fill };
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            Theme.ApplyLabel(lbl);
            parent.Controls.Add(lbl, 0, row);
            parent.Controls.Add(control, 1, row);
        }

        private void LoadZhanry()
        {
            var dt = Base.ExecuteQuery("SELECT id_zhanra, nazvanie FROM zhanr ORDER BY nazvanie;");
            cmbZhanr.DataSource = dt;
            cmbZhanr.DisplayMember = "nazvanie";
            cmbZhanr.ValueMember = "id_zhanra";
        }

        private void LoadKniga()
        {
            var dt = Base.ExecuteQuery("SELECT * FROM kniga WHERE id_knigi = @id;",
                new Microsoft.Data.Sqlite.SqliteParameter("@id", _idKnigi));
            if (dt.Rows.Count == 0) return;
            var r = dt.Rows[0];
            cmbZhanr.SelectedValue = r["id_zhanra"];
            txtNazvanie.Text = r["nazvanie"].ToString();
            txtAvtory.Text = r["avtory"].ToString();
            txtGod.Text = r["god_izdaniya"].ToString();
            txtIzdatelstvo.Text = r["izdatelstvo"].ToString();
            txtMesto.Text = r["mesto_izdaniya"].ToString();
            txtStranic.Text = r["kolichestvo_stranic"].ToString();
            txtTsena.Text = r["tsena"].ToString();
            _coverPath = r["oblozhka"] == DBNull.Value ? "" : r["oblozhka"].ToString();
            ShowCover();
        }

        private void ShowCover()
        {
            picCover.Image = null;
            if (string.IsNullOrEmpty(_coverPath)) return;
            string full = Path.Combine(AppContext.BaseDirectory, _coverPath);
            if (!File.Exists(full)) return;
            try
            {
                using var fs = new FileStream(full, FileMode.Open, FileAccess.Read);
                picCover.Image = Image.FromStream(fs);
            }
            catch { }
        }

        private void BtnCover_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Выберите файл обложки",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp|Все файлы|*.*"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            try
            {
                _coverPath = Base.SaveCoverToProject(ofd.FileName);
                ShowCover();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить обложку: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            if (string.IsNullOrWhiteSpace(txtNazvanie.Text)) { lblError.Text = "Введите название"; return; }
            if (string.IsNullOrWhiteSpace(txtAvtory.Text)) { lblError.Text = "Введите авторов"; return; }
            if (!int.TryParse(txtGod.Text, out int god) || god < 1000 || god > 2100) { lblError.Text = "Некорректный год"; return; }
            if (string.IsNullOrWhiteSpace(txtIzdatelstvo.Text)) { lblError.Text = "Введите издательство"; return; }
            if (!int.TryParse(txtStranic.Text, out int str) || str <= 0) { lblError.Text = "Некорректное кол-во страниц"; return; }
            if (!decimal.TryParse(txtTsena.Text, out decimal tsena) || tsena < 0) { lblError.Text = "Некорректная цена"; return; }
            if (cmbZhanr.SelectedValue == null) { lblError.Text = "Выберите жанр"; return; }

            int idZhanra = Convert.ToInt32(cmbZhanr.SelectedValue);

            if (_idKnigi == 0)
            {
                Base.ExecuteNonQuery(
                    "INSERT INTO kniga (id_zhanra, nazvanie, avtory, god_izdaniya, izdatelstvo, mesto_izdaniya, kolichestvo_stranic, tsena, oblozhka) VALUES (@z,@n,@a,@g,@i,@m,@s,@t,@ob);",
                    new Microsoft.Data.Sqlite.SqliteParameter("@z", idZhanra),
                    new Microsoft.Data.Sqlite.SqliteParameter("@n", txtNazvanie.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@a", txtAvtory.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@g", god),
                    new Microsoft.Data.Sqlite.SqliteParameter("@i", txtIzdatelstvo.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@m", txtMesto.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@s", str),
                    new Microsoft.Data.Sqlite.SqliteParameter("@t", tsena),
                    new Microsoft.Data.Sqlite.SqliteParameter("@ob", (object)_coverPath ?? DBNull.Value));
            }
            else
            {
                Base.ExecuteNonQuery(
                    "UPDATE kniga SET id_zhanra=@z, nazvanie=@n, avtory=@a, god_izdaniya=@g, izdatelstvo=@i, mesto_izdaniya=@m, kolichestvo_stranic=@s, tsena=@t, oblozhka=@ob WHERE id_knigi=@id;",
                    new Microsoft.Data.Sqlite.SqliteParameter("@z", idZhanra),
                    new Microsoft.Data.Sqlite.SqliteParameter("@n", txtNazvanie.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@a", txtAvtory.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@g", god),
                    new Microsoft.Data.Sqlite.SqliteParameter("@i", txtIzdatelstvo.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@m", txtMesto.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@s", str),
                    new Microsoft.Data.Sqlite.SqliteParameter("@t", tsena),
                    new Microsoft.Data.Sqlite.SqliteParameter("@ob", (object)_coverPath ?? DBNull.Value),
                    new Microsoft.Data.Sqlite.SqliteParameter("@id", _idKnigi));
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}