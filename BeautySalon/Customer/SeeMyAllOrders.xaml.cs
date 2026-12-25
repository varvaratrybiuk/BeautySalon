
using System.Windows;
using System.Windows.Controls;


namespace BeautySalon
{
    /// <summary>
    /// Interaction logic for SeeMyAllOrders.xaml
    /// </summary>
    public partial class SeeMyAllOrders : UserControl
    {
       // public static List<SeeMyOrders> seeMyOrders  = new List<SeeMyOrders>();
        public SeeMyAllOrders()
        {
            InitializeComponent();

           
        }

        private void datechoose_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            //DataAccess data = new();
            //seeMyOrders = data.SeemyOrders(User.id, datechoose.SelectedDate.Value);
            //orders.ItemsSource = seeMyOrders;
        }

        private void All_Click(object sender, RoutedEventArgs e)
        {
            //DataAccess data = new();
            //seeMyOrders = data.SeeMyAllOrders(User.id);
            //orders.ItemsSource = seeMyOrders;
            
        }
    }
}
