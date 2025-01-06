using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace EM.Entities.Awards
{
    [Table("EMS_TRANSFER_VESTING_SEGMENTS")]
    public partial class EMS_TRANSFER_VESTING_SEGMENTS
    {
        [Key]
        public decimal TRANSVESTINGSEGID { get; set; }

        public decimal TRANSFERID { get; set; }

        public decimal VESTINGSEGMENTID { get; set; }

        public DateTime VESTINGDATE { get; set; }

        [StringLength(20)]
        public string FREQUENCY { get; set; }

        public decimal? SHARESTRANSFERRED { get; set; }

        public decimal? DIVIDENDSSHARES { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_GRANT_TRANSFER EMS_GRANT_TRANSFER { get; set; }
    }
}
