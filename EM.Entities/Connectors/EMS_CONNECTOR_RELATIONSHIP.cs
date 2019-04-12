using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_RELATIONSHIP")]
    public partial class EMS_CONNECTOR_RELATIONSHIP
    {
        public EMS_CONNECTOR_RELATIONSHIP()
        {
            EMS_CONNECTOR = new HashSet<EMS_CONNECTOR>();
        }

        [Key]
        public decimal CONNECTORRELATIONSHIPID { get; set; }

        [Required]
        [StringLength(25)]
        public string CONNECTORRELATIONSHIPCODE { get; set; }

        [Required]
        [StringLength(255)]
        public string DESCRIPTION { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUESRID { get; set; }

        public virtual ICollection<EMS_CONNECTOR> EMS_CONNECTOR { get; set; }
    }
}
