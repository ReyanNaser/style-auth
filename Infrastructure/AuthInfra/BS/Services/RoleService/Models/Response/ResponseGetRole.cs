using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BS.Services.RoleService.Models.Response
{
    public class ResponseRole
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
    public class ResponseGetRole:ResponseRole
    {
        
        public string CreatedBy { get; set; }   
        public string UpdatedBy { get; set;}
        public DateTime UpdatedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class ResponseRoleWithActions : ResponseGetRole
    {
        public string Tag { get; set; }
        public string Name { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
