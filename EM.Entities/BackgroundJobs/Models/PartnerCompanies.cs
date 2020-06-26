using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.BackgroundJobs.Models
{
    public class PartnerCompanies
    {
        public decimal PartnerId { get; set; }
        public IEnumerable<decimal> CompanyIds { get; set; }

        public PartnerCompanies()
        {
            this.CompanyIds = Enumerable.Empty<decimal>();
        }
    }
}
