using EM.Entities.Companies;
using EM.Entities.Connectors;
using EM.Entities.Importer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_AUTOEX_COMPANY_LIST")]
    public partial class EMS_AUTOEX_COMPANY_LIST
    {
        public EMS_AUTOEX_COMPANY_LIST()
        {
            EMS_AUTOEXSVC = new HashSet<EMS_AUTOEXSVC>();
        }

        [Key]
        public decimal AUTOEXID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(100)]
        public string EXTRACTNAME { get; set; }

        [Required]
        [StringLength(200)]
        public string DESCRIPTION { get; set; }

        [Required]
        [StringLength(100)]
        public string SQLCLASSNAME { get; set; }

        [Required]
        [StringLength(100)]
        public string SQLPROPERTYNAME { get; set; }

        public decimal MASTERINPUTID { get; set; }

        public decimal? AUTOEXFILTERID { get; set; }

        public decimal? SCHEDULEID { get; set; }

        [StringLength(200)]
        public string FILENAME { get; set; }

        public DateTime? ASOFDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string APPROVED { get; set; }

        public decimal SORTORDER { get; set; }

        [Required]
        [StringLength(1)]
        public string FTPREQUESTTYPE { get; set; }

        public decimal? BROKERID { get; set; }

        public DateTime? APPROVALDATE { get; set; }

        public DateTime? STARTDATE { get; set; }

        public DateTime? ENDDATE { get; set; }

        public decimal? APPROVALUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [Required]
        [StringLength(1)]
        public string TOBROKERROUTINGCODE { get; set; }

        [Required]
        [StringLength(1)]
        public string ESPPFLAG { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_AUTOEX_COMPANY_FILTER EMS_AUTOEX_COMPANY_FILTER { get; set; }

        public virtual IMP_MASTERINPUT IMP_MASTERINPUT { get; set; }

        public virtual EMS_SCHEDULE EMS_SCHEDULE { get; set; }

        public virtual ICollection<EMS_AUTOEXSVC> EMS_AUTOEXSVC { get; set; }

        public virtual EMS_BROKER_INTERFACE_LIST EMS_BROKER_INTERFACE_LIST { get; set; }
    }
}
