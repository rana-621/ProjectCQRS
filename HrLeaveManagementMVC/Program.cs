using HrLeaveManagementMVC.Contracts;
using HrLeaveManagementMVC.Services;
using HrLeaveManagementMVC.Services.Base;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Reflection;

namespace HrLeaveManagementMVC;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // HTTP Context
        builder.Services.AddHttpContextAccessor();

        // Cookie Policy
        builder.Services.Configure<CookiePolicyOptions>(options =>
        {
            options.MinimumSameSitePolicy = SameSiteMode.None;
        });

        // Authentication
        builder.Services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/users/login";
            });

        builder.Services.AddAuthorization();

        // Application Services
        builder.Services.AddTransient<IAuthenticationService, AuthenticationService>();
        builder.Services.AddScoped<ILocalStorageService, LocalStorageService>();

        // API Client
        builder.Services.AddHttpClient<IClient, Client>(client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"]!);
        });

        // AutoMapper
        builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // MVC Services
        builder.Services.AddScoped<ILeaveTypeService, LeaveTypeService>();
        //builder.Services.AddScoped<ILeaveAllocationService, LeaveAllocationService>();
        //builder.Services.AddScoped<ILeaveRequestService, LeaveRequestService>();

        // Controllers and Views
        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseCookiePolicy();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}