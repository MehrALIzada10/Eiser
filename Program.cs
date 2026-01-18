using eiser.Data;
using Microsoft.EntityFrameworkCore;

namespace eiser
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<EiserDbContext>(options=>
            {
                options.UseSqlServer("Server=LAPTOP-JPPBS1UF\\SQLEXPRESS;Database=myDataBase;Trusted_Connection=True;TrustServerCertificate=True");
            }
                );
          
            var app = builder.Build();
            app.UseStaticFiles();
            app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
          );
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
                );


            app.Run();
        }
    }
}
