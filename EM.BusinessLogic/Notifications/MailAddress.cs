using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Notifications
{
    public class MailAddress
    {
        public string Address { get; set; }
        public string DisplayName { get; set; }

        public MailAddress()
        {

        }

        public MailAddress(string email)
        {
            Address = email;
        }

        public MailAddress(string email, string name)
        {
            Address = email;
            DisplayName = name;
        }
    }
}
