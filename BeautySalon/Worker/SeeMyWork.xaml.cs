using BeautySalonDB;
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

namespace BeautySalon.Worker
{
    /// <summary>
    /// Interaction logic for SeeMyWork.xaml
    /// </summary>
    public partial class SeeMyWork : Page
    {
        public static List<MyWork> works = new() ;
        public SeeMyWork()
        {
            InitializeComponent();
        }

        private void datechoose_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            DataAccess data = new();
            if (datechoose.SelectedDate.Value != null)
            {
                works = data.SeeMyWork(User.id, datechoose.SelectedDate.Value);
                orders.ItemsSource = works;
            }
        }

        private void All_Click(object sender, RoutedEventArgs e)
        {
            DataAccess data = new();
                works = data.SeeMyAllWork(User.id);
                orders.ItemsSource = works;
        }
    }
}

