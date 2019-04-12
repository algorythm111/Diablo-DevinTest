using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Equityholders;

namespace EM.Entities.Section16
{
    [Table("EMS_SECTION16_EVENT_LOG")]
    public partial class EMS_SECTION16_EVENT_LOG
    {
        [Key]
        public decimal SECTION16EVENTLOGID { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal EQUITYHOLDERID { get; set; }

        [Required]
        [StringLength(1)]
        public string FORMTYPE { get; set; }

        public DateTime TRANSACTIONDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string TRANSACTIONTYPECODE { get; set; }

        [Required]
        [StringLength(50)]
        public string TRANSACTIONTYPE { get; set; }

        public decimal TRANSACTIONID { get; set; }

        public DateTime? FILEDDATE { get; set; }

        public decimal? SHARESTRANSACTED { get; set; }

        public decimal? TRANSACTIONPRICE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime? COPIEDTOS16S { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
