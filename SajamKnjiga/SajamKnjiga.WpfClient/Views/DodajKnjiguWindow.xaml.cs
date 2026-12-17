using System.Windows;
using SajamKnjiga.WpfClient.Controllers;

namespace SajamKnjiga.WpfClient.Views
{
    public partial class DodajKnjiguWindow : Window
    {
        private readonly KnjigaController _controller;

        public DodajKnjiguWindow(KnjigaController controller)
        {
            InitializeComponent();
            _controller = controller;
        }
    }
}