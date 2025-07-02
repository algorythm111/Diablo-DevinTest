using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Awards
{
    [Table("EMS_RS_TERM_RVS")]
    public partial class EMS_RS_TERM_RVS
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal TERMID { get; set; }
        
        [Required]
        public decimal RSAWARDID { get; set; }

        [Required]
        public DateTime TERMINATIONDATE { get; set; }
        
        [Required]
        public decimal TERMINATIONTYPELOOKUPID { get; set; }

        [Required]
        [StringLength(1)]
        public string TERMINATIONACTION { get; set; }
        
        public decimal? GRACEPERIOD { get; set; }
        
        [StringLength(1)]
        public string GRACEPERIODUNIT { get; set; }
        
        public decimal? EXPIRATION { get; set; }
        
        [StringLength(1)]
        public string EXPIRATIONUNIT { get; set; }
        
        public decimal? TERMRULEID { get; set; }
        
        public DateTime? LASTMODDATETIME { get; set; }
        
        public decimal? LASTMODUSERID { get; set; }

        [Required]
        public decimal FLIPTERMTYPELOOKUPID { get; set; }

        [ForeignKey(nameof(RSAWARDID))]
        public virtual EMS_RS_AWARD EMS_RS_AWARD { get; set; }

        [ForeignKey(nameof(TERMINATIONTYPELOOKUPID))]
        public virtual BS__LOOKUP_VALUE TERMINATION_TYPE { get; set; }

        [ForeignKey(nameof(FLIPTERMTYPELOOKUPID))]
        public virtual BS__LOOKUP_VALUE FlipTerminationReason { get; set; }

    }
}