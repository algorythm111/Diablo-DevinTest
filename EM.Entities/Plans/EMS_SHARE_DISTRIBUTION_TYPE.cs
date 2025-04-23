using EM.Entities.Users;
using System;
using System.Collections.Generic;

namespace EM.Entities.Plans
{
    /// <summary>
    /// Defined POCO class for EMS_SHARE_DISTRIBUTION_TYPE entity type.
    /// </summary>
    public class EMS_SHARE_DISTRIBUTION_TYPE
    {
        public EMS_SHARE_DISTRIBUTION_TYPE()
        {
            EMS_RS_SHARE_DISTRIBUTIONS = new HashSet<EMS_RS_SHARE_DISTRIBUTION>();
        }
        public byte ShareDistributionTypeId { get; set; }
        public string ShareDistributionType { get; set; }
        public string Description { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal? LastModUserId { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual ICollection<EMS_RS_SHARE_DISTRIBUTION> EMS_RS_SHARE_DISTRIBUTIONS { get; set; }
    }
}
