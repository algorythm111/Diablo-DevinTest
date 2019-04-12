using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    [Table("BS__EMS_BLACKOUT_PERIOD")]
    public partial class BS__EMS_BLACKOUT_PERIOD
    {
        [Key]
        public decimal BLACKOUTPERIODID { get; set; }

        public decimal? SECURITYID { get; set; }

        public DateTime? BEGINNINGDATE { get; set; }

        public DateTime? ENDINGDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }
    }
}
