using System.Collections.Generic;

namespace EM.DTO.Users
{
    public class UserAccountNotificationDTO
    {
        public UserAccountNotificationDTO()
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