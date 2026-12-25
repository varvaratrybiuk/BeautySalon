using BeautySalon.ViewModels.AuthViewModels;
using System.Windows.Controls;

namespace BeautySalon
{
    public partial class RegPage : UserControl
    {
        public RegPage()
        {
            InitializeComponent();
        }

        public RegPage(RegistrationViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }

        private void PasswordInput_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is RegistrationViewModel viewModel && sender is PasswordBox passwordBox)
                viewModel.Password = passwordBox.Password;
        }

        private void PasswordVisibility_Changed(object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is RegistrationViewModel viewModel)
                PasswordInput.Password = viewModel.Password;
        }
    }
}
