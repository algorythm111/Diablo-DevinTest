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
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public string AttributeName { get; set; }
        public string Description { get; set; }
        public decimal DisplayOrder { get; set; }
        public string Disable { get; set; }
        public string Source { get; set; }
        public decimal GrantAttributeDataTypeId { get; set; }
        
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }
        public string ListValue { get; set; }

        public EMS_GRANT_ATTRIBUTE()
        {
            EMS_GRANT_ATTRIBUTE_OPTION_MAPPING = new HashSet<EMS_GRANT_ATTRIBUTE_OPTION_MAPPING>();
            EMS_GRANT_ATTRIBUTE_RSAWARD_MAPPING = new HashSet<EMS_GRANT_ATTRIBUTE_RSAWARD_MAPPING>();
            EMS_GRANT_ATTRIBUTE_LIST_VALUE = new HashSet<EMS_GRANT_ATTRIBUTE_LIST_VALUE>();
        }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
        public virtual EMS_GRANT_ATTRIBUTE_DATATYPE EMS_GRANT_ATTRIBUTE_DATATYPE { get; set; }
        public virtual ICollection<EMS_GRANT_ATTRIBUTE_LIST_VALUE> EMS_GRANT_ATTRIBUTE_LIST_VALUE { get; set; }
        public virtual ICollection<EMS_GRANT_ATTRIBUTE_OPTION_MAPPING> EMS_GRANT_ATTRIBUTE_OPTION_MAPPING { get; set; }
        public virtual ICollection<EMS_GRANT_ATTRIBUTE_RSAWARD_MAPPING> EMS_GRANT_ATTRIBUTE_RSAWARD_MAPPING { get; set; }
    }
}
