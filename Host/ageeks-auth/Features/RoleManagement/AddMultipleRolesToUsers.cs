using AttendanceService.Common;
using Auth.Extensions.RouteHandler;
using Auth.Middlewares;
using BS.CustomExceptions.Common;
using BS.CustomExceptions.CustomExceptionMessage;
using BS.Services.RoleService.Models;
using BS.Services.RoleService.Models.Request;
using BS.Services.RoleService.Models.Response;
using FluentValidation;
using Logger;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using CustomHTTP;

namespace Auth.Features.RoleManagement
{
    public class AddMultipleRolesToUsers : IRoleManagementFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app
            .MapPost($"/{nameof(AddMultipleRolesToUsers)}", Handle)
            .WithSummary("Assigned roles to multiple users")
            .WithRequestValidation<RequestAddMultipleRolesToUsers>()
            .Produces(HTTPStatusCode200.Created)
            .Produces(HTTPStatusCode400.BadRequest)
            .Produces(HTTPStatusCode400.NotFound)
            .Produces(HTTPStatusCode400.Forbidden)
            .Produces<ResponseAddRoleToUser>();

        public class RequestValidator : AbstractValidator<RequestAddMultipleRolesToUsers>
        {
            public RequestValidator()
            {
                //RuleFor(x => x.Email).EmailAddress().NotEmpty();
            }
        }

        private static async Task<IResult> Handle([FromBody] RequestAddMultipleRolesToUsers request, IUserContext userContext, IRoleService roleService, ICustomLogger _logger, CancellationToken cancellationToken)
        {
            int statusCode = HTTPStatusCode200.Created;
            string message = "Success";
            try
            {
                var result = await roleService.AddMultipleRolesToUsers(request, userContext.Data.UserId, cancellationToken);

                var response = new ResponseAddRoleToUser();
                return ApiResponseHelper.Convert(true, true, message, statusCode, result);
            }
            catch (DbUpdateException ex)
            {
                // Handle foreign key constraint violation specifically
                if (ex.InnerException is PostgresException pgEx && pgEx.SqlState == "23503") // PostgreSQL FK violation code
                {
                    return ApiResponseHelper.Convert(true, false, "One or more Role IDs or User IDs do not exist in the database.", 404, null);
                }
                else
                {
                    throw ex;
                }
            }
            catch (Exception e)
            {
                statusCode = HTTPStatusCode500.InternalServerError;
                message = ExceptionMessage.SWW;
                _logger.LogError(message, e);
                return ApiResponseHelper.Convert(false, false, message, statusCode, null);
            }
        }
    }
}
