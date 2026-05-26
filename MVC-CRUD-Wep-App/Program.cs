using Microsoft.EntityFrameworkCore;
using MVC_CRUD_Wep_App.Services;

namespace MVC_CRUD_Wep_App
{
    public class Program
    {
        /*
           1. builder.Services: 
              This is part of ASP.NET Core’s Dependency Injection (DI) container.
              Think of it as: A registry where you tell the app what services it can create and manage

           2. AddDbContext<ApplicationDbContext>()
              This line tells the system: Whenever someone needs ApplicationDbContext, create it and manage its lifetime.
              It also:
              Registers your DbContext
              Enables automatic injection into controllers/services

           3. The options => {} part
              This is a configuration function.
              Inside here, you define:
              Which database to use
              How to connect to it

           4. builder.Configuration.GetConnectionString("DefaultConnection")
              This reads from your appsettings.json.
              So this line:
              Looks for "DefaultConnection"
              Returns the actual connection string

           5. options.UseSqlServer(connectionString)
              It tells EF Core:
              Use SQL Server as the database provider with this connection string
              Without this:
              ? EF doesn’t know what database to use
              ? Your app will fail at runtime
         */
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
                options.UseSqlServer(connectionString);
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
