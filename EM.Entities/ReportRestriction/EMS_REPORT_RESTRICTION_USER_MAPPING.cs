using System;
using System.ComponentModel.DataAnnotations.Schema;
namespace EM.Entities.ReportRestriction
{
    [Table("EMS_REPORT_RESTRICTION_USER_MAPPING")]
    public partial class EMS_REPORT_RESTRICTION_USER_MAPPING
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long ID { get; set; }

        public long RESTRICTIONID { get; set; }

        public long USERID { get; set; }

        public long? USERROLEID { get; set; }

        public long LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }
        //public virtual EMS_REPORT_RESTRICTION_ENTITY EMS_REPORT_RESTRICTION_ENTITY { get; set; }
    }
}
