using EM.Entities.Companies;
using EM.Entities.Users;
using System;
using System.Collections.Generic;

namespace EM.Entities.EquityHolderAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_EQUITYHOLDER_ATTRIBUTE entity type.
    /// </summary>
    public partial class EMS_EQUITYHOLDER_ATTRIBUTE
    {
        public long ID { get; set; }
        public decimal COMPANYID { get; set; }
        public string ATTRIBUTENAME { get; set; }
        public string DESCRIPTION { get; set; }
        public string ISTRACKED { get; set; }
        public int DISPLAYORDER { get; set; }
        public string SECURITYMATRIXENABLED { get; set; }
        public string DISABLE { get; set; }
        public string SOURCE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public EMS_EQUITYHOLDER_ATTRIBUTE()
        {
            EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS = new HashSet<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING>();
        }
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING> EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS { get; set; }
    }
}
