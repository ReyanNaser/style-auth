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
using BS.ExternalServices.GrpcClients;
using BS.Services.AuthService;
using BS.Services.AuthService.Models.Request;
using BS.Services.AuthService.Models.Response;
using CustomHTTP;
using DA.Common.CommonRoles;
using FluentValidation;
using Helpers.Auth.Models;
using Logger;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;


namespace Auth.Features.AuthManagement
{
    public class GenerateOtpForVisitor : IAuthFeature
    {
        public static void Map(IEndpointRouteBuilder app) => app
            .MapPost($"/{nameof(GenerateOtpForVisitor)}", Handle)
            .WithSummary("used for visitors to generate otp, creates user if visitor exists in visitor service")
            .WithRequestValidation<RequestGenerateOTP>()
            .Produces(200)
            .Produces(HTTPStatusCode400.NotAcceptable)
            .Produces(HTTPStatusCode400.UnprocessableEntity)
            .Produces(HTTPStatusCode400.BadRequest)
            .Produces(HTTPStatusCode400.NotFound)
            .Produces(500)
            .Produces<bool>();
            
        public class RequestValidator : AbstractValidator<RequestGenerateOTP>
        {  
            public RequestValidator()
            {
               
                RuleFor(x => x.Email).NotEmpty().EmailAddress().Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
              
            }
            
        }

        private static async Task<IResult> Handle([FromBody] RequestGenerateOTP request, [FromHeader] string DeviceId, IAuthService _auth, ICustomLogger _logger,OakenServiceClient oakenServiceClient,  CancellationToken cancellationToken)
        {

            int statusCode = HTTPStatusCode200.Ok;
            string message = "Success";
            try
            {

                var result = await _auth.GenerateOtpForVisitor(request, DeviceId, oakenServiceClient, cancellationToken);
             
                return ApiResponseHelper.Convert(true, true, message, statusCode, result);
            }
            
            catch (RecordNotFoundException e)
            {
                statusCode = HTTPStatusCode400.NotFound;
                message = e.Message;
               
                return ApiResponseHelper.Convert(true, false, message, statusCode, null);
            }
            catch (InvalidDataException e)
            {
                statusCode = HTTPStatusCode400.UnprocessableEntity;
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

