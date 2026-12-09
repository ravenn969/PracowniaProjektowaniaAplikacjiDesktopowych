using System;
using System.Collections.Generic;
using System.Text;

namespace SerwisRowerowy.Services
{
    class Walidator
    {
        public static bool CzyPoprawnyTelefon(string telefon)
        {
            string numer = telefon.Replace(" ", "");
            return numer.Length == 9 && numer.All(char.IsDigit);
        }

        public static bool CzyPoprawnyKlient(string klient)
        {
            return klient.Length >= 3 && klient == klient.Trim();
        }

    }
}
