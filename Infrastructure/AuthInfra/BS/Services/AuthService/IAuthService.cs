using BS.ExternalServices.GrpcClients;
using BS.Services.AuthService.Models.Request;
using BS.Services.AuthService.Models.Response;
using BS.Services.RoleService.Models.Request;
using BS.Services.RoleService.Models.Response;
using Helpers.Auth.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BS.Services.AuthService
{
    public interface IAuthService
    {
        Task<bool> SignUp(RequestSignUp request,string deviceId, CancellationToken token);
        Task<bool> GenerateOTP(RequestGenerateOTP request,string deviceId, CancellationToken token);
        Task<bool> GenerateOtpForVisitor(RequestGenerateOTP request, string deviceId, OakenServiceClient oakenServiceClient, CancellationToken token);
        Task<IEnumerable<ResponseOTP>> ListOTPs(  CancellationToken token);
        Task<ResponseOTPWithDetail> GetOTPHistoryLogs(string otpId,CancellationToken token);
        Task<ResponseAuthorizedUser> VerifyOTP(RequestVerifyOTP request, string deviceId, CancellationToken token);
        Task<ResponseAuthorizedUser> Login(RequestLogin request, CancellationToken token);
        Task<ResponseForgetPassword> ForgetPassword(RequestForgetPassword request, CancellationToken token);
        Task<ResponseChangePassword> ChangePassword(RequestChangePassword request, string email, CancellationToken token);
        Task<ResponseAuthorizedUser> ContinueAsGuest(RequestContinueAsGuest request, CancellationToken token);
       
        Task<AccessAndRefreshTokens> UpdateAndGetRefreshToken(AccessAndRefreshTokens request, string claimUserId, string userId, string actions, CancellationToken token);
    }
}
