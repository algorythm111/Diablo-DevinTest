using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Companies
{
    [Table("BS__COMPANY_LOOKUP_CATEGORY")]
    public partial class BS__COMPANY_LOOKUP_CATEGORY
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal LOOKUPCATEGORYID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__LOOKUP_CATEGORY BS__LOOKUP_CATEGORY { get; set; }
    }
}
