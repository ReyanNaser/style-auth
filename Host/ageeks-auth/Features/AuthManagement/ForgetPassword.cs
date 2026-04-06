using AttendanceService.Common;
using Auth.Extensions.RouteHandler;
using BS.CustomExceptions.Common;
using BS.CustomExceptions.CustomExceptionMessage;
using BS.Services.AuthService;
using BS.Services.AuthService.Models.Request;
using BS.Services.AuthService.Models.Response;
using FluentValidation;
using Logger;
using Microsoft.AspNetCore.Mvc;
using CustomHTTP;

namespace Auth.Features.AuthManagement
{
    public class ForgetPassword : IAuthFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app
            .MapPost($"/{nameof(ForgetPassword)}", Handle)
            .WithSummary("Request password reset - sends reset token to email")
            .WithRequestValidation<RequestForgetPassword>()
            .Produces(200)
            .Produces(404)
            .Produces(400)
            .Produces(500)
            .Produces<ResponseForgetPassword>();

        public class RequestValidator : AbstractValidator<RequestForgetPassword>
        {
            public RequestValidator()
            {
                RuleFor(x => x.Email).NotEmpty().EmailAddress();
            }
        }

        private static async Task<IResult> Handle([FromBody] RequestForgetPassword request, IAuthService _auth, ICustomLogger _logger, CancellationToken cancellationToken)
        {
            int statusCode = HTTPStatusCode200.Ok;
            string message = "Success";
            try
            {
                var result = await _auth.ForgetPassword(request, cancellationToken);
                return ApiResponseHelper.Convert(true, true, message, statusCode, result);
            }
            catch (RecordNotFoundException e)
            {
                statusCode = HTTPStatusCode400.NotFound;
                message = e.Message;
                return ApiResponseHelper.Convert(true, false, message, statusCode, null);
            }
            catch (InvalidOperationException e)
            {
                statusCode = HTTPStatusCode400.BadRequest;
                message = e.Message;
                return ApiResponseHelper.Convert(true, false, message, statusCode, null);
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