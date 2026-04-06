
using Auth.Common;
using Auth.Common.Auth;
using Auth.Common.Constant;
using Auth.Common.Filters;
using Auth.Features.ActionsManagement;
using Auth.Features.AdminDashboardManagement;
using Auth.Features.AuthManagement;
using Auth.Features.NotificationManagement;
using Auth.Features.Reports;
using Auth.Features.RoleManagement;
using Auth.Features.UserManagement;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;

namespace Auth;

public static class Endpoints
{
  
    private static readonly OpenApiSecurityScheme securityScheme = new()
    {
        Type = SecuritySchemeType.Http,
        Name = JwtBearerDefaults.AuthenticationScheme,
        Scheme = JwtBearerDefaults.AuthenticationScheme,
        Reference = new()
        {
            Type = ReferenceType.SecurityScheme,
            Id = JwtBearerDefaults.AuthenticationScheme
        }
    };

    public static void MapEndpoints(this WebApplication app)
    {
        var endpoints = app.MapGroup(KConstant.ApiName)
            .AddEndpointFilter<RequestLoggingFilter>()
            .WithOpenApi();

        endpoints.MapAuthEndpoints();
        endpoints.MapRoleManagementEndpoints();
        endpoints.MapReportEndpoints();
        endpoints.MapActionsManagementEndpoints();
        endpoints.MapUserManagement();
        endpoints.MapAdminDashboardEndpoints();
        endpoints.MapNotificationManagementEndpoints();
    }
    private static void MapUserManagement(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup($"/{nameof(IUserManagementFeature)}")
            .WithTags("IUserManagementFeature");

        endpoints.MapAuthorizedGroup()
            .MapEndpoint<AddUser>()
            .MapEndpoint<DeleteUser>()
            .MapEndpoint<GetUser>()
            
            .MapEndpoint<GetUserDetailsWithActions>()
            .MapEndpoint<ListUsers>()
            .MapEndpoint<GetTotalUsers>()
            .MapEndpoint<UpdateUser>()
            .MapEndpoint<UpdateRefreshTokenExpireTime>()
            .MapEndpoint<UpdateUserUserType>()
           
            ;
    }
    private static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup($"/{nameof(IAuthFeature)}")
            .WithTags("IAuthFeature");

        endpoints.MapPublicGroup()
            .MapEndpoint<GenerateOTP>()
            .MapEndpoint<GenerateOtpForVisitor>()
            .MapEndpoint<ForgetPassword>()
            .MapEndpoint<SignUp>()
            .MapEndpoint<Login>()
            .MapEndpoint<RefreshToken>()
            .MapEndpoint<VerifyOTP>()
            .MapEndpoint<ContinueAsGuest>();

        endpoints.MapAuthorizedGroup()
            .MapEndpoint<GetOTPHistoryLogs>()
            .MapEndpoint<ListOTPs>()
            .MapEndpoint<ChangePassword>();
    }
    private static void MapNotificationManagementEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup($"/{nameof(INotificationFeature)}")
            .WithTags("INotificationFeatures");

        endpoints.MapAuthorizedGroup()
            .MapEndpoint<AddNotification>()
            .MapEndpoint<ListAllNotifications>()
            .MapEndpoint<ListNotificationByUserId>()
             .MapEndpoint<ListNotificationUserWise>()
            .MapEndpoint<UpdateOnClickNotification>()
            ;
    }
    private static void MapRoleManagementEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup($"/{nameof(IRoleManagementFeature)}")
            .WithTags("IRoleManagementFeature");

        endpoints.MapAuthorizedGroup()
            .MapEndpoint<AddActionInRoles>()
            .MapEndpoint<AddActionsInRole>()
            .MapEndpoint<AddMultipleRolesToUsers>()
            .MapEndpoint<AddRoleToUser>()
            .MapEndpoint<CreateRole>()
            .MapEndpoint<DeleteRole>()
            .MapEndpoint<DetachUserRole>()
            .MapEndpoint<DetachUserRoles>()
            .MapEndpoint<DetachUserRoleByUserId>()
            .MapEndpoint<DetachUserRolesByUserId>()
            
            .MapEndpoint<GetRbacMatrix>()
            .MapEndpoint<GetActionsByRoleId>()
            .MapEndpoint<GetRole>()
            .MapEndpoint<ListRoles>()
            .MapEndpoint<ListRolesWithActions>()

            //updated
            .MapEndpoint<GetRoleActionsByRoleId>()
            
            .MapEndpoint<ListRolesWithUsers>()
            .MapEndpoint<ListUserRoles>()
            .MapEndpoint<UpdateRole>();
    }
    private static void MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup($"/{nameof(IReportFeature)}")
            .WithTags("ReportsFeature");

        endpoints.MapAuthorizedGroup()
            .MapEndpoint<ListAssignedRoles>()
            .MapEndpoint<ListPendingActions>()
            .MapEndpoint<ListUnAssignedRoles>()
             .MapEndpoint<ListAssignedActions>();

    }
    private static void MapActionsManagementEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup($"/{nameof(IActionsFeature)}")
            .WithTags("IActionsFeature");

        endpoints.MapAuthorizedGroup()
           
            .MapEndpoint<AddActions>()
            .MapEndpoint<AppendActionTag>()
            //.MapEndpoint<Delete>()
            .MapEndpoint<DeleteActions>()
              .MapEndpoint<GetActionById>()
            .MapEndpoint<GetActionsDetailsById>()
            .MapEndpoint<GetAllAction>()
            .MapEndpoint<GetOverallActions>()
            .MapEndpoint<GetAllFeatures>()
            .MapEndpoint<RemoveActionTag>();
    }

    private static void MapAdminDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.MapGroup($"/{nameof(IAdminDashboardFeature)}")
            .WithTags("IAdminDashboardFeature");

        endpoints.MapAuthorizedGroup()
            .MapEndpoint<GetNewUsersByMonth>()
            .MapEndpoint<GetReportedBugsByMonth>()
            ;
    }





    private static RouteGroupBuilder MapPublicGroup(this IEndpointRouteBuilder app, string? prefix = null)
    {
        return app.MapGroup(prefix ?? string.Empty)
            .AllowAnonymous();
    }

    private static RouteGroupBuilder MapAuthorizedGroup(this IEndpointRouteBuilder app, string? prefix = null)
    {
        return app.MapGroup(prefix ?? string.Empty)
            .RequireAuthorization(KPolicyDescriptor.CustomPolicy)
            .WithOpenApi(x => new(x)
            {
                Security = [new() { [securityScheme] = [] }],
            });
    }

    private static IEndpointRouteBuilder MapEndpoint<TEndpoint>(this IEndpointRouteBuilder app) where TEndpoint : IFeature
    {
        
        TEndpoint.Map(app);
        return app;
    }
}