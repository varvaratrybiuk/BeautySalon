using BeautySalon.Guards;
using BeautySalon.Navigation;
using BeautySalon.Services;
using BeautySalon.Stores;
using BeautySalon.ViewModels;
using BeautySalon.ViewModels.AuthViewModels;
using BeautySalon.ViewModels.CustomerViewModels;
using BeautySalon.ViewModels.ManagerViewModels;
using BeautySalon.ViewModels.WorkerViewModels;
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
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<ISalonLocationRepository, SalonLocationRepository>();
            services.AddScoped<ISalonWorkerRepository, SalonWorkerRepository>();
            services.AddScoped<IServiceRepository, ServiceRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
            services.AddScoped<ISessionGuard, SessionGuard>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IAppointmentService, BeautySalon.Services.AppointmentService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IStaffManagementService, StaffManagementService>();
            services.AddScoped<ISalonManagementService, SalonManagementService>();
            services.AddSingleton<CurrentUserStore>();
            services.AddSingleton<NavigationStore>();

            services.AddScoped<LoginViewModel>();
            services.AddScoped<RegistrationViewModel>();
            services.AddScoped<GreetingViewModel>();
            services.AddScoped<BookAppointmentViewModel>();
            services.AddScoped<ChangeInfoViewModel>();
            services.AddScoped<SeeAllMyOrdersViewModel>();
            services.AddScoped<DeleteOrderViewModel>();
            services.AddScoped<CustomerStatisticViewModel>();
            services.AddScoped<CustomerWindowViewModel>();
            services.AddScoped<WorkerScheduleViewModel>();
            services.AddScoped<WorkerAddAppointmentViewModel>();
            services.AddScoped<WorkerStatisticViewModel>();
            services.AddScoped<WorkerWindowViewModel>();
            services.AddScoped<ManagerAddWorkerViewModel>();
            services.AddScoped<ManagerStatisticsViewModel>();
            services.AddScoped<ManagerUpdateWorkerViewModel>();
            services.AddScoped<ManagerDeleteWorkerViewModel>();
            services.AddScoped<ManagerUpdatePriceViewModel>();
            services.AddScoped<ManagerWindowViewModel>();

            services.AddScoped<INavigator<GreetingViewModel>>(sp =>
                 new NavigationService<GreetingViewModel>(
                     sp.GetRequiredService<NavigationStore>(),
                     () => sp.GetRequiredService<GreetingViewModel>()
                 )
            );

            services.AddScoped<INavigator<LoginViewModel>>(serviceProvider =>
                new NavigationService<LoginViewModel>(
                    serviceProvider.GetRequiredService<NavigationStore>(),
                    serviceProvider.GetRequiredService<LoginViewModel>));

            services.AddScoped<INavigator<CustomerWindowViewModel>>(serviceProvider =>
                new NavigationService<CustomerWindowViewModel>(
                    serviceProvider.GetRequiredService<NavigationStore>(),
                    serviceProvider.GetRequiredService<CustomerWindowViewModel>));

            services.AddScoped<INavigator<WorkerWindowViewModel>>(serviceProvider =>
                new NavigationService<WorkerWindowViewModel>(
                    serviceProvider.GetRequiredService<NavigationStore>(),
                    serviceProvider.GetRequiredService<WorkerWindowViewModel>));

            services.AddScoped<INavigator<ManagerWindowViewModel>>(serviceProvider =>
                new NavigationService<ManagerWindowViewModel>(
                    serviceProvider.GetRequiredService<NavigationStore>(),
                    serviceProvider.GetRequiredService<ManagerWindowViewModel>));

            _serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            _applicationScope = _serviceProvider.CreateScope();
            var scopedProvider = _applicationScope.ServiceProvider;

            _ = scopedProvider.GetRequiredService<NavigationStore>();
            var starter = scopedProvider.GetRequiredService<INavigator<GreetingViewModel>>();
            starter.Navigate();

            var mainWindow = scopedProvider.GetRequiredService<MainWindow>();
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
