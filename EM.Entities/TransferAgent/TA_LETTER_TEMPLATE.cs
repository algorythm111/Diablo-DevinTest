using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.TransferAgent
{
    [Table("TA_LETTER_TEMPLATE")]
    public partial class TA_LETTER_TEMPLATE
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long TEMPLATEID { get; set; }

        [ForeignKey(nameof(BS__EMS_COMPANY))]
        public decimal COMPANYID { get; set; }

        [Required]
        [MaxLength(300)]
        public string FILENAME { get; set; }

        [Required]
        public long CONTENTLENGTH { get; set; }

        [Required]
        [MaxLength(255)]
        public string CONTENTTYPE { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime SYSENTRYDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public long LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual TA_LETTER_TEMPLATE_DATA TA_LETTER_TEMPLATE_DATA { get; set; }


        [InverseProperty(nameof(TA_LETTER.TA_LETTER_TEMPLATE))]
        public virtual ICollection<TA_LETTER> TA_LETTERS { get; set; } = new HashSet<TA_LETTER>();

    }
}
