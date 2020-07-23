using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class LinkedEquityHolderEnvelopeDTO : LinkedRecipientEnvelopeDTO
    {
        public int EquityHolderId { get; set; }
        public virtual DateTime? HireDate { get; set; }
        public virtual string RelationshipToCompany { get; set; }
        public virtual string EquityHolderStatus { get; set; }
        public virtual string Department { get; set; }
        public virtual string ExperienceGroup { get; set; }
        public virtual string JobTitle { get; set; }
        public virtual string Subsidiary { get; set; }
        public virtual DateTime? TerminationDate { get; set; }
    }
}
