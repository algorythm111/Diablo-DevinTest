using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Notifications
{
    public class RenderedEmail
    {
        public string Subject { get; set; }
        public string Body { get; set; }
        public IList<EmailAttachment> Attachments { get; set; } = new List<EmailAttachment>();
    }
}
