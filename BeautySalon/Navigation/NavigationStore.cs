using CommunityToolkit.Mvvm.ComponentModel;

namespace BeautySalon.Navigation
{

    public class NavigationStore
    {
        private ObservableObject? _currentViewModel;
        public ObservableObject? CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                if (ReferenceEquals(_currentViewModel, value))
                    return;

                _currentViewModel = value;
                OnCurrentViewModelChanged();
            }
        }
        public event Action? CurrentViewModelChanged;

        private void OnCurrentViewModelChanged()
        {
            CurrentViewModelChanged?.Invoke();
        }
    }
}
