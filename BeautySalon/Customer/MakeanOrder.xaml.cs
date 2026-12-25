using BeautySalonDB;
using BeautySalonDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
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
    /// Interaction logic for MakeanOrder.xaml
    /// </summary>
    public partial class MakeanOrder : UserControl
    {
        //private string WindowTitle => Window.GetWindow(this)?.Title ?? string.Empty;

        //private static DataAccess data = new DataAccess();
        //private static List<SelectService> services = new();
        //private static List<SalonWorkSelect> works = new();
        public MakeanOrder()
        {
            InitializeComponent();
            //CityCombo.ItemsSource = data.City().Select(s => s.Salonstreet).ToList();
            //CityCombo.SelectedIndex = 0;
            //services = data.SelectServ();
            //ServiceCombo.ItemsSource = services.Select(n => n.nameserv).ToList();
        }

        private void CityCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //var city_id = data.City().Select(i => i.id_salon).ToList();
            //works = data.SalonWorkers(city_id[CityCombo.SelectedIndex]);
            //WorkerCombo.ItemsSource = works.Select(f => f.FullName).ToList();
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            //DateTime date;
            //if (DateTime.TryParse(timebox.Text, out DateTime time))
            //{
            //    if (proceduradate.SelectedDate.HasValue)
            //    {
            //        date = proceduradate.SelectedDate.Value.Date + time.TimeOfDay;
            //        string mes = data.MakeanOrder(User.id, date, 0, services[ServiceCombo.SelectedIndex].id_serv, works[WorkerCombo.SelectedIndex].id_work);
            //        MessageBox.Show(mes + $" Ціна без знижки: {services[ServiceCombo.SelectedIndex].price}", WindowTitle, MessageBoxButton.OK);
            //    }
            //    else
            //    {
            //        MessageBox.Show("Не обрано дату", WindowTitle, MessageBoxButton.OK);
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Час неправильного формату. Формат HH:MM", WindowTitle, MessageBoxButton.OK);
            //}
        }

        private void proceduradate_Loaded(object sender, RoutedEventArgs e)
        {
            //Calendar calendar = sender as Calendar;
            //if(calendar != null)
            //{
            //    calendar.DisplayDateStart = DateTime.Today.AddDays(1);
            //}
        }
    }
}
