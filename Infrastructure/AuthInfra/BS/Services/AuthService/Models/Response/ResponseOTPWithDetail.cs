using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BS.Services.AuthService.Models.Response
{
    public class ResponseOTPWithDetail:ResponseOTP
    {
        public IEnumerable<HL_History> History=new List<HL_History>(); 

    }
    public class HL_History
    {
        public string Description { get; set; }
        public string DeviceId { get; set; }    
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
