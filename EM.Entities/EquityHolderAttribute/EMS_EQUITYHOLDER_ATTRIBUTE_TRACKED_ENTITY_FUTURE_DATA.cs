using EM.Entities.Users;
using System;

namespace EM.Entities.EquityHolderAttribute
{
    public class EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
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
