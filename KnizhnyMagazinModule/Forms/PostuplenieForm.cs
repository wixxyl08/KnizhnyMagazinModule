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
            Size = new Size(780, 540);
            MinimumSize = new Size(620, 420);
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
                    if (!int.TryParse(row["Количество"].ToString(), out int kol) || kol <= 0)
                        row["Количество"] = 1;
                }
            };
            Controls.Add(dgvPozicii);

            var topPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 80,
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

            var lblNomer = new Label { Text = "Номер:", AutoSize = true, Margin = new Padding(20, 0, 0, 0) };
            Theme.ApplyLabel(lblNomer);
            topPanel.Controls.Add(lblNomer);

            txtNomer = new TextBox { Width = 150, Height = 28 };
            Theme.ApplyTextBox(txtNomer);
            topPanel.Controls.Add(txtNomer);

            var lblPost = new Label { Text = "Поставщик:", AutoSize = true, Margin = new Padding(20, 0, 0, 0) };
            Theme.ApplyLabel(lblPost);
            topPanel.Controls.Add(lblPost);

            cmbPostavshchik = new ComboBox { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            Theme.ApplyComboBox(cmbPostavshchik);
            topPanel.Controls.Add(cmbPostavshchik);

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

            var btnAdd = new Button { Text = "Добавить", Width = 120, Height = 32 };
            Theme.ApplyActionButton(btnAdd);
            btnAdd.Click += BtnAdd_Click;
            bottomPanel.Controls.Add(btnAdd);

            var btnDel = new Button { Text = "Удалить", Width = 100, Height = 32 };
            Theme.ApplySecondaryButton(btnDel);
            btnDel.Click += (s, e) => { if (dgvPozicii.CurrentRow != null) dtPozicii.Rows.RemoveAt(dgvPozicii.CurrentRow.Index); };
            bottomPanel.Controls.Add(btnDel);

            lblError = new Label { AutoSize = true, ForeColor = Color.Red };
            bottomPanel.Controls.Add(lblError);

            var spacer = new Label { Width = 200 };
            bottomPanel.Controls.Add(spacer);

            var btnSave = new Button { Text = "Сохранить", Width = 120, Height = 32 };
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
            dtPozicii.Columns.Add("Количество", typeof(int));
            dgvPozicii.DataSource = dtPozicii;
            dgvPozicii.Columns["IdКниги"].Visible = false;
        }

        private void LoadPostavshchiki()
        {
            var dt = Base.ExecuteQuery("SELECT id_postavshchika, nazvanie FROM postavshchik ORDER BY nazvanie;");
            cmbPostavshchik.DataSource = dt;
            cmbPostavshchik.DisplayMember = "nazvanie";
            cmbPostavshchik.ValueMember = "id_postavshchika";
        }

        private void LoadPostuplenie()
        {
            var dt = Base.ExecuteQuery("SELECT * FROM postuplenie WHERE id_postupleniya = @id;",
                new Microsoft.Data.Sqlite.SqliteParameter("@id", _id));
            if (dt.Rows.Count == 0) return;
            var r = dt.Rows[0];
            dtpData.Value = DateTime.Parse(r["data_postupleniya"].ToString());
            txtNomer.Text = r["nomer_dokumenta"].ToString();
            cmbPostavshchik.SelectedValue = r["id_postavshchika"];

            var dtPoz = Base.ExecuteQuery(
                "SELECT pk.id_knigi, k.nazvanie, pk.kolichestvo FROM postuplenie_kniga pk JOIN kniga k ON k.id_knigi=pk.id_knigi WHERE pk.id_postupleniya=@id;",
                new Microsoft.Data.Sqlite.SqliteParameter("@id", _id));
            foreach (DataRow row in dtPoz.Rows)
                dtPozicii.Rows.Add(row["id_knigi"], row["nazvanie"], row["kolichestvo"]);
        }

        private void AddKnigaToPozicii(int idKnigi)
        {
            var dt = Base.ExecuteQuery("SELECT nazvanie FROM kniga WHERE id_knigi=@id;",
                new Microsoft.Data.Sqlite.SqliteParameter("@id", idKnigi));
            if (dt.Rows.Count > 0)
                dtPozicii.Rows.Add(idKnigi, dt.Rows[0]["nazvanie"], 1);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using var f = new SelectKnigaForm();
            if (f.ShowDialog() != DialogResult.OK) return;

            int vDoc = 0;
            foreach (DataRow r in dtPozicii.Rows)
                if (Convert.ToInt32(r["IdКниги"]) == f.SelectedId) vDoc += Convert.ToInt32(r["Количество"]);

            var row = dtPozicii.NewRow();
            row["IdКниги"] = f.SelectedId;
            row["Название"] = f.SelectedNazvanie;
            row["Количество"] = 1;
            dtPozicii.Rows.Add(row);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtNomer.Text)) { lblError.Text = "Введите номер документа"; return; }
            if (cmbPostavshchik.SelectedValue == null) { lblError.Text = "Выберите поставщика"; return; }
            if (dtPozicii.Rows.Count == 0) { lblError.Text = "Добавьте хотя бы одну позицию"; return; }

            int idPost = Convert.ToInt32(cmbPostavshchik.SelectedValue);
            string data = dtpData.Value.ToString("yyyy-MM-dd");
            string today = DateTime.Now.ToString("yyyy-MM-dd");

            if (_id == 0)
            {
                int idPostupl = Base.ExecuteInsertReturningId(
                    "INSERT INTO postuplenie (data_postupleniya, nomer_dokumenta, id_postavshchika) VALUES (@d,@n,@p);",
                    new Microsoft.Data.Sqlite.SqliteParameter("@d", data),
                    new Microsoft.Data.Sqlite.SqliteParameter("@n", txtNomer.Text.Trim()),
                    new Microsoft.Data.Sqlite.SqliteParameter("@p", idPost));
                foreach (DataRow row in dtPozicii.Rows)
                    Base.ExecuteNonQuery(
                        "INSERT INTO postuplenie_kniga (id_postupleniya, id_knigi, kolichestvo) VALUES (@idp,@idk,@kol);",
                        new Microsoft.Data.Sqlite.SqliteParameter("@idp", idPostupl),
                        new Microsoft.Data.Sqlite.SqliteParameter("@idk", row["IdКниги"]),
                        new Microsoft.Data.Sqlite.SqliteParameter("@kol", row["Количество"]));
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
                    Base.ExecuteNonQuery(
                        "INSERT INTO postuplenie_kniga (id_postupleniya, id_knigi, kolichestvo) VALUES (@idp,@idk,@kol);",
                        new Microsoft.Data.Sqlite.SqliteParameter("@idp", _id),
                        new Microsoft.Data.Sqlite.SqliteParameter("@idk", row["IdКниги"]),
                        new Microsoft.Data.Sqlite.SqliteParameter("@kol", row["Количество"]));
            }

            int closed = 0;
            foreach (DataRow row in dtPozicii.Rows)
            {
                string nazv = row["Название"].ToString().Trim();
                var cnt = Base.ExecuteQuery(
                    "SELECT COUNT(*) AS c FROM zayavka WHERE nazvanie_knigi=@n AND status='ozhidaet';",
                    new Microsoft.Data.Sqlite.SqliteParameter("@n", nazv));
                int c = Convert.ToInt32(cnt.Rows[0]["c"]);
                if (c > 0)
                {
                    Base.ExecuteNonQuery(
                        "UPDATE zayavka SET status='ispolnena', data_ispolneniya=@d WHERE nazvanie_knigi=@n AND status='ozhidaet';",
                        new Microsoft.Data.Sqlite.SqliteParameter("@d", today),
                        new Microsoft.Data.Sqlite.SqliteParameter("@n", nazv));
                    closed += c;
                }
            }
            if (closed > 0)
                MessageBox.Show($"Поступление сохранено. Закрыто заявок: {closed}", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }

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
            MinimumSize = new Size(400, 300);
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