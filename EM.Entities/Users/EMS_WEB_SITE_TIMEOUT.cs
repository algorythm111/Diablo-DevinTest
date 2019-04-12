using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Users
{
    [Table("EMS_WEB_SITE_TIMEOUT")]
    public partial class EMS_WEB_SITE_TIMEOUT
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal ROLEID { get; set; }

        public decimal TIMEOUTMINUTES { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }
    }
}
