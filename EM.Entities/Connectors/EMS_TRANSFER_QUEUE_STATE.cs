using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_TRANSFER_QUEUE_STATE")]
    public partial class EMS_TRANSFER_QUEUE_STATE
    {
        [Key]        
        public decimal QUEUESTATEID { get; set; }

        [StringLength(25)]
        public string QUEUESTATECODE { get; set; }

        [StringLength(250)]
        public string DESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }
    }
}
