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
using static Azure.Core.HttpHeader;

namespace BeautySalon.Customer
{
    /// <summary>
    /// Interaction logic for Statistic.xaml
    /// </summary>
    public partial class Statistic : Page
    {
        private decimal price = 0;
        private List<string> names;
        public Statistic()
        {
            InitializeComponent();
            DataAccess dataAccess = new DataAccess();
            names = dataAccess.SelectServ();
            Serv.ItemsSource = names;
            info.ItemsSource = dataAccess.CustomerStats(User.id, ref price);
            Sum.Text = price.ToString();
        }

        private void Serv_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataAccess dataAccess = new DataAccess();
            info.ItemsSource = dataAccess.ServStats(User.id, ref price, names[Serv.SelectedIndex]);
            Sum.Text = price.ToString();
        }
    }
}
