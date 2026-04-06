using GenericRepository.CommonModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace DM.DomainModels
{
    public class OTPVerification:Base<string>
    {
        public virtual User? User { get; set; }
        public virtual string UserId { get; set; }
        public string DeviceId {  get; set; }   
        public string OTPCode { get; set; }
        public bool IsOTPVerified { get; set; }
        public  required DateTime ExpiredTime { get; set; }
        public  required DateTime NewTokenGenerateTime { get; set; }
        public int RetryCount { get; set; } = 4;
        public virtual ICollection<HL_OTPVerification> HistoryLogs { get; set; }=new 
            List<HL_OTPVerification>();


        public bool IsDeviceIdMatch(string deviceId, string userId)
        {
            var result = DeviceId.Equals(deviceId);
            string message = $"Matching DeviceId, Actual:{DeviceId}, Current:{deviceId}, IsMatch={result}";

            UpdateLogs(deviceId, userId, DateTime.UtcNow, message);
            return result;
            
        }
        public void UpdateNewOTP(string otpCode, string deviceId, string userId,int retryCount, int expiredTime)
        {
            var now = DateTime.UtcNow;
            OTPCode = otpCode;
            UpdatedBy = userId;
            DeviceId = deviceId;
            UpdatedDate = now;
            RetryCount= retryCount;
            NewTokenGenerateTime = now;
            ExpiredTime = now.AddMinutes(expiredTime);
            SetUnVerified(userId, deviceId);

            string message = $"OTP AddOrUpdated with RetryCount:{RetryCount} IsOTPVerified:{IsOTPVerified},ExpiredTime:{ExpiredTime}";
            UpdateLogs(deviceId, userId, now, message);
        }
        public void DecRetryCount( string deviceId, string userId)
        {
            RetryCount = RetryCount - 1;
            string message = $"DecRetryCount RetryCount:{RetryCount}";
            UpdateLogs(deviceId, userId, DateTime.UtcNow, message);
        }
        public bool IsRetryCountValid()
        {
            return RetryCount > 0;
        }
        private void UpdateLogs(string deviceId, string userId, DateTime now, string message)
        {
            HistoryLogs.Add(new HL_OTPVerification()
            {
                CreatedBy = userId,
                CreatedDate = now,
                Description = message,
                DeviceId = deviceId,
                UpdatedDate = now,
                IsActive = true,

                IsArchived = false,
                OTPVerificationId = Id,
                UpdatedBy = userId,
                Id = Guid.NewGuid().ToString(),
            });
        }

        public bool IsOTPMatch(string otp,string userId,string deviceId)
        {
            var result= OTPCode.Equals (otp);
            string message = $"Matching OTP, Actual:{OTPCode}, Current:{otp}, IsMatch={result}";

            UpdateLogs(deviceId, userId,DateTime.UtcNow, message);
            return result;
        }
        public void SetVerified(string userId, string deviceId)
        {
            IsOTPVerified = true;
            string message = $"Setting up to Verified";

            UpdateLogs(deviceId, userId, DateTime.UtcNow, message);
        }
        public void SetUnVerified(string userId, string deviceId)
        {
            IsOTPVerified=false;
            string message = $"Setting up to UnVerified";

            UpdateLogs(deviceId, userId, DateTime.UtcNow, message);
        }

        public void SetOTPGenerateTime(int v,string deviceId,string userId)
        {
            NewTokenGenerateTime = DateTime.UtcNow.AddMinutes(v);
            string message = $"setting NewTokenGenerateTime to {NewTokenGenerateTime}";

            UpdateLogs(deviceId, userId, DateTime.UtcNow, message);
        }
    }
}
