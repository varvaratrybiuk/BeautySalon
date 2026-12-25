using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using BeautySalonDB;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using BeautySalonDB.Models;


namespace BeautySalon.Manager
{
    /// <summary>
    /// Interaction logic for UpdateWorker.xaml
    /// </summary>
    public partial class UpdateWorker : UserControl
    {
        //private string WindowTitle => Window.GetWindow(this)?.Title ?? string.Empty;

        //List<SalonWorkSelect> workers = new();
        public UpdateWorker()
        {
            InitializeComponent();
            //DataAccess data = new DataAccess();
            //workers = data.SelectAllWorker();
            //sworker.ItemsSource = workers.Select(ln => ln.FullName);
            //sworker.SelectedIndex = 0;
            //this.DataContext = data.SelectWorker(workers[sworker.SelectedIndex].id_work);
        }

        private void update_Click(object sender, RoutedEventArgs e)
        {
            //if (name.Text != "" && lastname.Text != "" && phonenumber.Text != "" && birthday.SelectedDate.HasValue)
            //{
            //    DataAccess data = new DataAccess();
            //    if (data.UpdateWorkerData(name.Text, lastname.Text, phonenumber.Text, birthday.SelectedDate.Value, workers[sworker.SelectedIndex].id_work))
            //    {
            //        MessageBox.Show("Зміни успішно додано!", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            //        workers = data.SelectAllWorker();
            //        sworker.ItemsSource = workers.Select(ln => ln.FullName);
            //    }
            //    else
            //        MessageBox.Show("Номер телефону не задовільняє форму (000)-000-00-00", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            //}
            //else
            //{
            //    MessageBox.Show("Не всі поля заповнені!", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            //}
        }

        private void sworker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //DataAccess data = new DataAccess();
            //if(sworker.SelectedIndex != -1)
            //    this.DataContext = data.SelectWorker(workers[sworker.SelectedIndex].id_work);
        }
    }
}
