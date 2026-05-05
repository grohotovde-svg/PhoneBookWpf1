using Microsoft.Extensions.DependencyInjection;
using PhoneBook.ViewModels;
using PhoneBookWpf.Services;
using System.Configuration;
using System.Data;
using System.Windows;

namespace PhoneBookWpf
{
    public partial class App : Application
    {
        private IServiceProvider? _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            IServiceCollection services = new ServiceCollection();

            services.AddSingleton<IDialogService, DialogService>();
            services.AddTransient<MainViewModel>();
            services.AddSingleton<MainWindow>(sp =>
            {
                var window = new MainWindow
                {
                    DataContext = sp.GetRequiredService<MainViewModel>()
                };
                return window;
            });

            _serviceProvider = services.BuildServiceProvider();

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}
