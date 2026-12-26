using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WpfClient.Controllers;
using SajamKnjiga.WpfClient.Views;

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

        // ===== Tabela autora (8.9) =====

        private void TabelaAutora_Loaded(object sender, RoutedEventArgs e)
        {
            OsveziTabeluAutora();
        }

        private void OsveziTabeluAutora()
        {
            AutorController controller = new AutorController(AutorRepository);
            TabelaAutora.ItemsSource = null;
            TabelaAutora.ItemsSource = controller.GetAll();
        }
        // ===== Tabela knjiga (8.9) =====

        private void TabelaKnjiga_Loaded(object sender, RoutedEventArgs e)
        {
            OsveziTabeluKnjiga();
        }

        private void OsveziTabeluKnjiga()
        {
            KnjigaController controller = new KnjigaController(KnjigaRepository);
            TabelaKnjiga.ItemsSource = null;
            TabelaKnjiga.ItemsSource = controller.GetAll();
        }


        // ===== MenuBar (8.6) =====

        private void OpenPosetiociMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedItem = TabPosetioci;
        }

        private void OpenKnjigeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedItem = TabKnjige;
        }

        private void OpenAutoriMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Tabovi.SelectedItem = TabAutori;
        }

        private void OpenIzdavaciMenuItem_Click(object sender, RoutedEventArgs e)
        {
            // Prozor sa izdavačima (8.30) se pravi kasnije.
            MessageBox.Show("Prozor sa izdavačima još nije implementiran.", "Izdavači",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CloseMenuItem_Click(object sender, RoutedEventArgs e)
        {
            // Podaci se čuvaju pri svakoj izmeni, pa se aplikacija može odmah zatvoriti.
            Close();
        }

        private void NewMenuItem_Click(object sender, RoutedEventArgs e)
        {
            // New dodaje entitet u zavisnosti od otvorenog taba.
            if (Tabovi.SelectedItem == TabPosetioci)
            {
                DodajPosetiocaWindow dijalog = new DodajPosetiocaWindow(new PosetilacController(PosetilacRepository, KupovinaRepository, KnjigaRepository));
                dijalog.Owner = this;
                if (dijalog.ShowDialog() == true)
                    OsveziTabeluPosetilaca();
            }
            else if (Tabovi.SelectedItem == TabKnjige)
            {
                DodajKnjiguWindow dijalog = new DodajKnjiguWindow(new KnjigaController(KnjigaRepository));
                dijalog.Owner = this;
                if (dijalog.ShowDialog() == true)
                    OsveziTabeluKnjiga();
            }
            else if (Tabovi.SelectedItem == TabAutori)
            {
                DodajAutoraWindow dijalog = new DodajAutoraWindow(new AutorController(AutorRepository));
                dijalog.Owner = this;
                if (dijalog.ShowDialog() == true)
                    OsveziTabeluAutora();
            }
            else
            {
                MessageBox.Show("Dodavanje za ovaj tab još nije implementirano.", "New",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void SaveMenuItem_Click(object sender, RoutedEventArgs e)
        {
            PosetilacRepository.Save();
            AutorRepository.Save();
            KnjigaRepository.Save();
            KupovinaRepository.Save();
            IzdavacRepository.Save();

            MessageBox.Show("Svi podaci su sačuvani.", "Save",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AboutMenuItem_Click(object sender, RoutedEventArgs e)
        {
            string tekst =
                "Sajam knjiga, verzija 1.0\n\n" +
                "Informacioni sistem za upravu sajma knjiga. Aplikacija je namenjena " +
                "referentu sajma za vođenje evidencije o posetiocima, autorima, knjigama, " +
                "kupovinama i izdavačima.\n\n" +
                "Autori:\n\n" +
                "Ivana Milinković, RA 221/2023\n" +
                "Studentkinja Fakulteta tehničkih nauka u Novom Sadu. Na projektu je radila " +
                "posetioce, kupovine, izdavače, meni i statusnu traku.\n\n" +
                "Anđela Petrović, RA 207/2024\n" +
                "Studentkinja Fakulteta tehničkih nauka u Novom Sadu. Na projektu je radila " +
                "autore, knjige, adrese, glavni prozor i toolbar.";

            MessageBox.Show(tekst, "About", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        // ===== Toolbar (8.7) =====

        private void DodajButton_Click(object sender, RoutedEventArgs e)
        {
            // Dugme Dodaj radi isto što i File → New iz menija.
            NewMenuItem_Click(sender, e);
        }

        private void IzmeniButton_Click(object sender, RoutedEventArgs e)
        {
            // Dugme Izmeni radi isto što i Edit iz menija.
            EditMenuItem_Click(sender, e);
        }

        private void ObrisiButton_Click(object sender, RoutedEventArgs e)
        {
            // Briše izabrani entitet u otvorenom tabu (8.12).
            if (Tabovi.SelectedItem == TabPosetioci)
            {
                if (TabelaPosetilaca.SelectedItem is not Posetilac posetilac)
                {
                    MessageBox.Show("Izaberite posetioca u tabeli.", "Brisanje",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                MessageBoxResult odgovor = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete posetioca " + posetilac.Ime + " " + posetilac.Prezime + "?",
                    "Brisanje posetioca", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (odgovor != MessageBoxResult.Yes)
                    return;

                PosetilacController controller = new PosetilacController(PosetilacRepository, KupovinaRepository, KnjigaRepository);
                controller.Obrisi(posetilac);
                OsveziTabeluPosetilaca();
            }
            else
            {
                MessageBox.Show("Brisanje za ovaj tab još nije implementirano.", "Brisanje",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void PretragaButton_Click(object sender, RoutedEventArgs e)
        {
            // Pretraga je funkcionalnost 8.19.
            MessageBox.Show("Pretraga još nije implementirana.", "Pretraga",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ===== StatusBar (8.8) =====

        private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OsveziNazivTaba();
        }

        private void OsveziNazivTaba()
        {
            if (Tabovi.SelectedItem is TabItem tab)
                NazivTabaTextBlock.Text = "Sajam knjiga - " + tab.Header;
        }

        private DispatcherTimer? _sat;

        private void StatusnaTraka_Loaded(object sender, RoutedEventArgs e)
        {
            OsveziNazivTaba();
            OsveziDatumVreme();

            // Sat se osvežava svake sekunde.
            _sat = new DispatcherTimer();
            _sat.Interval = TimeSpan.FromSeconds(1);
            _sat.Tick += (s, args) => OsveziDatumVreme();
            _sat.Start();
        }

        private void OsveziDatumVreme()
        {
            DatumVremeTextBlock.Text = DateTime.Now.ToString("HH:mm  dd.MM.yyyy.");
        }

        // ===== Tabela posetilaca (8.9) =====

        private void TabelaPosetilaca_Loaded(object sender, RoutedEventArgs e)
        {
            OsveziTabeluPosetilaca();
        }

        private void OsveziTabeluPosetilaca()
        {
            PosetilacController controller =  new PosetilacController(PosetilacRepository, KupovinaRepository, KnjigaRepository);
            TabelaPosetilaca.ItemsSource = null;
            TabelaPosetilaca.ItemsSource = controller.GetAll();
        }

        // ===== Edit iz menija (8.11) =====

        private void EditMenuItem_Click(object sender, RoutedEventArgs e)
        {
            // Edit menja izabrani entitet u otvorenom tabu.
            if (Tabovi.SelectedItem == TabPosetioci)
            {
                if (TabelaPosetilaca.SelectedItem is not Posetilac posetilac)
                {
                    MessageBox.Show("Izaberite posetioca u tabeli.", "Edit",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                IzmeniPosetiocaWindow dijalog = new IzmeniPosetiocaWindow( new PosetilacController(PosetilacRepository, KupovinaRepository, KnjigaRepository), posetilac);
                dijalog.Owner = this;
                if (dijalog.ShowDialog() == true)
                    OsveziTabeluPosetilaca();
            }
            else if (Tabovi.SelectedItem == TabKnjige)
            {
                if (TabelaKnjiga.SelectedItem is not Knjiga knjiga)
                {
                    MessageBox.Show("Izaberite knjigu u tabeli.", "Edit",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                IzmeniKnjiguWindow dijalog = new IzmeniKnjiguWindow(new KnjigaController(KnjigaRepository), knjiga);
                dijalog.Owner = this;
                if (dijalog.ShowDialog() == true)
                    OsveziTabeluKnjiga();
            }
            else if (Tabovi.SelectedItem == TabAutori)
            {
                if (TabelaAutora.SelectedItem is not Autor autor)
                {
                    MessageBox.Show("Izaberite autora u tabeli.", "Edit",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                IzmeniAutoraWindow dijalog = new IzmeniAutoraWindow(new AutorController(AutorRepository), autor);
                dijalog.Owner = this;
                if (dijalog.ShowDialog() == true)
                    OsveziTabeluAutora();
            }
            else
            {
                MessageBox.Show("Izmena za ovaj tab još nije implementirana.", "Edit",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}