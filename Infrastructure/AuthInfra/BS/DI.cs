

using BS.ExternalServices.GrpcClients;
using BS.Services.ActionsService;
using BS.Services.AuthService;
using BS.Services.NotificationManagementService;
using BS.Services.RoleService.Models;
using BS.Services.UserService.Models;
using DA;
using Infrastructure.AuthInfra.BS.GrpcServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services
        .AddDALayer(configuration)
        .AddServices();

        Console.WriteLine($"[Info]----->{nameof(AddBusinessLayer)} service added");





        return services;
    }
    public static IServiceCollection AddServices(this IServiceCollection services)
    {


        services.TryAddScoped<IAuthService, AuthService>();
        services.TryAddScoped<IRoleService, RoleService>();
        services.TryAddScoped<IUserService, UserService>();
        services.TryAddScoped<IActionControllerService, ActionControllerService>();
        services.TryAddScoped<IActionService, ActionService>();
        services.TryAddScoped<INotificationManagementService, NotificationManagementService>();

        // Register gRPC User service
        services.AddTransient<UserServiceGrpcImpl>();


        Console.WriteLine($"[Info]----->{nameof(AddServices)} service added");




        return services;
    }
    
}

