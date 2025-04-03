using EM.BusinessLogic.CustomImport;
using EM.Entities.Companies;
using EM.Entities.Connectors;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.CustomImports
{
    [Table("EMS_CIMP_LAYOUT")]
    public class EMS_CIMP_LAYOUT
    {
        [Key, Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal CIMPLAYOUTID { get; set; }

        [Key, Column(Order = 1)]
        [Required]
        public decimal CIMPFILETYPEID { get; set; }

        [Required]
        public decimal CONNECTORCOMPANYFILEID { get; set; }

        [Required]
        public decimal COMPANYID { get; set; }

        [Required, MaxLength(200)]
        public string NAME { get; set; }

        [MaxLength(500)]
        public string IGNOREDLINES { get; set; }

        public int? HEADERROWCOUNT { get; set; }

        [Required]
        public DateTime LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [Required, MaxLength(1)]
        public string ACTIONTYPE { get; set; }

        [Required]
        [StringLength(1)]
        public string ISACTIVE { get; set; }
        [Required]
        public CustomImportOperationType OPERATIONTYPE { get; set; }

        public virtual EMS_CIMP_FILE_TYPE EMS_CIMP_FILE_TYPE { get; set; }

        public virtual EMS_CONNECTOR_COMPANY_FILE EMS_CONNECTOR_COMPANY_FILE { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        public virtual ICollection<EMS_CIMP_LAYOUT_COLUMN> EMS_CIMP_LAYOUT_COLUMNS { get; set; }
    }
}
