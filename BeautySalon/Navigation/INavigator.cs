namespace BeautySalon.Navigation
{
    public interface INavigator<TViewModel>
    {
        void Navigate();
    }
    public interface INavigator<TViewModel, TParameter>
    {
        void Navigate(TParameter parameter);
    }
}
