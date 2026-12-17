using System.Windows;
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
    }
}