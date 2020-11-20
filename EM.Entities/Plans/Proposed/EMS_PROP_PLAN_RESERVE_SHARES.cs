using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Plans
{
    [Table("EMS_PROP_PLAN_RESERVE_SHARES")]
    public class EMS_PROP_PLAN_RESERVE_SHARES
    {
        [Key]
        [Column(Order = 0)]
        public decimal PROPOSEDPLANID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime RESERVEDATE { get; set; }

        public decimal? RESERVESHARES { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(250)]
        public string COMMENTS { get; set; }

        public virtual EMS_PROPOSED_PLAN EMS_PROPOSED_PLAN { get; set; }
    }
}
