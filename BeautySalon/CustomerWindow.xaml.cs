using System.Text;
using BeautySalonDB;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.VisualBasic;

namespace BeautySalon
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            FullNameBlock.Text = User.FullName;
            Menu.ItemsSource = new List<string> { "Додати замовлення", "Переглянути замовлення" };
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
                Orders.Content = new MakeanOrder();

            }
            else
            {
                Orders.Content = new SeeMyAllOrders();
            }
        }

       
    }
}