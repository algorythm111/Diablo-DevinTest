using System;

namespace EM.BusinessLogic.Workflow
{
    public class WorkflowEmail
    {
        public decimal EmailID { get; set; }

        public string EmailTo { get; set; }

        public string EmailFrom { get; set; }

        public string EmailSubject { get; set; }

        public string StatusCode { get; set; }

        public DateTime? LastAttempt { get; set; }
        
        public DateTime? LastModDateTime { get; set; }
    }
}
