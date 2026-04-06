using System.Reflection.Metadata;
using AttendanceService.Common;
using Auth.Common;
using Auth.Extensions.RouteHandler;
using BS.CustomExceptions.Common;
using BS.CustomExceptions.CustomExceptionMessage;
using BS.Services.RoleService.Models;
using BS.Services.RoleService.Models.Request;
using BS.Services.RoleService.Models.Response;
using FluentValidation;
using Logger;
using Microsoft.AspNetCore.Mvc;
using CustomHTTP;
namespace Auth.Features.RoleManagement
{
    public class ListUnAssignedRoles : IReportFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app.
            MapGet($"/{nameof(ListUnAssignedRoles)}", Handle)
            .WithSummary("Get all unassigned Role Ids and name")
            .Produces(200)
            .Produces(500)
            .Produces<bool>();

        private static async Task<IResult> Handle([FromServices]IRoleService roleService, ICustomLogger _logger, CancellationToken cancellationToken)
        {
            int statusCode = 200;
            string message = "Success";

            try
            {
                var result = await roleService.ListUnAssignedRoles(cancellationToken);
                return ApiResponseHelper.Convert(true, true, message, statusCode, result);

            }
            catch (Exception e)
            {
                statusCode = HTTPStatusCode500.InternalServerError;
                _logger.LogError("Error Fetching UnAssigned Roles");
                return ApiResponseHelper.Convert(false, false, "An Error Occured", statusCode, null);
            }
        }



    }
}
