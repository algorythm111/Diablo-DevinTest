
using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    public class LogiSessionDataDTO
    {
        public string AccountDisplayName { get; set; }

        public string AccountId { get; set; }
        public string AccountName { get; set; }
        //public IList<Guid> ApplicationPrivilegeIds { get;}
        public DateTime CreatedTime { get; set; }
        public string CultureName { get; set; }
        public IList<CustomAttributeData> CustomAttributes { get; set; }

        // public string FederatedAuthenticationProviderId { get; set; }
        //public IList<Guid> GroupMembershipIds { get; }
        public string Id { get; set; }

        // public ImpersonationKind impersonationKind { get; set; }

        public bool IsAdministrator { get; set; }

        //public bool IsAnonymousAccount { get; set; }

        //public bool IsSeatReserved { get; set; }
        //public bool IsTenantAdministrator { get; set; }
        // public bool IsWindowsAccount { get; set; }
        public DateTime LastActivityTime { get; set; }

        public string TenantId { get; set; }

        public string TimeZoneDisplayName { get; set; }

        public string TimeZoneId { get; set; }

        public string UIClassName { get; set; }

        public DateTime ValidUntil { get; set; }
    }
}
