using System;

namespace EM.DTO.Users
{
    public class EMSGlobalCacheDTO
    {
        public decimal? CompanyID { get; set; }
        public string CacheKey { get; set; }
        public string CacheValue { get; set; }
        public DateTime CacheExpiry { get; set; }
    }
}
