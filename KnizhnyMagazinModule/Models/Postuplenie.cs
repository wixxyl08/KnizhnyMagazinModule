namespace KnizhnyMagazinModule.Models
{
    public class Postuplenie
    {
        public int Id { get; set; }
        public string DataPostupleniya { get; set; }
        public string NomerDokumenta { get; set; }
        public int IdPostavshchika { get; set; }

        public bool Check(out string error)
        {
            if (string.IsNullOrWhiteSpace(NomerDokumenta)) { error = "Введите номер документа"; return false; }
            error = null; return true;
        }
    }
}