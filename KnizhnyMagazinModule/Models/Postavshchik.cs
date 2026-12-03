namespace KnizhnyMagazinModule.Models
{
    public class Postavshchik
    {
        public int Id { get; set; }
        public string Nazvanie { get; set; }
        public string ContactLico { get; set; }
        public string Telefon { get; set; }
        public string Adres { get; set; }

        public bool Check(out string error)
        {
            if (string.IsNullOrWhiteSpace(Nazvanie)) { error = "Введите название поставщика"; return false; }
            error = null; return true;
        }
    }
}