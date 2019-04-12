using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_INTERFACE_TYPE")]
    public partial class EMS_CONNECTOR_INTERFACE_TYPE
    {
        public EMS_CONNECTOR_INTERFACE_TYPE()
        {
            EMS_CONNECTOR = new HashSet<EMS_CONNECTOR>();
        }

        [Key]
        public decimal CONNECTORINTERFACETYPEID { get; set; }

        [Required]
        [StringLength(25)]
        public string CONNECTORINTERFACETYPECODE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUESRID { get; set; }

        public virtual ICollection<EMS_CONNECTOR> EMS_CONNECTOR { get; set; }
    }
}
