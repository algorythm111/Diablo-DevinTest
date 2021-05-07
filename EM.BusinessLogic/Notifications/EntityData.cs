using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Notifications
{
    public class EntityData
    {
        public string Body { get; set; }
        public decimal? CompanyContactId { get; set; }
        public decimal? CompanyDedicatedFixBroker { get; set; }
        public decimal? CompanyId { get; set; }
        public string EmailAddress { get; set; }
        public decimal? EquityHolderId { get; set; }
        public decimal? ExerciseId { get; set; }
        public string FirstName { get; set; }
        public decimal? StockOptionId { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public decimal QueueStateId { get; set; }
        public decimal? RsAwardId { get; set; }
        public decimal? SecurityIssueId { get; set; }
        public decimal? SeedCapitalSecurityIssueId { get; set; }
        public string SigningSessionLink { get; set; }
        public string Subject { get; set; }
        public decimal TypeTemplateId { get; set; }
        public decimal? PreclearanceId { get; set; }
        public decimal? DocumentPackageId { get; set; }
        public decimal? DocumentEnvelopeId { get; set; }
        public decimal? DocumentEnvelopeRecipientId { get; set; }
    }
}
