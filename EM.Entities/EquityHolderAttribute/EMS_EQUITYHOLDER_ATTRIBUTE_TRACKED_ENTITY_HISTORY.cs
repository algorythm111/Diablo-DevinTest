using EM.Entities.Users;
using System;

namespace EM.Entities.EquityHolderAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY entity type.
    /// </summary>
    public partial class EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY
    {
        public long ID { get; set; }
        public long EQUITYHOLDERATTRIBUTEMAPPINGID { get; set; }
        public string EQUITYHOLDERATTRIBUTEVALUE { get; set; }
        public DateTime ASOFDATE { get; set; }
        public string SOURCE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING { get; set; }
    }
}
