using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Lookups;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.CompanyContacts
{
    public class COMPANY_CONTACT
    {
        [Key]
        [Column(Order = 0)]
        public decimal Id { get; set; }
        public decimal? ContactInfoId { get; set; }
        public decimal? EquityHolderId { get; set; }
        public decimal CompanyId { get; set; }
        public decimal? JobTitleLookupValueId { get; set; }
        [StringLength(255)]
        public string CompanyName { get; set; }

        public virtual BS__EMS_COMPANY Company { get; set; }
        public virtual BS__EMS_CONTACT_INFO ContactInfo { get; set; }
        public virtual EMS_EQUITYHOLDER EquityHolder { get; set; }
        public virtual BS__LOOKUP_VALUE JobTitleLookupValue { get; set; }
        public virtual ICollection<COMPANY_CONTACT_DISTGROUP> DistributionGroups { get; set; }
        public bool IsActive { get; internal set; }
    }
}
