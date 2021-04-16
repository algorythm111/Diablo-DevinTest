using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_AWARD_PROP")]
    public partial class EMS_CONNECTOR_AWARD_PROP
    {
        [Key]
        [Column(Order = 0)]
        public decimal CONNECTORAWARDPROPID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal RSAWARDID { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal CONNECTORKEYID { get; set; }
        
        [StringLength(200)]
        public string VALUE { get; set; }

        public DateTime? LASTMODIFIEDDATE { get; set; }

        public decimal? LASTMODIFIEDUSER { get; set; }

        public virtual EMS_CONNECTOR_KEY EMS_CONNECTOR_KEY { get; set; }

    }
}
