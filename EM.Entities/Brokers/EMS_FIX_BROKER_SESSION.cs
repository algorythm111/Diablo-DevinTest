using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_FIX_BROKER_SESSION")]
    public partial class EMS_FIX_BROKER_SESSION
    {
        [Key]
        [Column(Order = 0)]
        public decimal BROKERID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string SESSIONID { get; set; }

        [Required]
        [StringLength(15)]
        public string HOSTIP { get; set; }

        public decimal PORTNUMBER { get; set; }

        [Required]
        [StringLength(15)]
        public string SENDERCOMPID { get; set; }

        [Required]
        [StringLength(15)]
        public string TARGETCOMPID { get; set; }

        [Required]
        [StringLength(15)]
        public string DELIVERTOCOMPID { get; set; }

        [Required]
        [StringLength(10)]
        public string EXCHANGEID { get; set; }

        [Required]
        [StringLength(1)]
        public string ACTIVEFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string STATUS { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [Required]
        [StringLength(50)]
        public string APPLICATIONID { get; set; }

        public DateTime? BROKERCONNECTIONOPENTIME { get; set; }

        public DateTime? BROKERCONNECTIONCLOSETIME { get; set; }

        [StringLength(15)]
        public string DELIVERTOSUBID { get; set; }

        public virtual EMS_BROKER EMS_BROKER { get; set; }

        public virtual EMS_STOCK_EXCHANGE EMS_STOCK_EXCHANGE { get; set; }
    }
}
