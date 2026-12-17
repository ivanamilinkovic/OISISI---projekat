using System.Windows;
using SajamKnjiga.Core.DAO;

namespace SajamKnjiga.WpfClient
{
    public partial class MainWindow : Window
    {
        // Jedan repozitorijum po entitetu za celu aplikaciju.
        // Učitavaju podatke iz Data foldera pri pokretanju.
        public PosetilacRepository PosetilacRepository { get; } = new PosetilacRepository();
        public AutorRepository AutorRepository { get; } = new AutorRepository();
        public KnjigaRepository KnjigaRepository { get; } = new KnjigaRepository();
        public KupovinaRepository KupovinaRepository { get; } = new KupovinaRepository();
        public IzdavacRepository IzdavacRepository { get; } = new IzdavacRepository();

        public MainWindow()
        {
            InitializeComponent();

            // 8.5: prozor zauzima 3/4 ekrana i centriran je (WindowStartupLocation u XAML-u).
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;
        }
    }
}