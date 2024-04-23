using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_BATCH_ENTRY")]
    public partial class EMS_REPORT_BATCH_ENTRY
    {
        public EMS_REPORT_BATCH_ENTRY()
        {
            EMS_REPORT_BATCH_AWARD_TYPE = new HashSet<EMS_REPORT_BATCH_AWARD_TYPE>();
            EMS_REPORT_BATCH_REPORT_PARAM = new HashSet<EMS_REPORT_BATCH_REPORT_PARAM>();
        }

        [Key]
        public decimal REPORTBATCHENTRYID { get; set; }

        public decimal REPORTBATCHID { get; set; }

        [Required]
        [StringLength(25)]
        public string REPORTCODE { get; set; }

        public decimal REPORTPROCESSINGORDER { get; set; }

        [Required]
        [StringLength(1)]
        public string CREATECSVFLAG { get; set; }

        [StringLength(100)]
        public string CSVFILENAME { get; set; }

        [Required]
        [StringLength(1)]
        public string CREATECCSVFLAG { get; set; }

        [StringLength(100)]
        public string CCSVFILENAME { get; set; }

        [Required]
        [StringLength(1)]
        public string CREATEPDFFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string CREATECSVZIPFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string CREATECCSVZIPFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string CREATETSVZIPFLAG { get; set; }

        [StringLength(100)]
        public string CSVZIPFILENAME { get; set; }

        [StringLength(100)]
        public string CCSVZIPFILENAME { get; set; }

        [StringLength(100)]
        public string TSVZIPFILENAME { get; set; }

        [StringLength(100)]
        public string PDFFILENAME { get; set; }

        [Required]
        [StringLength(1)]
        public string SUMMARYONLYFLAG { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string CREATEHTMLFLAG { get; set; }

        [StringLength(100)]
        public string HTMLFILENAME { get; set; }

        [StringLength(1)]
        public string CREATEXLSXFLAG { get; set; }

        [StringLength(100)]
        public string XLSXFILENAME { get; set; }

        [StringLength(1)]
        public string CREATEXXLSXFLAG { get; set; }

        [StringLength(100)]
        public string XXLSXFILENAME { get; set; }
        [StringLength(1)]
        public string CREATETSVFLAG { get; set; }

        [StringLength(100)]
        public string TSVFILENAME { get; set; }

        [StringLength(1)]
        public string EXCLUDEREPORTPARAMETERS { get; set; }

        public virtual EMS_REPORT EMS_REPORT { get; set; }

        public virtual EMS_REPORT_BATCH EMS_REPORT_BATCH { get; set; }

        public virtual ICollection<EMS_REPORT_BATCH_AWARD_TYPE> EMS_REPORT_BATCH_AWARD_TYPE { get; set; }

        public virtual ICollection<EMS_REPORT_BATCH_REPORT_PARAM> EMS_REPORT_BATCH_REPORT_PARAM { get; set; }
    }
}
