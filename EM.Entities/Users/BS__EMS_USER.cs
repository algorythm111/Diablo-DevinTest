using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Accounting;
using EM.Entities.Analytics;
using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.TransactionAttribute;
using EM.Entities.Workflow;

namespace EM.Entities.Users
{
    /// <summary>
    /// List of all Certent users that can log into our system
    /// </summary>
    [Table("BS__EMS_USER")]
    public partial class BS__EMS_USER
    {
        public BS__EMS_USER()
        {
            EMS_EQUITYHOLDER = new HashSet<EMS_EQUITYHOLDER>();
            BS__EMS_WEB_SITE_SESSION = new HashSet<BS__EMS_WEB_SITE_SESSION>();
            EMS_SSO_MAP = new HashSet<EMS_SSO_MAP>();
            //EMS_WORKFLOW_QUEUE = new HashSet<EMS_WORKFLOW_QUEUE>();
            //EMS_USER_PREFERENCE = new HashSet<EMS_USER_PREFERENCE>();
            EMS_WORKFLOW_EMAIL = new HashSet<EMS_WORKFLOW_EMAIL>();
            EMS_PARTICIPANT_ADVISOR = new HashSet<EMS_PARTICIPANT_ADVISOR>();
            //EMS_PARTICIPANT_HOME_PAGE_MSG = new HashSet<EMS_PARTICIPANT_HOME_PAGE_MSG>();
            BS__EMS_USER_ROLE = new HashSet<BS__EMS_USER_ROLE>();
            EMS_COMPANY_EXTENDED = new HashSet<EMS_COMPANY_EXTENDED>();
            //BS__EMS_USER_PASSWORDS = new HashSet<BS__EMS_USER_PASSWORDS>();
            EMS_CARVE_OUT = new HashSet<EMS_CARVE_OUT>();
            LOGI_EMS_USER_MAPPING = new HashSet<LOGI_EMS_USER_MAPPING>();
            LOCKDOWN_MASTERS = new HashSet<LOCKDOWN_MASTER>();
            PEC_MASTERS = new HashSet<PEC_MASTER>();
            EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE = new HashSet<EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE>();
            EMS_TRANSACTION_ATTRIBUTE_RS_EVENT = new HashSet<EMS_TRANSACTION_ATTRIBUTE_RS_EVENT>();
        }

        [Key]
        public decimal USERID { get; set; }

        [Required]
        [StringLength(50)]
        public string LOGINID { get; set; }

        public decimal? CONTACTINFOID { get; set; }

        [Required]
        [StringLength(1)]
        public string PASSWORDMUSTCHANGE { get; set; }

        [Required]
        [StringLength(1)]
        public string PASSWORDCANNOTCHANGE { get; set; }

        [Required]
        [StringLength(1)]
        public string PASSWORDNEVEREXPIRES { get; set; }

        public decimal PASSWORDVALIDFORDAYS { get; set; }

        [Required]
        [StringLength(1)]
        public string ACCOUNTDISABLED { get; set; }

        [Required]
        [StringLength(1)]
        public string ACCOUNTPERMANENTDISABLED { get; set; }

        public DateTime? PASSWORDMODIFIEDDATE { get; set; }

        public decimal? UNSUCCESSFULLOGINATTEMPTS { get; set; }

        public DateTime? LASTLOGIN { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string PASSWORDRESTRICTEDFLAG { get; set; }

        [StringLength(1)]
        public string SSOENABLED { get; set; }

        [MaxLength(64)]
        public string RESETPASSWORDKEY { get; set; }

        public DateTime? RESETPASSWORDKEYGENERATEDATE { get; set; }

        [StringLength(1)]
        public string SUPPORTCASEPROVIDER { get; set; }

        [StringLength(1)]
        public string NEWDEVICELOGINNOTIFY { get; set; }

        [StringLength(1)]
        public string NEWDEVICELOGINCHALLENGE { get; set; }

        [StringLength(1)]
        public string ENABLECAPTABLEANALYTICS { get; set; }

        [MaxLength(256)]
        public byte[] PASSWORD { get; set; }

        public virtual BS__EMS_CONTACT_INFO BS__EMS_CONTACT_INFO { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER> EMS_EQUITYHOLDER { get; set; }

        public virtual ICollection<BS__EMS_WEB_SITE_SESSION> BS__EMS_WEB_SITE_SESSION { get; set; }

        public virtual EMS_SSO_COMMUNITY_USER EMS_SSO_COMMUNITY_USER { get; set; }

        public virtual ICollection<EMS_SSO_MAP> EMS_SSO_MAP { get; set; }

        public virtual ICollection<EMS_WORKFLOW_QUEUE> EMS_WORKFLOW_QUEUE { get; set; }

        //public virtual ICollection<EMS_USER_PREFERENCE> EMS_USER_PREFERENCE { get; set; }

        public virtual EMS_USER_AT_LARGE EMS_USER_AT_LARGE { get; set; }

        public virtual ICollection<EMS_WORKFLOW_EMAIL> EMS_WORKFLOW_EMAIL { get; set; }

        public virtual ICollection<EMS_PARTICIPANT_ADVISOR> EMS_PARTICIPANT_ADVISOR { get; set; }

        public virtual EMS_CERTENT_INTERNAL_USER EMS_CERTENT_INTERNAL_USER { get; set; }

        //public virtual ICollection<EMS_PARTICIPANT_HOME_PAGE_MSG> EMS_PARTICIPANT_HOME_PAGE_MSG { get; set; }

        public virtual ICollection<BS__EMS_USER_ROLE> BS__EMS_USER_ROLE { get; set; }

        public virtual ICollection<EMS_COMPANY_EXTENDED> EMS_COMPANY_EXTENDED { get; set; }

        //public virtual ICollection<BS__EMS_USER_PASSWORDS> BS__EMS_USER_PASSWORDS { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_GROUP> EMS_EQUITYHOLDER_GROUPS_CREATED { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_GROUP> EMS_EQUITYHOLDER_GROUPS_LAST_MODIFIED { get; set; }
        public virtual ICollection<EMS_CARVE_OUT> EMS_CARVE_OUT { get; set; }
        public virtual ICollection<LOGI_EMS_USER_MAPPING> LOGI_EMS_USER_MAPPING { get; set; }

        public virtual ICollection<LOCKDOWN_MASTER> LOCKDOWN_MASTERS { get; set; } // Navigation property to collection of LockdownMasters
        public virtual ICollection<PEC_MASTER> PEC_MASTERS { get; set; } // Navigation property to collection of PEC_MASTER

        public virtual ICollection<EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE> EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE { get; set; }
        public virtual ICollection<EMS_TRANSACTION_ATTRIBUTE_RS_EVENT> EMS_TRANSACTION_ATTRIBUTE_RS_EVENT { get; set; }

    }
}
