using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_PROPERTY")]
    public partial class EMS_CONNECTOR_PROPERTY
    {
        public decimal ID { get; set; }

        public decimal CONNECTORID { get; set; }

        [Required]
        [StringLength(256)]
        public string KEY { get; set; }

        [StringLength(4000)]
        public string VALUE { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public virtual EMS_CONNECTOR EMS_CONNECTOR { get; set; }
    }
}
