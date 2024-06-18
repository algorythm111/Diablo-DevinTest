using EM.Entities.Companies;
using EM.Entities.Connectors;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_BROKER_VALIDATION_KEYNAME")]
    public partial class EMS_BROKER_VALIDATION_KEYNAME
    {
        [Required]
        [Key]
        [StringLength(200)]
        public string EXPORTTYPE { get; set; }

        [Required]
        [StringLength(200)]
        public string EXPORTKEYNAME { get; set; }

        public decimal? CONNECTORFILEID { get; set; }

        public virtual EMS_CONNECTOR_FILE EMS_CONNECTOR_FILE { get; set; }
    }
}
