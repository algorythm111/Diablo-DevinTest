using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_COMPANY_PROP")]
    public partial class EMS_CONNECTOR_COMPANY_PROP
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal CONNECTORCOMPANYPROPID { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal CONNECTORKEYID { get; set; }
        
        [StringLength(255)]
        public string VALUE { get; set; }

        public DateTime? LASTMODIFIEDDATE { get; set; }

        public decimal? LASTMODIFIEDUSER { get; set; }

        public virtual EMS_CONNECTOR_KEY EMS_CONNECTOR_KEY { get; set; }
    }
}
