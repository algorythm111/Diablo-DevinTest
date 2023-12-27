using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Equityholders
{
    [Table("EMS_EQUITYHOLDER_YTD_COMP")]
    public partial class EMS_EQUITYHOLDER_YTD_COMP
    {
        [Key]
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal TAXYEAR { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal SUPPLEMENTALAMOUNT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? AMOUNT { get; set; }

        [StringLength(3)]
        public string COMPENSATIONCURRENCY { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
