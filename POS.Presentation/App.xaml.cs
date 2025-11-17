using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using POS.Application.Interfaces;
using POS.Application.Interfaces.Services;
using POS.Application.Services;
using POS.Infrastructure.Persistence.Contexts;
using POS.Infrastructure.Repositories;
using POS.Presentation.ViewModels;
using POS.Presentation.Views;
using System.IO;
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace POS.Presentation
{
    public partial class App : System.Windows.Application
    {
        private IHost _host;
        public IConfiguration Configuration { get; private set; }

        public App()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            Configuration = builder.Build();

            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    ConfigureServices(services);
                })
                .Build();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Register DbContext
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            // Register UnitOfWork and Repositories
            services.AddTransient<IUnitOfWork, UnitOfWork>();

            // Register Services
            services.AddSingleton<IAuthService, AuthService>();
            services.AddTransient<IProductService, ProductService>();
            services.AddTransient<ISaleService, SaleService>();
            services.AddTransient<ICustomerService, CustomerService>();
            services.AddTransient<ISupplierService, SupplierService>();
            services.AddTransient<IReportService, ReportService>();

            // Register ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddTransient<ProductManagementViewModel>();
            services.AddTransient<ProductDialogViewModel>();
            services.AddTransient<SaleViewModel>();
            services.AddTransient<CustomerManagementViewModel>();
            services.AddTransient<CustomerDialogViewModel>();
            services.AddTransient<SupplierManagementViewModel>();
            services.AddTransient<SupplierDialogViewModel>();
            services.AddTransient<ReportViewModel>();


            // Register Views
            services.AddTransient<MainWindow>();
            services.AddTransient<LoginWindow>();
            services.AddTransient<ProductDialog>();
            services.AddTransient<CustomerDialog>();
            services.AddTransient<SupplierDialog>();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();

            var loginWindow = _host.Services.GetRequiredService<LoginWindow>();
            var result = loginWindow.ShowDialog();

            if (result.HasValue && result.Value)
            {
                var mainWindow = _host.Services.GetRequiredService<MainWindow>();
                mainWindow.Show();
            }
            else
            {
                Shutdown();
            }

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            using (_host)
            {
                await _host.StopAsync(TimeSpan.FromSeconds(5));
            }

            base.OnExit(e);
        }
    }
}
