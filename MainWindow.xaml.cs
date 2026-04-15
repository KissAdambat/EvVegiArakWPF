using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
using Newtonsoft.Json;

namespace EvVegiArakWPF
{
    public partial class MainWindow : Window
    {
        private List<Termek> termekek = new List<Termek>();
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            string json = File.ReadAllText("TermekekArai.json");

            termekek = JsonConvert.DeserializeObject<List<Termek>>(json);

            arakdg.ItemsSource = termekek;
        }

        private void arakdg_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            torlesbtn.IsEnabled = arakdg.SelectedItem != null;
        }

        private void torlesbtn_Click(object sender, RoutedEventArgs e)
        {
            if (arakdg.SelectedItem != null)
            {
                Termek kivalasztott = (Termek)arakdg.SelectedItem;

                termekek.Remove(kivalasztott);

                string json = JsonConvert.SerializeObject(termekek, Formatting.Indented);
                File.WriteAllText("TermekekArai.json", json);

                arakdg.ItemsSource = null;
                arakdg.ItemsSource = termekek;

                torlesbtn.IsEnabled = false;
                MessageBox.Show("Sikeres törlés!");
            }
            else
            {
                MessageBox.Show("Nincs kijelölt elem!");
            }
        }

        private void felvitbtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int kod = int.Parse(kodtxt.Text);

                if (termekek.Any(t => t.Kod == kod))
                {
                    MessageBox.Show("Már létezik ilyen kód!");

                    kodtxt.Focus();
                    kodtxt.SelectAll();

                    return;
                }

                Termek uj = new Termek
                {
                    Kod = kod,
                    Megnevezes = nametxt.Text,
                    Szeptember = int.Parse(szeptembertxt.Text),
                    Oktober = int.Parse(oktobertxt.Text),
                    November = int.Parse(novembertxt.Text),
                    December = int.Parse(decembertxt.Text)
                };

                termekek.Insert(0, uj);

                string json = JsonConvert.SerializeObject(termekek, Formatting.Indented);
                File.WriteAllText("TermekekArai.json", json);

                arakdg.ItemsSource = null;
                arakdg.ItemsSource = termekek;

                kodtxt.Clear();
                nametxt.Clear();
                szeptembertxt.Clear();
                oktobertxt.Clear();
                novembertxt.Clear();
                decembertxt.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CsakSzam_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out _);
        }

        private void CsakSzam_Paste(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));

                if (!int.TryParse(text, out _))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }
    }
}
