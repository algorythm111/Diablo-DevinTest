using System.Collections.Generic;

namespace EM.BusinessLogic.Users
{
    public class UserAccountOptions
    {
        public UserAccountOptions()
        {
            NotificationTarget = new Dictionary<string, string>();
            //StatusFilter = new Dictionary<string, string>();
        }
        public Dictionary<string, string> NotificationTarget { get; set; }
        //public Dictionary<string, string> StatusFilter { get; set; }
    }
}