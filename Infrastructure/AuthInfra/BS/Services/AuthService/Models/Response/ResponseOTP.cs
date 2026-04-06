using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BS.Services.AuthService.Models.Response
{
    public class ResponseOTP
    {
        public required string OTPId { get; set; }   
        public required string UserId { get; set; }
        public required bool IsVerified { get; set; }
        public required string OTPCode { get; set; }
        public required string Email { get; set; }
        public required DateTime ExpiredTime { get; set; }
        public required DateTime NewTokenGenerateTime { get; set; }
        
    }
}
