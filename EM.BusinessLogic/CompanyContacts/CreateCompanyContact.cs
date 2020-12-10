using EM.DTO.Documents.Enums;
using System.Collections.Generic;

namespace EM.BusinessLogic.CompanyContacts
{
    public abstract class CreateCompanyContact
    {
        public List<int> DistributionGroupIds { get; set; }
        public bool IsActive { get; set; }
        public RecipientAuth AuthType { get; internal set; }
    }
}
