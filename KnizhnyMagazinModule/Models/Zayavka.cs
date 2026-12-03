using System;
using System.Collections.Generic;
namespace KnizhnyMagazinModule.Models
{
    public class Zayavka
    {
        public int Id { get; set; }
        public int IdPolzovatelya { get; set; }
        public string NazvanieKnigi { get; set; }
        public string Avtor { get; set; }
        public string DataZayavki { get; set; }
        public string Status { get; set; }
        public string DataIspolneniya { get; set; }
        public int Opoveshchen { get; set; }

        public bool Check(out string error)
        {
            if (string.IsNullOrWhiteSpace(NazvanieKnigi)) { error = "Введите название книги"; return false; }
            error = null; return true;
        }
    }
}