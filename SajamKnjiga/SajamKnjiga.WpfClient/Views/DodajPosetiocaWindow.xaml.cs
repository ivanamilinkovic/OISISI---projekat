using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.WpfClient.Controllers;

namespace SajamKnjiga.WpfClient.Views
{
    public partial class DodajPosetiocaWindow : Window
    {
        private readonly PosetilacController _controller;

        public DodajPosetiocaWindow(PosetilacController controller)
        {
            InitializeComponent();
            _controller = controller;

            // Posle svake promene u bilo kom polju forma se ponovo proverava.
            TextBox[] tekstualnaPolja =
            {
                ImeTextBox, PrezimeTextBox, UlicaTextBox, BrojTextBox, GradTextBox, DrzavaTextBox,
                TelefonTextBox, EmailTextBox, BrojKarteTextBox, GodinaClanstvaTextBox
            };
            foreach (TextBox polje in tekstualnaPolja)
                polje.TextChanged += (s, e) => ProveriFormu();

            DatumRodjenjaPicker.SelectedDateChanged += (s, e) => ProveriFormu();
            StatusComboBox.SelectionChanged += (s, e) => ProveriFormu();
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
            if (Prazno(BrojKarteTextBox))
                return "Unesite broj članske karte.";
            if (_controller.BrojKarteZauzet(BrojKarteTextBox.Text, 0))
                return "Posetilac sa tim brojem članske karte već postoji.";
            if (!int.TryParse(GodinaClanstvaTextBox.Text.Trim(), out int godina) || godina < 1 || godina > 100)
                return "Godina članstva mora biti ceo broj od 1 do 100.";
            if (StatusComboBox.SelectedIndex < 0)
                return "Izaberite status.";

            return null;
        }

        private static bool Prazno(TextBox polje)
        {
            return string.IsNullOrWhiteSpace(polje.Text);
        }
    }
}