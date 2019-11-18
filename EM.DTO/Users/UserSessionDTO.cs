using EM.DTO.Brokers;
using EM.DTO.Companies;

namespace EM.DTO.Users
{
    public class UserSessionDTO
    {
        public string LoginId { get; set; }
        public string SUID { get; set; }
        public int UserId { get; set; }
        public RoleDTO Role { get; set; }
        public RoleDTO ParentRole { get; set; }
        public BasicCompanyDTO Company { get; set; }
        public BasicCompanyDTO ProxyCompany { get; set; }
        public ProxyEquityHolderDTO ProxyEquityHolder { get; set; }
        public BrokerPartnerDTO BrokerPartner { get; set; }
        public bool IsSsoEnabled { get; set; }
    }
}
