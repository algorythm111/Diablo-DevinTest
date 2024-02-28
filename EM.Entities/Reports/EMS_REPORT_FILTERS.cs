using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_FILTERS")]
    public partial class EMS_REPORT_FILTERS
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(256)]
        public string SESSIONID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(25)]
        public string PARAMCODE { get; set; }

        public decimal? PARAMID { get; set; }

        [StringLength(3000)]
        public string PARAMVALUE { get; set; }

        public DateTime? PARAMFROMDATE { get; set; }

        public DateTime? PARAMTODATE { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string REPORTCODE { get; set; }
    }
}
