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

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER1 { get; set; }

        public virtual EMS_REPORT_RESTRICTION_ENTITY EMS_REPORT_RESTRICTION_ENTITY { get; set; }
    }
}
