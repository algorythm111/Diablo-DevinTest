using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Equityholders
{
    [Table("EMS_EQUITYHOLDER_FICA_TAX_AWARDS")]
    public class EMS_EQUITYHOLDER_FICA_TAX_AWARDS
    {
        [Key, Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Key, Column(Order = 1)]
        [StringLength(10)]
        public string AWARDTYPECODE { get; set; }

        [Column("LASTMODDATETIME")]
        public DateTime LASTMODDATETIME { get; set; } = DateTime.Now;

        [Column("LASTMODUSERID")]
        public decimal? LASTMODUSERID { get; set; }

        [ForeignKey(nameof(EQUITYHOLDERID))]
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
