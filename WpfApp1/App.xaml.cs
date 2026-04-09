using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Windows;
using WpfApp1.Data;
using WpfApp1.Services;
using WpfApp1.ViewModels;
using WpfApp1.Views;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        // is used manipulate different services
        public static IServiceProvider ServiceProvider { get; private set; } = null!;  
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            // register all services
            services.AddDbContext<AppDbContext>();

            services.AddSingleton<IAuthService, AuthService>();
            services.AddSingleton<IBookService, BookService>();
            services.AddSingleton<IApiService, ApiService>();

            services.AddSingleton<HttpClient>(); 

            services.AddSingleton<LoginViewModel>();
            services.AddSingleton<RegisterViewModel>();
            services.AddSingleton<HomeViewModel>();
            services.AddSingleton<AddEditBookViewModel>(); 
            services.AddSingleton<SearchBookOnlineViewModel>();
            services.AddSingleton<DashboardViewModel>();
            services.AddSingleton<ShellViewModel>();
            services.AddSingleton<MainViewModel>();
            // all views will be rendered in main view thank to CurrentViewModel. So, no need to register each view separately
            services.AddSingleton<MainWindow>();

            ServiceProvider = services.BuildServiceProvider();

            using(var scope = ServiceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>(); 
                // make sure to delete existing database
                context.Database.EnsureDeleted();
                // create db, populate tables
                context.Database.EnsureCreated(); 
            }

            ServiceProvider.GetRequiredService<MainWindow>().Show(); 
        }
    }

}
