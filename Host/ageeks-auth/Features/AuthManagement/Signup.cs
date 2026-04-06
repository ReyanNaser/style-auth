using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;
using AttendanceService.Common;
using Auth.Common;
using Auth.Common.Auth;
using Auth.Extensions.RouteHandler;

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
    public class SignUp : IAuthFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app
            .MapPost($"/{nameof(SignUp)}", Handle)
            .WithSummary("sign up a user")
            .WithRequestValidation<RequestSignUp>()
            .Produces(201)
            .Produces(HTTPStatusCode400.NotAcceptable)
            .Produces(HTTPStatusCode400.BadRequest)
            .Produces(500)
            .Produces<bool>();
            
        public class RequestValidator : AbstractValidator<RequestSignUp>
        {  
            public RequestValidator()
            {
                RuleFor(n => n.Name)
                    .NotEmpty()
                    .WithMessage("Name is required.")
                    .MinimumLength(3)
                    .WithMessage("Name must be at least 3 characters long.")
                    .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("Name cannot be only whitespaces.");
                RuleFor(x => x.Email).NotEmpty().EmailAddress().Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
              
            }
            
        }

        private static async Task<IResult> Handle([FromBody] RequestSignUp request, [FromHeader] string DeviceId, IAuthService _auth, ICustomLogger _logger, CancellationToken cancellationToken)
        {

            int statusCode = HTTPStatusCode200.Created;
            string message = "Success";
            try
            {

                var result = await _auth.SignUp(request, DeviceId,cancellationToken);
             
                return ApiResponseHelper.Convert(true, true, message, statusCode, result);
            }
            
            catch (InvalidDataException e)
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
                return ApiResponseHelper.Convert(false, false, message, statusCode, null);
            }


        }
    }
}