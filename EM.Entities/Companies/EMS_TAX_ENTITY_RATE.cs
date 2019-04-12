using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_TAX_ENTITY_RATE")]
    public partial class EMS_TAX_ENTITY_RATE
    {
        [Key]
        [Column(Order = 0)]
        public decimal TAXENTITYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ASOFDATE { get; set; }

        public decimal? EFFECTIVETAXRATE { get; set; }

        [StringLength(1)]
        public string TAXDEDUCTIONALLOWED { get; set; }

        [StringLength(1)]
        public string NOLPOSITION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        [StringLength(1)]
        public string DEFAULTCORPRATEFLAG { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_TAX_ENTITY EMS_TAX_ENTITY { get; set; }
    }
}
