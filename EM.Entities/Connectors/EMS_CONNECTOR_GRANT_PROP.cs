using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_GRANT_PROP")]
    public partial class EMS_CONNECTOR_GRANT_PROP
    {
        [Key]
        [Column(Order = 0)]
        public decimal CONNECTORGRANTPROPID { get; set; }

        public decimal GRANTID { get; set; }

        public decimal CONNECTORKEYID { get; set; }

        [StringLength(200)]
        public string VALUE { get; set; }

        public DateTime? LASTMODIFIEDDATE { get; set; }

        public decimal? LASTMODIFIEDUSER { get; set; }

        public virtual EMS_CONNECTOR_KEY EMS_CONNECTOR_KEY { get; set; }
    }
}