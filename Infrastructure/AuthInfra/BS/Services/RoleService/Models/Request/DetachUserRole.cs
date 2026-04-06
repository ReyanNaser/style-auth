using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BS.Services.RoleService.Models.Request
{
    public class RequestDetachUserRole
    {
        public string RoleId {  get; set; } 
        public string UserIdToDetach { get; set; }
    }
}
