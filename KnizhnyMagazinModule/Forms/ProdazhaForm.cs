using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using KnizhnyMagazinModule.DataAccess;

namespace KnizhnyMagazinModule
{
    public class ProdazhaForm : Form
    {
        private DateTimePicker dtpData;
        private TextBox txtNomer;
        private DataGridView dgvPozicii;
        private DataTable dtPozicii;
        private Label lblError, lblItog;

        public ProdazhaForm()
        {
            BuildUi();
            InitPozicii();
        }

        private void BuildUi()
        {
            Theme.ApplyForm(this);
            Text = "Новая продажа";
            Size = new Size(750, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;

            int y = 15, lx = 15;

            var lblData = new Label { Text = "Дата продажи:", Left = lx, Top = y + 4 };
            Theme.ApplyLabel(lblData); Controls.Add(lblData);
            dtpData = new DateTimePicker { Left = 160, Top = y, Width = 150, Format = DateTimePickerFormat.Short };
            Controls.Add(dtpData);

            var lblNomer = new Label { Text = "Номер чека:", Left = lx + 330, Top = y + 4 };
            Theme.ApplyLabel(lblNomer); Controls.Add(lblNomer);
            txtNomer = new TextBox { Left = lx + 440, Top = y, Width = 200 };
            Theme.ApplyTextBox(txtNomer); Controls.Add(txtNomer);
            y += 40;

            dgvPozicii = new DataGridView
            {
                Left = lx,
                Top = y,
                Width = 700,
                Height = 280,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            Theme.ApplyGrid(dgvPozicii);
            dgvPozicii.CellEndEdit += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                if (dgvPozicii.Columns[e.ColumnIndex].Name == "Количество")
                {
                    var row = dtPozicii.Rows[e.RowIndex];
                    if (!int.TryParse(row["Количество"].ToString(), out int kol) || kol <= 0) { row["Количество"] = 1; kol = 1; }
                    row["Сумма"] = Convert.ToDecimal(row["Цена"]) * kol;
                    UpdateItog();
                }
            };
            Controls.Add(dgvPozicii);
            y += 290;

            var btnAdd = new Button { Text = "Добавить книгу", Left = lx, Top = y, Width = 140 };
            Theme.ApplyActionButton(btnAdd);
            btnAdd.Click += BtnAdd_Click;
            Controls.Add(btnAdd);

            var btnDel = new Button { Text = "Удалить позицию", Left = lx + 150, Top = y, Width = 140 };
            Theme.ApplySecondaryButton(btnDel);
            btnDel.Click += (s, e) => { if (dgvPozicii.CurrentRow != null) dtPozicii.Rows.RemoveAt(dgvPozicii.CurrentRow.Index); UpdateItog(); };
            Controls.Add(btnDel);

            lblItog = new Label { Text = "Итого: 0 руб.", Left = lx + 310, Top = y + 4, Width = 160, Font = Theme.TitleFont };
            Theme.ApplyLabel(lblItog);
            Controls.Add(lblItog);
            y += 40;

            lblError = new Label { Left = lx, Top = y, Width = 600, ForeColor = Color.Red };
            Controls.Add(lblError);

            var btnSave = new Button { Text = "Оформить продажу", Left = 450, Top = y, Width = 140 };
            Theme.ApplyActionButton(btnSave);
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Отмена", Left = 600, Top = y, Width = 100 };
            Theme.ApplySecondaryButton(btnCancel);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
        }

        private void InitPozicii()
        {
            dtPozicii = new DataTable();
            dtPozicii.Columns.Add("IdКниги", typeof(int));
            dtPozicii.Columns.Add("Название");
            dtPozicii.Columns.Add("Цена", typeof(decimal));
            dtPozicii.Columns.Add("Количество", typeof(int));
            dtPozicii.Columns.Add("Сумма", typeof(decimal));
            dgvPozicii.DataSource = dtPozicii;
            dgvPozicii.Columns["IdКниги"].Visible = false;
            dgvPozicii.Columns["Цена"].ReadOnly = true;
            dgvPozicii.Columns["Сумма"].ReadOnly = true;
        }

        private void UpdateItog()
        {
            decimal itog = 0;
            foreach (DataRow r in dtPozicii.Rows) itog += Convert.ToDecimal(r["Сумма"]);
            lblItog.Text = $"Итого: {itog} руб.";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using var f = new SelectKnigaForm();
            if (f.ShowDialog() != DialogResult.OK) return;

            var dtOst = Base.ExecuteQuery("SELECT ostatok FROM ostatki WHERE id_knigi=@id;",
                new Microsoft.Data.Sqlite.SqliteParameter("@id", f.SelectedId));
            int ost = dtOst.Rows.Count > 0 ? Convert.ToInt32(dtOst.Rows[0]["ostatok"]) : 0;
            int vDoc = 0;
            foreach (DataRow r in dtPozicii.Rows)
                if (Convert.ToInt32(r["IdКниги"]) == f.SelectedId) vDoc += Convert.ToInt32(r["Количество"]);
            if (vDoc >= ost)
            {
                MessageBox.Show($"Недостаточно на складе. Остаток: {ost} экз.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dtK = Base.ExecuteQuery("SELECT nazvanie, tsena FROM kniga WHERE id_knigi=@id;",
                new Microsoft.Data.Sqlite.SqliteParameter("@id", f.SelectedId));
            var row = dtPozicii.NewRow();
            row["IdКниги"] = f.SelectedId;
            row["Название"] = dtK.Rows[0]["nazvanie"];
            row["Цена"] = Convert.ToDecimal(dtK.Rows[0]["tsena"]);
            row["Количество"] = 1;
            row["Сумма"] = Convert.ToDecimal(dtK.Rows[0]["tsena"]);
            dtPozicii.Rows.Add(row);
            UpdateItog();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (dtPozicii.Rows.Count == 0) { lblError.Text = "Добавьте хотя бы одну позицию"; return; }
            if (string.IsNullOrWhiteSpace(txtNomer.Text)) { lblError.Text = "Введите номер чека"; return; }

            string data = dtpData.Value.ToString("yyyy-MM-dd");
            int idProd = Base.ExecuteInsertReturningId(
                "INSERT INTO prodazha (data_prodazhi, nomer_dokumenta) VALUES (@d,@n);",
                new Microsoft.Data.Sqlite.SqliteParameter("@d", data),
                new Microsoft.Data.Sqlite.SqliteParameter("@n", txtNomer.Text.Trim()));

            foreach (DataRow r in dtPozicii.Rows)
            {
                Base.ExecuteNonQuery(
                    "INSERT INTO prodazha_kniga (id_prodazhi, id_knigi, kolichestvo, summa) VALUES (@p,@k,@kol,@s);",
                    new Microsoft.Data.Sqlite.SqliteParameter("@p", idProd),
                    new Microsoft.Data.Sqlite.SqliteParameter("@k", r["IdКниги"]),
                    new Microsoft.Data.Sqlite.SqliteParameter("@kol", r["Количество"]),
                    new Microsoft.Data.Sqlite.SqliteParameter("@s", r["Сумма"]));
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}