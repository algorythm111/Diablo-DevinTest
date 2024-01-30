using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;

namespace EM.Entities.ESPP
{
    [Table("ESPP_EMPLOYEE_TRANSACTION")]
    public partial class ESPP_EMPLOYEE_TRANSACTION
    {
        public ESPP_EMPLOYEE_TRANSACTION()
        {
            ESPP_SALE_DISP_PURCH_LOT = new HashSet<ESPP_SALE_DISP_PURCH_LOT>();
            ESPP_PAYROLL_ELECTION = new HashSet<ESPP_PAYROLL_ELECTION>();
        }

        [Key]
        public decimal? EMPLOYEETRANSACTIONID { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        public decimal? PURCHASEPERIODID { get; set; }

        public decimal? PURCHASEID { get; set; }

        public DateTime TRANSACTIONDATE { get; set; }

        public decimal TRANSACTIONAMOUNTUS { get; set; }

        [StringLength(12)]
        public string TRANSACTIONTYPECODE { get; set; }

        public decimal? EXCHANGERATE { get; set; }

        public decimal? TRANSACTIONAMOUNTFOREIGN { get; set; }

        public decimal? TRANSACTIONSHARES { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(10)]
        public string CLIENTEMPLOYEETRANSACTIONID { get; set; }

        [StringLength(1)]
        public string CONTRIBUTIONTYPE { get; set; }

        [StringLength(50)]
        public string DESCRIPTION { get; set; }

        public decimal? PURCHASESEQNR { get; set; }

        public decimal? PURCHASEPRICE { get; set; }

        public decimal? CHILDPURCHASEID { get; set; }
        public decimal? ACTIVATIONID { get; set; }

        public decimal? CONTRIBUTIONAMOUNTINPUT { get; set; }

        [StringLength(3)]
        public string CONTRIBUTIONCURRENCY { get; set; }

        public decimal? CURRENCYEXCHANGERATE { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual ESPP_PURCHASE_PERIOD ESPP_PURCHASE_PERIOD { get; set; }

        public virtual ESPP_PURCHASE ESPP_PURCHASE { get; set; }

        public virtual ICollection<ESPP_SALE_DISP_PURCH_LOT> ESPP_SALE_DISP_PURCH_LOT { get; set; }

        public virtual ICollection<ESPP_PAYROLL_ELECTION> ESPP_PAYROLL_ELECTION { get; set; }
    }
}
