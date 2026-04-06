using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BS.Services.NotificationManagementService.Models.Response
{
    public class ResponseNotificationByBase
    {
        public required string UserId { get; set;}
    }
    public class ResponseNotificationLogs: ResponseNotificationByBase
    {
        public string NotificationId { get; set; }

        public string Message { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime At { get; set; }


        public string SendToUserType { get; set; }
        public string TargetNamespace { get; set; }
        public string Tag { get; set; }
        public bool IsOnClick { get; set; }
        public string OnClickDate { get; set; } = "NA";
       
    }
    
}
