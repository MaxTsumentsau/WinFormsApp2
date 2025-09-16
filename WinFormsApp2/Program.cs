using WinFormsApp2.Data;
using WinFormsApp2.Forms;
using WinFormsApp2.Repositories;
using WinFormsApp2.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace WinFormsApp2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Configure services
            var services = new ServiceCollection();
            ConfigureServices(services);

            // Build service provider
            var serviceProvider = services.BuildServiceProvider();

            // Ensure database is created
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ContractDbContext>();
                context.Database.EnsureCreated();
            }

            // Run application
            var mainForm = serviceProvider.GetRequiredService<MainForm>();
            Application.Run(mainForm);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // Add DbContext
            services.AddDbContext<ContractDbContext>(options =>
                options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ContractManagementDB;Trusted_Connection=true;MultipleActiveResultSets=true"));

            // Add repositories
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Add services
            services.AddScoped<IReportService, ReportService>();

            // Add forms
            services.AddTransient<MainForm>();
            services.AddTransient<AddContractForm>();
            services.AddTransient<AddCounterpartyForm>();
        }
    }
}