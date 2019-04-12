using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Awards
{
    [Table("EMS_AWARD_GRANT_CODE")]
    public partial class EMS_AWARD_GRANT_CODE
    {
        [Key]
        [Column(Order = 0)]
        public decimal GRANTAWARDID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(1)]
        public string AWARDTYPE { get; set; }

        public decimal COMPANYID { get; set; }

        [StringLength(250)]
        public string GRANTCODE1 { get; set; }

        [StringLength(250)]
        public string GRANTCODE2 { get; set; }

        [StringLength(250)]
        public string GRANTCODE3 { get; set; }

        [StringLength(250)]
        public string GRANTCODE4 { get; set; }

        [StringLength(250)]
        public string GRANTCODE5 { get; set; }

        [StringLength(250)]
        public string GRANTCODE6 { get; set; }

        [StringLength(250)]
        public string GRANTCODE7 { get; set; }

        [StringLength(250)]
        public string GRANTCODE8 { get; set; }

        [StringLength(250)]
        public string GRANTCODE9 { get; set; }

        [StringLength(250)]
        public string GRANTCODE10 { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(12)]
        public string GRANTAWARDCODE { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
