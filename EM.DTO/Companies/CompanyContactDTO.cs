using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Companies
{

    /// <summary>
    /// Company Contact (Dummy dto until implementation to create/get contacts
    /// </summary>
    public class CompanyContactDTO
    {
        public int Id { get; set; }
        public int? EquityHolderId { get; set; }
        public int? JobTitleId { get; set; }
        public List<int> DistributionGroupIds { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool Active { get; set; } // TODO rename to IsActive to match name of CompanyContact.IsActive
        public string CompanyName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public string EquityHolderCode { get; set; }
        public int? ContactInfoId { get; set; }
        public int CompanyId { get; set; }
        public string AuthType { get; set; }
        public bool IsLinkedToPackageEnvelope { get; set; }
    }
}
