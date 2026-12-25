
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

namespace BeautySalon.Customer
{
    /// <summary>
    /// Interaction logic for DeleteOrder.xaml
    /// </summary>
    public partial class DeleteOrder : UserControl
    {
       // private string WindowTitle => Window.GetWindow(this)?.Title ?? string.Empty;

      //  public static List<SeeMyOrders> delorder = new List<SeeMyOrders>();
        //public static int selectedrowindex;
        public DeleteOrder()
        {
            InitializeComponent();
            //DataAccess data = new();
            //delorder = data.SeeMyAllOrders(User.id);
            //orders.ItemsSource = delorder;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //DataAccess data = new();
            //selectedrowindex = orders.SelectedIndex;
            //if(selectedrowindex != -1)
            //{
            //    data.DeleteOrder(delorder[selectedrowindex].id_ord);
            //    MessageBox.Show("Видалення успішне", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            //    delorder = data.SeeMyAllOrders(User.id);
            //    orders.ItemsSource = delorder;
            //}
        }
    }
}
