using System.Windows;
using SajamKnjiga.WpfClient.Controllers;

namespace SajamKnjiga.WpfClient.Views
{
    public partial class DodajAutoraWindow : Window
    {
        private readonly AutorController _controller;

        public DodajAutoraWindow(AutorController controller)
        {
            InitializeComponent();
            _controller = controller;
        }
    }
}