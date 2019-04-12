using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Accounting
{
    [Table("EMS_TAXABLE_GAIN_RULE")]
    public partial class EMS_TAXABLE_GAIN_RULE
    {
        [Key]
        public decimal RULEID { get; set; }

        [StringLength(500)]
        public string DESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

    }

}
