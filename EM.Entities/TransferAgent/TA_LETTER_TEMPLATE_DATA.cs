using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.TransferAgent
{
    [Table("TA_LETTER_TEMPLATE_DATA")]
    public partial class TA_LETTER_TEMPLATE_DATA
    {
        [Key]
        [ForeignKey(nameof(TA_LETTER_TEMPLATE))]
        public long TEMPLATEID { get; set; }

        [Required]
        public byte[] DATA { get; set; }

        public virtual TA_LETTER_TEMPLATE TA_LETTER_TEMPLATE { get; set; }

    }
}
