using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WpfClient.Controllers;

namespace SajamKnjiga.WpfClient.Views
{
    public partial class IzmeniKnjiguWindow : Window
    {
        private readonly KnjigaController _controller;
        private readonly Knjiga _knjiga;

        public IzmeniKnjiguWindow(KnjigaController controller, Knjiga knjiga)
        {
            InitializeComponent();
            _controller = controller;
            _knjiga = knjiga;

            PopuniPolja();

            // Posle svake promene u bilo kom polju forma se ponovo proverava.
            TextBox[] polja =
            {
                IsbnTextBox, NazivTextBox, ZanrTextBox,
                GodinaIzdanjaTextBox, CenaTextBox, BrojStranaTextBox
            };
            foreach (TextBox polje in polja)
                polje.TextChanged += (s, e) => ProveriFormu();

            ProveriFormu();
        }

        // Polja se popunjavaju trenutnim podacima knjige.
        private void PopuniPolja()
        {
            IsbnTextBox.Text = _knjiga.Isbn;
            NazivTextBox.Text = _knjiga.Naziv;
            ZanrTextBox.Text = _knjiga.Zanr;
            GodinaIzdanjaTextBox.Text = _knjiga.GodinaIzdanja.ToString();
            CenaTextBox.Text = _knjiga.Cena.ToString(CultureInfo.InvariantCulture);
            BrojStranaTextBox.Text = _knjiga.BrojStrana.ToString();
        }

        private void ProveriFormu()
        {
            string? greska = PronadjiGresku();
            GreskaTextBlock.Text = greska ?? "";
            PotvrdiButton.IsEnabled = greska == null;
        }

        // Vraća opis prve greške, ili null ako su sva polja ispravna.
        private string? PronadjiGresku()
        {
            string isbn = IsbnTextBox.Text.Trim();
            if (isbn == "")
                return "Unesite ISBN.";
            if (!Regex.IsMatch(isbn, @"^[0-9][0-9-]{8,15}[0-9Xx]$"))
                return "ISBN sme da sadrži samo cifre i crtice (npr. 978-86-1-000001).";
            if (_controller.IsbnZauzet(isbn, _knjiga.Id))
                return "Druga knjiga već ima taj ISBN.";

            if (Prazno(NazivTextBox))
                return "Unesite naziv.";
            if (Prazno(ZanrTextBox))
                return "Unesite žanr.";

            int tekucaGodina = DateTime.Today.Year;
            if (!int.TryParse(GodinaIzdanjaTextBox.Text.Trim(), out int godina) || godina < 1450 || godina > tekucaGodina)
                return "Godina izdanja mora biti ceo broj od 1450 do " + tekucaGodina + ".";

            if (ProcitajCenu() is not decimal cena || cena < 0)
                return "Cena mora biti broj veći ili jednak 0 (npr. 1200 ili 999,99).";

            if (!int.TryParse(BrojStranaTextBox.Text.Trim(), out int brojStrana) || brojStrana < 1 || brojStrana > 10000)
                return "Broj strana mora biti ceo broj od 1 do 10000.";

            return null;
        }

        // Cena se može uneti i sa zarezom i sa tačkom; vraća null ako unos nije broj.
        private decimal? ProcitajCenu()
        {
            string unos = CenaTextBox.Text.Trim().Replace(',', '.');
            if (decimal.TryParse(unos, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal cena))
                return cena;
            return null;
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            // Izmene se upisuju u postojeću knjigu tek kad se klikne Potvrdi.
            _knjiga.Isbn = IsbnTextBox.Text.Trim();
            _knjiga.Naziv = NazivTextBox.Text.Trim();
            _knjiga.Zanr = ZanrTextBox.Text.Trim();
            _knjiga.GodinaIzdanja = int.Parse(GodinaIzdanjaTextBox.Text.Trim());
            _knjiga.Cena = ProcitajCenu()!.Value;
            _knjiga.BrojStrana = int.Parse(BrojStranaTextBox.Text.Trim());

            _controller.Izmeni(_knjiga);

            DialogResult = true;
        }

        private static bool Prazno(TextBox polje)
        {
            return string.IsNullOrWhiteSpace(polje.Text);
        }
    }
}