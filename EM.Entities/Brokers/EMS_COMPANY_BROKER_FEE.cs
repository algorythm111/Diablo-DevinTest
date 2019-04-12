using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_COMPANY_BROKER_FEE")]
    public partial class EMS_COMPANY_BROKER_FEE
    {
        [Key]
        public decimal COMPANYBROKERFEEID { get; set; }

        public decimal COMPANYBROKERID { get; set; }

        public decimal? BROKERFEEID { get; set; }

        [Required]
        [StringLength(1)]
        public string APPLIESTOSDSORDER { get; set; }

        [Required]
        [StringLength(1)]
        public string APPLIESTONONSDSORDER { get; set; }

        public decimal FEEAMOUNT { get; set; }

        [Required]
        [StringLength(1)]
        public string CHARGEPARTICIPANTFLAG { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual EMS_BROKER_FEE EMS_BROKER_FEE { get; set; }

        public virtual EMS_COMPANY_BROKER EMS_COMPANY_BROKER { get; set; }
    }
}
