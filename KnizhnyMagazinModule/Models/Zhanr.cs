namespace KnizhnyMagazinModule.Models
{
    public class Zhanr
    {
        public int Id { get; set; }
        public string Nazvanie { get; set; }

        public bool Check(out string error)
        {
            if (string.IsNullOrWhiteSpace(Nazvanie)) { error = "Введите название жанра"; return false; }
            error = null; return true;
        }
    }
}