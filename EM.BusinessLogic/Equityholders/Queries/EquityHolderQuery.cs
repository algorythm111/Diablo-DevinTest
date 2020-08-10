using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Equityholders.Queries
{
    public class EquityHolderQuery
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string HomeCellPhone { get; set; }
        public string Department { get; set; }
        public string ExperienceGroup { get; set; }
        public string EquityHolderCode { get; set; }
        public string EquityHolderStatus { get; set; }
        public string FirstName { get; set; }
        public string JobTitle { get; set; }
        public DateTime? HireDate { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string RelationshipToCompany { get; set; }
        public string Subsidiary { get; set; }
        public DateTime? TerminationDate { get; set; }
        public string CompanyName { get; set; }
    }

    public class LinkedEquityHolderDetail : EquityHolderQuery
    {
        public int LinkId { get; set; }
        public EnvelopeStatus? EnvelopeStatus { get; set; }
    }
}
