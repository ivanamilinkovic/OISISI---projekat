using System.Windows;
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
        }
    }
}