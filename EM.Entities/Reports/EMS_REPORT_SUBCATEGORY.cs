using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_SUBCATEGORY")]
    public partial class EMS_REPORT_SUBCATEGORY
    {
        [Required]
        [StringLength(50)]
        public string SUBCATEGORYNAME { get; set; }

        [Key]
        [Column(Order = 0)]
        public decimal SUBCATEGORYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal CATEGORYID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_REPORT_CATEGORY EMS_REPORT_CATEGORY { get; set; }
    }
}
