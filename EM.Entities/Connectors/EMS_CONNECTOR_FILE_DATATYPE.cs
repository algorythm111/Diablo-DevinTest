using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CONNECTOR_FILE_DATATYPE")]
    public partial class EMS_CONNECTOR_FILE_DATATYPE
    {
        [Key]        
        public decimal CONNECTORFILEDATATYPEID { get; set; }

        [StringLength(50)]
        public string DISPLAYNAME { get; set; }

        [StringLength(25)]
        public string CODE { get; set; }

        public DateTime? LASTMODIFIEDDATE { get; set; }
    }
}
