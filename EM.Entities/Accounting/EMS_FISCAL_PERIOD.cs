using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Accounting
{
    [Table("EMS_FISCAL_PERIOD")]
    public partial class EMS_FISCAL_PERIOD
    {
        [Key]
        public decimal FISCALPERIODID { get; set; }

        public decimal COMPANYID { get; set; }

        public DateTime? FISCALPERIODSTART { get; set; }

        public DateTime? FISCALPERIODEND { get; set; }

        [StringLength(1)]
        public string MONTHQUARTERFLAG { get; set; }

        [StringLength(8)]
        public string FISCALPERIODCODE { get; set; }

        public DateTime? PERIODCLOSEDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
