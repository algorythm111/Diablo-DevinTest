using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;
using EM.Entities.Securities;

namespace EM.Entities.Exercises
{
    [Table("BS__EMS_STOCK_OPTION_EXERCISE")]
    public partial class BS__EMS_STOCK_OPTION_EXERCISE
    {
        public BS__EMS_STOCK_OPTION_EXERCISE()
        {
            BS__EMS_SAR_EXERCISE = new HashSet<BS__EMS_SAR_EXERCISE>();
            BS__EMS_SECURITY_ISSUE = new HashSet<BS__EMS_SECURITY_ISSUE>();
            EMS_EXERCISE_PARAMETER = new HashSet<EMS_EXERCISE_PARAMETER>();
            EMS_ISO_DD = new HashSet<EMS_ISO_DD>();
            EMS_EXERCISE_ACTION = new HashSet<EMS_EXERCISE_ACTION>();
            EMS_EXERCISE_COST = new HashSet<EMS_EXERCISE_COST>();
            EMS_LOAN_EXERCISE = new HashSet<EMS_LOAN_EXERCISE>();
        }

        public decimal GRANTID { get; set; }

        [Key]
        public decimal EXERCISEID { get; set; }

        public DateTime EXERCISEDATE { get; set; }

        public decimal SHARESEXERCISED { get; set; }

        public decimal SWAPSHARES { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal SAMEDAYSALESHARES { get; set; }

        [Required]
        [StringLength(1)]
        public string STATUS { get; set; }

        public decimal FEDWHTAXRATE { get; set; }

        public decimal CASH { get; set; }

        public decimal LASTMODROLEID { get; set; }

        public decimal FICATAXRATE { get; set; }

        public decimal MEDICARETAXRATE { get; set; }

        public decimal LASTMODCOMPANYFIRMID { get; set; }

        public decimal PREOWNEDSHARESSOLD { get; set; }

        public decimal EMPLOYMENTSTATETAXRATE { get; set; }

        public decimal LASTMODEMPSALESREPID { get; set; }

        public decimal XBROKERFEES { get; set; }

        [Required]
        [StringLength(1)]
        public string EARLYEXERCISE { get; set; }

        public decimal LOANAMOUNT { get; set; }

        public decimal EXERCISEPRICE { get; set; }

        [Required]
        [StringLength(1)]
        public string TAXWHINPAYROLL { get; set; }

        public decimal ADDITIONALEMPSTATETAXRATE { get; set; }

        public DateTime? DATETRADED { get; set; }

        public decimal? TRADEPRICE { get; set; }

        public decimal? SHARESTRADED { get; set; }

        public DateTime? DATETRANSFERRED { get; set; }

        public decimal? SHARESTRANSFERRED { get; set; }

        public DateTime? EXECUTEDATE { get; set; }

        public DateTime? APPROVEDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string APPROVED { get; set; }

        public decimal MARKETPRICE { get; set; }

        public decimal PREOWNEDSHARESPRICE { get; set; }

        [StringLength(1)]
        public string CASHTRANSACTIONFLAG { get; set; }

        [StringLength(1)]
        public string CERTIFICATEDESTINATIONCODE { get; set; }

        [Required]
        [StringLength(1)]
        public string TAXPRICECODE { get; set; }

        [StringLength(30)]
        public string CLIENTSEQUENCENO { get; set; }

        public DateTime? ENTRYDATETIME { get; set; }

        [StringLength(250)]
        public string EXERCISECOMMENT { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string TRANSFER { get; set; }

        [Required]
        [StringLength(5)]
        public string TRANSCODE { get; set; }

        public decimal SALEPRICE { get; set; }

        public decimal XCOMMISSION { get; set; }

        public decimal XSECFEE { get; set; }

        public decimal TAXABLECOMP { get; set; }

        [StringLength(3)]
        public string EXERCISETYPE { get; set; }

        [Required]
        [StringLength(1)]
        public string ISOEXERCISETAXEDASNQSOFLAG { get; set; }

        [StringLength(2)]
        public string SHAREELECTION { get; set; }

        [StringLength(10)]
        public string GRANTPRICEPAYMENTMETHOD { get; set; }

        [StringLength(10)]
        public string TAXPAYMENTMETHOD { get; set; }

        [StringLength(1)]
        public string STOCKSWAPMETHOD { get; set; }

        [Required]
        [StringLength(1)]
        public string TAKE83BELECTION { get; set; }

        public DateTime? ELECTION83BFILINGDATE { get; set; }

        public decimal XTRANSACTIONFEES { get; set; }

        public decimal CASHFROMACCOUNT { get; set; }

        [StringLength(10)]
        public string GRANTPRICEROUNDINGRULE { get; set; }

        [StringLength(10)]
        public string TAXPAYMENTROUNDINGRULE { get; set; }

        [StringLength(10)]
        public string RESIDUALHANDLINGCODEUP { get; set; }

        [StringLength(10)]
        public string RESIDUALHANDLINGCODEDOWN { get; set; }

        public decimal SHARESSOLDGRANTPRICE { get; set; }

        public decimal SHARESSOLDTAX { get; set; }

        public decimal SHARESSOLDTOTAL { get; set; }

        public decimal SHARESSOLDVALUE { get; set; }

        public decimal SHARESWHGRANTPRICE { get; set; }

        public decimal SHARESWHTAX { get; set; }

        public decimal SHARESWHTOTAL { get; set; }

        public decimal SHARESWHVALUE { get; set; }

        public decimal SHARESSWAPGRANTPRICE { get; set; }

        public decimal SHARESSWAPTAX { get; set; }

        public decimal SHARESSWAPTOTAL { get; set; }

        public decimal SHARESSWAPVALUE { get; set; }

        public decimal FMVSHARESWH { get; set; }

        public decimal FMVSHARESSWAPPED { get; set; }

        public decimal FMVSAR { get; set; }

        [StringLength(10)]
        public string SARROUNDINGRULE { get; set; }

        public decimal SARAPPRECIATIONSHARES { get; set; }

        public decimal SARVALUE { get; set; }

        public DateTime? TAXPAIDDATE { get; set; }

        [StringLength(50)]
        public string TRANSACTIONTYPECODE { get; set; }

        [Required]
        [StringLength(1)]
        public string NOTAX1099FLAG { get; set; }

        public decimal TOTALTAXRATE { get; set; }

        public decimal EXERCISESEQUENCENO { get; set; }

        public decimal TAXABLECOMPSELLREMAINING { get; set; }

        public DateTime? SETTLEMENTDATE { get; set; }

        [StringLength(100)]
        public string BROKERDISTRMETHODCASH { get; set; }

        [StringLength(100)]
        public string BROKERDISTRMETHODSHARES { get; set; }

        [StringLength(100)]
        public string DWACNUMBER { get; set; }

        [Required]
        [StringLength(1)]
        public string FIXPARTIALFILLOKFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string ALLOWFIXWHENAPPRVREQFLAG { get; set; }

        [StringLength(1)]
        public string READYTOSETTLEOPSFLAG { get; set; }

        public decimal? BROKERID { get; set; }

        public decimal? ADVISORID { get; set; }

        public decimal XOTHERFEES { get; set; }

        public decimal XSHIPPINGFEE { get; set; }

        [Required]
        [StringLength(1)]
        public string BYPASSAUTOEXECUTIONFLAG { get; set; }

        [StringLength(500)]
        public string FIXSAVEERRORMSG { get; set; }

        [StringLength(30)]
        public string RECORDINPUTSOURCE { get; set; }

        [Required]
        [StringLength(3)]
        public string ORDERTYPE { get; set; }

        public decimal LIMITPRICE { get; set; }

        public decimal? CANCELLATIONREASONID { get; set; }

        public DateTime? SYSENTRYDATE { get; set; }

        [StringLength(50)]
        public string FAACCOUNTNUMBER { get; set; }

        [Required]
        [StringLength(1)]
        public string RECALCULATEWITHENDOFDAYFMV { get; set; }

        public decimal? PARTIALFILLFIRSTEXERCISEID { get; set; }

        public decimal TRANSACTIONREFERENCEID { get; set; }
        [StringLength(1)]
        public string IS10B51TRADE { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }

        public virtual ICollection<BS__EMS_SAR_EXERCISE> BS__EMS_SAR_EXERCISE { get; set; }

        public virtual ICollection<BS__EMS_SECURITY_ISSUE> BS__EMS_SECURITY_ISSUE { get; set; }

        public virtual ICollection<EMS_EXERCISE_PARAMETER> EMS_EXERCISE_PARAMETER { get; set; }

        public virtual ICollection<EMS_ISO_DD> EMS_ISO_DD { get; set; }

        public virtual EMS_EXERCISE_ORDER_CANC_REASON EMS_EXERCISE_ORDER_CANC_REASON { get; set; }

        public virtual ICollection<EMS_EXERCISE_ACTION> EMS_EXERCISE_ACTION { get; set; }

        public virtual ICollection<EMS_EXERCISE_COST> EMS_EXERCISE_COST { get; set; }

        public virtual ICollection<EMS_LOAN_EXERCISE> EMS_LOAN_EXERCISE { get; set; }
    }
}
