using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    [Table("BS__EMS_SECURITIES_AUTH_SHARES")]
    public partial class BS__EMS_SECURITIES_AUTH_SHARES
    {
        [Key]
        [Column(Order = 0)]
        public decimal SECURITYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime AUTHORIZATIONDATE { get; set; }

        public decimal AUTHORIZEDSHARES { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(250)]
        public string COMMENTS { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }
    }
}
