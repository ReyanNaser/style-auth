using AttendanceService.Common;
using Auth.Extensions.RouteHandler;
using Auth.Features.ActionsManagement;
using BS.CustomExceptions.Common;
using BS.CustomExceptions.CustomExceptionMessage;

using BS.Services.ActionsService.Models.Response;
using BS.Services.AuthService;
using BS.Services.AuthService.Models.Response;
using FluentValidation;
using Logger;
using Microsoft.AspNetCore.Mvc;
using CustomHTTP;

namespace Auth.Features.AuthManagement
{
    public class GetOTPHistoryLogs : IAuthFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app
                           .MapGet($"/{nameof(GetOTPHistoryLogs)}/{{userId}}", Handle)
                           .WithSummary("Get all logs on user otp verifications")
                           .WithRequestValidation<string>()
                           .Produces(200)
                           .Produces(500)
            .Produces(HTTPStatusCode400.NotFound)

                           .Produces<ResponseOTPWithDetail>();


        private static async Task<IResult> Handle([FromRoute] string userId, [FromServices] IAuthService actionService, ICustomLogger _logger, CancellationToken cancellationToken)
        {
            int statusCode = HTTPStatusCode200.Ok;
            string message = "Success";
            try
            {
                var result = await actionService.GetOTPHistoryLogs(userId, cancellationToken);
                
                var response = new ResponseAddAction();
                return ApiResponseHelper.Convert(true, true, message, statusCode, result);
            }
            catch (RecordNotFoundException e)
            {
                statusCode = HTTPStatusCode400.NotFound;
                message = e.Message;
                _logger.LogError(message, e);
                return ApiResponseHelper.Convert(false, false, message, statusCode, null);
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