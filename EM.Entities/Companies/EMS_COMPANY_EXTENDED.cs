using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Securities;
using EM.Entities.Users;

namespace EM.Entities.Companies
{
    [Table("EMS_COMPANY_EXTENDED")]
    public partial class EMS_COMPANY_EXTENDED
    {
        [Key]
        public decimal COMPANYID { get; set; }

        [StringLength(8)]
        public string DTC { get; set; }

        [StringLength(9)]
        public string CUSIP { get; set; }

        [Required]
        [StringLength(1)]
        public string PASSWORDMUSTCHANGE { get; set; }

        [Required]
        [StringLength(1)]
        public string PASSWORDCANNOTCHANGE { get; set; }

        [Required]
        [StringLength(1)]
        public string PASSWORDNEVEREXPIRES { get; set; }

        public decimal PASSWORDVALIDFORDAYS { get; set; }

        public decimal? TRANSFERAPPROVALUSERID { get; set; }

        [StringLength(4000)]
        public string EMPEXERCISEMESSAGE { get; set; }

        [StringLength(1)]
        public string TAXPRICECODE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(50)]
        public string DISPLAYLINE1 { get; set; }

        [StringLength(50)]
        public string DISPLAYLINE2 { get; set; }

        [StringLength(250)]
        public string DISPLAYLINE3 { get; set; }

        public decimal? PPTPORTALMARKETPRICESECURITYID { get; set; }

        [StringLength(1)]
        public string SHOWESPPWIZARD { get; set; }

        [StringLength(4000)]
        public string ESPP_INITIAL_ENR_ELECTION_MSG { get; set; }

        [StringLength(4000)]
        public string ESPP_CHANGE_ELECTION_MSG { get; set; }

        [StringLength(4000)]
        public string ESPP_DECLINE_ELECTION_MSG { get; set; }

        [StringLength(1)]
        public string ZEROMARKETPRICE { get; set; }

        [StringLength(1)]
        public string PPTPORTALSHOWSECURITIESLIST { get; set; }

        [StringLength(1)]
        public string EXECCOMPDISCLOSUREGAINPRICE { get; set; }

        [StringLength(1)]
        public string EXECCOMPDISCLOSUREBASIS { get; set; }

        [StringLength(1)]
        public string EXECCOMPDISCLOSUREPRICEDAY { get; set; }

        [StringLength(1)]
        public string EXECCOMPDISCLOSUREEXCLOSED { get; set; }

        [StringLength(1)]
        public string SHOWRSTAXELECTIONWIZARD { get; set; }

        [StringLength(20)]
        public string VANITYURLPREFIX { get; set; }

        public decimal PPTPORTALCHOICE { get; set; }

        [Required]
        [StringLength(1)]
        public string ALLOWPPTSALEPRICEENTRY { get; set; }

        [Required]
        [StringLength(1)]
        public string PPTPORTALSECURITYPRICECHOICE { get; set; }

        [Required]
        [StringLength(1)]
        public string PPTPORTSHOWSALESASNAONEXERCISE { get; set; }

        [StringLength(1)]
        public string USETEFORDTAREVERSALS { get; set; }

        public DateTime? LASTCAPANALYTICSRUNTIME { get; set; }

        public decimal? LASTCAPANALYTICSUSERID { get; set; }

        [StringLength(1)]
        public string ISDISPVALUE { get; set; }

        [StringLength(1)]
        public string ISDISPPORTSTM { get; set; }

        [StringLength(1)]
        public string PPT_SHOWSHAREISSUES { get; set; }

        [StringLength(1)]
        public string PPT_RPT_PORTFOLIOSTATEMENT { get; set; }

        [StringLength(1)]
        public string PPT_RPT_HOLDINGSTATEMENT { get; set; }

        [StringLength(1)]
        public string PPT_RPT_RSUSTATEMENT { get; set; }

        [StringLength(1)]
        public string PPT_RPT_EXERCISESTATEMENT { get; set; }

        public DateTime PPT_ACTIVITYSTARTDATE { get; set; }

        [StringLength(1)]
        public string PPT_RPT_TAX_3921 { get; set; }

        [StringLength(1)]
        public string PPT_RPT_TAX_3922 { get; set; }

        [StringLength(1)]
        public string PPT_CHART_EST_VALUE_METHOD { get; set; }

        [StringLength(1)]
        public string PPT_PIU_EST_VALUE_METHOD { get; set; }

        [StringLength(1)]
        public string PPT_SHOWTRANSACTIONS { get; set; }

        public DateTime? PPT_TRANSACTIONSTARTDATE { get; set; }

        [StringLength(1)]
        public string PPT_SHOWPORTFOLIO { get; set; }

        [StringLength(1)]
        public string PPT_GRANT_DETAILS_SHOW_FMV { get; set; }

        [StringLength(1)]
        public string PPT_CHART_SHOW_FMV { get; set; }

        [StringLength(1)]
        public string PPT_REPORT_ENABLE_DATE_RANGE { get; set; }

        [StringLength(1)]
        public string PPT_DASH_SHOW_CHART { get; set; }

        [StringLength(1)]
        public string PPT_DASH_SHOW_ACTIVITY { get; set; }

        [StringLength(1)]
        public string PPT_DASH_SHOW_NEWS { get; set; }

        [StringLength(1)]
        public string PPT_DASH_SHOW_ACTIONS { get; set; }

        [StringLength(1)]
        public string PPT_LGCY_HDR_SHOW_FMV { get; set; }

        [StringLength(1)]
        public string PPT_LGCY_GRID_HDR_SHOW_FMV { get; set; }

        [StringLength(1)]
        public string PPT_LGCY_HDR_SHOW_COMPANY_NAME { get; set; }

        [StringLength(1)]
        public string PPT_LGCY_GRID_SHOW_PLAN_COL { get; set; }

        [StringLength(1)]
        public string PPT_ENABLE_BROKER_INFO { get; set; }

        [StringLength(1)]
        public string PPT_ENBL_EXER { get; set; }

        [StringLength(1)]
        public string PPT_ENBL_EXER_MULTIGRANT { get; set; }

        [StringLength(1)]
        public string PPT_ENBL_EXER_FIXORDERS { get; set; }

        [StringLength(1)]
        public string PPT_ENBL_EXER_MULTI_PENDING { get; set; }

        [StringLength(4000)]
        public string PPT_LABELS { get; set; }

        [StringLength(1)]
        public string PPT_DASH_CHART_MODELER { get; set; }

        [StringLength(1)]
        public string PPT_GRNTDET_TERMDET { get; set; }

        [StringLength(1)]
        public string PPT_RSTAX_ELECT_WIZ { get; set; }

        [StringLength(1)]
        public string PPT_GRANT_ACCEPTANCE { get; set; }

        [StringLength(1)]
        public string PPT_PRT_ESPP { get; set; }

        [StringLength(1)]
        public string PPT_ENABLE { get; set; }

        [StringLength(1)]
        public string PPT_EXERCISE_ABILITY { get; set; }

        [StringLength(1)]
        public string PPT_SHOWESPP { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOACTION { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOGRANTNUM { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOGRANTDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOGRANTTYPE { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOGRANTPRICE { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOPLAN { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOGRANTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOVESTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOEXERCISED { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOCANCELLED { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOEXERCISABLE { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOUNVESTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOCURRMKTSHARE { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOVESTEDVAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOUNVESTEDVAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_SONETSHARES { get; set; }

        [StringLength(1)]
        public string PPT_PC_SONETSHAREVALUES { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOSHARESWTHELDFTAXES { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOGRANTEXPIRATION { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOTOTAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_ACTION { get; set; }
        [StringLength(1)]
        public string PPT_PC_RA_GRANTNUM { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_GRANTDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_GRANTTYPE { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_MKPRICEGRANT { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_PLAN { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_GRANTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_VESTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_RELEASED { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_CANCELLED { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_UNVESTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_RELEASABLE { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_DEFERREDVESTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_VALUEATVEST { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_CURMKPRICE { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_VESTEDVAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_UNVESTEDVAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_NETSHARES { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_NETSHAREVALUES { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_SHARESWTHELDFTAXES { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_TOTAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_RA_DEFERRED_VESTED_VAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOEXERCISEPEND { get; set; }

        public string SPLASHSCREENMESSAGE { get; set; }

        [StringLength(250)]
        public string PPT_TAB_PORTFOLIO { get; set; }

        [StringLength(250)]
        public string PPT_TAB_TRANSACTIONS { get; set; }

        [StringLength(250)]
        public string PPT_TAB_SHARESOWNED { get; set; }

        [StringLength(250)]
        public string PPT_TAB_ESPP { get; set; }

        [StringLength(1)]
        public string PPT_PRT_SHOWCANCELEDGRANTS { get; set; }

        [StringLength(1)]
        public string PPT_PRT_SHOWREPRICEDGRANTS { get; set; }

        [StringLength(1)]
        public string PPT_RPT_ESSPPARTSUMMARY { get; set; }

        [StringLength(1)]
        public string PPT_RPT_OPTIONSAREXERCISE { get; set; }

        [StringLength(1)]
        public string PPT_RPT_OPTOUTSTANDINTHEMONEY { get; set; }

        [StringLength(1)]
        public string PPT_RPT_RELEASESUMMARY { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAACTION { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAGRANTNUM { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAGRANTDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAGRANTTYPE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAVALUEATGRANTPERSHARE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAVALATGRANT { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAPLAN { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAGRANTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAEARNABLESHARES { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAEARNABLESHARESVALUE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAVESTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_PARELEASED { get; set; }

        [StringLength(1)]
        public string PPT_PC_PACANCELLED { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAUNVESTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAVALUEATVEST { get; set; }

        [StringLength(1)]
        public string PPT_PC_PARELEASABLE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PADEFERREDVESTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_PACURRENTMARKETPRICE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PACURRMKTSHARE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAVESTEDVAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_PAUNVESTEDVAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_PANETSHARES { get; set; }

        [StringLength(1)]
        public string PPT_PC_PANETSHAREVALUES { get; set; }

        [StringLength(1)]
        public string PPT_PC_PASHARESWTHELDFTAXES { get; set; }
        [StringLength(1)]
        public string PPT_PC_PATOTAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_PA_DEFERRED_VESTED_VAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_SOEXERCISABLEVAL { get; set; }


        [StringLength(1)]
        public string PPT_PC_PO_ACTION { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_GRANTNUMBER { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_GRANTDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_GRANTEXPIRATION { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_GRANTTYPE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_GRANTPRICE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_PLAN { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_GRANTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_EARNABLESHARES { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_EARNABLESHARESVALUE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_VESTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_EXCERCISED { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_EXCERCISEPENDING { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_CANCELLED { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_EXCERCISABLE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_UNVESTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_CURMKPRICE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_VESTEDVALUE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_UNVESTEDVALUE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_EXCERCISABLEVALUE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_NETSHARES { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_NETSHARESVALUE { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_SHARESWTHELDFTAXES { get; set; }

        [StringLength(1)]
        public string PPT_PC_PO_TOTAL { get; set; }


        [StringLength(1)]
        public string PPT_PC_HDACQUIREDDATE { get; set; }


        [StringLength(1)]
        public string PPT_PC_HDAVAILABLESALEDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_HDSOURCE { get; set; }

        [StringLength(1)]
        public string PPT_PC_HDCOSTBASIS { get; set; }

        [StringLength(1)]
        public string PPT_PC_HDQUANTITY { get; set; }

        [StringLength(1)]
        public string PPT_PC_HDTRANSFERRED { get; set; }

        [StringLength(1)]
        public string PPT_PC_HDPENDINGSALE { get; set; }

        [StringLength(1)]
        public string PPT_PC_HDAVAILABLE { get; set; }

        [StringLength(1)]
        public string PPT_PC_HDESTGAIN { get; set; }

        [StringLength(1)]
        public string PPT_PC_HDESTPROCEED { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIGRANTAGREEMENTACTION { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIGRANTNUMBER { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIGRANTDATE { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIGRANTTYPE { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIGRANTPRICE { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIVALUEATGRANT { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIPLAN { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIGRANTED { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIVESTED { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIUNVESTED { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIRELEASED { get; set; }
        [StringLength(1)]
        public string PPT_PC_PICANCELLED { get; set; }
        [StringLength(1)]
        public string PPT_PC_PICURRENTFAIRVALUE { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIVESTEDVALUE { get; set; }
        [StringLength(1)]
        public string PPT_PC_PIUNVESTEDVALUE { get; set; }
        [StringLength(1)]
        public string PPT_PC_PITOTALROW { get; set; }

        [StringLength(1)]
        public string PPT_PC_DIDIVID { get; set; }

        [StringLength(1)]
        public string PPT_PC_DITRANSACTIONID { get; set; }

        [StringLength(1)]
        public string PPT_PC_DISEQUENCENUMBER { get; set; }

        [StringLength(1)]
        public string PPT_PC_DIRECORDDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_DIPAYMENTDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_DISECURITYAWARDTYPE { get; set; }

        [StringLength(1)]
        public string PPT_PC_DICASHPERSHAREUNIT { get; set; }

        [StringLength(1)]
        public string PPT_PC_DISHARESUNITSHELD { get; set; }

        [StringLength(1)]
        public string PPT_PC_DICASHVALUE { get; set; } 
        
        [StringLength(1)]
        public string PPT_PC_DITOTAL { get; set; }

        //Warrants
        [StringLength(1)]
        public string PPT_PC_WR_WARRANTNUMBER { get; set; }

        [StringLength(1)]
        public string PPT_PC_WR_ISSUEDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_WR_EXPIRATIONDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_WR_SHAREPRICE { get; set; }

        [StringLength(1)]
        public string PPT_PC_WR_SHARES { get; set; }

        [StringLength(1)]
        public string PPT_PC_WR_STATUS { get; set; }

        [StringLength(1)]
        public string PPT_PC_WR_CLASS { get; set; }

        [StringLength(1)]
        public string PPT_PC_WR_CANCELLATIONDATE { get; set; }
        [StringLength(1)]
        public string PPT_PC_WR_TOTAL { get; set; }


        [StringLength(1)]
        public string PPT_SHOWDASHBOARD { get; set; }

        [StringLength(1)]
        public string PPT_SHOWDOCUMENTS { get; set; }

        [StringLength(250)]
        public string PPT_TAB_DASHBOARD { get; set; }

        [StringLength(250)]
        public string PPT_TAB_DOCUMENTS { get; set; }

        [StringLength(1)]
        public string PPT_ENBL_GRANTACCEPT { get; set; }

        [StringLength(1)]
        public string PPT_ENBL_CASHDIV { get; set; }

        [StringLength(1)]
        public string PPT_APPLY_MAXPERFFACTOR { get; set; }

        [StringLength(10)]
        public string NETSUITECASENUMBER { get; set; }

        [StringLength(10)]
        public string EMDEFAULTREPORTTYPE { get; set; }

        [StringLength(10)]
        public string ESPPDEFAULTREPORTTYPE { get; set; }

        [StringLength(1)]
        public string HIDEINTERACTIVE { get; set; }

        [StringLength(1)]
        public string HIDEINTERACTIVEV1 { get; set; }
        // convertible debt
        [StringLength(1)]
        public string PPT_PC_CD_ACTION { get; set; }
        
        [StringLength(1)]
        public string PPT_PC_CD_ID { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_ISSUEDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_PRINCIPAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_INTERESTRATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_INTERESTACCRUED { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_CONVERSIONPRICE { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_DISCOUNTPERCENT { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_DISCOUNTPRICE { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_ESTCONVERSIONSHRS { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_CONVERSIONSECURITY { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_CONVERTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_CONVERSIONDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_MATURITYDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_CD_TOTAL { get; set; }

        // safe

        [StringLength(1)]
        public string PPT_PC_SF_ACTION { get; set; }

        [StringLength(1)]
        public string PPT_PC_SF_ID { get; set; }

        [StringLength(1)]
        public string PPT_PC_SF_ISSUEDATE { get; set; }

        [StringLength(1)]
        public string PPT_PC_SF_PRINCIPAL { get; set; }

        [StringLength(1)]
        public string PPT_PC_SF_CONVERSIONPRICE { get; set; }

        [StringLength(1)]
        public string PPT_PC_SF_DISCOUNT { get; set; }

        [StringLength(1)]
        public string PPT_PC_SF_DISCOUNTPRICE { get; set; }

        [StringLength(1)]
        public string PPT_PC_SF_ESTCONVERSIONSHRS { get; set; }

        [StringLength(1)]
        public string PPT_PC_SF_TOTAL { get; set; }


        [StringLength(1)]
        public string PPT_PC_SF_CONVERSIONSECURITY { get; set; }

        [StringLength(1)]
        public string PPT_PC_SF_CONVERTED { get; set; }

        [StringLength(1)]
        public string PPT_PC_SF_CONVERSIONDATE { get; set; }

        [StringLength(1)]
        public string PPT_PRT_SHOWLONGSHARES { get; set; }

        [StringLength(1)]
        public string PPT_PRT_SHOWWARRANTS { get; set; }

        [StringLength(1)]
        public string PPT_SHOWREVIEWESTIMATEDTAXES { get; set; }

        [StringLength(1)]
        public string PPT_PCW_VESTEDEXERCISABLE { get; set; }

        [StringLength(1)]
        public string PPT_PCW_UNVESTEDEXERCISABLE { get; set; }

        [StringLength(1)]
        public string PPT_PCW_UNVESTEDOPTIONS { get; set; }

        [StringLength(1)]
        public string PPT_PCW_EXERCISEPENDING { get; set; }

        [StringLength(1)]
        public string PPT_PCW_UNVESTEDAWARDS { get; set; }

        [StringLength(1)]
        public string PPT_PCW_RELEASABLEAWARDS { get; set; }

        [StringLength(1)]
        public string PPT_PCW_AWARDSDEFERREDVESTED { get; set; }
        
        [StringLength(1)]
        public string PPT_PCW_EARNABLEPERFAWARDS { get; set; }

        [StringLength(1)]
        public string PPT_PCW_EARNABLEPERFGRANTS { get; set; }

        [StringLength(1)]
        public string PPT_PCW_PERFGRANTSEXERCISABLE { get; set; }

        [StringLength(1)]
        public string PPT_PCW_RESTRICTEDSHAREAWARDS { get; set; }

        [StringLength(1)]
        public string PPT_PCW_SHARESOWNED { get; set; }

        [StringLength(1)]
        public string PPT_EC_EMOFFERINGNUMBER { get; set; }

        [StringLength(1)]
        public string PPT_EC_EMOFFERINGPERIOD { get; set; }

        [StringLength(1)]
        public string PPT_EC_EMPERIOD { get; set; }

        [StringLength(1)]
        public string PPT_EC_EMPERIODSTATUS { get; set; }

        [StringLength(1)]
        public string PPT_EC_EMPURCHASEPERIOD { get; set; }

        [StringLength(1)]
        public string PPT_EC_EMPURCHASEDATE { get; set; }

        [StringLength(1)]
        public string PPT_EC_EMSTATUS { get; set; }

        [StringLength(1)]
        public string PPT_EC_EMSTATUSCHANGEDATE { get; set; }

        [StringLength(1)]
        public string PPT_EC_EMCONTRIBELECTION { get; set; }

        [StringLength(1)]
        public string PPT_EC_EMCONTRIBBALDATE { get; set; }

        [StringLength(1)]
        public string PPT_EC_EMACTION { get; set; }

        [StringLength(1)]
        public string PPT_EC_PHOFFERINGPERIOD { get; set; }

        [StringLength(1)]
        public string PPT_EC_PHPURCHASEDATE { get; set; }

        [StringLength(1)]
        public string PPT_EC_PHCONTRIBUTIONSUSED { get; set; }

        [StringLength(1)]
        public string PPT_EC_PHSHARESPURCHASED { get; set; }

        [StringLength(1)]
        public string PPT_EC_PHPURCHASEPRICE { get; set; }

        [StringLength(1)]
        public string PPT_EC_PHAVAILABLESHARES { get; set; }

        [StringLength(1)]
        public string PPT_EC_PHSOLDDISPOSITE { get; set; }

        [StringLength(1)]
        public string PPT_EC_PHESTIMATEDVALUE { get; set; }
        [StringLength(1)]
        public string PPT_EC_PHTOTAL { get; set; }

        [StringLength(1)]
        public string PPT_EC_HDACQUIREDDATE { get; set; }

        [StringLength(1)]
        public string PPT_EC_HDAVAILABLESALEDATE { get; set; }

        [StringLength(1)]
        public string PPT_EC_HDSOURCE { get; set; }

        [StringLength(1)]
        public string PPT_EC_HDCOSTBASIS { get; set; }

        [StringLength(1)]
        public string PPT_EC_HDQUANTITY { get; set; }

        [StringLength(1)]
        public string PPT_EC_HDTRANSFERRED { get; set; }

        [StringLength(1)]
        public string PPT_EC_HDPENDINGSALE { get; set; }

        [StringLength(1)]
        public string PPT_EC_HDAVAILABLE { get; set; }

        [StringLength(1)]
        public string PPT_EC_HDESTGAIN { get; set; }

        [StringLength(1)]
        public string PPT_EC_HDESTPROCEED { get; set; }

        [StringLength(4000)]
        public string SIGNATUREAGREEMENTTEXT { get; set; }

        [StringLength(4000)]
        public string PPT_DECIMALIZATION { get; set; }

        [StringLength(1)]
        public string PPT_PCW_WARRANTS { get; set; }

        [StringLength(1)]
        public string PPT_PCW_NET_SHARES { get; set; }

        [StringLength(1)]
        public string PPT_PCW_SHARESWTHELDFTAXES { get; set; }

        [StringLength(1)]
        public string PPT_PCW_ESPPSHARESHELD { get; set; }

        [StringLength(1)]
        public string PPT_PCW_PIU_GRANTED { get; set; }

        [StringLength(1)]
        public string PPT_PCW_PIU_VESTED { get; set; }

        [StringLength(1)]
        public string PPT_PCW_PIU_UNVESTED { get; set; }

        [StringLength(1)]
        public string PPT_PCW_PIU_REPURCHASED { get; set; }

        [StringLength(1)]
        public string ENABLEAUDITUI { get; set; }

        [StringLength(1)]
        public string HIDESTATISTICALVOLATILITY { get; set; }
        
        public decimal? DEFAULTLONGSHARESSECURITYID { get; set; }

        [StringLength(50)]
        public string EXERCISEAGREEMENTTYPE { get; set; }

        /// <summary>
        /// allow the creation of 0 tax items when annual salary limit reached
        /// </summary>
        [StringLength(1)]
        public string CREATEZEROLIMITREACHED { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        [StringLength(1)]
        public string PPT_RPT_GRANTSTATUSSTATEMENT { get; set; } 
        
        [StringLength(1)]
        public string PPT_DASH_SHOW_BLACKOUT_PERIOD { get; set; }        
        public string PPT_SHOWESTIMATEDVALUES { get; set; }
        public decimal? PPT_ESTIMATEDPRICEVALUE1 { get; set; }
        public decimal? PPT_ESTIMATEDPRICEVALUE2 { get; set; }

    }
}
