using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Users;

namespace EM.Entities.Reports.Logi
{
    [Table("LOGI_EMS_REPORT_CAT_SUBCAT_MAP")]
    public partial class LOGI_EMS_REPORT_CAT_SUBCAT_MAP
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal ID { get; set; }

        [Required]
        public decimal REPORTID { get; set; }

        [Required]
        public decimal CATEGORYID { get; set; }

        [Required]
        public decimal SUBCATEGORYID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual LOGI_EMS_REPORT LOGI_EMS_REPORT { get; set; }

        public virtual LOGI_EMS_REPORT_SUBCATEGORY LOGI_EMS_REPORT_SUBCATEGORY { get; set; }
    }
}
