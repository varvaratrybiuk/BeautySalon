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
using BeautySalonDB.Models;
using System.Windows.Markup;
using System.Windows.Automation;

namespace BeautySalon.Worker
{
    /// <summary>
    /// Interaction logic for AddOrder.xaml
    /// </summary>
    public partial class AddOrder : UserControl
    {
       // private string WindowTitle => Window.GetWindow(this)?.Title ?? string.Empty;

       //private static List<SelectService> services = new();
        public AddOrder()
        {
            InitializeComponent();
            //DataAccess data = new DataAccess();
            //services = data.SelectServ();
            //ServiceCombo.ItemsSource = services.Select(n => n.nameserv).ToList();
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            //DataAccess data = new DataAccess();
            //if(cname.Text != null && clastname.Text != null && cphone.Text != null)
            //{
            //    DateTime date;
            //    if (DateTime.TryParse(timebox.Text, out DateTime time))
            //    {
            //        if (data.ContainsCustomersLog(cname.Text, clastname.Text, cphone.Text))
            //        {
            //            var cus = data.ReturnCusIdBirth(cname.Text, clastname.Text, cphone.Text);
            //            date = proceduradate.SelectedDate.Value.Date + time.TimeOfDay;
            //            string mes = data.MakeanOrder(cus.id_cus, date, 0, services[ServiceCombo.SelectedIndex].id_serv, User.id);
            //            MessageBox.Show(mes);
            //        }
            //        else
            //        {
            //            MessageBoxResult result = MessageBox.Show("Такого клієнта не існує! Хочете додати?", WindowTitle, MessageBoxButton.YesNo, MessageBoxImage.Error);

            //            if (result == MessageBoxResult.Yes)
            //            {
            //                WorkerWindow window = (WorkerWindow)Window.GetWindow(this);
            //                var Reg = new RegPage();
            //                window.Orders.Content = Reg;
            //                Reg.firstname.Text = cname.Text;
            //                Reg.lastname.Text = clastname.Text;
            //                Reg.phonenumber.Text = cphone.Text;
                            
            //            }
            //        }
            //    }
            //    else
            //    {
            //        MessageBox.Show("Некоректний час!", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Заповніть всі поля!", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            //}
            
        }

        private void proceduradate_Loaded(object sender, RoutedEventArgs e)
        {
            //Calendar calendar = sender as Calendar;
            //if (calendar != null)
            //{
            //    calendar.DisplayDateStart = DateTime.Today.AddDays(1);
            //}
        }
    }
}
