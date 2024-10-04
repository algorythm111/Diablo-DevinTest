using EM.Entities.Reports.Logi;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ReportRestriction
{
    [Table("EMS_REPORT_RESTRICTION_CATEGORY_VALUE")]
    public partial class EMS_REPORT_RESTRICTION_CATEGORY_VALUE
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public EMS_REPORT_RESTRICTION_CATEGORY_VALUE()
        {
            EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE = new HashSet<EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public long RESTRICTIONID { get; set; }

        public decimal CATEGORYID { get; set; }

        [Required]
        [StringLength(1)]
        public string INCLUDEALLSUBCATEGORIES { get; set; }

        public long LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public virtual LOGI_EMS_REPORT_CATEGORY LOGI_EMS_REPORT_CATEGORY { get; set; }
        public virtual EMS_REPORT_RESTRICTION_ENTITY EMS_REPORT_RESTRICTION_ENTITY { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE> EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE { get; set; }
    }
}
