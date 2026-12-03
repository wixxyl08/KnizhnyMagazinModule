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
            MinimumSize = new Size(600, 400);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            dgvPozicii = new DataGridView
            {
                Dock = DockStyle.Fill,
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

            var topPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Theme.PanelBg,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(10, 10, 10, 10)
            };

            var lblData = new Label { Text = "Дата:", AutoSize = true };
            Theme.ApplyLabel(lblData);
            topPanel.Controls.Add(lblData);

            dtpData = new DateTimePicker { Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Now };
            topPanel.Controls.Add(dtpData);

            var lblNomer = new Label { Text = "Номер чека:", AutoSize = true, Margin = new Padding(20, 0, 0, 0) };
            Theme.ApplyLabel(lblNomer);
            topPanel.Controls.Add(lblNomer);

            txtNomer = new TextBox { Width = 180, Height = 28 };
            Theme.ApplyTextBox(txtNomer);
            topPanel.Controls.Add(txtNomer);

            Controls.Add(topPanel);

            var bottomPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Theme.PanelBg,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(10, 10, 10, 10)
            };

            var btnAdd = new Button { Text = "Добавить книгу", Width = 140, Height = 32 };
            Theme.ApplyActionButton(btnAdd);
            btnAdd.Click += BtnAdd_Click;
            bottomPanel.Controls.Add(btnAdd);

            var btnDel = new Button { Text = "Удалить позицию", Width = 140, Height = 32 };
            Theme.ApplySecondaryButton(btnDel);
            btnDel.Click += (s, e) => { if (dgvPozicii.CurrentRow != null) dtPozicii.Rows.RemoveAt(dgvPozicii.CurrentRow.Index); UpdateItog(); };
            bottomPanel.Controls.Add(btnDel);

            lblItog = new Label { Text = "Итого: 0 руб.", AutoSize = true, Font = Theme.TitleFont };
            Theme.ApplyLabel(lblItog);
            bottomPanel.Controls.Add(lblItog);

            lblError = new Label { AutoSize = true, ForeColor = Color.Red };
            bottomPanel.Controls.Add(lblError);

            var spacer = new Label { Width = 150 };
            bottomPanel.Controls.Add(spacer);

            var btnSave = new Button { Text = "Оформить продажу", Width = 160, Height = 32 };
            Theme.ApplyActionButton(btnSave);
            btnSave.Click += BtnSave_Click;
            bottomPanel.Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Отмена", Width = 100, Height = 32 };
            Theme.ApplySecondaryButton(btnCancel);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            bottomPanel.Controls.Add(btnCancel);

            Controls.Add(bottomPanel);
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