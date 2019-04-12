using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Awards;
using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Lookups;
using EM.Entities.Plans;

namespace EM.Entities.Securities
{
    [Table("EMS_SEEDCAPITAL_SEC_ISSUE")]
    public partial class EMS_SEEDCAPITAL_SECURITY_ISSUE
    {
        [Key]
        public decimal ID { get; set; }
        public decimal COMPANYID { get; set; }
        public decimal? CERTIFICATENUMBER { get; set; }
        public string DEBTIDNUMBER { get; set; }
        public DateTime ISSUEDATE { get; set; }
        public DateTime? BOARDAPPROVALDATE { get; set; }
        public DateTime? ACTIVATEDDATE { get; set; }
        public decimal DEBTISSUED { get; set; }
        public decimal? CONVERSIONPRICE { get; set; }
        public decimal? DISCOUNTPERCENTAGE { get; set; }
        public decimal? ADDITIONALCONVERSIONCOST { get; set; }
        public DateTime? INTERESTSTARTDATE { get; set; }
        public string INTERESTPAYMENTMETHOD { get; set; }
        // used if seed capital interest rate varies is false, if true this value not used
        public decimal? INTERESTRATE { get; set; }
        public string STATUS { get; set; }
        public string ISSUETYPECODE { get; set; }
        public decimal EQUITYHOLDERID { get; set; }
        [StringLength(150)]
        public string REGISTEREDNAME { get; set; }
        public decimal SEEDCAPITALID { get; set; }
        public DateTime? CONVERSIONDATE { get; set; }
        public decimal? CONVERSIONREFERENCEID { get; set; }
        public decimal CONVERSIONSECURITYID { get; set; }
        public int? GRANTPKGCODE { get; set; }
        public int? GRANTACTIONSETUPCODE { get; set; }
        public int? SPECIALINSTRUCTIONSCODE { get; set; }
        public int? GRANTACTIONSTATUSCODE { get; set; }
        public DateTime? GRANTACTIONACCEPTBYDATE { get; set; }
        public int? GRANTACTIONCHANGEUSERID { get; set; }
        public DateTime? GRANTACTIONCHANGEDATETIME { get; set; }
        public DateTime? DELETEDDATE { get; set; }
        public DateTime? REPAYMENTDATE { get; set; }
        public DateTime? DEBTMATURITYDATE { get; set; }
        public decimal? VALUATIONCAP { get; set; }
        [StringLength(1)]
        public string WARRANTCOVERAGE { get; set; }
        public decimal? WARRANTCOVERAGEPERCENTAGE { get; set; }
        [StringLength(250)]
        public string ERRORINFO { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }
        public decimal? LASTMODROLEID { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public decimal? LASTMODCOMPANYFIRMID { get; set; }
        public decimal? LASTMODEMPSALESREPID { get; set; }
        
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
        public virtual EmsSeedCapital EmsSeedCapital { get; set; }
        public virtual BS__EMS_SECURITY_ISSUE BS__EMS_SECURITY_ISSUE { get; set; }
        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }
        // using list here for future implementation of partial conversions
        public virtual List<EMS_SEEDCAPITAL_CONVERSIONS> EMS_SEEDCAPITAL_CONVERSIONS { get; set; }
    }
}
