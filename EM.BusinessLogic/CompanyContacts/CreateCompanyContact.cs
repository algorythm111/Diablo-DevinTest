using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CompanyContacts
{
    public abstract class CreateCompanyContact
    {
        public List<decimal> DistributionGroupIds { get; set; }
        public bool IsActive { get; set; }
    }
}
