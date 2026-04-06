using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BS.Services.AuthService.Models.Request
{
    public class RequestVerifyOTP
    {
        public string OTP {  get; set; }    
        public string Email { get; set; }
    }
}
