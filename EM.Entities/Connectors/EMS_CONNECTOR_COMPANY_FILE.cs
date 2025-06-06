using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.CustomImports;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_COMPANY_FILE")]
    public partial class EMS_CONNECTOR_COMPANY_FILE
    {
        public EMS_CONNECTOR_COMPANY_FILE()
        {
            EMS_CONNECTOR_COMPANY_APPROVE = new HashSet<EMS_CONNECTOR_COMPANY_APPROVE>();
            EMS_TRANSFER_QUEUE = new HashSet<EMS_TRANSFER_QUEUE>();
            EMS_CIMP_LAYOUTS = new HashSet<EMS_CIMP_LAYOUT>();
        }

        [Key]
        public decimal CONNECTORCOMPANYFILEID { get; set; }

        public decimal CONNECTORFILEID { get; set; }

        [StringLength(250)]
        public string FILENAME { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal? SCHEDULEID { get; set; }

        [Required]
        [StringLength(1)]
        public string APPROVEFLAG { get; set; }

        public DateTime? APPROVALDATE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public string TRANSFERPARMS { get; set; }

        public string FILTERSTOREDPROCEDURE { get; set; }

        public DateTime? LASTRUNDATETIME {get; set; }

        [Required]
        [StringLength(1)]
        public string INCLUDED { get; set; }

        [Required]
        [StringLength(1)]
        public string INCLUDEDINMANUAL { get; set; } = "Y";

        [StringLength(250)]
        public string IMPLEMENTATIONFILENAME { get; set; }

        [StringLength(1)]
        public string ENABLED { get; set; }

        [StringLength(1)]
        public string ESPPFILE { get; set; }

        public virtual ICollection<EMS_CONNECTOR_COMPANY_APPROVE> EMS_CONNECTOR_COMPANY_APPROVE { get; set; }

        public virtual EMS_CONNECTOR_FILE EMS_CONNECTOR_FILE { get; set; }

        public virtual ICollection<EMS_TRANSFER_QUEUE> EMS_TRANSFER_QUEUE { get; set; }

        public virtual ICollection<EMS_CIMP_LAYOUT> EMS_CIMP_LAYOUTS { get; set; } // Added navigation property
    }
}
