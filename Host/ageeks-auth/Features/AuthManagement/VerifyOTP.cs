using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;
using AttendanceService.Common;
using Auth.Common;
using Auth.Common.Auth;
using Auth.Extensions.RouteHandler;
using Helpers.Auth.JWT;
using BS.CustomExceptions.Common;
using BS.CustomExceptions.CustomExceptionMessage;
using BS.Services.AuthService;
using BS.Services.AuthService.Models.Request;
using BS.Services.AuthService.Models.Response;
using DA.Common.CommonRoles;
using FluentValidation;
using Helpers.Auth.Models;
using Logger;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using CustomHTTP;



namespace Auth.Features.AuthManagement
{
    public class VerifyOTP : IAuthFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app
            .MapPost($"/{nameof(VerifyOTP)}", Handle)
            .WithSummary("sign up a user")
            .WithRequestValidation<RequestVerifyOTP>()
            .Produces(HTTPStatusCode200.Ok)
            .Produces(HTTPStatusCode400.NotFound)
            .Produces(HTTPStatusCode400.BadRequest)
            .Produces(HTTPStatusCode400.NotAcceptable)
            .Produces(HTTPStatusCode400.UpgradeRequired)
            .Produces(HTTPStatusCode400.UnprocessableEntity)
            .Produces(500)
            .Produces<ResponseAuthorizedUser>();
            
        public class RequestValidator : AbstractValidator<RequestVerifyOTP>
        {  
            public RequestValidator()
            {
                RuleFor(x => x.OTP).NotEmpty()
                    .Length(4)
                    .Must(x => x.All(x =>char.IsDigit(x)))
                    .WithMessage("must contain all digits");
                RuleFor(x => x.Email).NotEmpty().EmailAddress().Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
              
            }
            
        }

        private static async Task<IResult> Handle([FromBody] RequestVerifyOTP request, [FromHeader] string DeviceId, IAuthService _auth, ICustomLogger _logger, CancellationToken cancellationToken)
        {

            int statusCode = HTTPStatusCode200.Ok;
            string message = "Success";
            try
            {

                var result = await _auth.VerifyOTP(request, DeviceId, cancellationToken);
             
                return ApiResponseHelper.Convert(true, true, message, statusCode, result);
            }
            catch (InvalidDataException e)
            {
                statusCode = HTTPStatusCode400.UnprocessableEntity;
                message = e.Message;
                
                return ApiResponseHelper.Convert(true, false, message, statusCode, null);
            }

            catch (RecordNotFoundException e)
            {
                statusCode = HTTPStatusCode400.NotFound;
                message = e.Message;
                
                return ApiResponseHelper.Convert(true, false, message, statusCode, null);
            }
            catch (InvalidOperationException e)
            {
                statusCode = HTTPStatusCode400.NotAcceptable;
                message = e.Message;
                
                return ApiResponseHelper.Convert(true, false, message, statusCode, null);
            }
            
            catch (Exception e)
            {
                statusCode = HTTPStatusCode500.InternalServerError;
                
                _logger.LogError(message, e);
                message = ExceptionMessage.SWW;
                return ApiResponseHelper.Convert(false, false, e.Message, statusCode, null);
            }


        }
    }
}