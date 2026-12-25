using BeautySalon.Customer;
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
using System.Windows.Shapes;

namespace BeautySalon.Manager
{
    /// <summary>
    /// Interaction logic for ManagerWindow.xaml
    /// </summary>
    public partial class ManagerWindow : Window
    {
        public ManagerWindow()
        {
            InitializeComponent();
            //FullNameBlock.Text = User.FullName;
            //Menu.ItemsSource = new List<string> { "Додати робітника", "Переглянути статистику по містам і клієнтам", "Оновити дані працівника", "Видалити працівника", "Оновити ціни" };
            //Menu.SelectedIndex = 0;
        }

        private void close_click(object sender, RoutedEventArgs e)
        {
            //this.Close();
        }

        private void Menu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (Menu.SelectedIndex == 0)
            //{
            //    Content.Content = new AddWorker();

            //}
            //else if (Menu.SelectedIndex == 1)
            //{
            //    Content.Content = new CityandCusStatistic();
            //}
            //else if (Menu.SelectedIndex == 2)
            //{
            //    Content.Content = new UpdateWorker();
            //}
            //else if (Menu.SelectedIndex == 3)
            //{
            //    Content.Content = new DeleteWorker();
            //}
            //else
            //{
            //    Content.Content = new UpdatePrice();
            //}
        }
    }
}
