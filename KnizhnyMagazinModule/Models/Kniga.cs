namespace KnizhnyMagazinModule.Models
{
    public class Kniga
    {
        public int Id { get; set; }
        public int IdZhanra { get; set; }
        public string Nazvanie { get; set; }
        public string Avtory { get; set; }
        public int GodIzdaniya { get; set; }
        public string Izdatelstvo { get; set; }
        public string MestoIzdaniya { get; set; }
        public int KolichestvoStranic { get; set; }
        public decimal Tsena { get; set; }
        public string Oblozhka { get; set; }
        public bool Check(out string error)
        {
            if (string.IsNullOrWhiteSpace(Nazvanie)) { error = "Введите название книги"; return false; }
            if (string.IsNullOrWhiteSpace(Avtory)) { error = "Введите авторов"; return false; }
            if (GodIzdaniya < 1000 || GodIzdaniya > 2100) { error = "Некорректный год издания"; return false; }
            if (string.IsNullOrWhiteSpace(Izdatelstvo)) { error = "Введите издательство"; return false; }
            if (KolichestvoStranic <= 0) { error = "Некорректное количество страниц"; return false; }
            if (Tsena < 0) { error = "Цена не может быть отрицательной"; return false; }
            error = null; return true;
        }
    }
}