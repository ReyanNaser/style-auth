 


using AttendanceService.Common;
using Auth.Common;
using Auth.Common.Constant;
using Auth.Extensions.RouteHandler;
using BS.CustomExceptions.Common;
using BS.CustomExceptions.CustomExceptionMessage;
using BS.ExternalServices.GrpcClients;
using BS.Services.ActionsService;
using BS.Services.RoleService.Models;
using BS.Services.RoleService.Models.Request;
using BS.Services.RoleService.Models.Response;
using FluentValidation;
using Logger;
using Microsoft.AspNetCore.Mvc;
using CustomHTTP;
using System.Reflection;

namespace Auth.Features.RoleManagement
{
    public class ListPendingActions : IReportFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app
            .MapGet($"/{nameof(ListPendingActions)}", Handle)
            .WithSummary("get all actions which are yet to be assign in role")
            .Produces(200)
            .Produces(500)
            .Produces(401)
            .Produces<bool>();


        private static async Task<IResult> Handle([FromServices] IActionService service,[FromServices]IActionControllerService action, ICustomLogger _logger, CancellationToken cancellationToken)
        {
            int statusCode = HTTPStatusCode200.Ok;
            string message = "Success";
            try
            {
                string ApiBaseName = KConstant.ApiName;
                Assembly assembly = Assembly.GetExecutingAssembly();
                var iFeature = typeof(IFeature);
                var actions = await action.GetAllActionsOfAllApis(ApiBaseName, assembly, iFeature, cancellationToken);

                var result = await service.ListPendingActions(actions,cancellationToken);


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
