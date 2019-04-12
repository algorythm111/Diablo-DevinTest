using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;
using EM.Entities.Menus;
using EM.Entities.Users;

namespace EM.Entities.Companies
{
    /// <summary>
    /// Map of roles assigned to a user that require a company, and what that company is.
    /// </summary>
    [Table("BS__EMS_COMPANY_ROLE_USER")]
    public partial class BS__EMS_COMPANY_ROLE_USER
    {
        public BS__EMS_COMPANY_ROLE_USER()
        {
            EMS_EQUITYHOLDER_ADVISOR = new HashSet<EMS_EQUITYHOLDER_ADVISOR>();
        }

        [Key]
        [Column(Order = 0)]
        public decimal ROLEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal USERID { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal COMPANYID { get; set; }

        public decimal SECURITYLEVEL { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(100)]
        public string SSOFEDERATIONID { get; set; }

        [StringLength(10)]
        public string NSTICKET { get; set; }

        public virtual BS__EMS_COMPANY_ROLE BS__EMS_COMPANY_ROLE { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_ADVISOR> EMS_EQUITYHOLDER_ADVISOR { get; set; }

        public virtual BS__EMS_USER_ROLE BS__EMS_USER_ROLE { get; set; }

        public virtual BS__EMS_SECURITY_LEVEL BS__EMS_SECURITY_LEVEL { get; set; }
    }
}
