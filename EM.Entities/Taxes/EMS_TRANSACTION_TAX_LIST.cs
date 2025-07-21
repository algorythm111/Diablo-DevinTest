using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Awards;
using EM.Entities.Lookups;

namespace EM.Entities.Taxes
{
    [Table("EMS_TRANSACTION_TAX_LIST")]
    public partial class EMS_TRANSACTION_TAX_LIST
    {
        [Key]
        [Column(Order = 0)]
        public decimal TRANSACTIONID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string TRANSACTIONTYPECODE { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal SEQUENCENUM { get; set; }

        public decimal? TAXITEMID { get; set; }

        [Required]
        [StringLength(200)]
        public string TAXITEMNAME { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? COUNTRYLOOKUPID { get; set; }

        public decimal? STATEORPROVINCELOOKUPID { get; set; }

        public decimal? DISTRICTORREGIONLOOKUPID { get; set; }

        [StringLength(100)]
        public string CITY { get; set; }

        [Required]
        [StringLength(1)]
        public string RATEORAMOUNTCODE { get; set; }

        public decimal RATEORAMOUNT { get; set; }

        public decimal? ANNUALSALARYLIMIT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? ADDITIONALTAX { get; set; }

        public decimal? RATEUSED { get; set; }

        [StringLength(5)]
        public string ROUNDINGUSED { get; set; }

        public decimal? PRECISIONUSED { get; set; }

        [StringLength(25)]
        public string TAXITEMCODE { get; set; }

        public decimal? TAXITEMPAIDAMOUNT { get; set; }

        public decimal? TAXITEMDUEAMOUNT { get; set; }

        public decimal? TAXITEMRESIDUALAMOUNT { get; set; }

        public decimal? TAXGROUPLOOKUPID { get; set; }

        [StringLength(1)]
        public string RETCIRCULARTAXAPPLY { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE1 { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE2 { get; set; }
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE3 { get; set; }

        public virtual EMS_TAX_ITEM EMS_TAX_ITEM { get; set; }

        public virtual EMS_TRANSACTION_TYPE EMS_TRANSACTION_TYPE { get; set; }
    }
}
