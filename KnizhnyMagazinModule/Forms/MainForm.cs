using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using KnizhnyMagazinModule.DataAccess;

namespace KnizhnyMagazinModule
{
    public partial class MainForm : Form
    {
        private string _login, _rol, _fio;
        private TabControl tabs;
        private ToolStripStatusLabel lblStatus;
        private ToolStripButton btnExit;

        private DataGridView dgvKnigi, dgvPost, dgvPostupl, dgvProdazhi, dgvOtchet, dgvZayavki, dgvMoiZayavki;
        private TextBox txtPoisk, txtPoiskPost, txtNazvZayavki, txtAvtorZayavki;
        private ComboBox cmbZhanr, cmbOtchet;
        private DateTimePicker dtpNach, dtpKon;
        private DataTable dtAll, dtPost;
        private Dictionary<string, Image> _coverCache = new Dictionary<string, Image>();

        public MainForm(string login, string rol, string fio)
        {
            _login = login; _rol = rol; _fio = fio;
            InitializeComponent();
            BuildUi();
        }

        private TabPage AddTab(string title) { var t = new TabPage(title); tabs.TabPages.Add(t); return t; }

        /// <summary>
        /// Создаёт адаптивную панель инструментов с автоматическим переносом
        /// и автоматическим изменением высоты под содержимое.
        /// </summary>
        private FlowLayoutPanel MakeToolbar()
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Theme.PanelBg,
                Padding = new Padding(6, 6, 6, 6)
            };
            return panel;
        }

        private DataGridView MakeGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            Theme.ApplyGrid(g);
            return g;
        }

        private Button MakeButton(FlowLayoutPanel p, string text, int w, bool primary, EventHandler click)
        {
            var b = new Button { Text = text, Width = w, Height = 32, Margin = new Padding(3, 3, 3, 3) };
            if (primary) Theme.ApplyActionButton(b); else Theme.ApplySecondaryButton(b);
            b.Click += click;
            p.Controls.Add(b);
            return b;
        }

        private void BuildUi()
        {
            Theme.ApplyForm(this);
            Text = "Книжный магазин — АИС";
            Size = new Size(1200, 650);
            MinimumSize = new Size(700, 500);
            tabs = new TabControl { Dock = DockStyle.Fill };
            Controls.Add(tabs);

            BuildKnigiTab();
            BuildPostavshchikiTab();
            if (_rol == "admin") { BuildPostupleniyaTab(); BuildProdazhiTab(); BuildOtchetyTab(); BuildZayavkiTab(); }
            else BuildMoiZayavkiTab();

            var status = new StatusStrip();
            lblStatus = new ToolStripStatusLabel($"Вход: {_fio} ({_rol})");
            status.Items.Add(lblStatus);
            status.Items.Add(new ToolStripStatusLabel { Spring = true });
            btnExit = new ToolStripButton("🚪 Выйти") { Alignment = ToolStripItemAlignment.Right };
            btnExit.Click += (s, e) => Logout();
            status.Items.Add(btnExit);
            Controls.Add(status);

            LoadKnigi(); LoadPostavshchiki();
            if (_rol == "admin") { LoadPostupleniya(); LoadProdazhi(); LoadZayavki(); }
            else { LoadMoiZayavki(); NotifyOnLogin(); }
        }

        private void Logout()
        {
            if (MessageBox.Show("Выйти из системы?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Hide();
                using var lf = new LoginForm();
                if (lf.ShowDialog() == DialogResult.OK)
                {
                    _login = lf.Login; _rol = lf.Rol; _fio = lf.Fio;
                    var newMain = new MainForm(_login, _rol, _fio);
                    newMain.Show();
                    Close();
                }
                else Show();
            }
        }

        // ---------- КНИГИ ----------
        private void BuildKnigiTab()
        {
            var tab = AddTab("Книги");
            var panel = MakeToolbar();

            if (_rol == "admin")
            {
                MakeButton(panel, "Добавить", 100, true, (s, e) => { using var f = new KnigaForm(); if (f.ShowDialog() == DialogResult.OK) LoadKnigi(); });
                MakeButton(panel, "Редактировать", 120, false, (s, e) => { if (dgvKnigi.CurrentRow == null) return; int id = Convert.ToInt32(dgvKnigi.CurrentRow.Cells["Id"].Value); using var f = new KnigaForm(id); if (f.ShowDialog() == DialogResult.OK) LoadKnigi(); });
                MakeButton(panel, "Удалить", 100, false, (s, e) => { if (dgvKnigi.CurrentRow == null) return; if (MessageBox.Show("Удалить книгу?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return; int id = Convert.ToInt32(dgvKnigi.CurrentRow.Cells["Id"].Value); try { Base.ExecuteNonQuery("DELETE FROM kniga WHERE id_knigi=@id;", new Microsoft.Data.Sqlite.SqliteParameter("@id", id)); LoadKnigi(); } catch { MessageBox.Show("Книгу нельзя удалить: есть поступления/продажи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); } });
                MakeButton(panel, "Пополнить", 110, true, (s, e) => PopolnitKnigu());
            }
            else
            {
                MakeButton(panel, "Оформить заявку", 150, true, (s, e) => OrderZayavka());
            }

            txtPoisk = new TextBox { Width = 200, Height = 30, Margin = new Padding(3, 3, 3, 3) };
            Theme.ApplyTextBox(txtPoisk);
            txtPoisk.PlaceholderText = "Поиск: название или автор";
            txtPoisk.TextChanged += (s, e) => FiltrKnigi();
            panel.Controls.Add(txtPoisk);

            cmbZhanr = new ComboBox { Width = 160, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(3, 3, 3, 3) };
            Theme.ApplyComboBox(cmbZhanr);
            cmbZhanr.SelectedIndexChanged += (s, e) => FiltrKnigi();
            panel.Controls.Add(cmbZhanr);

            MakeButton(panel, "Обновить", 100, false, (s, e) => LoadKnigi());

            dgvKnigi = MakeGrid();
            dgvKnigi.RowTemplate.Height = 64;
            dgvKnigi.CellFormatting += DgvKnigi_CellFormatting;
            dgvKnigi.DataError += (s, e) => { e.ThrowException = false; };
            tab.Controls.Add(dgvKnigi);
            tab.Controls.Add(panel);
        }

        private void DgvKnigi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var col = dgvKnigi.Columns[e.ColumnIndex];

            if (col.Name == "imgCover")
            {
                string path = null;
                try
                {
                    var row = (DataRowView)dgvKnigi.Rows[e.RowIndex].DataBoundItem;
                    path = row?.Row["ОбложкаПуть"]?.ToString();
                }
                catch { }
                e.Value = GetCover(path);
                e.FormattingApplied = true;
                return;
            }

            if (col.HeaderText == "Остаток")
            {
                var val = dgvKnigi.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                if (val != null && val != DBNull.Value && Convert.ToInt32(val) == 0)
                {
                    dgvKnigi.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                    dgvKnigi.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(180, 0, 0);
                    dgvKnigi.Rows[e.RowIndex].DefaultCellStyle.Font = new Font(dgvKnigi.Font, FontStyle.Bold);
                }
            }
        }

        private Image GetCover(string relPath)
        {
            if (string.IsNullOrEmpty(relPath)) return null;
            if (_coverCache.TryGetValue(relPath, out var cached)) return cached;
            Image result = null;
            string full = Path.Combine(AppContext.BaseDirectory, relPath);
            if (File.Exists(full))
            {
                try
                {
                    using var fs = new FileStream(full, FileMode.Open, FileAccess.Read);
                    using var orig = Image.FromStream(fs);
                    result = new Bitmap(orig, new Size(48, 60));
                }
                catch { result = null; }
            }
            _coverCache[relPath] = result;
            return result;
        }

        private void PopolnitKnigu()
        {
            if (dgvKnigi.CurrentRow == null) { MessageBox.Show("Выберите книгу"); return; }
            int idKnigi = Convert.ToInt32(dgvKnigi.CurrentRow.Cells["Id"].Value);
            string nazvanie = dgvKnigi.CurrentRow.Cells["Название"].Value.ToString();
            int ostatok = Convert.ToInt32(dgvKnigi.CurrentRow.Cells["Остаток"].Value);
            if (MessageBox.Show($"Оформить поступление книги «{nazvanie}»?\n(Текущий остаток: {ostatok} экз.)", "Пополнение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            using var f = new PostuplenieForm(0, idKnigi);
            if (f.ShowDialog() == DialogResult.OK) LoadKnigi();
        }

        private void OrderZayavka()
        {
            if (dgvKnigi.CurrentRow == null) { MessageBox.Show("Выберите книгу в списке"); return; }
            string nazv = dgvKnigi.CurrentRow.Cells["Название"].Value.ToString();
            string avtor = dgvKnigi.CurrentRow.Cells["Авторы"].Value.ToString();
            int ost = Convert.ToInt32(dgvKnigi.CurrentRow.Cells["Остаток"].Value);
            string status = ost > 0 ? "ispolnena" : "ozhidaet";
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            Base.ExecuteNonQuery(
                "INSERT INTO zayavka (id_polzovatelya, nazvanie_knigi, avtor, data_zayavki, status, data_ispolneniya, opoveshchen) VALUES (@id,@n,@a,@d,@s,@di,0);",
                new Microsoft.Data.Sqlite.SqliteParameter("@id", GetUserId()),
                new Microsoft.Data.Sqlite.SqliteParameter("@n", nazv),
                new Microsoft.Data.Sqlite.SqliteParameter("@a", avtor),
                new Microsoft.Data.Sqlite.SqliteParameter("@d", today),
                new Microsoft.Data.Sqlite.SqliteParameter("@s", status),
                new Microsoft.Data.Sqlite.SqliteParameter("@di", ost > 0 ? (object)today : DBNull.Value));
            if (ost > 0)
                MessageBox.Show($"Книга «{nazv}» в наличии (остаток {ost}). Заявка оформлена — обратитесь к сотруднику для покупки.",
                    "Заявка принята", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show($"Книги «{nazv}» нет в наличии. Вы занесены в очередь — мы оповестим вас, когда она поступит.",
                    "Заявка принята", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadMoiZayavki();
        }

        private void NotifyOnLogin()
        {
            var dt = Base.GetNewArrivals(GetUserId());
            if (dt.Rows.Count > 0)
            {
                string names = "";
                foreach (DataRow r in dt.Rows) names += "• " + r["nazvanie_knigi"] + "\n";
                MessageBox.Show($"Вам поступили книги из заявок!\n\n{names}\nОбратитесь к сотруднику для покупки.",
                    "Оповещение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMoiZayavki();
            }
        }

        private void LoadKnigi()
        {
            _coverCache.Clear();
            dtAll = Base.ExecuteQuery("SELECT k.id_knigi AS Id, k.oblozhka AS ОбложкаПуть, z.nazvanie AS Жанр, k.nazvanie AS Название, k.avtory AS Авторы, k.god_izdaniya AS [Год изд.], k.izdatelstvo AS Издательство, k.mesto_izdaniya AS [Место изд.], k.kolichestvo_stranic AS Страниц, k.tsena AS Цена, o.ostatok AS [Остаток] FROM kniga k JOIN zhanr z ON z.id_zhanra=k.id_zhanra LEFT JOIN ostatki o ON o.id_knigi=k.id_knigi ORDER BY k.id_knigi;");
            dgvKnigi.DataSource = dtAll;
            dgvKnigi.Columns["Id"].Visible = false;
            dgvKnigi.Columns["ОбложкаПуть"].Visible = false;

            if (!dgvKnigi.Columns.Contains("imgCover"))
            {
                var imgCol = new DataGridViewImageColumn
                {
                    HeaderText = "Обложка",
                    Name = "imgCover",
                    Width = 60,
                    ImageLayout = DataGridViewImageCellLayout.Zoom
                };
                dgvKnigi.Columns.Insert(0, imgCol);
            }

            if (cmbZhanr.Items.Count == 0) { var dtZ = Base.ExecuteQuery("SELECT nazvanie FROM zhanr ORDER BY nazvanie;"); cmbZhanr.Items.Add("Все жанры"); foreach (DataRow r in dtZ.Rows) cmbZhanr.Items.Add(r["nazvanie"].ToString()); cmbZhanr.SelectedIndex = 0; }
        }
        private void FiltrKnigi()
        {
            if (dtAll == null) return;
            string p = txtPoisk.Text.Trim().Replace("'", "''"), z = cmbZhanr.SelectedItem?.ToString() ?? "Все жанры", f = "";
            if (p != "") f = $"(Название LIKE '%{p}%' OR Авторы LIKE '%{p}%')";
            if (z != "Все жанры") f += (f == "" ? "" : " AND ") + $"Жанр = '{z}'";
            dtAll.DefaultView.RowFilter = f;
        }

        // ---------- ПОСТАВЩИКИ ----------
        private void BuildPostavshchikiTab()
        {
            var tab = AddTab("Поставщики");
            var panel = MakeToolbar();

            if (_rol == "admin")
            {
                MakeButton(panel, "Добавить", 100, true, (s, e) => { using var f = new PostavshchikForm(); if (f.ShowDialog() == DialogResult.OK) LoadPostavshchiki(); });
                MakeButton(panel, "Редактировать", 120, false, (s, e) => { if (dgvPost.CurrentRow == null) return; int id = Convert.ToInt32(dgvPost.CurrentRow.Cells["Id"].Value); using var f = new PostavshchikForm(id); if (f.ShowDialog() == DialogResult.OK) LoadPostavshchiki(); });
                MakeButton(panel, "Удалить", 100, false, (s, e) => { if (dgvPost.CurrentRow == null) return; if (MessageBox.Show("Удалить поставщика?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return; int id = Convert.ToInt32(dgvPost.CurrentRow.Cells["Id"].Value); try { Base.ExecuteNonQuery("DELETE FROM postavshchik WHERE id_postavshchika=@id;", new Microsoft.Data.Sqlite.SqliteParameter("@id", id)); LoadPostavshchiki(); } catch { MessageBox.Show("Поставщика нельзя удалить: есть поступления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); } });
            }

            txtPoiskPost = new TextBox { Width = 200, Height = 30, Margin = new Padding(3, 3, 3, 3) };
            Theme.ApplyTextBox(txtPoiskPost);
            txtPoiskPost.PlaceholderText = "Поиск: название или лицо";
            txtPoiskPost.TextChanged += (s, e) => FiltrPost();
            panel.Controls.Add(txtPoiskPost);

            MakeButton(panel, "Обновить", 100, false, (s, e) => LoadPostavshchiki());

            dgvPost = MakeGrid();
            tab.Controls.Add(dgvPost);
            tab.Controls.Add(panel);
        }
        private void LoadPostavshchiki()
        {
            dtPost = Base.ExecuteQuery("SELECT id_postavshchika AS Id, nazvanie AS Название, contact_lico AS [Контактное лицо], telefon AS Телефон, adres AS Адрес FROM postavshchik ORDER BY id_postavshchika;");
            dgvPost.DataSource = dtPost; dgvPost.Columns["Id"].Visible = false;
        }
        private void FiltrPost()
        {
            if (dtPost == null) return;
            string p = txtPoiskPost.Text.Trim().Replace("'", "''");
            dtPost.DefaultView.RowFilter = p == "" ? "" : $"(Название LIKE '%{p}%' OR [Контактное лицо] LIKE '%{p}%')";
        }

        // ---------- ПОСТУПЛЕНИЯ ----------
        private void BuildPostupleniyaTab()
        {
            var tab = AddTab("Поступления");
            var panel = MakeToolbar();

            MakeButton(panel, "Новое поступление", 150, true, (s, e) => { using var f = new PostuplenieForm(); if (f.ShowDialog() == DialogResult.OK) { LoadPostupleniya(); LoadKnigi(); } });
            MakeButton(panel, "Редактировать", 120, false, (s, e) => { if (dgvPostupl.CurrentRow == null) return; int id = Convert.ToInt32(dgvPostupl.CurrentRow.Cells["Id"].Value); using var f = new PostuplenieForm(id); if (f.ShowDialog() == DialogResult.OK) { LoadPostupleniya(); LoadKnigi(); } });
            MakeButton(panel, "Удалить", 100, false, (s, e) => { if (dgvPostupl.CurrentRow == null) return; if (MessageBox.Show("Удалить поступление?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return; int id = Convert.ToInt32(dgvPostupl.CurrentRow.Cells["Id"].Value); Base.ExecuteNonQuery("DELETE FROM postuplenie WHERE id_postupleniya=@id;", new Microsoft.Data.Sqlite.SqliteParameter("@id", id)); LoadPostupleniya(); LoadKnigi(); });
            MakeButton(panel, "Обновить", 100, false, (s, e) => LoadPostupleniya());

            dgvPostupl = MakeGrid();
            tab.Controls.Add(dgvPostupl);
            tab.Controls.Add(panel);
        }
        private void LoadPostupleniya()
        {
            dgvPostupl.DataSource = Base.ExecuteQuery("SELECT p.id_postupleniya AS Id, p.data_postupleniya AS Дата, p.nomer_dokumenta AS [Номер документа], ps.nazvanie AS Поставщик, (SELECT SUM(pk.kolichestvo) FROM postuplenie_kniga pk WHERE pk.id_postupleniya=p.id_postupleniya) AS [Всего книг] FROM postuplenie p JOIN postavshchik ps ON ps.id_postavshchika=p.id_postavshchika ORDER BY p.id_postupleniya DESC;");
            dgvPostupl.Columns["Id"].Visible = false;
        }

        // ---------- ПРОДАЖИ ----------
        private void BuildProdazhiTab()
        {
            var tab = AddTab("Продажи");
            var panel = MakeToolbar();

            MakeButton(panel, "Новая продажа", 140, true, (s, e) => { using var f = new ProdazhaForm(); if (f.ShowDialog() == DialogResult.OK) { LoadProdazhi(); LoadKnigi(); } });
            MakeButton(panel, "Удалить", 100, false, (s, e) => { if (dgvProdazhi.CurrentRow == null) return; if (MessageBox.Show("Удалить продажу? Книги вернутся на склад.", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return; int id = Convert.ToInt32(dgvProdazhi.CurrentRow.Cells["Id"].Value); Base.ExecuteNonQuery("DELETE FROM prodazha WHERE id_prodazhi=@id;", new Microsoft.Data.Sqlite.SqliteParameter("@id", id)); LoadProdazhi(); LoadKnigi(); });
            MakeButton(panel, "Обновить", 100, false, (s, e) => LoadProdazhi());

            dgvProdazhi = MakeGrid();
            tab.Controls.Add(dgvProdazhi);
            tab.Controls.Add(panel);
        }
        private void LoadProdazhi()
        {
            dgvProdazhi.DataSource = Base.ExecuteQuery("SELECT pr.id_prodazhi AS Id, pr.data_prodazhi AS Дата, pr.nomer_dokumenta AS Чек, (SELECT SUM(sk.kolichestvo) FROM prodazha_kniga sk WHERE sk.id_prodazhi=pr.id_prodazhi) AS Экземпляров, (SELECT SUM(sk.summa) FROM prodazha_kniga sk WHERE sk.id_prodazhi=pr.id_prodazhi) AS Сумма FROM prodazha pr ORDER BY pr.id_prodazhi DESC;");
            dgvProdazhi.Columns["Id"].Visible = false;
        }

        // ---------- ОТЧЁТЫ ----------
        private void BuildOtchetyTab()
        {
            var tab = AddTab("Отчёты");
            var panel = MakeToolbar();

            var lblOtchet = new Label { Text = "Отчёт:", AutoSize = true, Margin = new Padding(3, 6, 3, 3) };
            Theme.ApplyLabel(lblOtchet);
            panel.Controls.Add(lblOtchet);

            cmbOtchet = new ComboBox { Width = 280, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(3, 3, 3, 3) };
            Theme.ApplyComboBox(cmbOtchet);
            cmbOtchet.Items.AddRange(new object[] { "Поступления за период", "Продажи за период", "Прайс-лист по жанрам", "Остатки на складе" });
            cmbOtchet.SelectedIndex = 0;
            panel.Controls.Add(cmbOtchet);

            var lblPeriod = new Label { Text = "Период:", AutoSize = true, Margin = new Padding(8, 6, 3, 3) };
            Theme.ApplyLabel(lblPeriod);
            panel.Controls.Add(lblPeriod);

            dtpNach = new DateTimePicker { Width = 120, Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddMonths(-1), Margin = new Padding(3, 3, 3, 3) };
            panel.Controls.Add(dtpNach);

            dtpKon = new DateTimePicker { Width = 120, Format = DateTimePickerFormat.Short, Value = DateTime.Now, Margin = new Padding(3, 3, 3, 3) };
            panel.Controls.Add(dtpKon);

            MakeButton(panel, "Сформировать", 140, true, (s, e) => GenerateOtchet());
            MakeButton(panel, "Печать", 100, false, (s, e) => PrintOtchet());
            MakeButton(panel, "Экспорт в CSV", 130, false, (s, e) => ExportCsv());

            dgvOtchet = MakeGrid();
            tab.Controls.Add(dgvOtchet);
            tab.Controls.Add(panel);
        }
        private void GenerateOtchet()
        {
            string n = dtpNach.Value.ToString("yyyy-MM-dd"), k = dtpKon.Value.ToString("yyyy-MM-dd"), sql = "";
            switch (cmbOtchet.SelectedIndex)
            {
                case 0: sql = $"SELECT p.data_postupleniya AS Дата, p.nomer_dokumenta AS Документ, ps.nazvanie AS Поставщик, SUM(pk.kolichestvo) AS [Книг поступило] FROM postuplenie p JOIN postavshchik ps ON ps.id_postavshchika=p.id_postavshchika JOIN postuplenie_kniga pk ON pk.id_postupleniya=p.id_postupleniya WHERE p.data_postupleniya BETWEEN '{n}' AND '{k}' GROUP BY p.id_postupleniya ORDER BY p.data_postupleniya;"; break;
                case 1: sql = $"SELECT pr.data_prodazhi AS Дата, pr.nomer_dokumenta AS Чек, SUM(sk.kolichestvo) AS Экземпляров, SUM(sk.summa) AS [Сумма, руб] FROM prodazha pr JOIN prodazha_kniga sk ON sk.id_prodazhi=pr.id_prodazhi WHERE pr.data_prodazhi BETWEEN '{n}' AND '{k}' GROUP BY pr.id_prodazhi ORDER BY pr.data_prodazhi;"; break;
                case 2: sql = "SELECT z.nazvanie AS Жанр, k.nazvanie AS Название, k.avtory AS Авторы, k.god_izdaniya AS [Год изд.], k.tsena AS Цена FROM kniga k JOIN zhanr z ON z.id_zhanra=k.id_zhanra ORDER BY z.nazvanie, k.nazvanie;"; break;
                case 3: sql = "SELECT zhanr AS Жанр, nazvanie AS Название, avtory AS Авторы, ostatok AS [Остаток, экз.] FROM ostatki ORDER BY zhanr, nazvanie;"; break;
            }
            var dt = Base.ExecuteQuery(sql); dgvOtchet.DataSource = dt;
            lblStatus.Text = $"Отчёт «{cmbOtchet.SelectedItem}»: {dt.Rows.Count} строк";
        }
        private void PrintOtchet()
        {
            if (dgvOtchet.DataSource == null) { MessageBox.Show("Сначала сформируйте отчёт"); return; }
            var pd = new System.Drawing.Printing.PrintDocument();
            pd.PrintPage += (s, e) =>
            {
                var dt = (DataTable)dgvOtchet.DataSource; float y = 40;
                e.Graphics.DrawString($"Отчёт: {cmbOtchet.SelectedItem}", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, 40, 20);
                float cw = 600f / Math.Max(dt.Columns.Count, 1);
                for (int c = 0; c < dt.Columns.Count; c++) e.Graphics.DrawString(dt.Columns[c].ColumnName, new Font("Segoe UI", 9, FontStyle.Bold), Brushes.Black, 40 + c * cw, y);
                y += 20; foreach (DataRow r in dt.Rows) { for (int c = 0; c < dt.Columns.Count; c++) e.Graphics.DrawString(Convert.ToString(r[c]), new Font("Segoe UI", 9), Brushes.Black, 40 + c * cw, y); y += 18; if (y > 700) break; }
            };
            new PrintPreviewDialog { Document = pd, Width = 1000, Height = 700 }.ShowDialog();
        }
        private void ExportCsv()
        {
            if (dgvOtchet.DataSource == null) { MessageBox.Show("Сначала сформируйте отчёт"); return; }
            using var sfd = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "otchet.csv" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            var dt = (DataTable)dgvOtchet.DataSource; var sb = new System.Text.StringBuilder();
            for (int c = 0; c < dt.Columns.Count; c++) sb.Append(dt.Columns[c].ColumnName + (c < dt.Columns.Count - 1 ? ";" : "")); sb.AppendLine();
            foreach (DataRow r in dt.Rows) { for (int c = 0; c < dt.Columns.Count; c++) sb.Append(Convert.ToString(r[c]) + (c < dt.Columns.Count - 1 ? ";" : "")); sb.AppendLine(); }
            System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), System.Text.Encoding.UTF8);
            MessageBox.Show("Отчёт сохранён");
        }

        // ---------- ЗАЯВКИ (админ) ----------
        private void BuildZayavkiTab()
        {
            var tab = AddTab("Заявки покупателей");
            var panel = MakeToolbar();

            MakeButton(panel, "Исполнить", 110, true, (s, e) => { if (dgvZayavki.CurrentRow == null) return; int id = Convert.ToInt32(dgvZayavki.CurrentRow.Cells["Id"].Value); Base.ExecuteNonQuery("UPDATE zayavka SET status='ispolnena', data_ispolneniya=@d WHERE id_zayavki=@id;", new Microsoft.Data.Sqlite.SqliteParameter("@d", DateTime.Now.ToString("yyyy-MM-dd")), new Microsoft.Data.Sqlite.SqliteParameter("@id", id)); LoadZayavki(); });
            MakeButton(panel, "Отменить", 110, false, (s, e) => { if (dgvZayavki.CurrentRow == null) return; int id = Convert.ToInt32(dgvZayavki.CurrentRow.Cells["Id"].Value); Base.ExecuteNonQuery("UPDATE zayavka SET status='otmenena' WHERE id_zayavki=@id;", new Microsoft.Data.Sqlite.SqliteParameter("@id", id)); LoadZayavki(); });
            MakeButton(panel, "Обновить", 100, false, (s, e) => LoadZayavki());

            dgvZayavki = MakeGrid();
            tab.Controls.Add(dgvZayavki);
            tab.Controls.Add(panel);
        }
        private void LoadZayavki()
        {
            dgvZayavki.DataSource = Base.ExecuteQuery("SELECT z.id_zayavki AS Id, p.fio AS [Покупатель], z.nazvanie_knigi AS [Название книги], z.avtor AS Автор, z.data_zayavki AS [Дата заявки], z.status AS Статус, z.data_ispolneniya AS [Дата исполнения] FROM zayavka z JOIN polzovatel p ON p.id_polzovatelya=z.id_polzovatelya ORDER BY z.id_zayavki DESC;");
            dgvZayavki.Columns["Id"].Visible = false;
        }

        // ---------- МОИ ЗАЯВКИ (покупатель) ----------
        private void BuildMoiZayavkiTab()
        {
            var tab = AddTab("Мои заявки");
            var panel = MakeToolbar();

            var lblN = new Label { Text = "Название книги:", AutoSize = true, Margin = new Padding(3, 6, 3, 3) };
            Theme.ApplyLabel(lblN);
            panel.Controls.Add(lblN);

            txtNazvZayavki = new TextBox { Width = 180, Height = 30, Margin = new Padding(3, 3, 3, 3) };
            Theme.ApplyTextBox(txtNazvZayavki);
            panel.Controls.Add(txtNazvZayavki);

            var lblA = new Label { Text = "Автор:", AutoSize = true, Margin = new Padding(8, 6, 3, 3) };
            Theme.ApplyLabel(lblA);
            panel.Controls.Add(lblA);

            txtAvtorZayavki = new TextBox { Width = 140, Height = 30, Margin = new Padding(3, 3, 3, 3) };
            Theme.ApplyTextBox(txtAvtorZayavki);
            panel.Controls.Add(txtAvtorZayavki);

            MakeButton(panel, "Оформить заявку", 150, true, (s, e) => { if (string.IsNullOrWhiteSpace(txtNazvZayavki.Text)) { MessageBox.Show("Введите название книги"); return; } Base.ExecuteNonQuery("INSERT INTO zayavka (id_polzovatelya, nazvanie_knigi, avtor, data_zayavki, status, opoveshchen) VALUES (@id,@n,@a,@d,'ozhidaet',0);", new Microsoft.Data.Sqlite.SqliteParameter("@id", GetUserId()), new Microsoft.Data.Sqlite.SqliteParameter("@n", txtNazvZayavki.Text.Trim()), new Microsoft.Data.Sqlite.SqliteParameter("@a", txtAvtorZayavki.Text.Trim()), new Microsoft.Data.Sqlite.SqliteParameter("@d", DateTime.Now.ToString("yyyy-MM-dd"))); txtNazvZayavki.Text = ""; txtAvtorZayavki.Text = ""; LoadMoiZayavki(); MessageBox.Show("Заявка оформлена. Мы оповестим вас, когда книга поступит."); });
            MakeButton(panel, "Отменить заявку", 140, false, (s, e) => { if (dgvMoiZayavki.CurrentRow == null) return; int id = Convert.ToInt32(dgvMoiZayavki.CurrentRow.Cells["Id"].Value); Base.ExecuteNonQuery("UPDATE zayavka SET status='otmenena' WHERE id_zayavki=@id;", new Microsoft.Data.Sqlite.SqliteParameter("@id", id)); LoadMoiZayavki(); });

            dgvMoiZayavki = MakeGrid();
            tab.Controls.Add(dgvMoiZayavki);
            tab.Controls.Add(panel);
        }
        private void LoadMoiZayavki()
        {
            dgvMoiZayavki.DataSource = Base.ExecuteQuery("SELECT z.id_zayavki AS Id, z.nazvanie_knigi AS [Название книги], z.avtor AS Автор, z.data_zayavki AS [Дата заявки], z.status AS Статус, z.data_ispolneniya AS [Дата исполнения] FROM zayavka z WHERE z.id_polzovatelya=@id ORDER BY z.id_zayavki DESC;", new Microsoft.Data.Sqlite.SqliteParameter("@id", GetUserId()));
            dgvMoiZayavki.Columns["Id"].Visible = false;
        }
        private int GetUserId()
        {
            var dt = Base.ExecuteQuery("SELECT id_polzovatelya FROM polzovatel WHERE login=@l;", new Microsoft.Data.Sqlite.SqliteParameter("@l", _login));
            return Convert.ToInt32(dt.Rows[0]["id_polzovatelya"]);
        }
    }
}