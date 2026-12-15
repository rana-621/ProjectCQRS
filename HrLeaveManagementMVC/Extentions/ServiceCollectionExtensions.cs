using HrLeaveManagementMVC.Contracts;
using HrLeaveManagementMVC.Services;
using HrLeaveManagementMVC.Services.Base;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Reflection;
namespace HrLeaveManagementMVC.Extensions;


public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMvcServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // HTTP Context
        services.AddHttpContextAccessor();

        // Cookie Policy
        services.Configure<CookiePolicyOptions>(options =>
        {
            options.MinimumSameSitePolicy = SameSiteMode.None;
        });

        // Authentication
        services.AddAuthentication(
            CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/users/login";
            });

        services.AddAuthorization();

        // Application Services
        services.AddTransient<IAuthenticationService, AuthenticationService>();
        services.AddScoped<ILocalStorageService, LocalStorageService>();

        // API Client
        services.AddHttpClient<IClient, Client>(client =>
        {
            client.BaseAddress = new Uri(
                configuration["ApiSettings:BaseUrl"]!);
        });
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddScoped<ILeaveTypeService, LeaveTypeService>();
        // AutoMapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // MVC Services
        services.AddScoped<ILeaveTypeService, LeaveTypeService>();
        //services.AddScoped<ILeaveAllocationService, LeaveAllocationService>();
        //services.AddScoped<ILeaveRequestService, LeaveRequestService>();

        // Controllers and Views
        services.AddControllersWithViews();

        return services;
    }
}
