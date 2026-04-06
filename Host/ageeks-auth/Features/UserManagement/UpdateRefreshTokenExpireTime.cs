using AttendanceService.Common;
using Auth.Extensions.RouteHandler;
using Auth.Middlewares;
using BS.CustomExceptions.Common;
using BS.CustomExceptions.CustomExceptionMessage;
using BS.Services.RoleService.Models.Request;
using BS.Services.UserService.Models;
using BS.Services.UserService.Models.Request;
using FluentValidation;
using Logger;
using CustomHTTP;

namespace Auth.Features.UserManagement
{
    public class UpdateRefreshTokenExpireTime : IUserManagementFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app
            .MapPost($"/{nameof(UpdateRefreshTokenExpireTime)}", Handle)
            .WithSummary("Update refresh token expire time")
            .WithRequestValidation<RequestUpdateUserType>()
            .Produces(HTTPStatusCode200.Ok)
            .Produces(HTTPStatusCode400.BadRequest)
            .Produces(HTTPStatusCode400.Forbidden)
            .Produces<bool>();

        public class RequestValidator : AbstractValidator<RequestUpdateUserType>
        {

            IUserService _service;
            public RequestValidator(IUserService service)
            {
                _service = service;

                
                RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.")
                .Must(IsUserIdExist).WithMessage("Invalid UserId");

            }
            
            private bool IsUserIdExist(string userId)
            {
                return _service.IsUserExistByUserId(userId);
            }
        }

        private static async Task<IResult> Handle(RequestUpdateExpiryDate request, IUserContext userContext, IUserService service, ICustomLogger _logger, CancellationToken cancellationToken)
        {
            int statusCode = HTTPStatusCode200.Ok;
            string message = "Success";
            try
            {
                var result = await service.UpdateRefreshTokenExpireTime(request, userContext.Data.UserId, cancellationToken);

               
                return ApiResponseHelper.Convert(true, true, message, statusCode, result);
            }
            
            catch (RecordNotFoundException e)
            {
                statusCode = HTTPStatusCode400.NotFound;
                message = e.Message;
                
                return ApiResponseHelper.Convert(false, false, message, statusCode, null);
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
