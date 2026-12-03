using System;
using System.Data;
using System.IO;
using Microsoft.Data.Sqlite;

namespace KnizhnyMagazinModule.DataAccess
{
    public static class Base
    {
        public static string DbPath =>
            Path.Combine(AppContext.BaseDirectory, "knizhny_magazin.db");

        public static string CoversDir =>
            Path.Combine(AppContext.BaseDirectory, "covers");

        private static string ConnStr =>
            $"Data Source={DbPath};Foreign Keys=True;";

        private const string SchemaSql = @"
CREATE TABLE IF NOT EXISTS zhanr (
    id_zhanra INTEGER PRIMARY KEY AUTOINCREMENT,
    nazvanie  TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS postavshchik (
    id_postavshchika INTEGER PRIMARY KEY AUTOINCREMENT,
    nazvanie         TEXT NOT NULL,
    contact_lico     TEXT,
    telefon          TEXT,
    adres            TEXT
);

CREATE TABLE IF NOT EXISTS kniga (
    id_knigi            INTEGER PRIMARY KEY AUTOINCREMENT,
    id_zhanra           INTEGER NOT NULL REFERENCES zhanr(id_zhanra),
    nazvanie            TEXT NOT NULL,
    avtory              TEXT NOT NULL,
    god_izdaniya        INTEGER NOT NULL,
    izdatelstvo         TEXT NOT NULL,
    mesto_izdaniya      TEXT,
    kolichestvo_stranic INTEGER,
    tsena               REAL NOT NULL CHECK (tsena >= 0),
    oblozhka            TEXT
);

CREATE TABLE IF NOT EXISTS postuplenie (
    id_postupleniya   INTEGER PRIMARY KEY AUTOINCREMENT,
    data_postupleniya TEXT NOT NULL,
    nomer_dokumenta   TEXT NOT NULL UNIQUE,
    id_postavshchika  INTEGER NOT NULL REFERENCES postavshchik(id_postavshchika)
);

CREATE TABLE IF NOT EXISTS postuplenie_kniga (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    id_postupleniya INTEGER NOT NULL REFERENCES postuplenie(id_postupleniya) ON DELETE CASCADE,
    id_knigi        INTEGER NOT NULL REFERENCES kniga(id_knigi),
    kolichestvo     INTEGER NOT NULL CHECK (kolichestvo > 0)
);

CREATE TABLE IF NOT EXISTS prodazha (
    id_prodazhi     INTEGER PRIMARY KEY AUTOINCREMENT,
    data_prodazhi   TEXT NOT NULL,
    nomer_dokumenta TEXT UNIQUE
);

CREATE TABLE IF NOT EXISTS prodazha_kniga (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    id_prodazhi INTEGER NOT NULL REFERENCES prodazha(id_prodazhi) ON DELETE CASCADE,
    id_knigi    INTEGER NOT NULL REFERENCES kniga(id_knigi),
    kolichestvo INTEGER NOT NULL CHECK (kolichestvo > 0),
    summa       REAL NOT NULL CHECK (summa >= 0)
);

CREATE TABLE IF NOT EXISTS polzovatel (
    id_polzovatelya INTEGER PRIMARY KEY AUTOINCREMENT,
    login TEXT NOT NULL UNIQUE,
    parol TEXT NOT NULL,
    fio TEXT NOT NULL,
    rol TEXT NOT NULL CHECK (rol IN ('admin','polzovatel'))
);

CREATE TABLE IF NOT EXISTS zayavka (
    id_zayavki INTEGER PRIMARY KEY AUTOINCREMENT,
    id_polzovatelya INTEGER NOT NULL REFERENCES polzovatel(id_polzovatelya),
    nazvanie_knigi TEXT NOT NULL,
    avtor TEXT,
    data_zayavki TEXT NOT NULL,
    status TEXT NOT NULL CHECK (status IN ('ozhidaet','ispolnena','otmenena')),
    data_ispolneniya TEXT,
    opoveshchen INTEGER NOT NULL DEFAULT 0
);

CREATE VIEW IF NOT EXISTS ostatki AS
SELECT k.id_knigi, k.nazvanie, k.avtory, z.nazvanie AS zhanr,
       COALESCE((SELECT SUM(pk.kolichestvo) FROM postuplenie_kniga pk WHERE pk.id_knigi = k.id_knigi),0)
     - COALESCE((SELECT SUM(sk.kolichestvo) FROM prodazha_kniga sk WHERE sk.id_knigi = k.id_knigi),0) AS ostatok
FROM kniga k JOIN zhanr z ON z.id_zhanra = k.id_zhanra;";

        private const string SeedSql = @"
INSERT INTO zhanr (nazvanie) VALUES ('Роман'),('Детектив'),('Фантастика'),('Наука'),('Детская'),('Учебное'),('Поэзия');

INSERT INTO postavshchik (nazvanie, contact_lico, telefon, adres) VALUES
 ('ООО «Книжный Дом»','Сидоров А.Н.','+7 (495) 111-22-33','г. Москва, ул. Тверская, 1'),
 ('ИП Кузнецова Е.В.','Кузнецова Е.В.','+7 (812) 222-33-44','г. Санкт-Петербург, Невский пр., 20'),
 ('Издательский центр «Вектор»','Морозов Д.И.','+7 (343) 333-44-55','г. Екатеринбург, ул. Ленина, 5');

INSERT INTO kniga (id_zhanra, nazvanie, avtory, god_izdaniya, izdatelstvo, mesto_izdaniya, kolichestvo_stranic, tsena, oblozhka) VALUES
 (1,'Мастер и Маргарита','М. А. Булгаков',1973,'Художественная литература','Москва',480,350,'covers/master.jpg'),
 (1,'Война и мир. Том 1','Л. Н. Толстой',1965,'Художественная литература','Москва',736,520,'covers/voyna.jpg'),
 (2,'Приключения Шерлока Холмса','А. Конан Дойл',1990,'Правда','Москва',416,280,'covers/sherlok.jpg'),
 (3,'Хоббит, или Туда и обратно','Дж. Р. Р. Толкин',2002,'АСТ','Москва',416,640,'covers/hobbit.jpg'),
 (4,'Краткая история времени','С. Хокинг',2018,'АСТ','Москва',288,780,'covers/vselennaya.jpg'),
 (5,'Маленький принц','А. де Сент-Экзюпери',2015,'Эксмо','Москва',96,420,'covers/princ.jpg'),
 (6,'Высшая математика','Г. И. Петров',2010,'Лань','Санкт-Петербург',512,950,'covers/matematika.jpg'),
 (7,'Стихотворения','С. А. Есенин',1995,'Советский писатель','Москва',160,300,'covers/esenin.jpg');

INSERT INTO postuplenie (data_postupleniya, nomer_dokumenta, id_postavshchika) VALUES ('2026-11-10','ТН-0001',1);
INSERT INTO postuplenie_kniga (id_postupleniya, id_knigi, kolichestvo) VALUES (1,1,10),(1,2,5),(1,4,8);
INSERT INTO postuplenie (data_postupleniya, nomer_dokumenta, id_postavshchika) VALUES ('2026-11-25','ТН-0002',2);
INSERT INTO postuplenie_kniga (id_postupleniya, id_knigi, kolichestvo) VALUES (2,3,6),(2,5,4),(2,6,12);

INSERT INTO prodazha (data_prodazhi, nomer_dokumenta) VALUES ('2026-12-01','R-0001');
INSERT INTO prodazha_kniga (id_prodazhi, id_knigi, kolichestvo, summa) VALUES (1,1,2,700),(1,4,1,640);
INSERT INTO prodazha (data_prodazhi, nomer_dokumenta) VALUES ('2026-12-02','R-0002');
INSERT INTO prodazha_kniga (id_prodazhi, id_knigi, kolichestvo, summa) VALUES (2,6,3,1260),(2,2,1,520);

INSERT INTO polzovatel (login, parol, fio, rol) VALUES
 ('admin','admin123','Администратор системы','admin'),
 ('ivanov','ivan123','Иванов И.И.','polzovatel'),
 ('petrova','petr123','Петрова А.С.','polzovatel'),
 ('guest','','Покупатель','polzovatel');";

        public static void EnsureDatabase()
        {
            bool fresh = !File.Exists(DbPath);
            ExecuteNonQuery(SchemaSql);
            if (fresh) ExecuteNonQuery(SeedSql);
            else
            {
                // миграция для существующей базы: добавить новые колонки, если их нет
                try { ExecuteNonQuery("ALTER TABLE kniga ADD COLUMN oblozhka TEXT;"); } catch { }
                try { ExecuteNonQuery("ALTER TABLE zayavka ADD COLUMN opoveshchen INTEGER NOT NULL DEFAULT 0;"); } catch { }
            }
            // создать папку covers, если её нет
            if (!Directory.Exists(CoversDir)) Directory.CreateDirectory(CoversDir);
        }

        // Скопировать обложку в папку covers и вернуть относительный путь
        public static string SaveCoverToProject(string sourceFile)
        {
            Directory.CreateDirectory(CoversDir);
            string fullSource = Path.GetFullPath(sourceFile);
            string fullCovers = Path.GetFullPath(CoversDir);
            if (fullSource.StartsWith(fullCovers + Path.DirectorySeparatorChar))
                return "covers" + Path.DirectorySeparatorChar + Path.GetFileName(fullSource);
            string newName = Guid.NewGuid().ToString("N").Substring(0, 8) + Path.GetExtension(fullSource);
            File.Copy(fullSource, Path.Combine(CoversDir, newName), true);
            return "covers" + Path.DirectorySeparatorChar + newName;
        }

        public static DataTable ExecuteQuery(string sql, params SqliteParameter[] parameters)
        {
            System.Data.DataTable table = new System.Data.DataTable();
            using (var conn = new SqliteConnection(ConnStr))
            {
                conn.Open();
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    using (var reader = cmd.ExecuteReader())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                            table.Columns.Add(reader.GetName(i), typeof(object));
                        while (reader.Read())
                        {
                            var row = table.NewRow();
                            for (int i = 0; i < reader.FieldCount; i++)
                                row[i] = reader.IsDBNull(i) ? DBNull.Value : reader.GetValue(i);
                            table.Rows.Add(row);
                        }
                    }
                }
            }
            return table;
        }

        public static void ExecuteNonQuery(string sql, params SqliteParameter[] parameters)
        {
            using (var conn = new SqliteConnection(ConnStr))
            {
                conn.Open();
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static int ExecuteInsertReturningId(string sql, params SqliteParameter[] parameters)
        {
            using (var conn = new SqliteConnection(ConnStr))
            {
                conn.Open();
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                    cmd.CommandText = "SELECT last_insert_rowid();";
                    cmd.Parameters.Clear();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static DataTable GetNewArrivals(int userId)
        {
            var dt = ExecuteQuery(
                "SELECT nazvanie_knigi FROM zayavka WHERE id_polzovatelya=@id AND status='ispolnena' AND opoveshchen=0;",
                new SqliteParameter("@id", userId));
            if (dt.Rows.Count > 0)
                ExecuteNonQuery(
                    "UPDATE zayavka SET opoveshchen=1 WHERE id_polzovatelya=@id AND status='ispolnena' AND opoveshchen=0;",
                    new SqliteParameter("@id", userId));
            return dt;
        }
    }
}