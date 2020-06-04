using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class LinkedEquityHolderEnvelopeDTO
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string EquityHolderCode { get; set; }
        public DateTime? HireDate { get; set; }
        public string Relationship { get; set; }
        public string EquityHolderStatus { get; set; }
        public string Department { get; set; }
        public string ExperienceGroup { get; set; }
        public string JobTitle { get; set; }
        public string Subsidiary { get; set; }
        public DateTime? TerminationDate { get; set; }
        public string DisplayName { get; set; }
    }
}
