using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_FILE_TYPE")]
    public partial class EMS_CONNECTOR_FILE_TYPE
    {
        public EMS_CONNECTOR_FILE_TYPE()
        {
            EMS_CONNECTOR_FILE = new HashSet<EMS_CONNECTOR_FILE>();
        }

        [Key]        
        public decimal CONNECTORFILETYPEID { get; set; }

        [StringLength(30)]
        public string FORMATCODE { get; set; }

        [StringLength(250)]
        public string FORMATDESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? CONNECTORID { get; set; }

        public virtual EMS_CONNECTOR EMS_CONNECTOR { get; set; }

        public virtual ICollection<EMS_CONNECTOR_FILE> EMS_CONNECTOR_FILE { get; set; }

        public virtual ICollection<EMS_CONNECTOR_CACHE> EMS_CONNECTOR_CACHE { get; set; }

        public decimal? CONNECTORFILEDATATYPEID { get; set; }

        public virtual EMS_CONNECTOR_FILE_DATATYPE EMS_CONNECTOR_FILE_DATATYPE { get; set; }
    }
}
