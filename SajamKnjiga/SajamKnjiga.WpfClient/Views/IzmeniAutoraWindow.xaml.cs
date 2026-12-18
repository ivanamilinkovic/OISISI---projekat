using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WpfClient.Controllers;

namespace SajamKnjiga.WpfClient.Views
{
    public partial class IzmeniAutoraWindow : Window
    {
        private readonly AutorController _controller;
        private readonly Autor _autor;

        public IzmeniAutoraWindow(AutorController controller, Autor autor)
        {
            InitializeComponent();
            _controller = controller;
            _autor = autor;

            PopuniPolja();

            // Posle svake promene u bilo kom polju forma se ponovo proverava.
            TextBox[] tekstualnaPolja =
            {
                ImeTextBox, PrezimeTextBox, UlicaTextBox, BrojTextBox, GradTextBox, DrzavaTextBox,
                TelefonTextBox, EmailTextBox, BrojLkTextBox, GodineIskustvaTextBox
            };
            foreach (TextBox polje in tekstualnaPolja)
                polje.TextChanged += (s, e) => ProveriFormu();

            DatumRodjenjaPicker.SelectedDateChanged += (s, e) => ProveriFormu();

            ProveriFormu();
        }

        // Polja se popunjavaju trenutnim podacima autora.
        private void PopuniPolja()
        {
            ImeTextBox.Text = _autor.Ime;
            PrezimeTextBox.Text = _autor.Prezime;
            DatumRodjenjaPicker.SelectedDate = _autor.DatumRodjenja;
            UlicaTextBox.Text = _autor.Adresa.Ulica;
            BrojTextBox.Text = _autor.Adresa.Broj;
            GradTextBox.Text = _autor.Adresa.Grad;
            DrzavaTextBox.Text = _autor.Adresa.Drzava;
            TelefonTextBox.Text = _autor.Telefon;
            EmailTextBox.Text = _autor.Email;
            BrojLkTextBox.Text = _autor.BrojLicneKarte;
            GodineIskustvaTextBox.Text = _autor.GodineIskustva.ToString();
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
            if (Prazno(ImeTextBox))
                return "Unesite ime.";
            if (Prazno(PrezimeTextBox))
                return "Unesite prezime.";
            if (DatumRodjenjaPicker.SelectedDate == null)
                return "Izaberite datum rođenja.";
            if (DatumRodjenjaPicker.SelectedDate > DateTime.Today)
                return "Datum rođenja ne može biti u budućnosti.";
            if (Prazno(UlicaTextBox))
                return "Unesite ulicu.";
            if (Prazno(BrojTextBox))
                return "Unesite broj.";
            if (Prazno(GradTextBox))
                return "Unesite grad.";
            if (Prazno(DrzavaTextBox))
                return "Unesite državu.";
            if (!Regex.IsMatch(TelefonTextBox.Text.Trim(), @"^\+?[0-9 /-]{6,20}$"))
                return "Telefon sme da sadrži samo cifre, razmake, / i - (najmanje 6 znakova).";
            if (!Regex.IsMatch(EmailTextBox.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "Unesite ispravan e-mejl (npr. ime@mail.com).";
            if (Prazno(BrojLkTextBox))
                return "Unesite broj lične karte.";
            if (_controller.BrojLicneKarteZauzet(BrojLkTextBox.Text, _autor.Id))
                return "Drugi autor već ima taj broj lične karte.";
            if (!int.TryParse(GodineIskustvaTextBox.Text.Trim(), out int godine) || godine < 0 || godine > 100)
                return "Godine iskustva moraju biti ceo broj od 0 do 100.";

            return null;
        }

        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            // Izmene se upisuju u postojećeg autora tek kad se klikne Potvrdi.
            _autor.Ime = ImeTextBox.Text.Trim();
            _autor.Prezime = PrezimeTextBox.Text.Trim();
            _autor.DatumRodjenja = DatumRodjenjaPicker.SelectedDate!.Value;
            _autor.Adresa.Ulica = UlicaTextBox.Text.Trim();
            _autor.Adresa.Broj = BrojTextBox.Text.Trim();
            _autor.Adresa.Grad = GradTextBox.Text.Trim();
            _autor.Adresa.Drzava = DrzavaTextBox.Text.Trim();
            _autor.Telefon = TelefonTextBox.Text.Trim();
            _autor.Email = EmailTextBox.Text.Trim();
            _autor.BrojLicneKarte = BrojLkTextBox.Text.Trim();
            _autor.GodineIskustva = int.Parse(GodineIskustvaTextBox.Text.Trim());

            _controller.Izmeni(_autor);

            DialogResult = true;
        }

        private static bool Prazno(TextBox polje)
        {
            return string.IsNullOrWhiteSpace(polje.Text);
        }
    }
}