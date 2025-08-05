using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Analytics;
using EM.Entities.Awards;
using EM.Entities.Companies;
using EM.Entities.EquityHolderAttribute;
using EM.Entities.Connectors;
using EM.Entities.Lookups;
using EM.Entities.Plans;
using EM.Entities.Section16;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using EM.Entities.Users;
using EM.BusinessLogic.com.netsuite.webservices;

namespace EM.Entities.Equityholders
{
    /// <summary>
    /// Defines an equityholder
    /// </summary>
    [Table("EMS_EQUITYHOLDER")]
    public partial class EMS_EQUITYHOLDER
    {
        public EMS_EQUITYHOLDER()
        {
            BS__EMS_OPTION_GRANT = new HashSet<BS__EMS_OPTION_GRANT>();
            BS__EMS_SAR = new HashSet<BS__EMS_SAR>();
            BS__EMS_SECURITY_ISSUE = new HashSet<BS__EMS_SECURITY_ISSUE>();
            BS__EMS_WARRANT = new HashSet<BS__EMS_WARRANT>();
            EMS_AWARD = new HashSet<EMS_AWARD>();
            EMS_AWARD_LOAN = new HashSet<EMS_AWARD_LOAN>();
            EMS_COMPANY_AUTH_USER = new HashSet<EMS_COMPANY_AUTH_USER>();
            EMS_DIVIDEND_TRANSACT = new HashSet<EMS_DIVIDEND_TRANSACT>();
            //EMS_EQH_COST_SHARING = new HashSet<EMS_EQH_COST_SHARING>();
            EMS_EQUITYHOLDER_CONTACT = new HashSet<EMS_EQUITYHOLDER_CONTACT>();
            EMS_EQUITYHOLDER_LOOKUP_CATEG = new HashSet<EMS_EQUITYHOLDER_LOOKUP_CATEG>();
            EMS_EQUITYHOLDER_LOCATION = new HashSet<EMS_EQUITYHOLDER_LOCATION>();
            EMS_EQUITYHOLDER_DATA = new HashSet<EMS_EQUITYHOLDER_DATA>();
            EMS_RS_AWARD = new HashSet<EMS_RS_AWARD>();
            //EMS_SERVICE_PERIOD_OVERRIDE = new HashSet<EMS_SERVICE_PERIOD_OVERRIDE>();
            EMS_EQUITYHOLDER_TAX_ENTITY = new HashSet<EMS_EQUITYHOLDER_TAX_ENTITY>();
            EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPINGS = new HashSet<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING>();
            EMS_TRANCHE_ACCELERATION = new HashSet<EMS_TRANCHE_ACCELERATION>();
            EMS_EQUITYHOLDER_ADVISOR = new HashSet<EMS_EQUITYHOLDER_ADVISOR>();
            EMS_EQUITYHOLDER1 = new HashSet<EMS_EQUITYHOLDER>();
            //ESPP_DISPOSITIONS = new HashSet<ESPP_DISPOSITIONS>();
            //ESPP_PAYROLL_ELECTION = new HashSet<ESPP_PAYROLL_ELECTION>();
            //ESPP_EMPLOYEE_ENROLLMENT = new HashSet<ESPP_EMPLOYEE_ENROLLMENT>();
            //ESPP_EMPLOYEE_TRANSACTION = new HashSet<ESPP_EMPLOYEE_TRANSACTION>();
            //ESPP_EQUITYHOLDER_PAYROLL_DATA = new HashSet<ESPP_EQUITYHOLDER_PAYROLL_DATA>();
            EMS_PARTICIPANT_ADVISOR = new HashSet<EMS_PARTICIPANT_ADVISOR>();
            EMS_EQUITYHOLDER_YTD_COMP = new HashSet<EMS_EQUITYHOLDER_YTD_COMP>();
            EMS_LOAN = new HashSet<EMS_LOAN>();
            EMS_TAX_ITEM_WITHHOLDING = new HashSet<EMS_TAX_ITEM_WITHHOLDING>();
            EMS_SECTION16_EVENT_LOG = new HashSet<EMS_SECTION16_EVENT_LOG>();
            EMS_EQUITYHOLDER_GROUP_MEMBERSHIPS = new HashSet<EMS_EQUITYHOLDER_GROUP_MEMBER>();
            EQUITYHOLDER_COMPANY_CONTACTS = new HashSet<EQUITYHOLDER_COMPANY_CONTACT>();
        }

        [Key]
        public decimal EQUITYHOLDERID { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? USERID { get; set; }

        [StringLength(50)]
        public string FIRSTNAME { get; set; }

        [StringLength(25)]
        public string MIDDLENAME { get; set; }

        [StringLength(50)]
        public string LASTNAME { get; set; }

        [StringLength(250)]
        public string OWNERNAME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(25)]
        public string EQUITYHOLDERCODE { get; set; }

        [StringLength(250)]
        public string REFERENCEFIELD { get; set; }

        [StringLength(150)]
        public string EMAILADDRESS { get; set; }

        [StringLength(50)]
        public string SECURITYHOLDERGROUP { get; set; }

        public decimal? SECURITYHOLDERCATEGORYID { get; set; }

        public decimal? DERIVEDFROMID { get; set; }

        [StringLength(1)]
        public string HOLDERTYPE { get; set; }

        public DateTime? DATEOFBIRTH { get; set; }

        public DateTime? RETELIGIBILITYDATE { get; set; }

        public DateTime? TAXATIONREDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string SUSPENDVESTUPONTERM { get; set; }

        [StringLength(1000)]
        public string PARTICIPANTCOMMENT { get; set; }

        public DateTime? SYSENTRYDATE { get; set; }

        [StringLength(50)]
        public string TRANSFERAGENTACCOUNTNUMBER { get; set; }

        [StringLength(50)]
        public string NICKNAME { get; set; }

        [MaxLength(512)]
        public byte[] TAXID { get; set; }

        public string PROHIBITESPPLONGSHARES { get; set; }
        public string PROHIBITOPTIONLONGSHARES { get; set; }
        public string PROHIBITRSLONGSHARES { get; set; }

        public string EXCLUDEFICATAX { get; set; }

        [ForeignKey(nameof(TaxGroup))]
        public decimal? TAXGROUPLOOKUPID { get; set; }
        public string PRECLEARANCEREQD { get; set; }
        [StringLength(1)]
        public string FINANCIALSPONSOR { get; set; }
        [StringLength(25)]
        public string ACCACTIVATIONSETTING { get; set; }
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<BS__EMS_OPTION_GRANT> BS__EMS_OPTION_GRANT { get; set; }

        public virtual ICollection<BS__EMS_SAR> BS__EMS_SAR { get; set; }

        public virtual ICollection<BS__EMS_SECURITY_ISSUE> BS__EMS_SECURITY_ISSUE { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        public virtual ICollection<BS__EMS_WARRANT> BS__EMS_WARRANT { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        public virtual ICollection<EMS_AWARD> EMS_AWARD { get; set; }

        public virtual ICollection<EMS_AWARD_LOAN> EMS_AWARD_LOAN { get; set; }

        public virtual ICollection<EMS_COMPANY_AUTH_USER> EMS_COMPANY_AUTH_USER { get; set; }

        public virtual ICollection<EMS_DIVIDEND_TRANSACT> EMS_DIVIDEND_TRANSACT { get; set; }

        //public virtual ICollection<EMS_EQH_COST_SHARING> EMS_EQH_COST_SHARING { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_CONTACT> EMS_EQUITYHOLDER_CONTACT { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_LOOKUP_CATEG> EMS_EQUITYHOLDER_LOOKUP_CATEG { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_LOCATION> EMS_EQUITYHOLDER_LOCATION { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_DATA> EMS_EQUITYHOLDER_DATA { get; set; }

        //public virtual EMS_OPTIONEE_USER_CODES EMS_OPTIONEE_USER_CODES { get; set; }

        public virtual ICollection<EMS_RS_AWARD> EMS_RS_AWARD { get; set; }

        //public virtual ICollection<EMS_SERVICE_PERIOD_OVERRIDE> EMS_SERVICE_PERIOD_OVERRIDE { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_TAX_ENTITY> EMS_EQUITYHOLDER_TAX_ENTITY { get; set; }
        
        public virtual ICollection<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING> EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPINGS { get; set; }
        
        public virtual ICollection<EMS_TRANCHE_ACCELERATION> EMS_TRANCHE_ACCELERATION { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_ADVISOR> EMS_EQUITYHOLDER_ADVISOR { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER> EMS_EQUITYHOLDER1 { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER2 { get; set; }

        //public virtual ICollection<ESPP_DISPOSITIONS> ESPP_DISPOSITIONS { get; set; }

        //public virtual ICollection<ESPP_PAYROLL_ELECTION> ESPP_PAYROLL_ELECTION { get; set; }

        //public virtual ESPP_EMPLOYEE_ACCOUNT ESPP_EMPLOYEE_ACCOUNT { get; set; }

        //public virtual ESPP_EMPLOYEE_DATA ESPP_EMPLOYEE_DATA { get; set; }

        //public virtual ICollection<ESPP_EMPLOYEE_ENROLLMENT> ESPP_EMPLOYEE_ENROLLMENT { get; set; }

        //public virtual ICollection<ESPP_EMPLOYEE_TRANSACTION> ESPP_EMPLOYEE_TRANSACTION { get; set; }

        //public virtual ICollection<ESPP_EQUITYHOLDER_PAYROLL_DATA> ESPP_EQUITYHOLDER_PAYROLL_DATA { get; set; }

        public virtual ICollection<EMS_PARTICIPANT_ADVISOR> EMS_PARTICIPANT_ADVISOR { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_YTD_COMP> EMS_EQUITYHOLDER_YTD_COMP { get; set; }

        public virtual ICollection<EMS_LOAN> EMS_LOAN { get; set; }
        public virtual BS__LOOKUP_VALUE TaxGroup { get; set; }

        public virtual ICollection<EMS_TAX_ITEM_WITHHOLDING> EMS_TAX_ITEM_WITHHOLDING { get; set; }

        public virtual ICollection<EMS_SECTION16_EVENT_LOG> EMS_SECTION16_EVENT_LOG { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_GROUP> EMS_EQUITYHOLDER_GROUP { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_GROUP_MEMBER> EMS_EQUITYHOLDER_GROUP_MEMBERSHIPS { get; set; }
        public virtual ICollection<EQUITYHOLDER_COMPANY_CONTACT> EQUITYHOLDER_COMPANY_CONTACTS { get; set; }

        [InverseProperty(nameof(EMS_CONNECTOR_EQHOLDER_PROP.EMS_EQUITYHOLDER))]
        public virtual ICollection<EMS_CONNECTOR_EQHOLDER_PROP> EMS_CONNECTOR_EQHOLDER_PROPS { get; set; } = new HashSet<EMS_CONNECTOR_EQHOLDER_PROP>();

        [InverseProperty(nameof(EMS_EQUITYHOLDER_FICA_TAX_AWARDS.EMS_EQUITYHOLDER))]
        public virtual ICollection<EMS_EQUITYHOLDER_FICA_TAX_AWARDS> EQUITYHOLDER_FICA_TAX_AWARDS { get; set; } = new HashSet<EMS_EQUITYHOLDER_FICA_TAX_AWARDS>();
    }
}
