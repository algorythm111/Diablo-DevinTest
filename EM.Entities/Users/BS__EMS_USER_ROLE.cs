using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Users
{
    [Table("BS__EMS_USER_ROLE")]
    public partial class BS__EMS_USER_ROLE
    {
        public BS__EMS_USER_ROLE()
        {
            BS__EMS_COMPANY_ROLE_USER = new HashSet<BS__EMS_COMPANY_ROLE_USER>();
            BS__EMS_USER_SECURITY_LEVEL = new HashSet<BS__EMS_USER_SECURITY_LEVEL>();
        }

        [Key]
        [Column(Order = 0)]
        public decimal USERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal ROLEID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<BS__EMS_COMPANY_ROLE_USER> BS__EMS_COMPANY_ROLE_USER { get; set; }

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        public virtual ICollection<BS__EMS_USER_SECURITY_LEVEL> BS__EMS_USER_SECURITY_LEVEL { get; set; }
    }
}
