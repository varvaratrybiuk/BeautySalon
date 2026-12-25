using BeautySalon.Navigation;
using BeautySalon.Stores;
using BeautySalon.ViewModels;
using BeautySalon.ViewModels.AuthViewModels;
using BeautySalonDB;
using BeautySalonDB.Models;
using BeautySalonDB.Repositories;
using BeautySalonDB.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace BeautySalon
{
    public partial class App : Application
    {
        private readonly ServiceProvider _serviceProvider;
        private IServiceScope? _applicationScope;

        public App()
        {
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<App>()
                .Build();

            var connectionString = configuration["ConnectionStrings:BeautySalon"];
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException(
                    "Set ConnectionStrings:BeautySalon in user secrets or the environment before starting the application.");

            var services = new ServiceCollection();
            services.AddDbContext<ApplicationConfig>(options => options.UseSqlServer(connectionString));
            services.AddSingleton<MainViewModel>();
            services.AddSingleton((s) => new MainWindow()
            {
                DataContext = s.GetRequiredService<MainViewModel>()
            });

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
            services.AddSingleton<CurrentUserStore>();
            services.AddSingleton<NavigationStore>();

            services.AddScoped<LoginViewModel>();
            services.AddScoped<RegistrationViewModel>();
            services.AddScoped<GreetingViewModel>();

            services.AddSingleton<INavigator<GreetingViewModel>>(sp =>
                 new NavigationService<GreetingViewModel>(
                     sp.GetRequiredService<NavigationStore>(),
                     () => sp.GetRequiredService<GreetingViewModel>()
                 )
            );

            services.AddScoped<INavigator<LoginViewModel>>(serviceProvider =>
                new NavigationService<LoginViewModel>(
                    serviceProvider.GetRequiredService<NavigationStore>(),
                    serviceProvider.GetRequiredService<LoginViewModel>));

            _serviceProvider = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            _applicationScope = _serviceProvider.CreateScope();

            _ = _serviceProvider.GetRequiredService<NavigationStore>();
            var starter = _serviceProvider.GetRequiredService<INavigator<GreetingViewModel>>();
            starter.Navigate();

            var mainWindow = _applicationScope.ServiceProvider.GetRequiredService<MainWindow>();
            MainWindow = mainWindow;
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _applicationScope?.Dispose();
            _serviceProvider.Dispose();
            base.OnExit(e);
        }
    }
}
