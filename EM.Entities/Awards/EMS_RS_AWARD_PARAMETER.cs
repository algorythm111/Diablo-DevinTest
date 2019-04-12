using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_RS_AWARD_PARAMETER")]
    public partial class EMS_RS_AWARD_PARAMETER
    {
        [Key]
        [Column(Order = 0)]
        public decimal RSAWARDID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string PARAMCODE { get; set; }

        [Required]
        [StringLength(200)]
        public string PARAMVALUE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }
    }
}
