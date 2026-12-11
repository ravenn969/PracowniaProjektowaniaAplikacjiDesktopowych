// Plik: MainWindow.xaml.cs
// Opis: dodawanie zleceń do listy, usuwanie zaznaczonych zleceń, zmiana statusu i aktualizacja danych
// Etap: 2, 3, 4

using SerwisRowerowy.Models;
using SerwisRowerowy.Models;
using SerwisRowerowy.Services;
using SerwisRowerowy.Services;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SerwisRowerowy
{
    /// <summary>
    /// Główna klasa okna aplikacji obsługująca formularz i listę zleceń serwisowych.
    /// </summary>
    public partial class MainWindow : Window
    {
        ObservableCollection<Zlecenie> ListaZlecen = new ObservableCollection<Zlecenie>();
        int licznikZlecen = 1;
        /// <summary>
        /// Konstruktor okna inicjalizujący elementy interfejsu,
        /// przypisujący kolekcję do tabeli i wczytujący dostępne statusy.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            dgZlecenia.ItemsSource = ListaZlecen;
        }
        /// <summary>
        /// Metoda ButtonAdd_Click() sprawdza poprawność danych z formularza,
        /// tworzy nowe zlecenie i dodaje je do kolekcji.
        /// Jeśli dane są niepoprawne, wyświetla komunikat o błędzie.
        /// </summary>
        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            bool wynikWalidacjiTelefonu = Walidator.CzyPoprawnyTelefon(txtTelefon.Text);
            bool wynikWalidacjiKlienta = Walidator.CzyPoprawnyKlient(txtKlient.Text);

            if (wynikWalidacjiKlienta && wynikWalidacjiTelefonu && txtRower.Text.Length > 0)
            {
                Zlecenie noweZlecenie = new();
                string klient = txtKlient.Text;
                string telefon = txtTelefon.Text;
                string rowerMarkaModel = txtRower.Text;
                string OpisProblemu = txtOpis.Text;

                noweZlecenie.Numer = licznikZlecen;
                noweZlecenie.Klient = klient;
                noweZlecenie.Telefon = telefon;
                noweZlecenie.Rower = rowerMarkaModel;
                noweZlecenie.Opis = OpisProblemu;
                noweZlecenie.DataPrzyjecia = DateTime.Today;
                ListaZlecen.Add(noweZlecenie);
                MessageBox.Show($"Dodano zlecenie nr {licznikZlecen} dla klienta {klient}.", "Informacja", MessageBoxButton.OK);
                licznikZlecen++;
            }
            else
            {
                MessageBox.Show("Niepoprawne dane klienta lub telefonu. Proszę poprawić dane.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        /// <summary>
        /// Metoda ButtonRemoveSelected_Click() usuwa zaznaczone zlecenie z kolekcji.
        /// Przed usunięciem pyta użytkownika o potwierdzenie.
        /// </summary>
        private void btnUsun_Click(object sender, RoutedEventArgs e)
        {
            if (dgZlecenia.SelectedItem is Zlecenie wybraneZlecenie)
            {
                ListaZlecen.Remove(wybraneZlecenie);
                MessageBox.Show($"Usunięto zlecenie nr {wybraneZlecenie.Numer} dla klienta {wybraneZlecenie.Klient}.", "Informacja", MessageBoxButton.OK);
            }
            else
            {
                MessageBox.Show("Nie wybrano zlecenia do usunięcia.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}