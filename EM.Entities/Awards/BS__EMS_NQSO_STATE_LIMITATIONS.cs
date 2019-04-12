using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;
using EM.Entities.Plans;

namespace EM.Entities.Awards
{
    [Table("BS__EMS_NQSO_STATE_LIMITATIONS")]
    public partial class BS__EMS_NQSO_STATE_LIMITATIONS
    {
        public BS__EMS_NQSO_STATE_LIMITATIONS()
        {
            BS__EMS_RESTRICTION_EXEMPTED = new HashSet<BS__EMS_RESTRICTION_EXEMPTED>();
        }

        [Key]
        [Column(Order = 0)]
        public decimal STATEID { get; set; }

        public decimal? LIMITATIONVALUE { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal LIMITATIONCATEGORYID { get; set; }

        [StringLength(1)]
        public string CLAIMSJURISDICTION { get; set; }

        [StringLength(1)]
        public string PROVIDESEXEMPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<BS__EMS_RESTRICTION_EXEMPTED> BS__EMS_RESTRICTION_EXEMPTED { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE1 { get; set; }
    }
}
