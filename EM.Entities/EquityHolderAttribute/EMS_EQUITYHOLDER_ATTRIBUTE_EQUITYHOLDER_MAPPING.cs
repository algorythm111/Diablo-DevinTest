using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.EquityHolderAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING entity type.
    /// </summary>
    public partial class EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
    {
        public long ID { get; set; }
        public decimal COMPANYID { get; set; }
        public decimal EQUITYHOLDERID { get; set; }
        public long EQUITYHOLDERATTRIBUTEID { get; set; }
        public string EQUITYHOLDERATTRIBUTEVALUE { get; set; }
        public DateTime? ASOFDATE { get; set; }
        public string DISABLE { get; set; }
        public string SOURCE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING()
        {
            EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORIES = new HashSet<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY>();
            EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA = new HashSet<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA>();
        }
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
        public virtual EMS_EQUITYHOLDER_ATTRIBUTE EMS_EQUITYHOLDER_ATTRIBUTE { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        [ForeignKey("EQUITYHOLDERID")]
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDERS { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY> EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORIES { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA> EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA { get; set; }
    }
}
