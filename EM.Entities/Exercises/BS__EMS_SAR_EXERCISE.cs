using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;
using EM.Entities.Securities;

namespace EM.Entities.Exercises
{
    [Table("BS__EMS_SAR_EXERCISE")]
    public partial class BS__EMS_SAR_EXERCISE
    {
        [Key]
        public decimal SAREXERCISEID { get; set; }

        public decimal? SARID { get; set; }

        public DateTime? EXERCISEDATE { get; set; }

        public decimal? SHARESEXERCISED { get; set; }

        public decimal? MARKETPRICE { get; set; }

        public decimal? CASH { get; set; }

        public decimal? SECURITYSHARES { get; set; }

        public decimal? SECURITYISSUEID { get; set; }

        public decimal? OPTIONEXERCISEID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        [StringLength(1)]
        public string STATUS { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        [StringLength(30)]
        public string CLIENTSEQUENCENO { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_SAR BS__EMS_SAR { get; set; }

        public virtual BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }

        public virtual BS__EMS_SECURITY_ISSUE BS__EMS_SECURITY_ISSUE { get; set; }
    }
}
