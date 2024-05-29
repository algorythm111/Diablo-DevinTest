using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Users;
using System;

namespace EM.Entities.GrantAttribute
{
    /// <summary>
    /// Defined POCO class for EMS_GRANT_ATTRIBUTE_GRANT_MAPPING entity type.
    /// </summary>
    public class EMS_GRANT_ATTRIBUTE_GRANT_MAPPING
    {
        public decimal ID { get; set; }
        public decimal COMPANYID { get; set; }
        public decimal EQUITYHOLDERID { get; set; }
        public decimal GRANTATTRIBUTEID { get; set; }
        public string GRANTATTRIBUTEVALUE { get; set; }
        public string DISABLE { get; set; }
        public string SOURCE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }
        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
        public virtual EMS_GRANT_ATTRIBUTE EMS_GRANT_ATTRIBUTE { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
