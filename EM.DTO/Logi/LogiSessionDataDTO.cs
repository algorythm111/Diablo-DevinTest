
using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    public class LogiSessionDataDTO
    {
        public string AccountDisplayName { get; set; }

        public string AccountId { get; set; }
        public string AccountName { get; set; }
        public DateTime CreatedTime { get; set; }
        public string CultureName { get; set; }
        public IList<CustomAttributeData> CustomAttributes { get; set; }

        public string Id { get; set; }

        public bool IsAdministrator { get; set; }

        public DateTime LastActivityTime { get; set; }

        public string TenantId { get; set; }

        public string TimeZoneDisplayName { get; set; }

        public string TimeZoneId { get; set; }

        public string UIClassName { get; set; }

        public DateTime ValidUntil { get; set; }
    }
}
