using System.Windows;

namespace SajamKnjiga.WpfClient
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 8.5: prozor zauzima 3/4 ekrana i centriran je (WindowStartupLocation u XAML-u).
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;
        }
    }
}