using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Users;

namespace EM.Entities.Reports.Logi
{
    [Table("LOGI_EMS_REPORT_SUBCATEGORY")]
    public partial class LOGI_EMS_REPORT_SUBCATEGORY
    {
        [Key]
        [Column(Order = 0)]
        public decimal SUBCATEGORYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal CATEGORYID { get; set; }

        [Required]
        [StringLength(50)]
        public string SUBCATEGORYNAME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual LOGI_EMS_REPORT_CATEGORY LOGI_EMS_REPORT_CATEGORY { get; set; }
    }
}
