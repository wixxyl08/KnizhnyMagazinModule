using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using KnizhnyMagazinModule.DataAccess;

namespace KnizhnyMagazinModule
{
    public class LoginForm : Form
    {
        public string Login { get; private set; }
        public string Rol { get; private set; }
        public string Fio { get; private set; }

        private Panel panelAdmin;
        private TextBox txtLogin, txtParol;
        private Label lblError;

        public LoginForm()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            Theme.ApplyForm(this);
            Text = "Книжный магазин — Вход";
            Size = new Size(450, 320);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var lblTitle = new Label { Text = "Добро пожаловать в книжный магазин!", Left = 20, Top = 15, Width = 400, Font = Theme.TitleFont };
            Theme.ApplyLabel(lblTitle);
            Controls.Add(lblTitle);

            var lblSub = new Label { Text = "Выберите способ входа:", Left = 20, Top = 45, Width = 400 };
            Theme.ApplyLabel(lblSub);
            Controls.Add(lblSub);

            var btnGuest = new Button { Text = "Я покупатель", Left = 20, Top = 75, Width = 400, Height = 45 };
            Theme.ApplyActionButton(btnGuest);
            btnGuest.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGuest.Click += BtnGuest_Click;
            Controls.Add(btnGuest);

            var lblOr = new Label { Text = "— или —", Left = 20, Top = 130, Width = 400, TextAlign = ContentAlignment.MiddleCenter };
            Theme.ApplyLabel(lblOr);
            Controls.Add(lblOr);

            var btnAdmin = new Button { Text = "Я сотрудник магазина", Left = 20, Top = 155, Width = 400, Height = 45 };
            Theme.ApplySecondaryButton(btnAdmin);
            btnAdmin.Font = new Font("Segoe UI", 11F);
            btnAdmin.Click += BtnAdmin_Click;
            Controls.Add(btnAdmin);

            // Панель ввода — увеличена высота, добавлены отступы
            panelAdmin = new Panel { Left = 20, Top = 215, Width = 400, Height = 110, Visible = false };
            Controls.Add(panelAdmin);

            var lblL = new Label { Text = "Логин:", Left = 0, Top = 5, Width = 70 };
            Theme.ApplyLabel(lblL); panelAdmin.Controls.Add(lblL);
            txtLogin = new TextBox { Left = 80, Top = 3, Width = 300, Height = 28 };
            Theme.ApplyTextBox(txtLogin); panelAdmin.Controls.Add(txtLogin);

            var lblP = new Label { Text = "Пароль:", Left = 0, Top = 38, Width = 70 };
            Theme.ApplyLabel(lblP); panelAdmin.Controls.Add(lblP);
            txtParol = new TextBox { Left = 80, Top = 36, Width = 300, Height = 28, UseSystemPasswordChar = true };
            Theme.ApplyTextBox(txtParol); panelAdmin.Controls.Add(txtParol);

            // Кнопки сдвинуты вниз, между ними зазор 20 пикселей
            var btnOk = new Button { Text = "Войти", Left = 80, Top = 75, Width = 130, Height = 30 };
            Theme.ApplyActionButton(btnOk);
            btnOk.Click += BtnOk_Click;
            panelAdmin.Controls.Add(btnOk);

            var btnCancel = new Button { Text = "Отмена", Left = 220, Top = 75, Width = 130, Height = 30 };
            Theme.ApplySecondaryButton(btnCancel);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            panelAdmin.Controls.Add(btnCancel);

            lblError = new Label { Left = 20, Top = 335, Width = 400, ForeColor = Color.Red, Visible = false };
            Controls.Add(lblError);

            AcceptButton = btnOk;
        }

        private void BtnGuest_Click(object sender, EventArgs e)
        {
            Login = "guest";
            Rol = "polzovatel";
            Fio = "Покупатель";
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            panelAdmin.Visible = true;
            lblError.Visible = false;
            this.Height = 380;
            txtLogin.Focus();
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            if (string.IsNullOrWhiteSpace(txtLogin.Text)) { ShowError("Введите логин"); return; }
            if (string.IsNullOrWhiteSpace(txtParol.Text)) { ShowError("Введите пароль"); return; }

            var dt = Base.ExecuteQuery(
                "SELECT id_polzovatelya, fio, rol FROM polzovatel WHERE login=@l AND parol=@p;",
                new Microsoft.Data.Sqlite.SqliteParameter("@l", txtLogin.Text.Trim()),
                new Microsoft.Data.Sqlite.SqliteParameter("@p", txtParol.Text));

            if (dt.Rows.Count == 0)
            {
                ShowError("Неверный логин или пароль");
                return;
            }

            Login = txtLogin.Text.Trim();
            Fio = dt.Rows[0]["fio"].ToString();
            Rol = dt.Rows[0]["rol"].ToString();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.Visible = true;
        }
    }
}