using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using KnizhnyMagazinModule.DataAccess;

namespace KnizhnyMagazinModule
{
    public class PostuplenieForm : Form
    {
        private int _id = 0;
        private DateTimePicker dtpData;
        private TextBox txtNomer;
        private ComboBox cmbPostavshchik;
        private DataGridView dgvPozicii;
        private DataTable dtPozicii;
        private Label lblError;

        public PostuplenieForm(int id = 0, int idKnigi = 0)
        {
            _id = id;
            BuildUi();
            LoadPostavshchiki();
            InitPozicii();
            if (_id > 0) LoadPostuplenie();
            else if (idKnigi > 0) AddKnigaToPozicii(idKnigi);
        }

        private void BuildUi()
        {
            Theme.ApplyForm(this);
            Text = _id > 0 ? "Редактирование поступления" : "Новое поступление";
            Size = new Size(750, 550);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            int y = 15, lx = 15, fx = 160, fw = 250, h = 28;

            var lblData = new Label { Text = "Дата поступления:", Left = lx, Top = y + 4 };
            Theme.ApplyLabel(lblData);
            Controls.Add(lblData);
            dtpData = new DateTimePicker { Left = fx, Top = y, Width = 150, Format = DateTimePickerFormat.Short };
            Controls.Add(dtpData);

            var lblNomer = new Label { Text = "Номер документа:", Left = lx + 330, Top = y + 4 };
            Theme.ApplyLabel(lblNomer);
            Controls.Add(lblNomer);
            txtNomer = new TextBox { Left = fx + 330, Top = y, Width = 200 };
            Theme.ApplyTextBox(txtNomer);
            Controls.Add(txtNomer);
            y += h + 10;

            var lblPost = new Label { Text = "Поставщик:", Left = lx, Top = y + 4 };
            Theme.ApplyLabel(lblPost);
            Controls.Add(lblPost);
            cmbPostavshchik = new ComboBox { Left = fx, Top = y, Width = 400, DropDownStyle = ComboBoxStyle.DropDownList };
            Theme.ApplyComboBox(cmbPostavshchik);
            Controls.Add(cmbPostavshchik);
            y += h + 15;

            var lblPoz = new Label { Text = "Позиции поступления:", Left = lx, Top = y + 4 };
            Theme.ApplyLabel(lblPoz);
            Controls.Add(lblPoz);
            y += 20;

            dgvPozicii = new DataGridView
            {
                Left = lx,
                Top = y,
                Width = 700,
                Height = 300,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            Theme.ApplyGrid(dgvPozicii);
            Controls.Add(dgvPozicii);
            y += 310;

            var btnAddPoz = new Button { Text = "Добавить позицию", Left = lx, Top = y, Width = 140 };
            Theme.ApplyActionButton(btnAddPoz);
            btnAddPoz.Click += BtnAddPoz_Click;
            Controls.Add(btnAddPoz);

            var btnDelPoz = new Button { Text = "Удалить позицию", Left = lx + 150, Top = y, Width = 140 };
            Theme.ApplySecondaryButton(btnDelPoz);
            btnDelPoz.Click += (s, e) =>
            {
                if (dgvPozicii.CurrentRow != null)
                    dtPozicii.Rows.RemoveAt(dgvPozicii.CurrentRow.Index);
            };
            Controls.Add(btnDelPoz);

            lblError = new Label { Left = lx, Top = y + 35, Width = 600, ForeColor = Color.Red };
            Controls.Add(lblError);

            var btnSave = new Button { Text = "Сохранить", Left = 450, Top = y, Width = 120 };
            Theme.ApplyActionButton(btnSave);
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Отмена", Left = 580, Top = y, Width = 100 };
            Theme.ApplySecondaryButton(btnCancel);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
        }

        private void LoadPostavshchiki()
        {
            var dt = Base.ExecuteQuery("SELECT id_postavshchika, nazvanie FROM postavshchik ORDER BY nazvanie;");
            cmbPostavshchik.DataSource = dt;
            cmbPostavshchik.DisplayMember = "nazvanie";
            cmbPostavshchik.ValueMember = "id_postavshchika";
        }

        private void InitPozicii()
        {
            dtPozicii = new DataTable();
            dtPozicii.Columns.Add("IdКниги", typeof(int));
            dtPozicii.Columns.Add("Название");
            dtPozicii.Columns.Add("Количество", typeof(int));
            dgvPozicii.DataSource = dtPozicii;
        }

        private void LoadPostuplenie()
        {
            var dt = Base.ExecuteQuery(
                "SELECT data_postupleniya, nomer_dokumenta, id_postavshchika FROM postuplenie WHERE id_postupleniya=@id;",
                new Microsoft.Data.Sqlite.SqliteParameter("@id", _id));
            if (dt.Rows.Count == 0) return;
            var r = dt.Rows[0];
            dtpData.Value = DateTime.Parse(r["data_postupleniya"].ToString());
            txtNomer.Text = r["nomer_dokumenta"].ToString();
            cmbPostavshchik.SelectedValue = r["id_postavshchika"];

            var dtPoz = Base.ExecuteQuery(
                @"SELECT pk.id_knigi, k.nazvanie, pk.kolichestvo
                  FROM postuplenie_kniga pk JOIN kniga k ON k.id_knigi = pk.id_knigi
                  WHERE pk.id_postupleniya=@id;",
                new Microsoft.Data.Sqlite.SqliteParameter("@id", _id));
            foreach (DataRow row in dtPoz.Rows)
            {
                dtPozicii.Rows.Add(row["id_knigi"], row["nazvanie"], row["kolichestvo"]);
            }
        }

        private void BtnAddPoz_Click(object sender, EventArgs e)
        {
            using var f = new SelectKnigaForm();
            if (f.ShowDialog() == DialogResult.OK)
            {
                dtPozicii.Rows.Add(f.SelectedId, f.SelectedNazvanie, 1);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtNomer.Text)) { lblError.Text = "Введите номер документа"; return; }
            if (cmbPostavshchik.SelectedValue == null) { lblError.Text = "Выберите поставщика"; return; }
            if (dtPozicii.Rows.Count == 0) { lblError.Text = "Добавьте хотя бы одну позицию"; return; }

            int idPost = Convert.ToInt32(cmbPostavshchik.SelectedValue);
            string data = dtpData.Value.ToString("yyyy-MM-dd");

            if (_id == 0)
            {
                int idPostupl = Base.ExecuteInsertReturningId(
                    "INSERT INTO postuplenie (data_postupleniya, nomer_dokumenta, id_postavshchika) VALUES (@d,@n,@p);",
                    new Microsoft.Data.Sqlite.SqliteParameter("@d", data),
                    new Microsoft.Data.Sqlite.SqliteParameter("@n", txtNomer.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@p", idPost));

                foreach (DataRow row in dtPozicii.Rows)
                {
                    Base.ExecuteNonQuery(
                        "INSERT INTO postuplenie_kniga (id_postupleniya, id_knigi, kolichestvo) VALUES (@idp,@idk,@kol);",
                        new Microsoft.Data.Sqlite.SqliteParameter("@idp", idPostupl),
                        new Microsoft.Data.Sqlite.SqliteParameter("@idk", row["IdКниги"]),
                        new Microsoft.Data.Sqlite.SqliteParameter("@kol", row["Количество"]));
                }
            }
            else
            {
                Base.ExecuteNonQuery(
                    "UPDATE postuplenie SET data_postupleniya=@d, nomer_dokumenta=@n, id_postavshchika=@p WHERE id_postupleniya=@id;",
                    new Microsoft.Data.Sqlite.SqliteParameter("@d", data),
                    new Microsoft.Data.Sqlite.SqliteParameter("@n", txtNomer.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@p", idPost),
                    new Microsoft.Data.Sqlite.SqliteParameter("@id", _id));

                Base.ExecuteNonQuery("DELETE FROM postuplenie_kniga WHERE id_postupleniya=@id;",
                    new Microsoft.Data.Sqlite.SqliteParameter("@id", _id));

                foreach (DataRow row in dtPozicii.Rows)
                {
                    Base.ExecuteNonQuery(
                        "INSERT INTO postuplenie_kniga (id_postupleniya, id_knigi, kolichestvo) VALUES (@idp,@idk,@kol);",
                        new Microsoft.Data.Sqlite.SqliteParameter("@idp", _id),
                        new Microsoft.Data.Sqlite.SqliteParameter("@idk", row["IdКниги"]),
                        new Microsoft.Data.Sqlite.SqliteParameter("@kol", row["Количество"]));
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        private void AddKnigaToPozicii(int idKnigi)
        {
            var dt = Base.ExecuteQuery("SELECT nazvanie FROM kniga WHERE id_knigi=@id;",
                new Microsoft.Data.Sqlite.SqliteParameter("@id", idKnigi));
            if (dt.Rows.Count > 0)
                dtPozicii.Rows.Add(idKnigi, dt.Rows[0]["nazvanie"], 1);
        }
    }

    // Вспомогательная форма выбора книги
    public class SelectKnigaForm : Form
    {
        public int SelectedId { get; private set; }
        public string SelectedNazvanie { get; private set; }
        private DataGridView dgv;

        public SelectKnigaForm()
        {
            Theme.ApplyForm(this);
            Text = "Выберите книгу";
            Size = new Size(500, 400);
            StartPosition = FormStartPosition.CenterParent;

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            Theme.ApplyGrid(dgv);
            Controls.Add(dgv);

            var dt = Base.ExecuteQuery("SELECT id_knigi, nazvanie, avtory, tsena FROM kniga ORDER BY nazvanie;");
            dgv.DataSource = dt;
            dgv.Columns["id_knigi"].Visible = false;

            var btnOk = new Button { Text = "Выбрать", Dock = DockStyle.Bottom, Height = 40 };
            Theme.ApplyActionButton(btnOk);
            btnOk.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                SelectedId = Convert.ToInt32(dgv.CurrentRow.Cells["id_knigi"].Value);
                SelectedNazvanie = dgv.CurrentRow.Cells["nazvanie"].Value.ToString();
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(btnOk);
        }
    }
}