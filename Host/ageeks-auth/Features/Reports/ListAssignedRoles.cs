 


using AttendanceService.Common;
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
    public class ListAssignedRoles : IReportFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app
            .MapGet($"/{nameof(ListAssignedRoles)}", Handle)
            .WithSummary("get all assigned role Ids and Name")
            .Produces(200)
            .Produces(500)
            .Produces<bool>();


        private static async Task<IResult> Handle( IRoleService roleService, ICustomLogger _logger, CancellationToken cancellationToken)
        {
            int statusCode = HTTPStatusCode200.Ok;
            string message = "Success";
            try
            {
                var result = await roleService.ListAssignedRoles(cancellationToken);


                return ApiResponseHelper.Convert(true, true, message, statusCode, result);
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
