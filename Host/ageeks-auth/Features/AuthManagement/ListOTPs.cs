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
    public class ListOTPs : IAuthFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app
                          .MapGet($"/{nameof(ListOTPs)}", Handle)
                           .WithSummary("Get all otps  by admin")
                           .Produces(200)
                           .Produces(500)
                           .Produces<IEnumerable<ResponseOTP>>();

       

        private static async Task<IResult> Handle( [FromServices] IAuthService actionService, ICustomLogger _logger, CancellationToken cancellationToken)
        {
            int statusCode = HTTPStatusCode200.Ok;
            string message = "Success";
            try
            {
                var result = await actionService.ListOTPs( cancellationToken);
                var response = new ResponseAddAction();
                return ApiResponseHelper.Convert(true, true, message, statusCode, result);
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