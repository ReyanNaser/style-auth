
using BS.Services.AuthService.Models.Request;
using BS.Services.AuthService.Models.Response;
using DM.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttendanceServices.Services.AllowanceService.Models
{
    public static class CRTAuth
    {
        public static ResponseOTP ToOTPResponse(this  OTPVerification response,string email)
        {
            return new ResponseOTP()
            {
                IsVerified = response.IsOTPVerified,
                OTPCode = response.OTPCode,
                Email=email,
                OTPId = response.Id,
                UserId = response.UserId,
                ExpiredTime = response.ExpiredTime,
                NewTokenGenerateTime=response.NewTokenGenerateTime,

            };
        }
        public static ResponseOTPWithDetail  ToOTPResponseWithDetail(this OTPVerification response,string email)
        {
            return new ResponseOTPWithDetail()
            {
                IsVerified = response.IsOTPVerified,
                OTPCode = response.OTPCode,
                Email=email,
                OTPId = response.Id,
                NewTokenGenerateTime=response.NewTokenGenerateTime,
                UserId = response.UserId,
                History = response.HistoryLogs.Select(x => x.ToOTPLogs()),
                ExpiredTime=response.ExpiredTime,
               

            };
        }
        public static HL_History ToOTPLogs(this HL_OTPVerification response)
        {
            return new HL_History()
            {
                Description = response.Description,
                DeviceId = response.DeviceId,
                UpdatedBy = response.UpdatedBy,
                UpdatedDate = response.UpdatedDate,
            };
        }

    }
}
