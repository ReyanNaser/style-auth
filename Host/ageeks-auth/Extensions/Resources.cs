using Auth.Common;
using Auth.Common.Auth;
using Auth.Common.Auth.Requirements;
using Auth.Common.Constant;
using Auth.Common.Validators;
using Auth.GrpcServices.NotificationService;
using Auth.Middlewares;
using BS.ExternalServices.GrpcClients;
using EmailSenders;
using FluentValidation;
using Helpers;
using Helpers.Auth.JWT;
using Helpers.Auth.Models;
using Helpers.ServiceCollectionExtensions;
using Logger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using NATSNotificationSystem;
using SessionManager;
using StackExchange.Redis;

namespace ConfigResource
{
    public static class ConfigDI
    {
       
        public static IServiceCollection RegisterService(this IServiceCollection services, IConfiguration configuration)
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            var featureType = typeof(IFeature);
            string validatorName = "RequestValidator";
            services

            .AddCustomLogger(configuration)
            .AddRedisSessionManager(configuration)
            .AddSwagger(KConstant.ApiName)
            .AddMiddlewares()
            //TODO: AddServicesLayers
            .AddAuthDI(configuration)
            .AddBusinessLayer(configuration)
            .AddHelpers(configuration)
            .AddNatsService(configuration)
            .AddValidatorUsingAssemblies( assemblies, featureType, validatorName,typeof(IValidator<>))
            .AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                          
                });
            }).AddMetrics()
            .AddEmailSender(configuration);
            Console.WriteLine($"[Info]----->all {nameof(RegisterService)} done");
            services.AddGrpc();
            services.AddTransient<NotificationGrpcImpl>();
            services.AddScoped<OakenServiceClient>();
            return services;
        }



        public static IServiceCollection AddRedisSessionManager(this IServiceCollection services, IConfiguration configuration)
        {

            var RedisHost = Environment.GetEnvironmentVariable("RedisHost")?? "localhost:6379";
            ArgumentNullException.ThrowIfNullOrEmpty(RedisHost, "please add env:RedisHost value");
           
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var configurationOptions = ConfigurationOptions.Parse(RedisHost, true);
                return ConnectionMultiplexer.Connect(configurationOptions);
            });

            services.AddScoped<RedisSessionManager>();
            Console.WriteLine($"[Info]----->{nameof(AddRedisSessionManager)} service added");
            return services;
        }

        private static IServiceCollection AddMiddlewares(this IServiceCollection services)
        {
            services.AddScoped<IUserContext, UserContext>();
            Console.WriteLine($"[Info]----->{nameof(AddMiddlewares)} service added");
            return services;
        }
        
        private static IServiceCollection AddSwagger(this IServiceCollection services,string pTitle)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo()
                {
                    Title = pTitle,
                    Version = "v1",
                });
                
                options.CustomSchemaIds(type => type.FullName?.Replace('+', '.'));
                options.InferSecuritySchemes();
            });
            Console.WriteLine($"[Info]----->{nameof(AddSwagger)} service added");
            return services;

        }
        public static IServiceCollection AddAuthDI(this IServiceCollection services, IConfiguration configuration)
        {

            var Key = Environment.GetEnvironmentVariable("JWT_KEY") ?? "asdavvasd132132131231232312312dsadasdsdsdsds@asd112";
            var Issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "localhost";
            var Audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "localhost";
            var AccessTokenExpirationInMinutes = int.Parse(Environment.GetEnvironmentVariable("JWT_ACCESS_TOKEN_EXPIRATION_IN_MINUTES") ?? "10");
            var RefreshTokenExpirationInDays = int.Parse(Environment.GetEnvironmentVariable("JWT_REFRESH_TOKEN_EXPIRATION_IN_DAYS") ?? "10");


            services.Configure<JwtOptions>(options =>
            {
                options.Key = Key;
                options.Issuer = Issuer;
                options.Audience = Audience;
                options.AccessTokenExpirationInMinutes = AccessTokenExpirationInMinutes;
                options.RefreshTokenExpirationInDays = RefreshTokenExpirationInDays;
            });

            
            services
          
            .AddJwtValidator(configuration, Key, Issuer, Audience)
            .AddCustomAuthorization();

            services.AddTransient<Jwt>();
            Console.WriteLine($"[Info]----->{nameof(AddAuthDI)} service added");
            return services;
        }

        private static IServiceCollection AddCustomAuthorization(this IServiceCollection services)
        {

            services.AddHttpContextAccessor();

            services.AddAuthorization(options =>
            {
               // options.AddPolicy(KPolicyDescriptor.SuperAdminPolicy, policy=>policy.RequireAuthenticatedUser());
                options.AddPolicy(KPolicyDescriptor.CustomPolicy, policy => policy.RequireAuthenticatedUser()
                .AddRequirements(new CustomAuthorizationRequirement()));
            });

            services.AddSingleton<IAuthorizationHandler, CustomAuthorizationHandler>();
            services.AddSingleton<Func<UserPayload, AccessAndRefreshTokens>>(sp =>
            {
                var jwt = sp.GetRequiredService<Jwt>();
                return (user) => jwt.GenerateToken (user);
            });
            /* services.AddAuthorization(options =>
             {
                 options.AddPolicy(KPolicyDescriptor.SuperAdminPolicy, policy =>
                 {
                     policy.RequireAssertion(context =>
                     {
                         // Ensure the Resource is an HttpContext
                         if (context.Resource is HttpContext httpContext)
                         {
                             var roleManager = httpContext.RequestServices.GetRequiredService<RoleManager<IdentityRole>>();
                             var userRoles = context.User.FindAll(ClaimTypes.Role).Select(r => r.Value);

                             foreach (var role in userRoles)
                             {
                                 var roleEntity = roleManager.FindByNameAsync(role).Result;
                                 if (roleEntity != null)
                                 {
                                     *//*var rolePolicies = roleEntity.Policies; // Assuming roleEntity has a Policies property

                                     if (rolePolicies.Any(p => p.Name == "RequiredPolicy"))
                                     {
                                         return true;
                                     }*//*
                                     return true;
                                 }
                             }
                         }

                         return false;
                     });
                 });
             });*/
            return services;
        }
    }
}
