using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.TransferAgent
{
    [Table("TA_LETTER_LOG")]
    public partial class TA_LETTER_LOG
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long LOGID { get; set; }

        [ForeignKey(nameof(BS__EMS_COMPANY))]
        public decimal COMPANYID { get; set; }

        [ForeignKey(nameof(TA_LETTER))]
        public long? LETTERID { get; set; }

        [Required]
        [StringLength(255)]
        public string LETTERNAME { get; set; }

        [StringLength(1)]
        public string RUNTYPECODE { get; set; }

        [Required]
        public long CONTROLNUMBER { get; set; }

        [StringLength(10)]
        public string CONTROLNUMBERPREF { get; set; }

        [Required]
        public long CONTENTLENGTH { get; set; }

        [Required]
        [MaxLength(255)]
        public string CONTENTTYPE { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTimeOffset SYSENTRYDATE { get; set; }


        public virtual TA_LETTER TA_LETTER { get; set; }
        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
        public virtual TA_LETTER_LOG_DATA TA_LETTER_LOG_DATA { get; set; }
    }
}
