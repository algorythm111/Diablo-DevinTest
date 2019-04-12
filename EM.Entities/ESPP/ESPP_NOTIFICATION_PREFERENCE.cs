using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Users;

namespace EM.Entities.ESPP
{
    [Table("ESPP_NOTIFICATION_PREFERENCE")]
    public partial class ESPP_NOTIFICATION_PREFERENCE
    {
        [Key]
        public decimal NOTIFICATIONPREFERENCEID { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal ROLEID { get; set; }

        public decimal NOTIFICATIONSENABLED { get; set; }

        [StringLength(250)]
        public string DEFAULTFROMADDRESS { get; set; }

        public decimal ENABLESENDTOPARTICIPANT { get; set; }

        public decimal ENABLESENDTOROLE { get; set; }

        public decimal ENABLESENDTOEMAIL { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }
    }
}
