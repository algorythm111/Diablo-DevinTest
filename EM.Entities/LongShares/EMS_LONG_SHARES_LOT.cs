using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.ESPP;
using EM.Entities.Exercises;
using EM.Entities.Securities;
using EM.Entities.Taxes;

namespace EM.Entities.LongShares
{
    [Table("EMS_LONG_SHARES_LOT")]
    public partial class EMS_LONG_SHARES_LOT
    {
        public EMS_LONG_SHARES_LOT()
        {
            EMS_LONG_SHARES_TRANSACTION = new HashSet<EMS_LONG_SHARES_TRANSACTION>();
        }

        [Key]
        public decimal LOTID { get; set; }
        public DateTime? LOTDATE { get; set; }
        public decimal? COMPANYID { get; set; }
        public decimal? EQUITYHOLDERID { get; set; }
        public decimal? SECURITYID { get; set; }
        public decimal? EXERCISEID { get; set; }
        public decimal? RSTAXABLEEVENTID { get; set; }
        public decimal? EMPLOYEETRANSACTIONID { get; set; }
        public decimal? NUMBEROFSHARES { get; set; }
        public decimal? COSTBASIS { get; set; }
        public string ACQUISITIONSOURCE { get; set; }
        public string STATUS { get; set; }
        public decimal? LASTMODUSERID { get; set; }
        public DateTime? LASTMODDATETIME { get; set; }
        public string RECORDINPUTSOURCE { get; set; }
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }
        public virtual BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }
        public virtual EMS_RS_TAXABLE_EVENT EMS_RS_TAXABLE_EVENT { get; set; }
        public virtual ESPP_EMPLOYEE_TRANSACTION ESPP_EMPLOYEE_TRANSACTION { get; set; }
        public virtual ICollection<EMS_LONG_SHARES_TRANSACTION> EMS_LONG_SHARES_TRANSACTION { get; set; }
    }
}
