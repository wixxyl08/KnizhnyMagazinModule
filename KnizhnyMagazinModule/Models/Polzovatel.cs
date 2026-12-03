namespace KnizhnyMagazinModule.Models
{
    public class Polzovatel
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Parol { get; set; }
        public string Fio { get; set; }
        public string Rol { get; set; }

        public bool Check(out string error)
        {
            if (string.IsNullOrWhiteSpace(Login)) { error = "Введите логин"; return false; }
            if (string.IsNullOrWhiteSpace(Parol)) { error = "Введите пароль"; return false; }
            if (string.IsNullOrWhiteSpace(Fio)) { error = "Введите ФИО"; return false; }
            error = null; return true;
        }
    }
}