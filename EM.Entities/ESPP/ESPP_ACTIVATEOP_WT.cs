using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.ESPP
{
    [Table("ESPP_ACTIVATEOP_WT")]
    public partial class ESPP_ACTIVATEOP_WT
    {
        public decimal? OFFERINGPERIODID { get; set; }

        public decimal? ROLLEDFROMOP { get; set; }

        public decimal? ROLLEDTOOP { get; set; }

        [Key]
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        public decimal? PURCHASEPERIODID { get; set; }

        public decimal? ENROLLMENTID { get; set; }

        public decimal? EMPLOYEETRANSACTIONID { get; set; }

        public decimal? AMOUNT { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime TRANSACTIONDATE { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string TRANSACTIONTYPE { get; set; }

        [StringLength(200)]
        public string INFO { get; set; }

        public decimal? ELECTIONAMT { get; set; }

        [StringLength(1)]
        public string ELECTIONTYPE { get; set; }

        public decimal? ACTIVATEOPID { get; set; }
    }
}
