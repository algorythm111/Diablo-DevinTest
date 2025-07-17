using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Accounting;
using EM.Entities.Awards;
using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.ESPP;
using EM.Entities.Plans;
using EM.Entities.Reports;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using EM.Entities.Termination;

namespace EM.Entities.Lookups
{
    [Table("BS__LOOKUP_VALUE")]
    public partial class BS__LOOKUP_VALUE
    {
        public BS__LOOKUP_VALUE()
        {
            BS__EMS_COMPANY1 = new HashSet<BS__EMS_COMPANY>();
            BS__EMS_COMPANY2 = new HashSet<BS__EMS_COMPANY>();
            BS__EMS_NQSO_STATE_LIMITATIONS = new HashSet<BS__EMS_NQSO_STATE_LIMITATIONS>();
            BS__EMS_NQSO_STATE_LIMITATIONS1 = new HashSet<BS__EMS_NQSO_STATE_LIMITATIONS>();
            BS__EMS_SECURITIES = new HashSet<BS__EMS_SECURITIES>();
            BS__EMS_SECURITY_ISSUE = new HashSet<BS__EMS_SECURITY_ISSUE>();
            BS__EMS_WARRANT = new HashSet<BS__EMS_WARRANT>();
            EMS_BLACKOUT_PERIOD_CATEGORIES = new HashSet<EMS_BLACKOUT_PERIOD_CATEGORIES>();
            EMS_EQUITYHOLDER_DATA = new HashSet<EMS_EQUITYHOLDER_DATA>();
            EMS_EQUITYHOLDER = new HashSet<EMS_EQUITYHOLDER>();
            EMS_EQUITYHOLDER_DATA1 = new HashSet<EMS_EQUITYHOLDER_DATA>();
            EMS_EQUITYHOLDER_DATA2 = new HashSet<EMS_EQUITYHOLDER_DATA>();
            EMS_EQUITYHOLDER_LOOKUP_CATEG = new HashSet<EMS_EQUITYHOLDER_LOOKUP_CATEG>();
            EMS_EQUITYHOLDER_DATA3 = new HashSet<EMS_EQUITYHOLDER_DATA>();
            EMS_FORFEITURE_EXP_PERCENTAGE = new HashSet<EMS_FORFEITURE_EXP_PERCENTAGE>();
            EMS_OPTION_EXPECTED_LIFE = new HashSet<EMS_OPTION_EXPECTED_LIFE>();
            ESPP_FORFEITURE_EXP_PERCENTAGE = new HashSet<ESPP_FORFEITURE_EXP_PERCENTAGE>();
            EMS_LOOKUP_CATEGORY_TYPE = new HashSet<EMS_LOOKUP_CATEGORY_TYPE>();
            EMS_REPORT_AUDIENCE = new HashSet<EMS_REPORT_AUDIENCE>();
            EMS_REPORT_FREQUENCY = new HashSet<EMS_REPORT_FREQUENCY>();
            EMS_TAX_ITEM = new HashSet<EMS_TAX_ITEM>();
            EMS_TAX_ITEM1 = new HashSet<EMS_TAX_ITEM>();
            BS__LOOKUP_VALUE1 = new HashSet<BS__LOOKUP_VALUE>();
            EMS_TAX_ITEM2 = new HashSet<EMS_TAX_ITEM>();
            EMS_TRANSACTION_TAX_LIST = new HashSet<EMS_TRANSACTION_TAX_LIST>();
            EMS_TRANSACTION_TAX_LIST1 = new HashSet<EMS_TRANSACTION_TAX_LIST>();
            EMS_TRANSACTION_TAX_LIST2 = new HashSet<EMS_TRANSACTION_TAX_LIST>();
            EMS_TRANSACTION_TAX_LIST3 = new HashSet<EMS_TRANSACTION_TAX_LIST>();
        }

        [Key]
        public decimal LOOKUPID { get; set; }

        public decimal LOOKUPCATEGORYID { get; set; }

        public decimal? COMPANYID { get; set; }

        [Required]
        [StringLength(100)]
        public string VALUE { get; set; }

        [StringLength(100)]
        public string DESCRIPTION { get; set; }

        public decimal? PARENTLOOKUPID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<BS__EMS_COMPANY> BS__EMS_COMPANY1 { get; set; }

        public virtual ICollection<BS__EMS_COMPANY> BS__EMS_COMPANY2 { get; set; }

        public virtual ICollection<BS__EMS_NQSO_STATE_LIMITATIONS> BS__EMS_NQSO_STATE_LIMITATIONS { get; set; }

        public virtual ICollection<BS__EMS_NQSO_STATE_LIMITATIONS> BS__EMS_NQSO_STATE_LIMITATIONS1 { get; set; }

        public virtual ICollection<BS__EMS_SECURITIES> BS__EMS_SECURITIES { get; set; }

        public virtual ICollection<BS__EMS_SECURITY_ISSUE> BS__EMS_SECURITY_ISSUE { get; set; }

        public virtual ICollection<BS__EMS_WARRANT> BS__EMS_WARRANT { get; set; }

        public virtual BS__LOOKUP_CATEGORY BS__LOOKUP_CATEGORY { get; set; }

        public virtual ICollection<EMS_BLACKOUT_PERIOD_CATEGORIES> EMS_BLACKOUT_PERIOD_CATEGORIES { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_DATA> EMS_EQUITYHOLDER_DATA { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER> EMS_EQUITYHOLDER { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_DATA> EMS_EQUITYHOLDER_DATA1 { get; set; }

        /// <summary>
        ///  Termination reason.
        /// </summary>
        public virtual ICollection<EMS_EQUITYHOLDER_DATA> EMS_EQUITYHOLDER_DATA2 { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_LOOKUP_CATEG> EMS_EQUITYHOLDER_LOOKUP_CATEG { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_DATA> EMS_EQUITYHOLDER_DATA3 { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER> EquityHolderTaxGroups { get; set; } = new HashSet<EMS_EQUITYHOLDER>();

        public virtual ICollection<EMS_FORFEITURE_EXP_PERCENTAGE> EMS_FORFEITURE_EXP_PERCENTAGE { get; set; }

        public virtual ICollection<EMS_OPTION_EXPECTED_LIFE> EMS_OPTION_EXPECTED_LIFE { get; set; }

        public virtual EMS_RECHARGE_ENTITY EMS_RECHARGE_ENTITY { get; set; }

        public virtual ICollection<ESPP_FORFEITURE_EXP_PERCENTAGE> ESPP_FORFEITURE_EXP_PERCENTAGE { get; set; }

        public virtual ICollection<EMS_LOOKUP_CATEGORY_TYPE> EMS_LOOKUP_CATEGORY_TYPE { get; set; }

        public virtual ICollection<EMS_REPORT_AUDIENCE> EMS_REPORT_AUDIENCE { get; set; }

        public virtual ICollection<EMS_REPORT_FREQUENCY> EMS_REPORT_FREQUENCY { get; set; }

        public virtual ICollection<EMS_TAX_ITEM> EMS_TAX_ITEM { get; set; }

        public virtual ICollection<EMS_TAX_ITEM> EMS_TAX_ITEM1 { get; set; }

        /// <summary>
        /// Child lookups
        /// </summary>
        public virtual ICollection<BS__LOOKUP_VALUE> BS__LOOKUP_VALUE1 { get; set; }

        /// <summary>
        /// Parent lookup
        /// </summary>
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE2 { get; set; }

        public virtual ICollection<EMS_TAX_ITEM> EMS_TAX_ITEM2 { get; set; }

        public virtual ICollection<EMS_TRANSACTION_TAX_LIST> EMS_TRANSACTION_TAX_LIST { get; set; }

        public virtual ICollection<EMS_TRANSACTION_TAX_LIST> EMS_TRANSACTION_TAX_LIST1 { get; set; }

        public virtual ICollection<EMS_TRANSACTION_TAX_LIST> EMS_TRANSACTION_TAX_LIST2 { get; set; }
        public virtual ICollection<EMS_TRANSACTION_TAX_LIST> EMS_TRANSACTION_TAX_LIST3 { get; set; }
        public virtual ICollection<BS__EMS_SECURITY_ISSUE> BS__EMS_SECURITY_ISSUE2 { get; set; }

        [InverseProperty(nameof(BS__EMS_OPTION_GRANT.BS__LOOKUP_VALUE))]
        public virtual ICollection<BS__EMS_OPTION_GRANT> GrantPackageCode { get; set; } = new HashSet<BS__EMS_OPTION_GRANT>();

        [InverseProperty(nameof(EMS_RS_AWARD.BS__LOOKUP_VALUE))]
        public virtual ICollection<EMS_RS_AWARD> AwardPackageCode { get; set; } = new HashSet<EMS_RS_AWARD>();

        [InverseProperty(nameof(BS__EMS_OPTION_GRANT.TaxGroup))]
        public virtual ICollection<BS__EMS_OPTION_GRANT> OptionTaxGroups { get; set; } = new HashSet<BS__EMS_OPTION_GRANT>();

        [InverseProperty(nameof(EMS_RS_AWARD.TaxGroup))]
        public virtual ICollection<EMS_RS_AWARD> AwardTaxGroups { get; set; } = new HashSet<EMS_RS_AWARD>();

        [InverseProperty(nameof(EMS_EQUITYHOLDER_TERMINATION_HISTORY.TerminationReason))]
        public virtual ICollection<EMS_EQUITYHOLDER_TERMINATION_HISTORY> TerminationHistory { get; set; } = new HashSet<EMS_EQUITYHOLDER_TERMINATION_HISTORY>();
   
        [InverseProperty(nameof(EMS_TAX_ITEM_GROUP.BS__LOOKUP_VALUE))]
        public virtual ICollection<EMS_TAX_ITEM_GROUP> TaxGroupItems { get; set; } = new HashSet<EMS_TAX_ITEM_GROUP>();

        [InverseProperty(nameof(EMS_TERM_RULE.BS__LOOKUP_VALUE))]
        public virtual ICollection<EMS_TERM_RULE> TerminationRules { get; set; } = new HashSet<EMS_TERM_RULE>();

        [InverseProperty(nameof(EM.Entities.Taxes.EMS_TAX_ITEM.TaxType))]
        public virtual ICollection<EMS_TAX_ITEM> TaxTypeItems { get; set; } = new HashSet<EMS_TAX_ITEM>();
    }
}
