using EM.BusinessLogic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Notifications
{
    public class EmailTemplate : BaseEntity
    {
        public string SubjectTemplate { get; set; }
        public string BodyTemplate { get; set; }

        public EmailTemplate(string subject, string body)
        {
            BodyTemplate = body;
            SubjectTemplate = subject;
        }
    }
}
