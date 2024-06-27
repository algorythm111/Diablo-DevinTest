namespace EM.Entities
{
    using EM.Entities.Users;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("EMS_REPORT_RESTRICTION_REPORT_VALUE")]
    public partial class EMS_REPORT_RESTRICTION_REPORT_VALUE
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal ID { get; set; }

        public decimal RESTRICTIONID { get; set; }

        public string REPORTCODE { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

    }
}
