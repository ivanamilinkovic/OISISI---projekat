using System.Globalization;
using System.Windows;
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
    }
}