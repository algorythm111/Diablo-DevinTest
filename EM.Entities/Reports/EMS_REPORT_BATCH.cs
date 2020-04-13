using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_BATCH")]
    public partial class EMS_REPORT_BATCH
    {
        public EMS_REPORT_BATCH()
        {
            EMS_REPORT_BATCH_ENTRY = new HashSet<EMS_REPORT_BATCH_ENTRY>();
            EMS_REPORT_BATCH_SCHEDULE = new HashSet<EMS_REPORT_BATCH_SCHEDULE>();
        }

        [Key]
        public decimal REPORTBATCHID { get; set; }

        public decimal? COMPANYID { get; set; }

        [StringLength(80)]
        public string BATCHNAME { get; set; }

        [StringLength(200)]
        public string DESTINATIONFOLDER { get; set; }

        [StringLength(1)]
        public string APPENDJOBNBRFLAG { get; set; }

        [StringLength(1)]
        public string PREFIXCLIENTCOMPANYIDFLAG { get; set; }

        [StringLength(1)]
        public string INCLUDEFISCALPERIODCODEFLAG { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? ROLEID { get; set; }

        [StringLength(1)]
        public string INCLUDEDATEFLAG { get; set; }

        [StringLength(1)]
        public string FTPFLAG { get; set; }

        [StringLength(1)]
        public string SUPPRESSREPORTPARAMETERSONCSV { get; set; }

        [StringLength(200)]
        public string FTPDOMAIN { get; set; }

        [StringLength(80)]
        public string FTPUSERNAME { get; set; }

        [StringLength(80)]
        public string FTPPASSWORD { get; set; }

        [StringLength(1)]
        public string RUNONCEBATCHFLAG { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EMS_REPORT_BATCH_ENTRY> EMS_REPORT_BATCH_ENTRY { get; set; }

        public virtual ICollection<EMS_REPORT_BATCH_SCHEDULE> EMS_REPORT_BATCH_SCHEDULE { get; set; }
    }
}
