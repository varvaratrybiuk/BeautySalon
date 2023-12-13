using BeautySalonDB;
using BeautySalonDB.Models;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BeautySalon
{
    /// <summary>
    /// Interaction logic for SeeMyAllOrders.xaml
    /// </summary>
    public partial class SeeMyAllOrders : Page
    {
        public static List<SeeMyOrders> seeMyOrders  = new List<SeeMyOrders>();
        public SeeMyAllOrders()
        {
            InitializeComponent();

           
        }

        private void datechoose_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            DataAccess data = new();
            seeMyOrders = data.SeemyOrders(User.id, datechoose.SelectedDate.Value);
            orders.ItemsSource = seeMyOrders;
        }

        private void All_Click(object sender, RoutedEventArgs e)
        {
            DataAccess data = new();
            seeMyOrders = data.SeeMyAllOrders(User.id);
            orders.ItemsSource = seeMyOrders;
            
        }
    }
}
