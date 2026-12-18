using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.WpfClient.Controllers;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WpfClient.Views
{
    public partial class DodajAutoraWindow : Window
    {
        private readonly AutorController _controller;

        public DodajAutoraWindow(AutorController controller)
        {
            InitializeComponent();
            _controller = controller;

            // Posle svake promene u bilo kom polju forma se ponovo proverava.
            TextBox[] tekstualnaPolja =
            {
                ImeTextBox, PrezimeTextBox, UlicaTextBox, BrojTextBox, GradTextBox, DrzavaTextBox,
                TelefonTextBox, EmailTextBox, BrojLkTextBox, GodineIskustvaTextBox
            };
            foreach (TextBox polje in tekstualnaPolja)
                polje.TextChanged += (s, e) => ProveriFormu();

            DatumRodjenjaPicker.SelectedDateChanged += (s, e) => ProveriFormu();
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
            if (_controller.BrojLicneKarteZauzet(BrojLkTextBox.Text, 0))
                return "Autor sa tim brojem lične karte već postoji.";
            if (!int.TryParse(GodineIskustvaTextBox.Text.Trim(), out int godine) || godine < 0 || godine > 100)
                return "Godine iskustva moraju biti ceo broj od 0 do 100.";

            return null;
        }
        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            Autor autor = new Autor();
            autor.Ime = ImeTextBox.Text.Trim();
            autor.Prezime = PrezimeTextBox.Text.Trim();
            autor.DatumRodjenja = DatumRodjenjaPicker.SelectedDate!.Value;
            autor.Adresa = new Adresa
            {
                Ulica = UlicaTextBox.Text.Trim(),
                Broj = BrojTextBox.Text.Trim(),
                Grad = GradTextBox.Text.Trim(),
                Drzava = DrzavaTextBox.Text.Trim()
            };
            autor.Telefon = TelefonTextBox.Text.Trim();
            autor.Email = EmailTextBox.Text.Trim();
            autor.BrojLicneKarte = BrojLkTextBox.Text.Trim();
            autor.GodineIskustva = int.Parse(GodineIskustvaTextBox.Text.Trim());

            _controller.Dodaj(autor);

            DialogResult = true;
        }
        private static bool Prazno(TextBox polje)
        {
            return string.IsNullOrWhiteSpace(polje.Text);
        }

        
    }
}