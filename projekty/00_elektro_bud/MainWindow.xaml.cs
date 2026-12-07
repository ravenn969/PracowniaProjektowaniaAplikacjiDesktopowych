using System.Collections.ObjectModel;
using System.Windows;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Produkt> Produkty { get; set; }
            = new ObservableCollection<Produkt>();


        public MainWindow()
        {
            InitializeComponent();

            ProduktyGrid.ItemsSource = Produkty;

            Produkty.Add(new Produkt
            {
                Nazwa = "Przewód elektryczny",
                Cena = 2.50,
                Ilosc = 100
            });

            Produkty.Add(new Produkt
            {
                Nazwa = "Gniazdko",
                Cena = 12.90,
                Ilosc = 25
            });
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(NazwaBox.Text) ||
                !double.TryParse(CenaBox.Text, out double cena) ||
                !int.TryParse(IloscBox.Text, out int ilosc) ||
                cena < 0 || ilosc < 0)
            {
                MessageBox.Show(
                    "Wpisz nazwę oraz poprawną cenę i ilość.");
                return;
            }

            Produkt nowyProdukt = new Produkt
            {
                Nazwa = NazwaBox.Text,
                Cena = cena,
                Ilosc = ilosc
            };


            Produkty.Add(nowyProdukt);


            NazwaBox.Clear();
            CenaBox.Clear();
            IloscBox.Clear();
        }

        private void Usun_Click(object sender, RoutedEventArgs e)
        {

            if (ProduktyGrid.SelectedItem is Produkt produkt)
            {
                Produkty.Remove(produkt);
            }
            else
            {
                MessageBox.Show("Zaznacz produkt do usunięcia.");
            }
        }
    }

    public class Produkt
    {
        public string Nazwa { get; set; } = "";

        public double Cena { get; set; }

        public int Ilosc { get; set; }
    }
}