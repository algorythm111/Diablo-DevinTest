using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.PartnerIntegration
{
    public class Partner : BaseEntity
    {
        public string ApiClientId { get; set; }
        public int CompanyId { get; set; }
        public CompanyType CompanyType { get; set; }
        public int? DefaultAdvisorId { get; set; }
        public int? SsoProviderId { get; set; }
        public int? UserId { get; set; }
    }
}
