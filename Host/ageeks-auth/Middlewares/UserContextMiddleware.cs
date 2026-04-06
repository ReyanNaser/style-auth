using Helpers.Auth;
using Helpers.Auth.Models;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using AttendanceService.Common;
using CustomHTTP;
using Microsoft.AspNetCore.Http;

namespace Auth.Middlewares
{
    public interface IUserContext { UserPayload Data { get; set; } }

    public class UserContext : IUserContext { public UserPayload Data { get; set; } }

    public class UserContextMiddleware
    {
        private readonly RequestDelegate _next;

        public UserContextMiddleware(RequestDelegate next) { _next = next; }

        public async Task InvokeAsync(HttpContext context, IUserContext userContext)
        {
            var payload= HTTPContextUserRetriever.GetUserPayloadFromClaims(context.User);
            userContext.Data = payload;
            if(payload!=null && DateTime.TryParse(payload.SessionStartDate,out DateTime time) && time > DateTime.UtcNow)
            {

                await context.Response.WriteAsJsonAsync(ApiResponseHelper.Convert(true, false, $"Session will be start after {time}", HTTPStatusCode400.Forbidden, null));
            }
            else
            {
                await _next(context);
            }
           
        }
    }

}
