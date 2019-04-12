using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Equityholders
{
    [Table("EMS_EQUITYHOLDER_TAX_ENTITY")]
    public partial class EMS_EQUITYHOLDER_TAX_ENTITY
    {
        [Key]
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ASOFDATE { get; set; }

        public decimal? TAXENTITYID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual EMS_TAX_ENTITY EMS_TAX_ENTITY { get; set; }
    }
}
