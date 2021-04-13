using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_KEYNAME")]
    public partial class EMS_CONNECTOR_KEYNAME
    {
        public EMS_CONNECTOR_KEYNAME()
        {
            EMS_CONNECTOR_KEY = new HashSet<EMS_CONNECTOR_KEY>();
        }

        [Key]
        [Column(Order = 0)]
        public decimal CONNECTORKEYNAMEID { get; set; }

        [StringLength(100)]
        public string KEYNAME { get; set; }

        [StringLength(2000)]
        public string DESCRIPTION { get; set; }

        public DateTime? LASTMODIFIEDDATE { get; set; }

        public decimal? LASTMODIFIEDUSER { get; set; }

        public virtual ICollection<EMS_CONNECTOR_KEY> EMS_CONNECTOR_KEY { get; set; }
    }
}

