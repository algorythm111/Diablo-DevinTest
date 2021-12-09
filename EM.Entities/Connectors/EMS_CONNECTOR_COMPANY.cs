using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_COMPANY")]
    public partial class EMS_CONNECTOR_COMPANY
    {
        [Key]
        public decimal CONNECTORCOMPANYID { get; set; }

        public decimal CONNECTORID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(1)]
        public string ENABLED { get; set; }

        [Required]
        [StringLength(1)]
        public string AUTOAPPROVEFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string ONETIMEAPPROVEFLAG { get; set; }

        public decimal? IMPORTSCHEDULEID { get; set; }

        public decimal? EXPORTSCHEDULEID { get; set; }

        public decimal? RELEASELOOKBACKDAYS { get; set; }

        public decimal? RELEASELOOKFORWARDDAYS { get; set; }

        [StringLength(50)]
        public string CONNECTORCLIENTID { get; set; }

        [Required]
        [StringLength(1)]
        public string INIMPLEMENTATION { get; set; }

        [StringLength(100)]
        public string FILENAMEPREFIX { get; set; }

        [StringLength(10)]
        public string FILENAMECOMPANYIDENTIFIER { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string USEBANKEDSHARESMODEL { get; set; }

        [StringLength(1)]
        public string RELEASEEXPORTEMPTYFILE { get; set; }

        [StringLength(9)]
        public string BOFALEPNUMBER { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_CONNECTOR EMS_CONNECTOR { get; set; }
    }
}
