using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Equityholders
{
    [Table("EMS_EQUITYHOLDER_LOCATION")]
    public partial class EMS_EQUITYHOLDER_LOCATION
    {
        [Key]
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(1)]
        public string LOCATIONTYPECODE { get; set; }

        [Key]
        [Column(Order = 2)]
        public DateTime ASOFDATE { get; set; }

        [StringLength(100)]
        public string ADDRESSLINE1 { get; set; }

        [StringLength(100)]
        public string DISTRICTORREGION { get; set; }

        [StringLength(100)]
        public string ADDRESSLINE2 { get; set; }

        [StringLength(100)]
        public string ADDRESSLINE3 { get; set; }

        [StringLength(100)]
        public string CITY { get; set; }

        [StringLength(100)]
        public string STATEORPROVINCECODE { get; set; }

        [StringLength(3)]
        public string COUNTRYCODE { get; set; }

        [StringLength(25)]
        public string POSTALCODE { get; set; }

        [StringLength(50)]
        public string OFFICEPHONE { get; set; }

        [StringLength(50)]
        public string HOMEPHONE { get; set; }

        [StringLength(50)]
        public string CELLPHONE { get; set; }

        [StringLength(50)]
        public string FAXPHONE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string FLAG_PARTSRECORD { get; set; }

        [StringLength(100)]
        public string ADDRESSLINE4 { get; set; }
        
        public decimal? TAXGROUPLOOKUPID { get; set; }
        public DateTime? TODATE { get; set; }
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
