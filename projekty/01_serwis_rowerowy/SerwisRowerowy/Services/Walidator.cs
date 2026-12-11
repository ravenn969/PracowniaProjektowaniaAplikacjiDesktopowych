using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace SerwisRowerowy.Services
{
    // Plik: Services/Walidator.cs
    // Opis: sprawdzanie poprawności danych wpisanych przez użytkownika w formularzu
    // Etap: 3
    class Walidator
    {
        /// <summary>
        /// Sprawdza, czy numer telefonu zawiera dokładnie 9 cyfr.
        /// Usuwa spacje przed sprawdzeniem numeru.
        /// </summary
        public static bool CzyPoprawnyTelefon(string telefon)
        {
            string numer = telefon.Replace(" ", "");
            return numer.Length == 9 && numer.All(char.IsDigit);
        }

        /// <summary>
        /// Sprawdza, czy nazwa klienta ma minimum 3 znaki i nie zawiera spacji na początku ani końcu.
        /// </summary>
        public static bool CzyPoprawnyKlient(string klient)
        {
            return klient.Length >= 3 && klient == klient.Trim();
        }

    }
}
