using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WpfClient.Controllers;

namespace SajamKnjiga.WpfClient.Views
{
    public partial class IzmeniPosetiocaWindow : Window
    {
        private readonly PosetilacController _controller;
        private readonly Posetilac _posetilac;

        public IzmeniPosetiocaWindow(PosetilacController controller, Posetilac posetilac)
        {
            InitializeComponent();
            _controller = controller;
            _posetilac = posetilac;

            PopuniPolja();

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

            ProveriFormu();
        }

        // Polja se popunjavaju trenutnim podacima posetioca.
        private void PopuniPolja()
        {
            ImeTextBox.Text = _posetilac.Ime;
            PrezimeTextBox.Text = _posetilac.Prezime;
            DatumRodjenjaPicker.SelectedDate = _posetilac.DatumRodjenja;
            UlicaTextBox.Text = _posetilac.Adresa.Ulica;
            BrojTextBox.Text = _posetilac.Adresa.Broj;
            GradTextBox.Text = _posetilac.Adresa.Grad;
            DrzavaTextBox.Text = _posetilac.Adresa.Drzava;
            TelefonTextBox.Text = _posetilac.KontaktTelefon;
            EmailTextBox.Text = _posetilac.Email;
            BrojKarteTextBox.Text = _posetilac.BrojClanskeKarte;
            GodinaClanstvaTextBox.Text = _posetilac.TrenutnaGodinaClanstva.ToString();
            StatusComboBox.SelectedIndex = _posetilac.Status == StatusPosetioca.R ? 0 : 1;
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
            if (_controller.BrojKarteZauzet(BrojKarteTextBox.Text, _posetilac.Id))
                return "Drugi posetilac već ima taj broj članske karte.";
            if (!int.TryParse(GodinaClanstvaTextBox.Text.Trim(), out int godina) || godina < 1 || godina > 100)
                return "Godina članstva mora biti ceo broj od 1 do 100.";
            if (StatusComboBox.SelectedIndex < 0)
                return "Izaberite status.";

            return null;
        }


        private void PotvrdiButton_Click(object sender, RoutedEventArgs e)
        {
            // Izmene se upisuju u postojećeg posetioca tek kad se klikne Potvrdi.
            _posetilac.Ime = ImeTextBox.Text.Trim();
            _posetilac.Prezime = PrezimeTextBox.Text.Trim();
            _posetilac.DatumRodjenja = DatumRodjenjaPicker.SelectedDate!.Value;
            _posetilac.Adresa.Ulica = UlicaTextBox.Text.Trim();
            _posetilac.Adresa.Broj = BrojTextBox.Text.Trim();
            _posetilac.Adresa.Grad = GradTextBox.Text.Trim();
            _posetilac.Adresa.Drzava = DrzavaTextBox.Text.Trim();
            _posetilac.KontaktTelefon = TelefonTextBox.Text.Trim();
            _posetilac.Email = EmailTextBox.Text.Trim();
            _posetilac.BrojClanskeKarte = BrojKarteTextBox.Text.Trim();
            _posetilac.TrenutnaGodinaClanstva = int.Parse(GodinaClanstvaTextBox.Text.Trim());
            _posetilac.Status = StatusComboBox.SelectedIndex == 0 ? StatusPosetioca.R : StatusPosetioca.V;

            _controller.Izmeni(_posetilac);

            DialogResult = true;
        }

        private static bool Prazno(TextBox polje)
        {
            return string.IsNullOrWhiteSpace(polje.Text);
        }
    }
}