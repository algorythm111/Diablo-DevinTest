using EM.Entities.Exercises;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace EM.Entities.Awards
{
    [Table("EMS_GRANT_TRANSFER")]
    public partial class EMS_GRANT_TRANSFER
    {
        [Key]
        public decimal TRANSFERID { get; set; }

        public decimal TRANSACTIONID { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal? OPTIONID { get; set; }

        public decimal? AWARDID { get; set; }

        public decimal? PARENTOPTIONID { get; set; }

        public decimal? PARENTAWARDID { get; set; }

        public decimal? SHARESTRANSFERRED { get; set; }

        public decimal? TOTALSHARESTRANSFERRED { get; set; }

        public decimal? DIVIDENDSTRANSFERRED { get; set; }

        public decimal? TOTALDIVIDENDSTRANSFERRED { get; set; }

        public DateTime TRANSFERDATE { get; set; }

        [StringLength(100)]
        public string TRANSFERREASON { get; set; }

        [StringLength(10)]
        public string TRANSFERTYPE { get; set; }
        public byte[] TRANREFID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }
        public decimal? CANCELLATIONTRANNUMBER { get; set; }
        public decimal? PARENTID { get; set; }
        public decimal? CHILDID { get; set; }

        [ForeignKey("PARENTOPTIONID")]
        public virtual BS__EMS_OPTION_GRANT PARENT_OPTION_GRANT { get; set; }

        [ForeignKey("OPTIONID")]
        public virtual BS__EMS_OPTION_GRANT CHILD_OPTION_GRANT { get; set; }

        [ForeignKey("PARENTAWARDID")]
        public virtual EMS_RS_AWARD PARENT_AWARD_GRANT { get; set; }

        [ForeignKey("AWARDID")]
        public virtual EMS_RS_AWARD CHILD_AWARD_GRANT { get; set; }

        public virtual ICollection<EMS_TRANSFER_VESTING_SEGMENTS> EMS_TRANSFER_VESTING_SEGMENTS { get; set; }
    }
}
