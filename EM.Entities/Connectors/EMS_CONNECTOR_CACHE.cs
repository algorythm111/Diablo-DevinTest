using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_CACHE")]
    public partial class EMS_CONNECTOR_CACHE
    {
        public EMS_CONNECTOR_CACHE()
        {
        }

        [Key]        
        public decimal CONNECTORCACHEID { get; set; }
        public decimal CONNECTORFILETYPEID { get; set; }
        public decimal CACHETABLEID { get; set; }

        [StringLength(1)]
        public string PRELOADCACHE { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }
        public virtual CDI_CACHE_TABLE CDI_CACHE_TABLE { get; set; }
    }
}
