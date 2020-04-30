using EM.Entities.Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.CompanyContacts
{
    public class COMPANY_CONTACT_DISTGROUP
    {
        [Key]
        [Column(Order = 0)]
        public decimal Id { get; set; }
        public decimal CompanyContactId { get; set; }
        public decimal DistGroupLookupValueId { get; set; }

        public virtual COMPANY_CONTACT CompanyContact { get; set; }
        public virtual BS__LOOKUP_VALUE DistGroupLookupValue { get; set; }
    }
}
