using EM.Entities.Companies;
using EM.Entities.Users;
using System;
using System.Collections.Generic;

namespace EM.Entities.GrantAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_GRANT_ATTRIBUTE entity type.
    /// </summary>
    public partial class EMS_GRANT_ATTRIBUTE
    {
        public decimal ID { get; set; }
        public decimal COMPANYID { get; set; }
        public string ATTRIBUTENAME { get; set; }
        public string DESCRIPTION { get; set; }
        public decimal DISPLAYORDER { get; set; }
        public string DISABLE { get; set; }
        public string SOURCE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }
        public decimal LASTMODUSERID { get; set; }

        public EMS_GRANT_ATTRIBUTE()
        {
            EMS_GRANT_ATTRIBUTE_GRANT_MAPPING = new HashSet<EMS_GRANT_ATTRIBUTE_GRANT_MAPPING>();
        }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual ICollection<EMS_GRANT_ATTRIBUTE_GRANT_MAPPING> EMS_GRANT_ATTRIBUTE_GRANT_MAPPING { get; set; }
    }
}
