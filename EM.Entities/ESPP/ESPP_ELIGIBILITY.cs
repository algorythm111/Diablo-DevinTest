using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.ESPP
{
    [Table("ESPP_ELIGIBILITY")]
    public partial class ESPP_ELIGIBILITY
    {
        public ESPP_ELIGIBILITY()
        {
            EMS_COMPANY_AUTH_USER = new HashSet<EMS_COMPANY_AUTH_USER>();
        }

        [Key]
        public decimal ELIGIBILITYID { get; set; }

        public decimal COMPANYID { get; set; }

        [StringLength(25)]
        public string EQUITYHOLDERCODE { get; set; }

        [StringLength(50)]
        public string FIRSTNAME { get; set; }

        [StringLength(25)]
        public string MIDDLENAME { get; set; }

        [StringLength(50)]
        public string LASTNAME { get; set; }

        [StringLength(250)]
        public string OWNERNAME { get; set; }

        [StringLength(100)]
        public string ADDRESSLINE1 { get; set; }

        [StringLength(100)]
        public string ADDRESSLINE2 { get; set; }

        [StringLength(100)]
        public string ADDRESSLINE3 { get; set; }

        [StringLength(100)]
        public string DISTRICTORREGION { get; set; }

        [StringLength(100)]
        public string CITY { get; set; }

        [StringLength(100)]
        public string STATEORPROVINCECODE { get; set; }

        [StringLength(25)]
        public string POSTALCODE { get; set; }

        [StringLength(3)]
        public string COUNTRYCODE { get; set; }

        [StringLength(15)]
        public string OFFICEPHONE { get; set; }

        [StringLength(15)]
        public string HOMEPHONE { get; set; }

        [StringLength(15)]
        public string FAXPHONE { get; set; }

        [StringLength(150)]
        public string EMAILADDRESS { get; set; }

        [Required]
        [StringLength(1)]
        public string RELATIONSHIPTOCOMPANYCODE { get; set; }

        public DateTime? HIREDATE { get; set; }

        public DateTime? TERMINATIONDATE { get; set; }

        [StringLength(35)]
        public string TERMINATIONTYPE { get; set; }

        [StringLength(1)]
        public string INSIDERFLAG { get; set; }

        [StringLength(1)]
        public string OFFICERFLAG { get; set; }

        [StringLength(1)]
        public string DIRECTORFLAG { get; set; }

        [StringLength(1)]
        public string NAMEDEXECUTIVEFLAG { get; set; }

        [StringLength(1)]
        public string MORETHAN10PERCENTOWNERFLAG { get; set; }

        [StringLength(3)]
        public string CITIZENSHIPCOUNTRYCODE { get; set; }

        [StringLength(3)]
        public string COMPSOURCECOUNTRYCODE { get; set; }

        [StringLength(1)]
        public string EXPATRIATETAXSTATUS { get; set; }

        [StringLength(55)]
        public string JOBTITLE { get; set; }

        [StringLength(50)]
        public string DEPARTMENT { get; set; }

        [StringLength(35)]
        public string SECTION { get; set; }

        [StringLength(35)]
        public string BRANCHLOCATION { get; set; }

        [StringLength(50)]
        public string EXERCISETAXTREATMENT { get; set; }

        public DateTime? BIRTHDATE { get; set; }

        [StringLength(250)]
        public string LINEITEM { get; set; }

        [StringLength(100)]
        public string SUBSIDIARYCODE { get; set; }

        [StringLength(250)]
        public string USERCODE1 { get; set; }

        public decimal? ENROLLMENTNUMBER { get; set; }

        public decimal ELIGIBILITYSTATUS { get; set; }

        public decimal? ESPPCONTRIBUTIONGROUP { get; set; }

        public DateTime? AUTHDATEFIELD1 { get; set; }

        public DateTime? AUTHDATEFIELD2 { get; set; }

        [StringLength(40)]
        public string AUTHUSERDEFINEDFIELD1 { get; set; }

        [StringLength(40)]
        public string AUTHUSERDEFINEDFIELD2 { get; set; }

        [StringLength(40)]
        public string AUTHUSERDEFINEDFIELD3 { get; set; }

        [StringLength(40)]
        public string AUTHUSERDEFINEDFIELD4 { get; set; }

        [Required]
        [StringLength(1)]
        public string SECTION16INSIDER { get; set; }

        public DateTime? ELIGIBILITYDATE { get; set; }


        [StringLength(512)]
        public string TAXID { get; set; }

        public decimal ENROLLMENTPERIODID { get; set; }

        public decimal OFFERINGPERIODID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ESPP_ENROLLMENT_PERIOD ESPP_ENROLLMENT_PERIOD { get; set; }

        public virtual ESPP_OFFERING_PERIOD ESPP_OFFERING_PERIOD{ get; set; }

        public virtual ICollection<EMS_COMPANY_AUTH_USER> EMS_COMPANY_AUTH_USER { get; set; }
    }
}
