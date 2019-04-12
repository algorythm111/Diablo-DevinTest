using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.ESPP
{
    [Table("ESPP_ENROLLMENT_PERIOD")]
    public partial class ESPP_ENROLLMENT_PERIOD
    {
        public decimal COMPANYID { get; set; }

        [Key]
        public decimal ENROLLMENTPERIODID { get; set; }

        public decimal OFFERINGPERIODID { get; set; }

        [StringLength(10)]
        public string PREFIX { get; set; }

        public decimal ENROLLMENTNUMBER { get; set; }

        [StringLength(50)]
        public string DESCRIPTION { get; set; }

        public DateTime ENROLLMENTBEGINDATE { get; set; }

        public DateTime ENROLLMENTENDDATE { get; set; }

        public decimal? PURCHASEPERIODID { get; set; }

        public decimal AUTH_HIREDATE { get; set; }

        public decimal AUTH_BIRTHDATE { get; set; }

        public decimal AUTH_LASTNAME { get; set; }

        public decimal AUTH_PARTICIPANTID { get; set; }

        public decimal AUTH_TAXID { get; set; }

        public decimal AUTHDATE1 { get; set; }

        [StringLength(100)]
        public string AUTHDATE1DESCRIPTION { get; set; }

        public decimal AUTHDATE2 { get; set; }

        [StringLength(100)]
        public string AUTHDATE2DESCRIPTION { get; set; }

        public decimal USERDEFINED1 { get; set; }

        [StringLength(100)]
        public string USERDEFINED1DESCRIPTION { get; set; }

        public decimal USERDEFINED2 { get; set; }

        [StringLength(100)]
        public string USERDEFINED2DESCRIPTION { get; set; }

        public decimal USERDEFINED3 { get; set; }

        [StringLength(100)]
        public string USERDEFINED3DESCRIPTION { get; set; }

        public decimal USERDEFINED4 { get; set; }

        [StringLength(100)]
        public string USERDEFINED4DESCRIPTION { get; set; }

        [Required]
        [StringLength(6)]
        public string LASTDAYTIME { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ESPP_OFFERING_PERIOD ESPP_OFFERING_PERIOD { get; set; }

        public virtual ESPP_PURCHASE_PERIOD ESPP_PURCHASE_PERIOD { get; set; }
    }
}
