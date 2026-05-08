using FinanceTracker.MVC.BLL;
using FinanceTracker.MVC.DAL;
using System.Globalization;


namespace FinanceTracker.MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var cultureInfo = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

            var builder = WebApplication.CreateBuilder(args);

            // MVC
            builder.Services.AddControllersWithViews();

            // DAL - HttpClient pointed at API
            builder.Services.AddHttpClient<IFinanceRepository, FinanceRepository>(client =>
            {
                client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7187");
            });

            // BLL
            builder.Services.AddScoped<IFinanceService, FinanceService>();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Finance}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
