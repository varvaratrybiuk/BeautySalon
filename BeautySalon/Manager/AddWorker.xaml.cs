using BeautySalon.ViewModels.ManagerViewModels;
using System.Windows.Controls;

namespace BeautySalon.Manager;

public partial class AddWorker : UserControl
{
    public AddWorker()
    {
        InitializeComponent();
    }

    private void InitialPassword_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (DataContext is ManagerAddWorkerViewModel viewModel && sender is PasswordBox passwordBox)
            viewModel.InitialPassword = passwordBox.Password;
    }
}

