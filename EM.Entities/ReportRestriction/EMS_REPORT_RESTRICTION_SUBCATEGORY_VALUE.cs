namespace EM.Entities
{
    using EM.Entities.Users;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE")]
    public partial class EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public long REPORTRESTRICTIONCATEGORYVALUEID { get; set; }

        public string INCLUDEALLREPORTS { get; set; }

        public decimal SUBCATEGORYID { get; set; }

        public long LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public virtual EMS_REPORT_RESTRICTION_CATEGORY_VALUE EMS_REPORT_RESTRICTION_CATEGORY_VALUE { get; set; }
    }
}
