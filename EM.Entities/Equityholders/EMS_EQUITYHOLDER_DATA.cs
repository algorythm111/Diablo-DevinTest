using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Equityholders
{
    [Table("EMS_EQUITYHOLDER_DATA")]
    public partial class EMS_EQUITYHOLDER_DATA
    {
        [Key]
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Required]
        [StringLength(1)]
        public string RELATIONSHIPTOCOMPANYCODE { get; set; }

        [Required]
        [StringLength(1)]
        public string STATUSCODE { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ASOFDATE { get; set; }

        [StringLength(1)]
        public string NAMEDEXECUTIVE { get; set; }

        [StringLength(1)]
        public string INSIDER { get; set; }
        
        [StringLength(1)]
        public string DIRECTOR { get; set; }
        
        public decimal? OWNERSHIPPERCENT { get; set; }

        [StringLength(1)]
        public string OFFICERFLAG { get; set; }

        public decimal? TERMINATIONTYPELOOKUPID { get; set; }

        public decimal? EXERCISETAXTREATMENTLOOKUPID { get; set; }

        public decimal? TAXSTATUSLOOKUPID { get; set; }

        public decimal? TAXJURISDICTIONID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? CITIZENSHIPCOUNTRYCODE { get; set; }

        public decimal? COMPENSATIONSOURCECOUNTRYCODE { get; set; }

        public decimal? EXPATRIATETAXSTATUSLOOKUPID { get; set; }

        public decimal? HOMECOUNTRYLOOKUPID { get; set; }

        public decimal? HOSTCOUNTRYLOOKUPID { get; set; }

        [ForeignKey(nameof(TaxGroup))]
        public decimal? TAXGROUPLOOKUPID { get; set; }

        public decimal ANNUALSALARY { get; set; }

        [Required]
        [StringLength(1)]
        public string SECTION16INSIDER { get; set; }

        [StringLength(1)]
        public string FLAG_PARTSRECORD { get; set; }

        [StringLength(1)]
        public string FLAG10B51 { get; set; }

        /// <summary>
        /// EXERCISETAXTREATMENTLOOKUPID
        /// </summary>
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        /// <summary>
        /// TAXJURISDICTIONID
        /// </summary>
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE1 { get; set; }

        /// <summary>
        /// TERMINATIONTYPELOOKUPID
        /// </summary>
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE2 { get; set; }

        /// <summary>
        /// TAXSTATUSLOOKUPID
        /// </summary>
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE3 { get; set; }

        public virtual BS__LOOKUP_VALUE TaxGroup { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
