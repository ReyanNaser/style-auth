using AttendanceService.Common;
using Auth.Common;
using Auth.Common.Constant;
using Auth.Extensions.RouteHandler;
using Auth.Middlewares;
using BS.CustomExceptions.Common;
using BS.CustomExceptions.CustomExceptionMessage;
using BS.ExternalServices.GrpcClients;
using BS.Services.RoleService.Models;
using BS.Services.RoleService.Models.Request;
using BS.Services.RoleService.Models.Response;
using FluentValidation;
using GenericRepository;
using Logger;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using CustomHTTP;
using System.Reflection;

namespace Auth.Features.RoleManagement
{
    public class AddActionInRoles : IRoleManagementFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app
            .MapPost($"/{nameof(AddActionInRoles)}", Handle)
            .WithSummary("Add action in multiple roles")
            .WithRequestValidation<RequestAddActionInRoles>()
            .Produces(HTTPStatusCode200.Created)
            .Produces(HTTPStatusCode400.BadRequest)
            .Produces(HTTPStatusCode400.Forbidden)
            .Produces(HTTPStatusCode400.NotFound)
                      
            .Produces(HTTPStatusCode400.Conflict)
            .Produces<bool>();

        public class RequestValidator : AbstractValidator<RequestAddActionInRoles>
        {
            IRoleService _role;
            public RequestValidator(IRoleService roleService)
            {
                _role = roleService;

               RuleFor(x=>x.Name)
                    .NotEmpty().WithMessage("actions is required.");
            }
            
        }

        private static async Task<IResult> Handle([FromBody] RequestAddActionInRoles request, IUserContext userContext, IRoleService roleService,IActionControllerService action, ICustomLogger _logger, CancellationToken cancellationToken)
        {
            int statusCode = HTTPStatusCode200.Created;
            string message = "Success";
            try
            {
                #region Setup API and Assembly Details
                string ApiBaseName = KConstant.ApiName;
                Assembly assembly = Assembly.GetExecutingAssembly();
                var iFeature = typeof(IFeature);
                #endregion Setup API and Assembly Details

                #region Retrieve Actions from API
                var actions = await action.GetAllActionsOfAllApis(ApiBaseName, assembly, iFeature, cancellationToken);
                #endregion

                #region Validations
               
                var isAllValid =  actions.SelectMany(x=>x.Routes).Any(x =>request.Name.ToLower().Equals(x.ToLower()));
                if (!isAllValid)
                {
                    statusCode = HTTPStatusCode400.NotFound;
                    message = "Invalid actions";
                    return ApiResponseHelper.Convert(true, false, message, statusCode, isAllValid);
                }
                #endregion Validations


                var result = await roleService.AddActionInRoles(request, userContext.Data.UserId, cancellationToken);
                return ApiResponseHelper.Convert(true, true, message, statusCode, result);
            }
            catch (DbUpdateException ex)
            {
                // Handle foreign key constraint violation specifically
                if (ex.InnerException is PostgresException pgEx && pgEx.SqlState == PosgtreSqlStates.ForignKeyNotFound) // PostgreSQL FK violation code
                {
                    return ApiResponseHelper.Convert(true, false, "One or more Role IDs does not exist in the database.", 404, null);
                }
                else
                {
                    throw ex;
                }
            }
            catch (RecordAlreadyExistException ex)
            {
                statusCode = HTTPStatusCode400.Conflict;
                message = ex.Message;
               
                return ApiResponseHelper.Convert(true, false, message, statusCode, null);
            }
            catch (Exception e)
            {
                statusCode = HTTPStatusCode500.InternalServerError;
                
                _logger.LogError(message, e);
                return ApiResponseHelper.Convert(false, false, message, statusCode, null);
            }
        }
    }
}
