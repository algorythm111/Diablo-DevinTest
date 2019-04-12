using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Accounting
{
    [Table("EMS_RECHARGE_ALLOC_RULE")]
    public partial class EMS_RECHARGE_ALLOC_RULE
    {
        public EMS_RECHARGE_ALLOC_RULE()
        {
            EMS_RECHARGE_COUNTRY_RULE = new HashSet<EMS_RECHARGE_COUNTRY_RULE>();
        }

        [Key]
        public decimal ALLOCID { get; set; }

        [Required]
        [StringLength(3)]
        public string COUNTRYCODE { get; set; }

        [StringLength(100)]
        public string SPNAME { get; set; }

        public decimal? COMPANYID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_RECHARGE_COUNTRY_RULE> EMS_RECHARGE_COUNTRY_RULE { get; set; }
    }

}
