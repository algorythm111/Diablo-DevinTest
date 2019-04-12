using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Management
{
    [Table("EASIMGT_COMPANY_PRODUCT")]
    public partial class EASIMGT_COMPANY_PRODUCT
    {
        [Key]
        public decimal COMPANYPRODUCTID { get; set; }

        public decimal? PRODUCTITEMID { get; set; }

        public decimal? COMPANYID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EASIMGT_PRODUCT_ITEM EASIMGT_PRODUCT_ITEM { get; set; }
    }
}
