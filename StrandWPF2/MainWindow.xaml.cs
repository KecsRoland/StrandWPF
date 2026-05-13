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
using System.IO;
using Microsoft.Win32;

namespace StrandWPF2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Furdo> Strandok = new List<Furdo>();
        public MainWindow()
        {
            InitializeComponent();

            string[] adatok = File.ReadAllLines("strandadatok.txt");

            for (int i = 1; i < adatok.Length; i++)
            {
                Strandok.Add(new Furdo(adatok[i]));
            }

            Tablazat.ItemsSource = Strandok;
        }

        private void Mentes(object sender, RoutedEventArgs e)
        {
            if (Tablazat.SelectedItem is Furdo kivalasztottFurdo)
            {
                var sfd = new SaveFileDialog();
                sfd.FileName = kivalasztottFurdo.Nev +".txt";

                if (sfd.ShowDialog() == true)
                {
                    string mentendo = $"{kivalasztottFurdo.Nev}\nCim: {kivalasztottFurdo.Cim}\nÁr:{kivalasztottFurdo.Ar}\nHőfok:{kivalasztottFurdo.Vizhofok}";
                    File.WriteAllText(sfd.FileName, mentendo);
                }
            }
            else
            {
                MessageBox.Show("Nem menthető, amíg nincs kiválasztva semmi!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Vonal(object sender, SelectionChangedEventArgs e)
        {
            if (Tablazat.SelectedItem is Furdo kivalasztottFurdo)
            {
                Bar.Value = kivalasztottFurdo.Vizhofok;
                Nevbe.Text = kivalasztottFurdo.Nev;
                Cimbe.Text = kivalasztottFurdo.Cim;
                Arbe.Text = kivalasztottFurdo.Ar.ToString();
                Vizhofokbe.Text = kivalasztottFurdo.Vizhofok.ToString();
            }
        }
    }
}