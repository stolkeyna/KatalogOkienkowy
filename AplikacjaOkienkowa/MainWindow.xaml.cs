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
using System.Xml.Linq;

namespace AplikacjaOkienkowa
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Product> products;
        public MainWindow()
        {
            InitializeComponent();

            //stwórz listę kilku produktów
            products = new List<Product>
            {
                new Product("Mleko", 2.50, "Nabiał", 5, 0),
                new Product("Yogurt", 10.00, "Nabiał", 5, 0),
                new Product("Chleb", 1.00, "Pieczywo", 2, 0),
                new Product("Herbata", 4.50, "Napoje", 10, 0),
                new Product("Sok", 6.00, "Napoje", 3, 0),
                new Product("Chipsy", 7.50, "Przekąski", 10, 1),
                new Product("Czekolada", 12.50, "Słodycze", 5, 1)
            };
            AktualizujStatystki();
            ButtonDodaj.IsEnabled = false;
        }
        private void AktualizujStatystki()
        {
            EtykietaLiczbaProduktow.Text = $"{products.Count}";
            EtykietaWartoscMagazynu.Text = $"{Product.ObliczWartoscMagazynu(products):C}";
        }

        private void ZamknijOknoButton(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void UsunButton(object sender, RoutedEventArgs e)
        {
            if(products.Count > 0)
            {
                MessageBoxResult ResultUsuniecie = MessageBox.Show($"Czy napewno chcesz usunąć (nazwa produktu)?",
                    "Usunięcie produktu",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (ResultUsuniecie == MessageBoxResult.Yes)
                {
                    products.RemoveAt(products.Count - 1);
                    AktualizujStatystki();
                }
            }
            else
            {
                MessageBox.Show("Lista jest pusta!",
                    "Lista",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                ButtonUsun.IsEnabled = false;
            }

        }

        private void ZamykanieOkna(object sender, System.ComponentModel.CancelEventArgs e)
        {
            ////to tylko wyświetli  okienko ale nie zrobi nic z informacją zwrotną
            //MessageBox.Show("Zamknąć katalog?", "Zamykanie", MessageBoxButton.YesNo, MessageBoxImage.Question);
            MessageBoxResult result = MessageBox.Show("Zamknąć katalog?", 
                                                 "Zamykanie", 
                                                 MessageBoxButton.YesNo, 
                                                 MessageBoxImage.Question);
            if (result == MessageBoxResult.No) 
            {
                e.Cancel = true;
            }
        }

        private void NowyProduktZmianaKategorii(object sender, SelectionChangedEventArgs e)
        {
            if(ComboboxKategoriaProduktu.SelectedItem is ComboBoxItem wybranaPozycja)
            {
                string wybranaKategoria = wybranaPozycja.Content.ToString() ?? string.Empty;
                EtykietaPodglad.Text = $"Wybrano kategorie: {wybranaKategoria}";
            }
        }

        private void ZmianaDostepnosci(object sender, RoutedEventArgs e)
        {
            if (CheckBox_DostepnoscProduktu.IsChecked == true) 
            {
                CheckBox_DostepnoscProduktu.Content = "Produkt dostępny";
            }
            else{
                CheckBox_DostepnoscProduktu.Content = "Produkt niedostępny";
            }
        }

        private void ZmianaTekstu(object sender, TextChangedEventArgs e)
        {
            TextBox pole = (TextBox)sender;
            if(pole == TextboxNazwaProduktu)
            {
                bool poprawneDane = !string.IsNullOrWhiteSpace(pole.Text);
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;
            }
            if (pole == TextboxCenaProduktu || pole == TextboxIloscProduktu)
            {
                //sprawdzamy poprawność liczbową wpisanych danych
                bool poprawneDane = true;
                //jeżęli pole jest puste to też uznajemy że danne są niepoprawne
                if (pole.Text == "")
                {
                    poprawneDane = false;
                }            
                if (double.TryParse(pole.Text, out double wynik))
                {
                    if (wynik < 0) poprawneDane = false;
                }
                else
                {
                    poprawneDane = false;
                }
                //zmień kolor pola w zależności od poprawności dannych
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;
                if(TextboxNazwaProduktu.Background == Brushes.White &&
                    TextboxCenaProduktu.Background == Brushes.White &&
                    TextboxIloscProduktu.Background == Brushes.White)
                {
                    ButtonDodaj.IsEnabled = true; //jeżeli wszytkie pola są poprawne wmyka przycisk
                }
                else
                {
                    ButtonDodaj.IsEnabled = false; //jeżeli niepoprawne zostaje wyłączony
                }
                GenerujPodglad();
            }
        }
        public void GenerujPodglad()
        {
            string podgladProduktu = string.Empty;
            podgladProduktu += $"Nazwa: {TextboxNazwaProduktu.Text}, \n";
            podgladProduktu += $"Cena: {TextboxCenaProduktu.Text}, \n";
            podgladProduktu += $"Ilość: {TextboxIloscProduktu.Text}, \n";
            podgladProduktu += $"Kategoria: {(ComboboxKategoriaProduktu.SelectedItem as ComboBoxItem)?.Content}, \n";
            podgladProduktu += $"Dostępność: {(CheckBox_DostepnoscProduktu.IsChecked == true ? "Dostępny" : "Niedostępny")}";
            EtykietaPodglad.Text = podgladProduktu;
        }

        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextboxNazwaProduktu.Text))
            {
                MessageBox.Show("Nazwa produktu nie może być pusta!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return; //jeżeli nazwa jest pusta to return wyjdzie z metody i nic dalej się nie wykona
            }
            string nazwa = TextboxNazwaProduktu.Text;
            if(double.TryParse(TextboxCenaProduktu.Text, out double cena) == false || cena < 0) //out oznacza że cena zostanie przypisana do zmiennej cena, jeżeli to nie dodać TryParse zwróci tylko bool
            {
                MessageBox.Show("Cena produktu musi być liczbą nieujemną!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if(int.TryParse(TextboxIloscProduktu.Text, out int ilosc) == false || ilosc < 0)
            {
                MessageBox.Show("Ilość produktu musi być liczbą całkowitą nieujemną!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            //czytamy kategorie - jako kontent ComboBoxItem na podstawie wybranego elementu ComboBox
            if(ComboboxKategoriaProduktu.SelectedItem is not ComboBoxItem wybranaPozycja)
            {
                MessageBox.Show("Nie wybrano kategorii produktu!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string kategoria = wybranaPozycja.Content.ToString() ?? "Brak kategorii";

            bool dostepny = CheckBox_DostepnoscProduktu.IsChecked == true;
            Product nowyProdukt = new Product(nazwa, cena, kategoria, ilosc, 0);
            nowyProdukt.IsAvailable = dostepny;
            //dodajemy produkt do listy
            products.Add(nowyProdukt);
            AktualizujStatystki();
            WyczyscFormularz();
        }
        private void WyczyscFormularz()
        {
            TextboxNazwaProduktu.Text = string.Empty;
            TextboxCenaProduktu.Text = string.Empty;
            TextboxIloscProduktu.Text = string.Empty;
            ComboboxKategoriaProduktu.SelectedIndex = -1; //ustawienie na brak wybranej pozycji
            CheckBox_DostepnoscProduktu.IsChecked = false;
            EtykietaPodglad.Text = string.Empty;
            TextboxNazwaProduktu.Focus(); //ustawienie kursora na polu nazwy produktu
        }
    }
}