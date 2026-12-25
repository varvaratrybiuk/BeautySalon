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
using BeautySalonDB;

namespace BeautySalon.Customer
{
    /// <summary>
    /// Interaction logic for ChangeInform.xaml
    /// </summary>
    public partial class ChangeInform : UserControl
    {
       // private string WindowTitle => Window.GetWindow(this)?.Title ?? string.Empty;

        public ChangeInform()
        {
            InitializeComponent();
            //DataAccess data = new DataAccess();
           
            //this.DataContext = data.SelectCustomer(User.id);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //if(name.Text != "" && lastname.Text != "" && phonenumber.Text != "" && birthday.SelectedDate.HasValue)
            //{
            //    DataAccess data = new DataAccess();
            //    if(data.UpdateCustomerData(name.Text, lastname.Text, phonenumber.Text, birthday.SelectedDate.Value, User.id))
            //    {
            //        User.UpdateName(name.Text, lastname.Text, birthday.SelectedDate.Value);
            //        MessageBox.Show("Зміни успішно додано!", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Information);
            //        MainWindow window = (MainWindow)Window.GetWindow(this);
            //        window.FullNameBlock.Text = User.FullName;
            //    }
            //    else
            //        MessageBox.Show("Номер телефону не задовільняє форму (000)-000-00-00", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            //}
            //else
            //{
            //    MessageBox.Show("Не всі поля заповнені!", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            //}
        }
    }
}
