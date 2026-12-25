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
    /// Interaction logic for CityandCusStatistic.xaml
    /// </summary>
    public partial class CityandCusStatistic : UserControl
    {
        //private static List<SelectCustomerName> name = new();
        //private static List<SelectLocation> city = new();
        public CityandCusStatistic()
        {
            InitializeComponent();
            //List<string> cat = new List<string> { "Місто", "Клієнт"};
            //category.ItemsSource = cat;
        }

        private void category_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //DataAccess dataAccess = new DataAccess();
           
            //if (category.SelectedIndex == 0)
            //{
            //    city = dataAccess.City();
            //    cityorcustomer.ItemsSource = city.Select(c => c.Salonstreet);
      
            //}
            //else
            //{
            //    name = dataAccess.SelectCustomerNames();
            //    cityorcustomer.ItemsSource = name.Select(n => n.FullName);
            //}
           
        }

        private void cityorcustomer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //DataAccess dataAccess = new DataAccess();
         
            //if (category.SelectedIndex == 0 )
            //{
            //    if (city != null && cityorcustomer.SelectedIndex != -1)
            //    {
            //        info.ItemsSource = dataAccess.GetAveragePriceByCity(city[cityorcustomer.SelectedIndex].id_salon);
            //    }
            //}
            //else
            //{
            //    if(name != null && cityorcustomer.SelectedIndex != -1)
            //    {
            //        info.ItemsSource = dataAccess.GetAveragePriceByCustomer(name[cityorcustomer.SelectedIndex].id_cus);
            //    }
                
            //}
        }
    }
}
