using BeautySalonDB;
using BeautySalonDB.Models;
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

namespace BeautySalon.Manager
{
    /// <summary>
    /// Interaction logic for DeleteWorker.xaml
    /// </summary>
    public partial class DeleteWorker : UserControl
    {
        //private string WindowTitle => Window.GetWindow(this)?.Title ?? string.Empty;

      //  private static List<SalonWorkSelect> sworker = new List<SalonWorkSelect>();
        public DeleteWorker()
        {
            InitializeComponent();
            //DataAccess data = new DataAccess();
            //sworker = data.SelectAllWorker();
            //worker.ItemsSource = sworker.Select(ln => ln.FullName);
            //worker.SelectedIndex = 0;
            //info.ItemsSource = data.GetAveragePriceByWorker(sworker[worker.SelectedIndex].id_work);
        }

        private void worker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //DataAccess data = new DataAccess();
            //if(worker.SelectedIndex != -1)
            //    info.ItemsSource = data.GetAveragePriceByWorker(sworker[worker.SelectedIndex].id_work);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //DataAccess data = new DataAccess();
            //MessageBoxResult result = MessageBox.Show($"Ви впевнені що хочете видалити {sworker[worker.SelectedIndex].FullName} ?", WindowTitle, MessageBoxButton.YesNo, MessageBoxImage.Error);
            //if (result == MessageBoxResult.Yes)
            //{
            //    data.DeleteWorker(sworker[worker.SelectedIndex].id_work);
            //    sworker = data.SelectAllWorker();
            //    worker.ItemsSource = sworker.Select(ln => ln.FullName);
            //}
            
        }
    }
}
