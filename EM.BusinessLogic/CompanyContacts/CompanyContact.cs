using EM.BusinessLogic.Common;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Lookup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CompanyContacts
{
    public class CompanyContact
    {
        public decimal Id { get; set; }
        public int CompanyId { get; set; }
        public decimal? ContactInfoId { get; set; }
        public decimal? EquityHolderId { get; set; }
        public decimal? JobTitleId { get; set; }
        public List<decimal> DistributionGroupIds { get; set; }
        public bool IsActive { get; set; }
        public string CompanyName { get; set; }
        public DateTime LastModifiedDate { get; set; }
    }
}
