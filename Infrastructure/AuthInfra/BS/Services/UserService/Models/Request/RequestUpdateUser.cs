using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BS.Services.UserService.Models.Request
{
    public class RequestUser
    {
        public string UserId { get; set; }
    }
    public class RequestUpdateUser: RequestUser
    {
        

        public string Email { get; set; }
        public string Name { get; set; }
        
    }

    public class RequestUpdateUserType : RequestUser
    {


        public string UserType { get; set; }
        

    }
    public class RequestUpdateExpiryDate:RequestUser
    {
        public DateTime ExpiryDate { get; set; }
    }
}
