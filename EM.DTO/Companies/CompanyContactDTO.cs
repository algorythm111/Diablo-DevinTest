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
    public class ContactDTO
    {
        public decimal Id { get; set; }
        public decimal? EquityHolderId { get; set; }
        public decimal? JobTitleId { get; set; }
        public List<decimal> DistributionGroupIds { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool Active { get; set; }
        public string CompanyName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public string EquityHolderCode { get; set; }
    }
}
