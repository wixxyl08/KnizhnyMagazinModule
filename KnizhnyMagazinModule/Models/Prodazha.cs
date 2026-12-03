namespace KnizhnyMagazinModule.Models
{
    public class Prodazha
    {
        public int Id { get; set; }
        public string DataProdazhi { get; set; }
        public string NomerDokumenta { get; set; }

        public bool Check(out string error)
        {
            if (string.IsNullOrWhiteSpace(NomerDokumenta)) { error = "Введите номер чека"; return false; }
            error = null; return true;
        }
    }
}