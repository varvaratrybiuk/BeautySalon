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

namespace BeautySalon
{
    /// <summary>
    /// Interaction logic for SeeMyAllOrders.xaml
    /// </summary>
    public partial class SeeMyAllOrders : Page
    {
        public SeeMyAllOrders()
        {
            InitializeComponent();
            

        }

        private void datechoose_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            orders.ItemsSource = null;
            DataAccess data = new();
            if(datechoose.SelectedDate.Value != null)
            {
                orders.ItemsSource = data.SeemyOrders(User.id, datechoose.SelectedDate.Value);
            }
        }
    }
}
