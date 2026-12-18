using GYMManagmentSystem.Context;
using GYMManagmentSystem.DataSeeding;
using GYMManagmentSystem.Extensions;
using GYMManagmentSystem.Profiles;
using GYMManagmentSystem.Repoditeris.Contract;
using GYMManagmentSystem.Repositories;
using GYMManagmentSystem.Repositries;
using GYMManagmentSystem.Services;
using GYMManagmentSystem.Services.Contract;
using Microsoft.EntityFrameworkCore;


namespace GYMManagmentSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            

            builder.Services.AddDbContext<GymDbContext>(Options =>
            Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<IMembershipRepository, MembershipsRepository>();
            builder.Services.AddScoped<IPlanRepository, PlanRepositery>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddAutoMapper(mapper => mapper.AddProfile(new MappingProfiles()));


            var app = builder.Build();
           await app.MigrationAndSeedAsync();
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
