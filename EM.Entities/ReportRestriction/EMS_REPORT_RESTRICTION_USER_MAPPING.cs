namespace EM.Entities
{
    using EM.Entities.Users;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("EMS_REPORT_RESTRICTION_USER_MAPPING")]
    public partial class EMS_REPORT_RESTRICTION_USER_MAPPING
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal ID { get; set; }

        public decimal RESTRICTIONID { get; set; }

        public decimal USERID { get; set; }

        public decimal? USERROLEID { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }
    }
}
