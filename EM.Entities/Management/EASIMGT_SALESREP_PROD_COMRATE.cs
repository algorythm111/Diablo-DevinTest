using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Management
{
    [Table("EASIMGT_SALESREP_PROD_COMRATE")]
    public partial class EASIMGT_SALESREP_PROD_COMRATE
    {
        [Key]
        public decimal SALESREPPRODCOMRATEID { get; set; }

        public decimal? COMPANYSALESREPID { get; set; }

        public decimal? PRODUCTITEMID { get; set; }

        public decimal COMMISSIONRATE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual EASIMGT_COMPANY_SALESREP EASIMGT_COMPANY_SALESREP { get; set; }

        public virtual EASIMGT_PRODUCT_ITEM EASIMGT_PRODUCT_ITEM { get; set; }
    }
}
