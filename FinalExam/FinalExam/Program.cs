using FinalExam.DAL;
using FinalExam.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FinalExam
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<AppDbContext>(ops =>
            {
                ops.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
            });

            builder.Services.AddIdentity<AppUser, IdentityRole>(ops =>
            {
                ops.User.RequireUniqueEmail= true;
                ops.Lockout.AllowedForNewUsers= true;
                ops.Lockout.MaxFailedAccessAttempts= 3;
                ops.Lockout.DefaultLockoutTimeSpan= TimeSpan.FromSeconds(10);
                ops.Password.RequireNonAlphanumeric=true;
            }).AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();


            var app = builder.Build();

            

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
            );

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
