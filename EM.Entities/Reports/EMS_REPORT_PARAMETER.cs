using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_PARAMETER")]
    public partial class EMS_REPORT_PARAMETER
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(25)]
        public string REPORTCODE { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string PARAMNAME { get; set; }

        [Required]
        [StringLength(25)]
        public string PARAMTYPE { get; set; }

        [Required]
        [StringLength(100)]
        public string PARAMVALUE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_REPORT EMS_REPORT { get; set; }
    }
}
