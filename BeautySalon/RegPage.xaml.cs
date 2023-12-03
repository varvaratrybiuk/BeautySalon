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
using Microsoft.Extensions.Logging;
using Microsoft.SqlServer.Server;

namespace BeautySalon
{
    /// <summary>
    /// Interaction logic for RegPage.xaml
    /// </summary>
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
        }

        private void RegMe_Click(object sender, RoutedEventArgs e)
        {
           DataAccess data = new DataAccess();
           DateOnly bdate;
            if (!string.IsNullOrEmpty(firstname.Text) &&
                !string.IsNullOrEmpty(lastname.Text) &&
                !string.IsNullOrEmpty(phonenumber.Text) &&
                !string.IsNullOrEmpty(birthday.Text))
            {
                if (DateOnly.TryParse(birthday.Text, out bdate))
                {
                    if (!data.ContainsCustomersReg(firstname.Text, lastname.Text, phonenumber.Text))
                    {
                        data.InsertCustomerData(firstname.Text, lastname.Text, phonenumber.Text, bdate);
                        MessageBox.Show("Тепер ви можете зайти у свій кабінет!", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                       
                    }
                    else
                    {
                        MessageBox.Show("Ваш обліковий запис вже існує", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Некоректно встановлено дату народження", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else
            {
                MessageBox.Show("Ви пропустили заповнити поле!", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
    }
}
