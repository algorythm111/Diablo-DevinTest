using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_CATEGORY")]
    public partial class EMS_REPORT_CATEGORY
    {
        public EMS_REPORT_CATEGORY()
        {
            EMS_REPORT_SUBCATEGORY = new HashSet<EMS_REPORT_SUBCATEGORY>();
        }

        [Required]
        [StringLength(25)]
        public string CATEGORYNAME { get; set; }

        [Key]
        public decimal CATEGORYID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_REPORT_SUBCATEGORY> EMS_REPORT_SUBCATEGORY { get; set; }
    }
}
