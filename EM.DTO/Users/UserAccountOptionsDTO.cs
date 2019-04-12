using System.Collections.Generic;

namespace EM.DTO.Users
{
    public class UserAccountOptionsDTO
    {
        public UserAccountOptionsDTO()
        {
            NotificationTarget = new Dictionary<string, string>();
            //StatusFilter = new Dictionary<string, string>();
        }
        public Dictionary<string, string> NotificationTarget { get; set; }
        //public Dictionary<string, string> StatusFilter { get; set; }
    }
}