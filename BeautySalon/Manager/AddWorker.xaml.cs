using BeautySalonDB;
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
    /// Interaction logic for AddWorker.xaml
    /// </summary>
    public partial class AddWorker : UserControl
    {
        //private string WindowTitle => Window.GetWindow(this)?.Title ?? string.Empty;

        //private static List<SelectLocation> locations = new();
        public AddWorker()
        {
            InitializeComponent();
            //DataAccess data = new DataAccess();
            //locations = data.City();
            //city.ItemsSource = locations.Select(n => n.Salonstreet);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //DataAccess data = new DataAccess();
          
            //if (!string.IsNullOrEmpty(name.Text) &&
            //    !string.IsNullOrEmpty(lastname.Text) &&
            //    !string.IsNullOrEmpty(phonenumber.Text) &&
            //    !string.IsNullOrEmpty(position.Text) &&
            //    birth.SelectedDate.HasValue)
            //{
            //        if (!data.ContainsWorkersReg(name.Text, lastname.Text, phonenumber.Text))
            //        {
            //            if (data.InsertWorkerData(name.Text, lastname.Text, phonenumber.Text, birth.SelectedDate.Value, position.Text, locations[city.SelectedIndex].id_salon))
            //                    MessageBox.Show("Створення клієнта вдалося!", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            //                else
            //                    MessageBox.Show("Номер телефону не задовільняє форму (000)-000-00-00", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            //        }
            //        else
            //        {
            //            MessageBox.Show("Даний працівник вже працює", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            //        }
            //}
            //else
            //{
            //    MessageBox.Show("Ви пропустили заповнити поле!", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            //}
        }
    }
}
