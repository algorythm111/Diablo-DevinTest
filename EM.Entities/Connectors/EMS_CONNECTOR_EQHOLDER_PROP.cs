using EM.Entities.Equityholders;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_EQHOLDER_PROP")]
    public partial class EMS_CONNECTOR_EQHOLDER_PROP
    {
        [Key]
        public decimal CONNECTOREQHOLDERPROPID { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        public decimal? CONNECTORKEYID { get; set; }

        [StringLength(200)]
        public string VALUE { get; set; }

        public DateTime? LASTMODIFIEDDATE { get; set; }

        public decimal? LASTMODIFIEDUSER { get; set; }

        public virtual EMS_CONNECTOR_KEY EMS_CONNECTOR_KEY { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
