using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CompanyContacts
{
    public abstract class CreateCompanyContact
    {
        public List<int> DistributionGroupIds { get; set; }
        public bool IsActive { get; set; }
        public DocumentManagementAuthType AuthType { get; internal set; }
    }
}
