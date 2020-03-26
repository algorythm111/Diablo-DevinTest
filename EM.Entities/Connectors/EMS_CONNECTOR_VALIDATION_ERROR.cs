using EM.Entities.Companies;
using EM.Entities.Connectors;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_VALIDATION_ERROR")]
    public partial class EMS_CONNECTOR_VALIDATION_ERROR
    {
        [Key]
        public decimal VALIDATIONID { get; set; }

        public DateTime RUNDATE { get; set; }

        public decimal? TRANSFERQUEUEID { get; set; }

        [Required]
        [StringLength(100)]
        public string KEYNAME { get; set; }

        [StringLength(100)]
        public string KEYVALUE { get; set; }

        [StringLength(2000)]
        public string MESSAGE { get; set; }

        [StringLength(20)]
        public string SEVERITY { get; set; }

        public virtual EMS_CONNECTOR EMS_CONNECTOR { get; set; }

        public virtual EMS_TRANSFER_QUEUE EMS_TRANSFER_QUEUE { get; set; }
    }
}
