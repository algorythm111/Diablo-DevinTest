using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Plans
{
    [Table("EMS_EXPECTED_VEST_FACTOR")]
    public partial class EMS_EXPECTED_VEST_FACTOR
    {
        [Key]
        public decimal EXPECTEDVESTFACTORID { get; set; }

        public decimal? COMPANYID { get; set; }

        [StringLength(10)]
        public string AWARDTYPE { get; set; }

        public DateTime? ASOFDATE { get; set; }

        public DateTime? GRANTDATE { get; set; }

        public decimal? AWARDID { get; set; }

        public decimal? EXPECTEDVESTFACTOR { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(25)]
        public string AWARDNUMBER { get; set; }

        public decimal? STOCKOPTIONPLANID { get; set; }

        public decimal? NOOFSHARES { get; set; }

        [Required]
        [StringLength(1)]
        public string SOURCE_FLAG { get; set; }

        public DateTime? VESTDATE { get; set; }

        public decimal? GRANTPACKAGECODEID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
