using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR")]
    public partial class EMS_CONNECTOR
    {
        public EMS_CONNECTOR()
        {
            CDI_CACHE_CONTROL = new HashSet<CDI_CACHE_CONTROL>();
            EMS_CONNECTOR_COMPANY = new HashSet<EMS_CONNECTOR_COMPANY>();
            EMS_CONNECTOR_FILE_TYPE = new HashSet<EMS_CONNECTOR_FILE_TYPE>();
            EMS_CONNECTOR_PROPERTY = new HashSet<EMS_CONNECTOR_PROPERTY>();
            EMS_CONNECTOR_VALIDATION_ERROR = new HashSet<EMS_CONNECTOR_VALIDATION_ERROR>();
        }

        [Key]
        public decimal CONNECTORID { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal CONNECTORTYPEID { get; set; }

        public decimal CONNECTORINTERFACETYPEID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUESRID { get; set; }

        public decimal? IMPORTSCHEDULEID { get; set; }

        public decimal? EXPORTSCHEDULEID { get; set; }

        [Required]
        [StringLength(1)]
        public string SUPPORTSIMPLEMENTATION { get; set; }

        public decimal CONNECTORRELATIONSHIPID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<CDI_CACHE_CONTROL> CDI_CACHE_CONTROL { get; set; }

        public virtual ICollection<EMS_CONNECTOR_COMPANY> EMS_CONNECTOR_COMPANY { get; set; }

        public virtual ICollection<EMS_CONNECTOR_FILE_TYPE> EMS_CONNECTOR_FILE_TYPE { get; set; }

        public virtual EMS_CONNECTOR_TYPE EMS_CONNECTOR_TYPE { get; set; }

        public virtual EMS_CONNECTOR_INTERFACE_TYPE EMS_CONNECTOR_INTERFACE_TYPE { get; set; }

        public virtual EMS_CONNECTOR_RELATIONSHIP EMS_CONNECTOR_RELATIONSHIP { get; set; }

        public virtual ICollection<EMS_CONNECTOR_PROPERTY> EMS_CONNECTOR_PROPERTY { get; set; }

        public virtual ICollection<EMS_CONNECTOR_VALIDATION_ERROR> EMS_CONNECTOR_VALIDATION_ERROR { get; set; }
    }
}
