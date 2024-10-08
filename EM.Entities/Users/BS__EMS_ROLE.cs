using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.ESPP;
using EM.Entities.Reports;

namespace EM.Entities.Users
{
    /// <summary>
    /// List of roles that users can be part of. Typically we only care about standard roles.
    /// </summary>
    [Table("BS__EMS_ROLE")]
    public partial class BS__EMS_ROLE
    {
        public BS__EMS_ROLE()
        {
            BS__EMS_COMPANY_ROLE = new HashSet<BS__EMS_COMPANY_ROLE>();
            //EMS_REPORT_ROLE = new HashSet<EMS_REPORT_ROLE>();
            EMS_REPORT_COMPANY = new HashSet<EMS_REPORT_COMPANY>();
            BS__EMS_WEB_SITE_SESSION = new HashSet<BS__EMS_WEB_SITE_SESSION>();
            //EMS_USER_PREFERENCE = new HashSet<EMS_USER_PREFERENCE>();
            //EMS_WEB_SITE_TIMEOUT = new HashSet<EMS_WEB_SITE_TIMEOUT>();
            //EMS_WORKFLOW_EMAIL = new HashSet<EMS_WORKFLOW_EMAIL>();
            //EMS_HOMEPAGE_MESSAGE = new HashSet<EMS_HOMEPAGE_MESSAGE>();
            BS__EMS_USER_ROLE = new HashSet<BS__EMS_USER_ROLE>();
            //BS__EMS_ROLE_MENU_ITEM = new HashSet<BS__EMS_ROLE_MENU_ITEM>();
            EMS_EMPLOYEE_FORM = new HashSet<EMS_EMPLOYEE_FORM>();
            LOGI_EMS_ROLE_GROUP_MAPPING = new HashSet<LOGI_EMS_ROLE_GROUP_MAPPING>();
        }

        [Key]
        public decimal ROLEID { get; set; }

        [Required]
        [StringLength(50)]
        public string ROLENAME { get; set; }

        [Required]
        [StringLength(1)]
        public string STANDARDROLE { get; set; }

        [Required]
        [StringLength(1)]
        public string COMPANYREQUIRED { get; set; }

        public decimal? PARENTROLEID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [Required]
        [StringLength(1)]
        public string PROXYEQUITYHOLDERIDREQUIRED { get; set; }

        public string PROXYCOMPANYREQUIRED { get; set; }

        [Required]
        [StringLength(1)]
        public string UDBIDATAENABLED { get; set; }

        [Required]
        [StringLength(1)]
        public string ACTIVE { get; set; }

        public virtual ICollection<BS__EMS_COMPANY_ROLE> BS__EMS_COMPANY_ROLE { get; set; }

        //public virtual ICollection<EMS_REPORT_ROLE> EMS_REPORT_ROLE { get; set; }

        public virtual ICollection<EMS_REPORT_COMPANY> EMS_REPORT_COMPANY { get; set; }

        public virtual ICollection<BS__EMS_WEB_SITE_SESSION> BS__EMS_WEB_SITE_SESSION { get; set; }

        //public virtual ICollection<EMS_USER_PREFERENCE> EMS_USER_PREFERENCE { get; set; }

        //public virtual ICollection<EMS_WEB_SITE_TIMEOUT> EMS_WEB_SITE_TIMEOUT { get; set; }

        //public virtual ICollection<EMS_WORKFLOW_EMAIL> EMS_WORKFLOW_EMAIL { get; set; }

        //public virtual ICollection<EMS_HOMEPAGE_MESSAGE> EMS_HOMEPAGE_MESSAGE { get; set; }

        public virtual ICollection<BS__EMS_USER_ROLE> BS__EMS_USER_ROLE { get; set; }

        //public virtual ICollection<BS__EMS_ROLE_MENU_ITEM> BS__EMS_ROLE_MENU_ITEM { get; set; }

        public virtual ICollection<EMS_EMPLOYEE_FORM> EMS_EMPLOYEE_FORM { get; set; }

        public virtual ICollection<LOGI_EMS_ROLE_GROUP_MAPPING> LOGI_EMS_ROLE_GROUP_MAPPING { get; set; }

        public virtual ESPP_NOTIFICATION_PREFERENCE ESPP_NOTIFICATION_PREFERENCE { get; set; }
    }
}
