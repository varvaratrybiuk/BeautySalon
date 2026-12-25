using BeautySalon.Customer;
using BeautySalonDB;
using System.Windows;
using System.Windows.Controls;

namespace BeautySalon
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        //public void ShowCustomerDashboard()
        //{
        //    FullNameBlock.Text = User.FullName;
        //    Menu.ItemsSource = new List<string>
        //    {
        //        "Додати замовлення",
        //        "Переглянути замовлення",
        //        "Оновити дані",
        //        "Статистика",
        //        "Видалити замовлення"
        //    };
        //    Dashboard.Visibility = Visibility.Visible;
        //    LoginHost.Visibility = Visibility.Collapsed;
        //    Menu.SelectedIndex = 0;
        //}

        //private void close_click(object sender, RoutedEventArgs e)
        //{
        //    Close();
        //}

        //private void Menu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    Orders.Content = Menu.SelectedIndex switch
        //    {
        //        0 => new MakeanOrder(),
        //        1 => new SeeMyAllOrders(),
        //        2 => new ChangeInform(),
        //        3 => new StatisticC(),
        //        4 => new DeleteOrder(),
        //        _ => null
        //    };
        //}
    }
}
