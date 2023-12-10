using BeautySalonDB;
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
    public partial class MakeanOrder : Page
    {
        private DataAccess data = new DataAccess();
        
        public MakeanOrder()
        {
            InitializeComponent();
            CityCombo.ItemsSource = data.City().Select(s => s.Salonstreet).ToList();
            CityCombo.SelectedIndex = 0;
            
        }

        private void CityCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var city_id = data.City().Select(i => i.id_salon).ToList();
            WorkerCombo.ItemsSource = data.SalonWorkers(city_id[CityCombo.SelectedIndex]);
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            DateTime date;
            if (DateTime.TryParse(timebox.Text, out DateTime time))
            {

                if (proceduradate.SelectedDate.HasValue)
                {
                    date = proceduradate.SelectedDate.Value.Date + time.TimeOfDay;
                    
                }
                else
                {
                    MessageBox.Show("Не обрано дату", WindowTitle, MessageBoxButton.OK);
                }
            }
            else
            {
                MessageBox.Show("Час неправильного формату. Формат HH:MM", WindowTitle, MessageBoxButton.OK);
            }
        }
    }
}
