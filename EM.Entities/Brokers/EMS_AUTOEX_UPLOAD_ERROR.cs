using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_AUTOEX_UPLOAD_ERROR")]
    public partial class EMS_AUTOEX_UPLOAD_ERROR
    {
        [Key]
        [Column(Order = 0)]
        public decimal ID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal ROWNUMBER { get; set; }

        [StringLength(25)]
        public string TRANSACTIONIDCODE { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal ERRORCODE { get; set; }

        [StringLength(300)]
        public string INVALIDNUMERICFIELDS { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_AUTOEXSVC EMS_AUTOEXSVC { get; set; }
    }
}
