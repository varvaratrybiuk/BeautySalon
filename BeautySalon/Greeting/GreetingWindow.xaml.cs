using BeautySalon.ViewModels.AuthViewModels;
using System.Windows;
using System.Windows.Controls;

namespace BeautySalon
{
    public partial class GreetingView : UserControl
    {
        public GreetingView()
        {
            InitializeComponent();
        }

        private void close_click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }
    }
}
