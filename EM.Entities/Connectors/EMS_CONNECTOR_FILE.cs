using EM.Entities.Brokers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_FILE")]
    public partial class EMS_CONNECTOR_FILE
    {
        public EMS_CONNECTOR_FILE()
        {
            EMS_CONNECTOR_COMPANY_FILE = new HashSet<EMS_CONNECTOR_COMPANY_FILE>();
            EMS_CONNECTOR_FILE_DEPENDENCY = new HashSet<EMS_CONNECTOR_FILE_DEPENDENCY>();
            EMS_CONNECTOR_FILE_DEPENDENCY1 = new HashSet<EMS_CONNECTOR_FILE_DEPENDENCY>();
        }

        [Key]
        public decimal CONNECTORFILEID { get; set; }

        [StringLength(100)]
        public string NAME { get; set; }

        [StringLength(250)]
        public string DESCRIPTION { get; set; }

        public string DISPLAYNAME { get; set; }

        [StringLength(1)]
        public string TRANSFERTYPECODE { get; set; }

        public decimal TRANSFERTYPEID { get; set; }

        [StringLength(250)]
        public string TEMPLATEFILENAME { get; set; }

        [StringLength(250)]
        public string IMPLEMENTATIONFILENAME { get; set; }

        public decimal? MAXRETRYCOUNT { get; set; }

        public decimal? SORTORDER { get; set; }

        [Required]
        [StringLength(1)]
        public string OPTIONAL { get; set; }

        [StringLength(1)]
        public string TEMPLATEDATEMUSTBETODAY { get; set; }

        [StringLength(1)]
        public string ONCEPERDAY { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? CONNECTORFILETYPEID { get; set; }

        public string TRANSFERPARMS { get; set; }

        public string FILTERSTOREDPROCEDURE { get; set; }

        public string FILTERMANUALEXPORTS { get; set; }

        [StringLength(1)]
        public string ENABLED { get; set; }

        [Required]
        [StringLength(1)]
        public string ISTRANSFERMODECONFIGURABLE { get; set; } = "N";

        [StringLength(1)]
        public string ESPPFILE { get; set; }

        public virtual EMS_CONNECTOR_FILE_TYPE EMS_CONNECTOR_FILE_TYPE { get; set; }

        public virtual ICollection<EMS_CONNECTOR_COMPANY_FILE> EMS_CONNECTOR_COMPANY_FILE { get; set; }

        public virtual ICollection<EMS_CONNECTOR_FILE_DEPENDENCY> EMS_CONNECTOR_FILE_DEPENDENCY { get; set; }

        public virtual ICollection<EMS_CONNECTOR_FILE_DEPENDENCY> EMS_CONNECTOR_FILE_DEPENDENCY1 { get; set; }

        public virtual ICollection<EMS_BROKER_VALIDATION_KEYNAME> EMS_BROKER_VALIDATION_KEYNAME { get; set; }
    }
}
