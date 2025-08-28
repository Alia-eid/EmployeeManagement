using BL.Service;
using DAL;
using DAL.Model;
using DAL.Repo;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            builder.Services.AddScoped<IEmployeeService, EmployeeServ>();

            builder.Services.AddScoped<IDepartmentRepo, DepartmentRepo>();
            builder.Services.AddScoped<IDepartmentService, DepartmentServ>();
            builder.Services.AddDbContext<ApplicationDbContext>(optional =>
            {
                var config = builder.Configuration.GetConnectionString("DefaultConnection");
                optional.UseSqlServer(config);
            });

            var app = builder.Build();
          


            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
    
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
