using EM.Entities.Companies;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("BS__EMS_COMPANY_GRANT_NEXT_NUM")]
    public partial class BS__EMS_COMPANY_GRANT_NEXT_NUM
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        public decimal NEXTNUMBER { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
