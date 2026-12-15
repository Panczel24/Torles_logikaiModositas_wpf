using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Torles_logikaiModositas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int selectedId;
        private bool selectedavailable;

        public MainWindow()
        {

            InitializeComponent();
            try
            {
                dgBooks.ItemsSource = Database.GetBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("nem sikerült kapcsolódni az adatbázishoz\n" + ex.Message, "adatbázishiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            Application.Current.Shutdown();

        }

        private void btnAvailable_Click(object sender, RoutedEventArgs e)
        {
            if (dgBooks.SelectedItem is Book konyv)
            {
                bool ujAllapot = !konyv.Available;
                Database.UpdateBook(konyv.Id, ujAllapot);
                dgBooks.ItemsSource = Database.GetBooks();
                MessageBox.Show("sikeres módosítás", "siker", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("előpször válaaszon ki könyvet", "figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgBooks.SelectedItem is Book konyv)
            {
                MessageBoxResult valasz =  MessageBox.Show("biztos ki akarod törölni?", "megerősítés", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if(valasz == MessageBoxResult.Yes)
                {
                    Database.Delete(konyv.Id);
                    dgBooks.ItemsSource = Database.GetBooks();
                    MessageBox.Show("sikeres törlés", "törlés", MessageBoxButton.OK, MessageBoxImage.Information);
                }

            }
            else
            {
                MessageBox.Show("előpször válaaszon ki könyvet", "figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void dgBooks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(dgBooks.SelectedItem is Book konyv)
            {
                selectedId = konyv.Id;
                selectedavailable = konyv.Available;
                btnAvailable.Content = selectedavailable ? "Kölcsönözhető" : "nem kölcsönözhető";
            }
            else
            {
                btnAvailable.Content = "Kölcsönözhető";
            }
        }
    }
}