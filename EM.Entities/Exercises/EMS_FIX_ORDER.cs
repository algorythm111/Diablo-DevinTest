using EM.DTO.Orders;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Exercises
{
    [Table("EMS_FIX_ORDER")]
    public partial class EMS_FIX_ORDER
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public EMS_FIX_ORDER()
        {
            EMS_FIX_ORDER_LOG = new HashSet<EMS_FIX_ORDER_LOG>();
            EMS_FIX_ORDER1 = new HashSet<EMS_FIX_ORDER>();
        }

        [Key]
        public decimal FIXORDERID { get; set; }

        [Required]
        [StringLength(1)]
        public string TRANSACTIONTYPEID { get; set; }

        [StringLength(25)]
        public string TRANSACTIONID { get; set; }

        public DateTime? TRANSACTIONDATETIME { get; set; }

        public decimal? COMPANYID { get; set; }

        [Required]
        [StringLength(1)]
        public string STATUS { get; set; }

        [Required]
        [StringLength(50)]
        public string SESSIONID { get; set; }

        [Required]
        [StringLength(50)]
        public string ACCOUNTNUMBER { get; set; }

        [Required]
        [StringLength(20)]
        public string ACTION { get; set; }

        [StringLength(20)]
        public string TICKERSYMBOL { get; set; }

        public decimal SHAREQUANTITY { get; set; }

        public decimal FILLEDQUANTITY { get; set; }

        public decimal? PRICE { get; set; }

        [StringLength(25)]
        public string BROKERSTATUS { get; set; }

        [StringLength(2000)]
        public string STATUSMESSAGE { get; set; }

        public decimal? BROKERID { get; set; }

        [StringLength(200)]
        public string BROKERNAME { get; set; }

        public decimal? ADVISORID { get; set; }

        [StringLength(200)]
        public string ADVISORNAME { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public DateTime? EXPIRATIONDATE { get; set; }

        public decimal? LIMITPRICE { get; set; }

        [Required]
        [StringLength(1)]
        public string FIXMESSAGETYPE { get; set; }

        public decimal ORDERTYPE { get; set; }

        public decimal SIDE { get; set; }

        public decimal? TIMEINFORCE { get; set; }

        [StringLength(50)]
        public string BROKERORDERID { get; set; }

        public decimal? ORIGINALFIXORDERID { get; set; }

        [StringLength(500)]
        public string BROKERTEXT { get; set; }

        public decimal? CANCELLATIONREASONID { get; set; }

        public decimal? ORDERID { get; set; }

        public decimal PARTIALFILLEDQUANTITY { get; set; }

        public decimal? PARTIALFILLFIRSTFIXORDERID { get; set; }

        public virtual EMS_EXERCISE_ORDER_CANC_REASON EMS_EXERCISE_ORDER_CANC_REASON { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_FIX_ORDER_LOG> EMS_FIX_ORDER_LOG { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_FIX_ORDER> EMS_FIX_ORDER1 { get; set; }

        public virtual EMS_FIX_ORDER EMS_FIX_ORDER2 { get; set; }

        public FixOrderDto MapToDto()
        {
            return new FixOrderDto
            {
                FIXORDERID = this.FIXORDERID,
                TRANSACTIONTYPEID = this.TRANSACTIONTYPEID,
                TRANSACTIONID = this.TRANSACTIONID,
                TRANSACTIONDATETIME = this.TRANSACTIONDATETIME,
                COMPANYID = this.COMPANYID,
                STATUS = this.STATUS,
                SESSIONID = this.SESSIONID,
                ACCOUNTNUMBER = this.ACCOUNTNUMBER,
                ACTION = this.ACTION,
                TICKERSYMBOL = this.TICKERSYMBOL,
                SHAREQUANTITY = this.SHAREQUANTITY,
                FILLEDQUANTITY = this.FILLEDQUANTITY,
                PRICE = this.PRICE,
                BROKERSTATUS = this.BROKERSTATUS,
                STATUSMESSAGE = this.STATUSMESSAGE,
                BROKERID = this.BROKERID,
                BROKERNAME = this.BROKERNAME,
                ADVISORID = this.ADVISORID,
                ADVISORNAME = this.ADVISORNAME,
                LASTMODDATETIME = this.LASTMODDATETIME,
                LASTMODUSERID = this.LASTMODUSERID,
                EXPIRATIONDATE = this.EXPIRATIONDATE,
                LIMITPRICE = this.LIMITPRICE,
                FIXMESSAGETYPE = this.FIXMESSAGETYPE,
                ORDERTYPE = this.ORDERTYPE,
                SIDE = this.SIDE,
                TIMEINFORCE = this.TIMEINFORCE,
                BROKERORDERID = this.BROKERORDERID,
                ORIGINALFIXORDERID = this.ORIGINALFIXORDERID,
                BROKERTEXT = this.BROKERTEXT,
                CANCELLATIONREASONID = this.CANCELLATIONREASONID,
                ORDERID = this.ORDERID,
                PARTIALFILLEDQUANTITY = this.PARTIALFILLEDQUANTITY,
                PARTIALFILLFIRSTFIXORDERID = this.PARTIALFILLFIRSTFIXORDERID,
            };
        }
    }
}
