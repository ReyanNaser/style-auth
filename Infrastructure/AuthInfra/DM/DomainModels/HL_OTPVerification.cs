using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GenericRepository.CommonModels;
using System.Threading.Tasks;

namespace DM.DomainModels
{
    public class HL_OTPVerification:Base<string>
    {
        public string DeviceId { get; set; }
        public string Description { get; set; }
        public virtual OTPVerification OTPVerification { get; set; }
        public virtual string OTPVerificationId { get; set; }


    }
}
