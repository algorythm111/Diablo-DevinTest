using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EM.Entities.ESPP
{
    [Table("ESPP_ACTIVATION")]
    public partial class ESPP_ACTIVATION
    {
        [Key]
        public decimal ACTIVATIONID { get; set; }
        public decimal? FROMPPID { get; set; }
        public decimal? FROMOPID { get; set; }
        public decimal? TOOPID { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }
        public string ACTIVATIONTYPE { get; set; }
        //public virtual ESPP_OFFERING_PERIOD ESPP_OFFERING_PERIOD { get; set; }
        //public virtual ESPP_PURCHASE_PERIOD ESPP_PURCHASE_PERIOD { get; set; }
    }
}
