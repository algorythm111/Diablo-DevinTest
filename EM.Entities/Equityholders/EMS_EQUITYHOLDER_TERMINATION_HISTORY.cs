using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Lookups;

namespace EM.Entities.Equityholders
{
    [Table("EMS_EQUITYHOLDER_TERMINATION_HISTORY")]
    public partial class EMS_EQUITYHOLDER_TERMINATION_HISTORY
    {
        [Key]
        [Column(Order = 0)]
        [ForeignKey(nameof(EMS_EQUITYHOLDER))]
        public decimal EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ASOFDATE { get; set; }

        [ForeignKey(nameof(TerminationReason))]
        public decimal? TERMINATIONTYPELOOKUPID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime DELETEDDATETIME { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual BS__LOOKUP_VALUE TerminationReason { get; set; }
    }
}
