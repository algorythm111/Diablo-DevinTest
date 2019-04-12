using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_OPTION_GRANT_BROKER_CODES")]
    public partial class EMS_OPTION_GRANT_BROKER_CODES
    {
        [Key]
        public decimal GRANTID { get; set; }

        [StringLength(250)]
        public string BROKERCODE1 { get; set; }

        [StringLength(250)]
        public string BROKERCODE2 { get; set; }

        [StringLength(250)]
        public string BROKERCODE3 { get; set; }

        [StringLength(250)]
        public string BROKERCODE4 { get; set; }

        [StringLength(250)]
        public string BROKERCODE5 { get; set; }

        [StringLength(250)]
        public string BROKERCODE6 { get; set; }

        [StringLength(250)]
        public string BROKERCODE7 { get; set; }

        [StringLength(250)]
        public string BROKERCODE8 { get; set; }

        [StringLength(250)]
        public string BROKERCODE9 { get; set; }

        [StringLength(250)]
        public string BROKERCODE10 { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODBROKERID { get; set; }
    }
}