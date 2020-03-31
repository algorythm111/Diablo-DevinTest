using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_SQL")]
    public partial class EMS_REPORT_SQL
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(25)]
        public string REPORTCODE { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal SEQUENCENBR { get; set; }

        [Required]
        [StringLength(4000)]
        public string SQLSEGMENT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal CONTEXT { get; set; }

        [Key]
        [Column(Order = 3)]
        public decimal ROLEID { get; set; }

        [Key]
        [Column(Order = 4)]
        public decimal USERID { get; set; }

        [Key]
        [Column(Order = 5)]
        public decimal COMPANYID { get; set; }

        public virtual EMS_REPORT EMS_REPORT { get; set; }
    }
}
