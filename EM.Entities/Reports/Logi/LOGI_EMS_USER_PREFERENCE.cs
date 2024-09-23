using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Users;

namespace EM.Entities.Reports.Logi
{
    [Table("LOGI_REPORT_EMS_USER_PREFERENCE")]
    public partial class LOGI_REPORT_EMS_USER_PREFERENCE
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal USERPREFERENCEID { get; set; }

        public decimal USERID { get; set; }

        public decimal ROLEID { get; set; }

        public decimal USERPREFERENCETYPEID { get; set; }

        public decimal USERREPORTPREFERENCEID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        public virtual EMS_USER_PREFERENCE_TYPE EMS_USER_PREFERENCE_TYPE { get; set; }
    }
}
