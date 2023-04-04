using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Lookup;
using EM.DTO.Documents.Enums;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.CompanyContacts
{
    public class CompanyContact : BaseEntity
    {
        public bool IsActive { get; set; }
        public bool IsLinkedToPackageEnvelope { get; set; }
        public int CompanyId { get; set; }
        public int? ContactInfoId { get; set; }
        public int? EquityHolderId { get; set; }
        public List<LookupValueDomain> DistributionGroups { get; set; }
        public LookupValueDomain JobTitle { get; set; }
        public RecipientAuth AuthType { get; set; }
        public string CompanyName { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string EquityHolderCode { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
