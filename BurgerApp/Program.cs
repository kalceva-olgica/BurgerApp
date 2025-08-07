using BurgerApp.DataAccess;
using BurgerApp.DataAccess.Interfaces;
using BurgerApp.DataAccess.Repositories;
using BurgerApp.Domain;
using BurgerApp.Services.Interfaces;
using BurgerApp.Services;
using Microsoft.EntityFrameworkCore;

namespace BurgerApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            string connectionString = builder.Configuration.GetConnectionString("BurgerAppConnectionString");

            builder.Services.AddDbContext<BurgerAppDbContext>(options => options.UseSqlServer(connectionString));

           
            builder.Services.AddTransient<IRepository<Burger>, BurgerRepository>();
            builder.Services.AddTransient<IOrderRepository, OrderRepository>();
            builder.Services.AddTransient<IRepository<Location>, LocationRepository>();
            builder.Services.AddTransient<IOrderBurgerRepository, OrderBurgerRepository>();


            builder.Services.AddTransient<IBurgerService, BurgerService>();
            builder.Services.AddTransient<IOrderService, OrderService>();
            builder.Services.AddTransient<ILocationService, LocationService>();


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
