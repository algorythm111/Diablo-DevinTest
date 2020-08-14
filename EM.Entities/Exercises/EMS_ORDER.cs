using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Exercises
{
    [Table("EMS_ORDER")]
    public partial class EMS_ORDER
    {
        [Key]
        public decimal ORDERID { get; set; }

        public decimal ORDERTYPEID { get; set; }

        [Required]
        [StringLength(50)]
        public string TRANSACTIONTYPECODE { get; set; }

        public decimal? FIXORDERID { get; set; }

        public decimal? EXERCISEID { get; set; }

        public decimal? RSTAXABLEEVENTID { get; set; }

        public decimal COMPANYID { get; set; }

        [StringLength(200)]
        public string COMPANYNAME { get; set; }

        public decimal EQUITYHOLDERID { get; set; }

        [StringLength(200)]
        public string EQUITYHOLDERNAME { get; set; }

        public decimal? BROKERID { get; set; }

        [StringLength(200)]
        public string BROKERNAME { get; set; }

        public decimal? ADVISORID { get; set; }

        [StringLength(200)]
        public string ADVISORNAME { get; set; }

        [StringLength(20)]
        public string TICKERSYMBOL { get; set; }

        public decimal REQUESTEDSHAREQUANTITY { get; set; }

        [StringLength(10)]
        public string GRANTPRICEPAYMENTMETHOD { get; set; }

        [StringLength(10)]
        public string TAXPAYMENTMETHOD { get; set; }

        [StringLength(2)]
        public string SHAREELECTION { get; set; }

        public decimal? FIRSTELECTEDSAVEUSERID { get; set; }

        public decimal? FIRSTELECTEDSAVEROLEID { get; set; }

        public DateTime? FIRSTELECTEDSAVEDATE { get; set; }

        [StringLength(50)]
        public string BROKERORDERID { get; set; }

        public DateTime? ORDERSUBMISSIONDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string STATUS { get; set; }

        public DateTime STATUSLASTUPDATED { get; set; }

        [StringLength(50)]
        public string ACCOUNTNUMBER { get; set; }

        [Required]
        [StringLength(20)]
        public string ACTION { get; set; }

        public decimal FILLEDQUANTITY { get; set; }

        public decimal? FILLEDPRICE { get; set; }

        [StringLength(25)]
        public string BROKERSTATUS { get; set; }

        [StringLength(4000)]
        public string STATUSMESSAGE { get; set; }

        public DateTime CREATEDATETIME { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public decimal? CANCELLATIONREASONID { get; set; }

        [StringLength(1000)]
        public string ORDERCOMMENTS { get; set; }

        public decimal SECURITYID { get; set; }

        public decimal? REQUESTEDLIMITPRICE { get; set; }

        public DateTime ORDEREXPIRATIONDATE { get; set; }

        [StringLength(1)]
        public string FORM10B51FILEDFLAG { get; set; }

        [StringLength(1)]
        public string FORM144FILEDFLAG { get; set; }

        public decimal ORDSEQUENCENO { get; set; }

        [StringLength(25)]
        public string EXERERRORCODE { get; set; }

        [Required]
        [StringLength(1)]
        public string CANCELREJECTED { get; set; }

        public virtual EMS_EXERCISE_ORDER_CANC_REASON EMS_EXERCISE_ORDER_CANC_REASON { get; set; }

        public virtual EMS_ORDER_TYPE EMS_ORDER_TYPE { get; set; }

        public virtual EMS_FIX_ORDER EMS_FIX_ORDER { get; set; }
    }
}
