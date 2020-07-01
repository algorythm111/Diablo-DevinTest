using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class LinkedRecipientSummaryDTO
    {
        public virtual string FirstName { get; set; }
        public virtual string MiddleName { get; set; }
        public virtual string LastName { get; set; }
        public virtual string EquityHolderCode { get; set; }
        public virtual string DisplayName { get; set; }
        public virtual string Status { get; set; }
        public virtual DateTimeOffset? StatusDate { get; set; }
    }
}
