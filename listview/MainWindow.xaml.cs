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
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace listview
{
    /// <summary>
    /// Logika interakcji dla klasy MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<dane> danee = null;
        public MainWindow()
        {
            InitializeComponent();
            Wiazanie();
        }
        private void Wiazanie()
        {
            danee = new ObservableCollection<dane>();
            danee.Add(new dane("x1", "okno", 150, "plock"));
            danee.Add(new dane("x2", "komin", 600, "warszawa"));
            danee.Add(new dane("x3", "ziemniak", 100, "sierpc"));
            lvLista.ItemsSource = danee;
            CollectionView CV = (CollectionView)CollectionViewSource.GetDefaultView(lvLista.ItemsSource);
            CV.SortDescriptions.Add(new SortDescription("miasto", ListSortDirection.Ascending));
            CV.SortDescriptions.Add(new SortDescription("nazwa", ListSortDirection.Ascending));
            CV.Filter = Filtrowanie;
        }
        private bool Filtrowanie(object item)
        {
            if (string.IsNullOrEmpty(filtr.Text))
                return true;
            else
                return ((item as dane).nazwa.IndexOf(filtr.Text, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private void filtr_TextChanged(object sender, TextChangedEventArgs e)
        {
            CollectionViewSource.GetDefaultView(lvLista.ItemsSource).Refresh();
        }

        private void lvLista_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Window1 w1 = new Window1(this);
            w1.ShowDialog();
        }

        private void Usun_Click(object sender, RoutedEventArgs e)
        {
            dane d = lvLista.SelectedItem as dane;
            if (d != null) {
                MessageBoxResult result = MessageBox.Show("Czy na pewno chcesz usunąć ten element? " + d.ToString() + "?", "Usuwanie elementu" , MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    danee.Remove(d);
                }
            } 

        }
    }
}