using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Accounting
{
    [Table("EMS_RECHARGE_COUNTRY_RULE")]
    public partial class EMS_RECHARGE_COUNTRY_RULE
    {
        [Key]
        [Column(Order = 0)]
        public decimal ALLOCID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal RULEID { get; set; }

        [StringLength(1)]
        public string PRICEDATEBASIS { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal COMPANYID { get; set; }

        public virtual EMS_RECHARGE_ALLOC_RULE EMS_RECHARGE_ALLOC_RULE { get; set; }
    }
}
