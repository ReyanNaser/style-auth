using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DA.Common.CommonRoles
{
    public static class KDefinedRoles
    {
        public static string SuperAdmin { get; set; } = nameof(SuperAdmin);
        public static string SuperAdminId { get; set; } = "78f4b56a-3fa3-4067-b641-7adb0a7a2ca7";
        
        public static string AppUser { get; set; } = nameof(AppUser);
        public static string AppUserId { get; set; } = "55990663-2edc-4c10-b331-cd1c65e412e0";
        
        public static string Guard { get; set; } = nameof(Guard);
        public static string GuardId { get; set; } = "66990663-2edc-4c10-b331-cd1c65e413e1";
        
        public static string Visitor { get; set; } = nameof(Visitor);
        public static string VisitorId { get; set; } = "77990663-2edc-4c10-b331-cd1c65e414e2";
        
        public static string Guest { get; set; } = nameof(Guest);
        public static string GuestId { get; set; } = "71bc28ae-4ab9-41af-bd2f-52a87af263c2";
        
        public static string Admin { get; set; } = nameof(Admin);
        public static string AdminId { get; set; } = "88990663-2edc-4c10-b331-cd1c65e415e3";
        
        // Client IDs
        public static string VisitorAppClientId { get; set; } = "visitor_app";
        public static string GuardAppClientId { get; set; } = "guard_app";
        public static string AdminAppClientId { get; set; } = "admin_app";
    }

}
