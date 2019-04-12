using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Equityholders;

namespace EM.Entities.Taxes
{
    [Table("EMS_TAX_ITEM_WITHHOLDING")]
    public partial class EMS_TAX_ITEM_WITHHOLDING
    {
        [Key]
        [Column(Order = 0)]
        public decimal TAXITEMID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal TAXYEAR { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal AMOUNT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual EMS_TAX_ITEM EMS_TAX_ITEM { get; set; }
    }
}
