using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT")]
    public partial class EMS_REPORT
    {
        public EMS_REPORT()
        {
            EMS_REPORT_DISPLAY_PARM_GROUP = new HashSet<EMS_REPORT_DISPLAY_PARM_GROUP>();
            EMS_REPORT_PARAMETER = new HashSet<EMS_REPORT_PARAMETER>();
            EMS_REPORT_COMPANY = new HashSet<EMS_REPORT_COMPANY>();
            EMS_REPORT_SQL = new HashSet<EMS_REPORT_SQL>();
            EMS_REPORT_COLUMN = new HashSet<EMS_REPORT_COLUMN>();
            EMS_REPORT_DISPLAY_PARM_GROUP1 = new HashSet<EMS_REPORT_DISPLAY_PARM_GROUP1>();
            EMS_REPORT_BATCH_ENTRY = new HashSet<EMS_REPORT_BATCH_ENTRY>();
            EMS_REPORT_GROUP_VISIBILITY = new HashSet<EMS_REPORT_GROUP_VISIBILITY>();
            EMS_REPORT_AUDIENCE = new HashSet<EMS_REPORT_AUDIENCE>();
            EMS_REPORT_FREQUENCY = new HashSet<EMS_REPORT_FREQUENCY>();
        }

        //public decimal COMPANYID { get; set; }

        [StringLength(10)]
        public string REPORTGROUP { get; set; }

        [StringLength(100)]
        public string REPORTTITLE { get; set; }

        [StringLength(1000)]
        public string REPORTDESCRIPTION { get; set; }

        [StringLength(100)]
        public string REPORTNAME { get; set; }

        [StringLength(1)]
        public string ESPPFINANCIALREPORT { get; set; }

        [Key]
        [StringLength(25)]
        public string REPORTCODE { get; set; }

        [StringLength(75)]
        public string CSVFILENAME { get; set; }

        [StringLength(100)]
        public string REPORTURL { get; set; }

        [StringLength(1)]
        public string STANDARDREPORTFLAG { get; set; }

        public decimal? CATEGORYID { get; set; }

        public decimal? SUBCATEGORYID { get; set; }

        [StringLength(70)]
        public string STOREDPROCNAME { get; set; }

        [StringLength(1)]
        public string SUPPRESSAUTOMATICPAGEBREAKS { get; set; }

        [StringLength(150)]
        public string AWARDTYPES { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(30)]
        public string TEMPTBL { get; set; }

        [Required]
        [StringLength(1)]
        public string PRINTLAYOUT { get; set; }

        [Required]
        [StringLength(2)]
        public string PAPERSIZE { get; set; }

        [StringLength(20)]
        public string POSTREPORTCODE { get; set; }

        [StringLength(25)]
        public string REPORTBY { get; set; }

        [StringLength(5)]
        public string COMPUTEFVEXPFLAG { get; set; }

        public decimal REPORTSOURCETYPEID { get; set; }

        [StringLength(1)]
        public string ENABLECSVFLAG { get; set; }

        [StringLength(1)]
        public string ENABLETXTFLAG { get; set; }

        [StringLength(1)]
        public string GENERATEDFROMDATASOURCE { get; set; }

        [StringLength(1)]
        public string SHOWALLCOMPANIESFORUSER { get; set; }

        [StringLength(1)]
        public string ISBIRTREPORT { get; set; }

        [StringLength(1)]
        public string ISCUSTOMBIRT { get; set; }
        [StringLength(1)]
        public string ISDELETED { get; set; }

        //Below 1 property added by Shravan 07-Oct-2018 for getting interactive report json data 
        public string INTERACTIVEDATA { get; set; }

        //public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        [StringLength(1)]
        public string CUSTOMIZABLE { get; set; }

        [StringLength(1)]
        public string BUILDABLE { get; set; }

        [StringLength(1)]
        public string HIDEFORMULASINEXCEL { get; set; }
        [StringLength(1)]
        public string SECTION16RELATIVEFLAG { get; set; }
        [StringLength(1)]
        public string CAPANALYTICSRELATIVEFLAG { get; set; }

        public string IsMultiCurrencyReport { get; set; }

        public string SYMPHONYREPORTID { get; set; }

        public virtual ICollection<EMS_REPORT_DISPLAY_PARM_GROUP> EMS_REPORT_DISPLAY_PARM_GROUP { get; set; }

        public virtual ICollection<EMS_REPORT_PARAMETER> EMS_REPORT_PARAMETER { get; set; }

        public virtual ICollection<EMS_REPORT_COMPANY> EMS_REPORT_COMPANY { get; set; }

        public virtual ICollection<EMS_REPORT_SQL> EMS_REPORT_SQL { get; set; }

        public virtual ICollection<EMS_REPORT_COLUMN> EMS_REPORT_COLUMN { get; set; }

        public virtual ICollection<EMS_REPORT_DISPLAY_PARM_GROUP1> EMS_REPORT_DISPLAY_PARM_GROUP1 { get; set; }

        public virtual ICollection<EMS_REPORT_BATCH_ENTRY> EMS_REPORT_BATCH_ENTRY { get; set; }

        public virtual ICollection<EMS_REPORT_GROUP_VISIBILITY> EMS_REPORT_GROUP_VISIBILITY { get; set; }

        public virtual ICollection<EMS_REPORT_AUDIENCE> EMS_REPORT_AUDIENCE { get; set; }

        public virtual ICollection<EMS_REPORT_FREQUENCY> EMS_REPORT_FREQUENCY { get; set; }
    }
}
