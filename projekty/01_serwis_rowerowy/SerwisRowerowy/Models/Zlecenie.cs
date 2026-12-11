
// Plik: Models/Zlecenie.cs
// Opis: przechowywanie danych pojedynczego zlecenia serwisowego
// Etap: 3

using System;
using System.Collections.Generic;
using System.Text;

namespace SerwisRowerowy.Models
{
    /// <summary>
    /// Klasa przechowująca wszystkie informacje dotyczące zlecenia naprawy roweru.
    /// </summary>
    class Zlecenie
    {
        public int Numer { get; set; }
        public string Klient { get; set; }
        public string Rower { get; set; }
        public DateTime DataPrzyjecia { get; set; }
        public string Telefon { get; set; }
        public string Opis { get; set; }
    }
}
