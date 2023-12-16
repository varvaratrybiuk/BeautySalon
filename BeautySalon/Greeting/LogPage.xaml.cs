using BeautySalon.Manager;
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

namespace BeautySalon
{
    /// <summary>
    /// Interaction logic for LogPage.xaml
    /// </summary>
    public partial class LogPage : Page
    {
        public LogPage()
        {
            InitializeComponent();
        }

        private void LogMe_Click(object sender, RoutedEventArgs e)
        {
            DataAccess data = new DataAccess();
            if (!string.IsNullOrEmpty(firstname.Text) &&
               !string.IsNullOrEmpty(lastname.Text) &&
               !string.IsNullOrEmpty(phonenumber.Text))
            {
                if (worker.IsChecked.HasValue && worker.IsChecked.Value && data.ContainsWorkersLog(firstname.Text, lastname.Text, phonenumber.Text))
                {
                    data.InitializationUser(0);
                   
                    if (data.IsItManager(firstname.Text, lastname.Text, phonenumber.Text))
                    {
                        ManagerWindow window = new ManagerWindow();
                        window.Show();
                    }
                    else
                    {
                        WorkerWindow window = new WorkerWindow();
                        window.Show();
                    }
                    Application.Current.Windows[0].Close();

                }
                else if (!(worker.IsChecked.HasValue && worker.IsChecked.Value) && data.ContainsCustomersLog(firstname.Text, lastname.Text, phonenumber.Text))
                {
                    data.InitializationUser(1);
                    MainWindow window = new MainWindow();
                    Application.Current.Windows[0].Close();
                    window.Show();
                }
                else
                {
                    MessageBox.Show("Немає даного користувача!", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
             else
             {
                MessageBox.Show("Ви пропустили заповнити поле!", WindowTitle, MessageBoxButton.OK, MessageBoxImage.Error);
             }
        }
           
}   }


   
