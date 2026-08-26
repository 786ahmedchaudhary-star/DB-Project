using ExpenseApplication.Data;
using ExpenseApplication.Repository;
using ExpenseApplication.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;

namespace ExpenseApplication
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
           
            services.AddDbContext<ApplicationDbContext>(options => 
            options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            services.AddIdentity<IdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();


            //services.AddSession(options =>
            //{
            //    // Set a short timeout for testing purposes. Adjust as needed.
            //    options.IdleTimeout = TimeSpan.FromMinutes(30);
            //    options.Cookie.HttpOnly = true;
            //    options.Cookie.IsEssential = true;
            //});

            services.AddControllersWithViews();

            services.AddSingleton<IEmployeeRepository, EmployeeRepository>();
            services.AddSingleton<IManagerRepository, ManagerRepository>();
            services.AddSingleton<IAccountantRepository, AccountantRepository>();
            services.AddSingleton<IAdminRepository, AdminRepository>();
            services.AddSingleton<IErrorRepository, ErrorRepository>();
            services.AddSingleton<ISharedRepository, SharedRepository>();
            services.AddSingleton<IDapper, Service.Dapper>();

            // Additional configurations for services
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
          //  app.UseSession();

            // Configure middleware, routing, etc.
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                // app.UseDatabaseErrorPage();
            }
            else
            {
                // Production configurations
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            //app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                   pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }

    }
}
