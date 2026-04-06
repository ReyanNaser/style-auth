
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using ActionExposedGRPC;
using AttendanceService.Common;
using Auth.Common;
using Auth.Common.Constant;

using BS.CustomExceptions.CustomExceptionMessage;
using BS.ExternalServices;
using BS.ExternalServices.GrpcClients;
using EndpointGRPC.Exposed;
using FluentValidation;
using Helpers;
using Logger;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using CustomHTTP;
using Helpers.Auth.JWT;

namespace Auth.Features.ActionsManagement
{
    public class GetOverallActions : IActionsFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app
            .MapGet($"/{nameof(GetOverallActions)}", Handle)
            .WithSummary("get overall actions in the current project. will not be fetch from db,else directly get from multiple apis.")
            .Produces(200)
            .Produces(400);


        private static async Task<IResult> Handle(IActionControllerService action, ICustomLogger _logger, Jwt jwt, CancellationToken cancellationToken)
        {

            int statusCode = HTTPStatusCode200.Ok;
            string message = "Success";
            try
            {

                string ApiBaseName = KConstant.ApiName;
                Assembly assembly = Assembly.GetExecutingAssembly();
                var iFeature = typeof(IFeature);
                var result = await action.GetAllActionsOfAllApis(ApiBaseName, assembly, iFeature, cancellationToken);
                return ApiResponseHelper.Convert(true, true, message, statusCode, result);
            }
            catch (Exception e)
            {

                statusCode = HTTPStatusCode500.InternalServerError;
              
                _logger.LogError(message, e);
                message = ExceptionMessage.SWW;
                return ApiResponseHelper.Convert(false, false, message, statusCode, null);
            }


        }


    }
}