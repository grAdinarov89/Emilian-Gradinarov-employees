using Employees.Core.Interfaces;
using Employees.Infrastructure.Services;
using Employees.Presentation.Interfaces;
using Employees.Presentation.Services;
using Employees.Presentation.ViewModels;
using Employees.Presentation.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Employees.Presentation
{
    public partial class App : Application
    {
        public ServiceProvider? ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            ConfigureServices(services);

            ServiceProvider = services.BuildServiceProvider();

            var mainView = new MainView
            {
                DataContext = ServiceProvider.GetRequiredService<MainViewModel>()
            };

            mainView.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IWorkPeriodCalculator, WorkPeriodCalculator>();
            services.AddSingleton<IEmployeePairAnalyzer, EmployeePairAnalyzer>();
            services.AddSingleton<ICsvLoader, CsvLoader>();
            services.AddSingleton<IFileDialogService, FileDialogService>();
            services.AddSingleton<IMessageService, MessageService>();
            services.AddSingleton<MainViewModel>();
        }
    }
}
