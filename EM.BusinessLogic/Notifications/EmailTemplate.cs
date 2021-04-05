using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Notifications
{
    public class EmailTemplate : BaseEntity
    {
        public string SubjectTemplate { get; set; }
        public string BodyTemplate { get; set; }

        public EmailTemplate()
        {

        }

        public EmailTemplate(string subject, string body)
        {
            BodyTemplate = body;
            SubjectTemplate = subject;
        }
    }
}
