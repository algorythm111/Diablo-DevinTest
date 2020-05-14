using EM.BusinessLogic.Common;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Lookup;
using EM.DTO.Companies;
using EM.Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CompanyContacts
{
    public abstract class CompanyContact : ICompanyContact
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        //public decimal? ContactInfoId { get; set; }
        //public decimal? EquityHolderId { get; set; }
        //public decimal? JobTitleId { get; set; }
        public List<int> DistributionGroupIds { get; set; }
        public bool IsActive { get; set; }
        //public string CompanyName { get; set; }
        public DateTime LastModifiedDate { get; set; }

        internal CompanyContactDTO Update(CompanyContactService companyContactService, CompanyContactDTO contactDTO)
        {
            throw new NotImplementedException();
        }
    }
}
