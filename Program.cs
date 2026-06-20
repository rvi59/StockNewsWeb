using StockNews.Web.Interfaces;
using StockNews.Web.Services;

namespace StockNews.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout =
                    TimeSpan.FromHours(2);

                options.Cookie.HttpOnly = true;

                options.Cookie.IsEssential = true;
            });

            builder.Services.AddHttpClient();


            builder.Services.AddHttpClient<IAuthService,AuthService>();

            builder.Services.AddScoped<IAuthService,AuthService>();

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddHttpClient<IStockService,StockService>();

            builder.Services.AddScoped<IStockService,StockService>();

            builder.Services.AddScoped<IAdminService,AdminService>();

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

            app.UseSession();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
