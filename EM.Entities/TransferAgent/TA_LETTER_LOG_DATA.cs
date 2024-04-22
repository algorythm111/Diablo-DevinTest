using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.TransferAgent
{
    [Table("TA_LETTER_LOG_DATA")]
    public partial class TA_LETTER_LOG_DATA
    {
        [Key]
        [ForeignKey(nameof(TA_LETTER_LOG))]
        public long LOGID { get; set; }

        [Required]
        public byte[] DATA { get; set; }

        public virtual TA_LETTER_LOG TA_LETTER_LOG { get; set; }

    }
}
