using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BS.Services.RoleService.Models.Request
{
    public class RequestChangePassword
    {
        public string CurrentPassword { get; set; }

        public string NewPassword { get; set; }
    }
}
