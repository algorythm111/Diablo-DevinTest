using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_KEY")]
    public partial class EMS_CONNECTOR_KEY
    {
        [Key]
        [Column(Order = 0)]
        public decimal CONNECTORKEYID { get; set; }

        public decimal CONNECTORID { get; set; }

        public decimal CONNECTORKEYNAMEID { get; set; }

        public DateTime? LASTMODIFIEDDATE { get; set; }

        public decimal? LASTMODIFIEDUSER { get; set; }

        public virtual EMS_CONNECTOR_KEYNAME EMS_CONNECTOR_KEYNAME { get; set; }

        public virtual ICollection<EMS_CONNECTOR_GRANT_PROP> EMS_CONNECTOR_GRANT_PROP { get; set; }
    }
}
