namespace EM.Entities
{
    using EM.Entities.Users;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE")]
    public partial class EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal ID { get; set; }

        public decimal REPORTRESTRICTIONCATEGORYVALUEID { get; set; }

        public decimal SUBCATEGORYID { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        public virtual EMS_REPORT_RESTRICTION_CATEGORY_VALUE EMS_REPORT_RESTRICTION_CATEGORY_VALUE { get; set; }
    }
}
