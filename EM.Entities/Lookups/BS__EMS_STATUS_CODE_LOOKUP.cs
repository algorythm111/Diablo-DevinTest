using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Lookups
{
    [Table("BS__EMS_STATUS_CODE_LOOKUP")]
    public partial class BS__EMS_STATUS_CODE_LOOKUP
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string TABLENAME { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(1)]
        public string CODE { get; set; }

        [Required]
        [StringLength(50)]
        public string LABEL { get; set; }

        [StringLength(50)]
        public string DESCRIPTION { get; set; }

        public decimal? SORTORDER { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }
    }
}
