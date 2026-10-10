using GrokChat.Desktop.Configuration;
using GrokChat.Desktop.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using WinApp = System.Windows.Application;

namespace GrokChat.Desktop
{

    public partial class App : WinApp
    {
        private readonly ServiceProvider _serviceProvider;

        public App()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile(
                    "appsettings.json",
                    optional: false,
                    reloadOnChange: false)
                .AddEnvironmentVariables()
                .Build();

            var services = new ServiceCollection();

            services.AddApplicationServices(configuration);

            _serviceProvider = services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateOnBuild = true,
                ValidateScopes = true
            });
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var mainWindow = new MainWindow
            {
                DataContext = _serviceProvider.GetRequiredService<ChatViewModel>()
            };

            mainWindow.Show();
        }
    }
}