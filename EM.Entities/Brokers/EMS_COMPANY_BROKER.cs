using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Brokers
{
    [Table("EMS_COMPANY_BROKER")]
    public partial class EMS_COMPANY_BROKER
    {
        public EMS_COMPANY_BROKER()
        {
            EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD = new HashSet<EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD>();
            EMS_COMP_BROKER_REL_SETTING = new HashSet<EMS_COMP_BROKER_REL_SETTING>();
            EMS_COMPANY_BROKER_FEE = new HashSet<EMS_COMPANY_BROKER_FEE>();
        }

        [Key]
        public decimal COMPANYBROKERID { get; set; }

        public decimal BROKERID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(1)]
        public string SUPPORTFIXSELLALLFLAG { get; set; }

        [StringLength(1)]
        public string PRORATECOMMISSIONONPARTIALFILL { get; set; }

        [Required]
        [StringLength(1)]
        public string SUPPORTFIXSELLREMAININGFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string SUPPORTFIXSELLTOCOVERFLAG { get; set; }

        public decimal MAXVALUEFIXTRANSACTION { get; set; }

        [StringLength(25)]
        public string DWACREQUESTTIMING { get; set; }

        [Required]
        [StringLength(1)]
        public string DWACELIGIBLEFLAG { get; set; }

        [StringLength(25)]
        public string DWACNUMBER { get; set; }

        public decimal XCOMMISSIONCOSTPERSHARE { get; set; }

        public decimal MINIMUMCOMMISSIONAMOUNT { get; set; }

        [Required]
        [StringLength(1)]
        public string CHGMARGININTERESTSALEFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string CHGMARGININTERESTNONSALEFLAG { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [Required]
        [StringLength(1)]
        public string GTCLIMITORDERSUPPORTEDFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string DAYLIMITORDERSUPPORTEDFLAG { get; set; }

        public decimal GTCMONTHSUNTILEXPIRE { get; set; }

        public decimal GTCDAYSUNTILEXPIRE { get; set; }

        [StringLength(1)]
        public string SECFEEFLAG { get; set; }

        public decimal? STCPADDINGSHRAMOUNT { get; set; }

        public decimal? MAXFIXSTCSHRAMOUNT { get; set; }

        public decimal? MAXIMUMCOMMISSIONAMOUNT { get; set; }

        [StringLength(1)]
        public string COMMISSIONBASIS { get; set; }

        public decimal? MARGININTYEARDAYS { get; set; }

        public decimal? MARGININTLOANOUTDAYS { get; set; }

        [StringLength(1)]
        public string MARGININTERESTBASISGRANTPRICE { get; set; }

        [StringLength(1)]
        public string MARGININTERESTBASISTAXES { get; set; }

        [StringLength(1)]
        public string MARGININTERESTBASISFEES { get; set; }

        [StringLength(1)]
        public string STOPFIXEXPIRELIMITCANCELORDMSG { get; set; }

        [MaxLength(256)]
        public byte[] FACILITATIONACCOUNTNBR { get; set; }

        [StringLength(1)]
        public string SHAREORDOLLARAMOUNTCODE { get; set; }

        [StringLength(1)]
        public string SUPPORTMINPRICEINCREMENTFLAG { get; set; }

        public decimal? MINPRICEINCREMENT { get; set; }

        public string MINPRICEINCREMENTERRORMSG { get; set; }

        public decimal? STCBUFFERAMOUNT { get; set; }
        [StringLength(1)]
        public string REQUIRESAMEPAYMENTMETHOD { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_BROKER EMS_BROKER { get; set; }

        public virtual ICollection<EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD> EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD { get; set; }

        public virtual ICollection<EMS_COMP_BROKER_REL_SETTING> EMS_COMP_BROKER_REL_SETTING { get; set; }

        public virtual ICollection<EMS_COMPANY_BROKER_FEE> EMS_COMPANY_BROKER_FEE { get; set; }
    }
}
