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
            Size = new Size(640, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            // --- Левый блок: обложка ---
            picCover = new PictureBox
            {
                Left = 15,
                Top = 15,
                Width = 170,
                Height = 240,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };
            Controls.Add(picCover);

            var btnCover = new Button { Text = "📷 Выбрать обложку", Left = 15, Top = 262, Width = 170, Height = 30 };
            Theme.ApplySecondaryButton(btnCover);
            btnCover.Click += BtnCover_Click;
            Controls.Add(btnCover);

            var btnClearCover = new Button { Text = "Удалить обложку", Left = 15, Top = 298, Width = 170, Height = 28 };
            Theme.ApplySecondaryButton(btnClearCover);
            btnClearCover.Click += (s, e) => { _coverPath = ""; picCover.Image = null; };
            Controls.Add(btnClearCover);

            // --- Правый блок: поля ---
            int y = 15, lx = 205, fx = 340, fw = 270, h = 30;

            AddLabel("Жанр:", lx, y);
            cmbZhanr = new ComboBox { Left = fx, Top = y, Width = fw, DropDownStyle = ComboBoxStyle.DropDownList };
            Theme.ApplyComboBox(cmbZhanr);
            Controls.Add(cmbZhanr); y += h + 6;

            AddLabel("Название:", lx, y);
            txtNazvanie = new TextBox { Left = fx, Top = y, Width = fw };
            Theme.ApplyTextBox(txtNazvanie);
            Controls.Add(txtNazvanie); y += h + 6;

            AddLabel("Автор(ы):", lx, y);
            txtAvtory = new TextBox { Left = fx, Top = y, Width = fw };
            Theme.ApplyTextBox(txtAvtory);
            Controls.Add(txtAvtory); y += h + 6;

            AddLabel("Год издания:", lx, y);
            txtGod = new TextBox { Left = fx, Top = y, Width = 100 };
            Theme.ApplyTextBox(txtGod);
            Controls.Add(txtGod); y += h + 6;

            AddLabel("Издательство:", lx, y);
            txtIzdatelstvo = new TextBox { Left = fx, Top = y, Width = fw };
            Theme.ApplyTextBox(txtIzdatelstvo);
            Controls.Add(txtIzdatelstvo); y += h + 6;

            AddLabel("Место издания:", lx, y);
            txtMesto = new TextBox { Left = fx, Top = y, Width = fw };
            Theme.ApplyTextBox(txtMesto);
            Controls.Add(txtMesto); y += h + 6;

            AddLabel("Кол-во страниц:", lx, y);
            txtStranic = new TextBox { Left = fx, Top = y, Width = 100 };
            Theme.ApplyTextBox(txtStranic);
            Controls.Add(txtStranic); y += h + 6;

            AddLabel("Цена:", lx, y);
            txtTsena = new TextBox { Left = fx, Top = y, Width = 100 };
            Theme.ApplyTextBox(txtTsena);
            Controls.Add(txtTsena); y += h + 12;

            lblError = new Label { Left = 205, Top = y, Width = 400, ForeColor = Color.Red };
            Controls.Add(lblError); y += 32;

            var btnSave = new Button { Text = "Сохранить", Left = 340, Top = y, Width = 110, Height = 32 };
            Theme.ApplyActionButton(btnSave);
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Отмена", Left = 460, Top = y, Width = 110, Height = 32 };
            Theme.ApplySecondaryButton(btnCancel);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
        }

        private void AddLabel(string text, int x, int y)
        {
            var lbl = new Label { Text = text, Left = x, Top = y + 5, Width = 130 };
            Theme.ApplyLabel(lbl);
            Controls.Add(lbl);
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
                    @"INSERT INTO kniga (id_zhanra, nazvanie, avtory, god_izdaniya, izdatelstvo, mesto_izdaniya, kolichestvo_stranic, tsena, oblozhka)
                      VALUES (@z, @n, @a, @g, @i, @m, @s, @t, @ob);",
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
                    @"UPDATE kniga SET id_zhanra=@z, nazvanie=@n, avtory=@a, god_izdaniya=@g,
                      izdatelstvo=@i, mesto_izdaniya=@m, kolichestvo_stranic=@s, tsena=@t, oblozhka=@ob
                      WHERE id_knigi=@id;",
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