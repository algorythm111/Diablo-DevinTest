using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_PLAN_AWARD_TYPE")]
    public partial class EMS_PLAN_AWARD_TYPE
    {
        [Key]
        [Column(Order = 0)]
        public decimal EMSPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal EMSAWARDTYPEID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string ACCELERATEVESTINGATRETIREMENT { get; set; }

        public virtual EMS_AWARD_TYPE EMS_AWARD_TYPE { get; set; }
    }
}
