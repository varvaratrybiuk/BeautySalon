using BeautySalon.Customer;
using BeautySalon.Worker;
using BeautySalonDB;
using BeautySalonDB.Procedures;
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


namespace BeautySalon
{
    /// <summary>
    /// Interaction logic for WorkerWindow.xaml
    /// </summary>
    public partial class WorkerWindow : Window
    {
        public WorkerWindow()
        {
            InitializeComponent();
            FullNameBlock.Text = User.FullName;
            Menu.ItemsSource = new List<string> { "Переглянути роботи", "Додати замолення", "Статистика" };
            Menu.SelectedIndex = 0;
        }

        private void close_click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Menu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Menu.SelectedIndex == 0)
            {
                Orders.Content = new SeeMyWork();

            }
            else if(Menu.SelectedIndex == 1)
            {
                Orders.Content = new AddOrder();
            }
            else if(Menu.SelectedIndex == 2) 
            {
                Orders.Content = new StatisticW();
            }
        }
    }
}
