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

namespace BeautySalon.Worker
{
    /// <summary>
    /// Interaction logic for StatisticW.xaml
    /// </summary>
    public partial class StatisticW : UserControl
    {
        //private static decimal price = 0;
        //private static List<string> names;
        public StatisticW()
        {
            InitializeComponent();
            //DataAccess dataAccess = new DataAccess();
            //names = dataAccess.SelectServ().Select(n => n.nameserv).ToList();
            //Serv.ItemsSource = names;
            //info.ItemsSource = dataAccess.WorkerStats(User.id, ref price);
            //Sum.Text = price.ToString();
        }

        private void Serv_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            //DataAccess dataAccess = new DataAccess();
            //info.ItemsSource = dataAccess.WorkerServStats(User.id, ref price, names[Serv.SelectedIndex]);
            //Sum.Text = price.ToString();

            
            
       
        }
    }
}
