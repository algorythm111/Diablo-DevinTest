using EM.Entities.Companies;
using EM.Entities.Connectors;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER_VALIDATION_ERROR")]
    public partial class EMS_BROKER_VALIDATION_ERROR
    {
        [Key]
        public decimal VALIDATIONID { get; set; }

        public DateTime RUNDATE { get; set; }

        public decimal BROKERID { get; set; }

        [Required]
        [StringLength(30)]
        public string BROKERINTERFACEID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(50)]
        public string EXPORTTYPE { get; set; }

        [Required]
        [StringLength(100)]
        public string EXPORTKEY { get; set; }

        [StringLength(1000)]
        public string ERRORTEXT { get; set; }

        public decimal? CONNECTORFILEID { get; set; }

        public decimal? TRANSFERQUEUEID { get; set; }

        [StringLength(20)]
        public string SEVERITY { get; set; }

        public decimal? FILERECNUM { get; set; }

        [StringLength(100)]
        public string FIELDNAME { get; set; }

        [StringLength(1)]
        public string RECORDTYPE { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_BROKER EMS_BROKER { get; set; }

        public virtual EMS_TRANSFER_QUEUE EMS_TRANSFER_QUEUE { get; set; }
    }
}
