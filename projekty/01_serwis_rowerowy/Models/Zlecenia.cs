using System;
using System.Collections.Generic;
using System.Text;

namespace SerwisRowerowy.Models
{
    class Zlecenie
    {
        public int Numer { get; set; }
        public string Klient { get; set; }
        public string Rower { get; set; }
        public DateTime DataPrzyjecia { get; set; }
        public int Telefon { get; set; }
        public string Opis { get; set; }
    }
}
