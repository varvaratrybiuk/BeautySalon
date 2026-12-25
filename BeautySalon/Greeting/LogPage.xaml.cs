using BeautySalon.ViewModels.AuthViewModels;
using System.Windows;
using System.Windows.Controls;

namespace BeautySalon
{
    public partial class LogPage : UserControl
    {
        public LogPage()
        {
            InitializeComponent();
        }

        public LogPage(LoginViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }

        private void PasswordInput_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel viewModel && sender is PasswordBox passwordBox)
                viewModel.Password = passwordBox.Password;
        }

        private void PasswordVisibility_Changed(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel viewModel)
                PasswordInput.Password = viewModel.Password;
        }
    }
}
