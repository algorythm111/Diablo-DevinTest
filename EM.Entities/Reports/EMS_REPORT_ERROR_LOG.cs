using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_ERROR_LOG")]
    public partial class EMS_REPORT_ERROR_LOG
    {
        [Key]
        public decimal LOGID { get; set; }

        public decimal? JOBID { get; set; }

        public decimal COMPANYID { get; set; }

        [StringLength(25)]
        public string REPORTCODE { get; set; }

        [StringLength(100)]
        public string GRANTNUMBER { get; set; }

        [StringLength(500)]
        public string PARAMS { get; set; }

        [StringLength(1000)]
        public string MSG { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [StringLength(8)]
        public string AWARDTYPE { get; set; }

        [StringLength(50)]
        public string REPORTID { get; set; }

}
}
