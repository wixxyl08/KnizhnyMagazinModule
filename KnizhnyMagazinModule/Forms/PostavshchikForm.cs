using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using KnizhnyMagazinModule.DataAccess;

namespace KnizhnyMagazinModule
{
    public class PostavshchikForm : Form
    {
        private int _id = 0;
        private TextBox txtNazvanie, txtContact, txtTelefon, txtAdres;
        private Label lblError;

        public PostavshchikForm(int id = 0)
        {
            _id = id;
            BuildUi();
            if (_id > 0) LoadPostavshchik();
        }

        private void BuildUi()
        {
            Theme.ApplyForm(this);
            Text = _id > 0 ? "Редактирование поставщика" : "Добавление поставщика";
            Size = new Size(500, 320);
            MinimumSize = new Size(400, 280);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;

            int y = 15, lx = 15, lx2 = 130, fw = 340, h = 30;

            AddLabel("Название:", lx, y);
            txtNazvanie = new TextBox { Left = lx2, Top = y, Width = fw, Height = 28 };
            Theme.ApplyTextBox(txtNazvanie);
            Controls.Add(txtNazvanie); y += h + 8;

            AddLabel("Контактное лицо:", lx, y);
            txtContact = new TextBox { Left = lx2, Top = y, Width = fw, Height = 28 };
            Theme.ApplyTextBox(txtContact);
            Controls.Add(txtContact); y += h + 8;

            AddLabel("Телефон:", lx, y);
            txtTelefon = new TextBox { Left = lx2, Top = y, Width = fw, Height = 28 };
            Theme.ApplyTextBox(txtTelefon);
            Controls.Add(txtTelefon); y += h + 8;

            AddLabel("Адрес:", lx, y);
            txtAdres = new TextBox { Left = lx2, Top = y, Width = fw, Height = 28 };
            Theme.ApplyTextBox(txtAdres);
            Controls.Add(txtAdres); y += h + 15;

            lblError = new Label { Left = lx, Top = y, Width = 460, ForeColor = Color.Red };
            Controls.Add(lblError); y += 30;

            var btnSave = new Button { Text = "Сохранить", Left = lx2, Top = y, Width = 120, Height = 32 };
            Theme.ApplyActionButton(btnSave);
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Отмена", Left = lx2 + 130, Top = y, Width = 100, Height = 32 };
            Theme.ApplySecondaryButton(btnCancel);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
        }

        private void AddLabel(string text, int x, int y)
        {
            var lbl = new Label { Text = text, Left = x, Top = y + 5, Width = 110 };
            Theme.ApplyLabel(lbl);
            Controls.Add(lbl);
        }

        private void LoadPostavshchik()
        {
            var dt = Base.ExecuteQuery("SELECT * FROM postavshchik WHERE id_postavshchika = @id;",
                new Microsoft.Data.Sqlite.SqliteParameter("@id", _id));
            if (dt.Rows.Count == 0) return;
            var r = dt.Rows[0];
            txtNazvanie.Text = r["nazvanie"].ToString();
            txtContact.Text = r["contact_lico"]?.ToString() ?? "";
            txtTelefon.Text = r["telefon"]?.ToString() ?? "";
            txtAdres.Text = r["adres"]?.ToString() ?? "";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtNazvanie.Text)) { lblError.Text = "Введите название"; return; }

            if (_id == 0)
            {
                Base.ExecuteNonQuery(
                    "INSERT INTO postavshchik (nazvanie, contact_lico, telefon, adres) VALUES (@n,@c,@t,@a);",
                    new Microsoft.Data.Sqlite.SqliteParameter("@n", txtNazvanie.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@c", txtContact.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@t", txtTelefon.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@a", txtAdres.Text.Trim()));
            }
            else
            {
                Base.ExecuteNonQuery(
                    "UPDATE postavshchik SET nazvanie=@n, contact_lico=@c, telefon=@t, adres=@a WHERE id_postavshchika=@id;",
                    new Microsoft.Data.Sqlite.SqliteParameter("@n", txtNazvanie.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@c", txtContact.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@t", txtTelefon.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@a", txtAdres.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@id", _id));
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}