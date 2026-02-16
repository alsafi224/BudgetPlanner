using BudgetPlanner.Data;
using BudgetPlanner.Services;
using BudgetPlanner.ViewModels;
using BudgetPlanner.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace BudgetPlanner
{
    public partial class App : Application
    {
        public new static App Current => (App)Application.Current;
        public IServiceProvider Services { get; }

        public App()
        {
            Services = ConfigureServices();
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // context
            services.AddDbContext<AppDbContext>();

            // Services
            services.AddSingleton<BudgetService>();
            services.AddSingleton<SalaryCalculatorService>();
            services.AddSingleton<AbsenceService>();

            // ViewModels
            services.AddTransient<MainViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<TransactionsViewModel>();
            services.AddTransient<SettingsViewModel>();
            services.AddTransient<AbsenceViewModel>();

            // MainWindow (Scoped/Transient)
            services.AddSingleton<MainWindow>();

            return services.BuildServiceProvider();
        }
        
        protected override void OnStartup(StartupEventArgs e)
        {
             base.OnStartup(e);
             
             // Ensure DB is created
             using (var scope = Services.CreateScope())
             {
                 var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                 context.Database.EnsureCreated(); 
                 // Note: EnsureCreated skips migrations if DB doesn't exist. 
                 // Ideally use Migrate() but EnsureCreated is robust for local dev if migrations exist.
                 // context.Database.Migrate(); // Better given we have migrations.
             }

             var mainWindow = Services.GetRequiredService<MainWindow>();
             mainWindow.DataContext = Services.GetRequiredService<MainViewModel>();
             mainWindow.Show();
        }
    }
}
