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
    /// Interaction logic for UpdatePrice.xaml
    /// </summary>
    public partial class UpdatePrice : UserControl
    {
       // private static List<SelectService> services = new();
        public UpdatePrice()
        {
            InitializeComponent();
            //DataAccess dataAccess = new DataAccess();
            //services = dataAccess.SelectServ();
            //info.ItemsSource = services;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //if(procent.Text != "")
            //{
            //    if(float.TryParse(procent.Text, out var numproc))
            //    {
            //        DataAccess dataAccess = new DataAccess();
            //        if (info.SelectedIndex == -1) {
            //            dataAccess.UpdateAllPrice(numproc);
            //        }
            //        else
            //        {
            //            dataAccess.UpdatePrice(numproc, services[info.SelectedIndex].id_serv);
            //        }
            //        services = dataAccess.SelectServ();
            //        info.ItemsSource = services;
            //    }
            //}
        }
    }
}
