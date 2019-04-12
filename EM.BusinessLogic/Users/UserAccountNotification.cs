using System.Collections.Generic;

namespace EM.BusinessLogic.Users
{
    public class UserAccountNotification
    {
        public UserAccountNotification()
        {
            UserIds = new List<int>();
        }

        public List<int> UserIds { get; set; }
        public string FromEmailAddress { get; set; }
        public string Subject { get; set; }
        public string EmailBody { get; set; }
        public string TargetGroup { get; set; }
    }
}