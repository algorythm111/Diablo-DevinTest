using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("BS__EMS_WEB_SITE_SESSION")]
    public partial class BS__EMS_WEB_SITE_SESSION
    {
        public BS__EMS_WEB_SITE_SESSION()
        {
            //EMS_TMP_RPTBLDR_REPORT_COLUMN = new HashSet<EMS_TMP_RPTBLDR_REPORT_COLUMN>();
            //EMS_TMP_RPTBLDR_RPT_PARAMETER = new HashSet<EMS_TMP_RPTBLDR_RPT_PARAMETER>();
            //EMS_TMP_RPTBLDR_DISP_PARM_GRP = new HashSet<EMS_TMP_RPTBLDR_DISP_PARM_GRP>();
            //EMS_TMP_RPTBLDR_DISP_PARM_GRP1 = new HashSet<EMS_TMP_RPTBLDR_DISP_PARM_GRP1>();
            //EMS_TMP_RPTBLDR_RPT_ROLE = new HashSet<EMS_TMP_RPTBLDR_RPT_ROLE>();
            //EMS_TMP_RPTBLDR_REPORT_SQL = new HashSet<EMS_TMP_RPTBLDR_REPORT_SQL>();
            BS__EMS_WEB_SITE_SESSION_VAR = new HashSet<BS__EMS_WEB_SITE_SESSION_VAR>();
            //BS__EMS_WEB_SITE_SESSION_DATA = new HashSet<BS__EMS_WEB_SITE_SESSION_DATA>();
        }

        [Key]
        public decimal SESSIONID { get; set; }

        public Guid? LOGISESSIONID { get; set; }
        public Guid? DATADISCOVERYSESSIONID { get; set; }


        [Required]
        [StringLength(32)]
        public string SUID { get; set; }

        [Required]
        [StringLength(1)]
        public string LOGGEDINFLAG { get; set; }

        public decimal? USERID { get; set; }

        public decimal? ROLEID { get; set; }

        [StringLength(4000)]
        public string URL { get; set; }

        public DateTime TIMESTAMP { get; set; }

        public decimal TIMEOUT { get; set; }

        public decimal? SECURITYLEVEL { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? WEBSITELAYOUTID { get; set; }

        public decimal? PARENTROLEID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string CALLEDFROMCBA { get; set; }

        [StringLength(1)]
        public string LOGFLAG { get; set; }

        [StringLength(25)]
        public string REPORTCODE { get; set; }

        public DateTime? SESSIONEXPDATETIME { get; set; }

        [StringLength(100)]
        public string REMOTEIPADDRESS { get; set; }

        [StringLength(1000)]
        public string BROWSERINFO { get; set; }

        [StringLength(50)]
        public string CLIENTID { get; set; }

        public decimal? BROKERID { get; set; }

        public decimal? BROKERINTERFACEID { get; set; }

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        //public virtual BS__EMS_WEB_SITE_LAYOUT BS__EMS_WEB_SITE_LAYOUT { get; set; }

        //public virtual ICollection<EMS_TMP_RPTBLDR_REPORT_COLUMN> EMS_TMP_RPTBLDR_REPORT_COLUMN { get; set; }

        //public virtual ICollection<EMS_TMP_RPTBLDR_RPT_PARAMETER> EMS_TMP_RPTBLDR_RPT_PARAMETER { get; set; }

        //public virtual ICollection<EMS_TMP_RPTBLDR_DISP_PARM_GRP> EMS_TMP_RPTBLDR_DISP_PARM_GRP { get; set; }

        //public virtual ICollection<EMS_TMP_RPTBLDR_DISP_PARM_GRP1> EMS_TMP_RPTBLDR_DISP_PARM_GRP1 { get; set; }

        //public virtual EMS_TMP_RPTBLDR_REPORT EMS_TMP_RPTBLDR_REPORT { get; set; }

        //public virtual ICollection<EMS_TMP_RPTBLDR_RPT_ROLE> EMS_TMP_RPTBLDR_RPT_ROLE { get; set; }

        //public virtual ICollection<EMS_TMP_RPTBLDR_REPORT_SQL> EMS_TMP_RPTBLDR_REPORT_SQL { get; set; }

        public virtual ICollection<BS__EMS_WEB_SITE_SESSION_VAR> BS__EMS_WEB_SITE_SESSION_VAR { get; set; }

        //public virtual EMS_TEMP_PEER_GRP_PRICES EMS_TEMP_PEER_GRP_PRICES { get; set; }

        //public virtual EMS_UPLOAD_COMPANY EMS_UPLOAD_COMPANY { get; set; }

        //public virtual ICollection<BS__EMS_WEB_SITE_SESSION_DATA> BS__EMS_WEB_SITE_SESSION_DATA { get; set; }
    }
}
