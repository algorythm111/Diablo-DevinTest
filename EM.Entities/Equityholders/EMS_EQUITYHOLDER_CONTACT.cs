using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Equityholders
{
    [Table("EMS_EQUITYHOLDER_CONTACT")]
    public partial class EMS_EQUITYHOLDER_CONTACT
    {
        [Key]
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(1)]
        public string CONTACTTYPECODE { get; set; }

        [StringLength(50)]
        public string FIRSTNAME { get; set; }

        [StringLength(25)]
        public string MIDDLENAME { get; set; }

        [StringLength(50)]
        public string LASTNAME { get; set; }

        [StringLength(100)]
        public string ADDRESSLINE1 { get; set; }

        [StringLength(150)]
        public string FIRMNAME { get; set; }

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

        [StringLength(15)]
        public string OFFICEPHONE { get; set; }

        [StringLength(15)]
        public string HOMEPHONE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(15)]
        public string CELLPHONE { get; set; }

        [StringLength(150)]
        public string EMAILADDRESS { get; set; }

        [StringLength(15)]
        public string FAXPHONE { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
