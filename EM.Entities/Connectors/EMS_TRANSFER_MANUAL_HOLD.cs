using EM.Entities.Companies;
using EM.Entities.Users;
using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel.DataAnnotations.Schema;


namespace EM.Entities.Connectors
{
    [Table("EMS_TRANSFER_MANUAL_HOLD")]
    public partial class EMS_TRANSFER_MANUAL_HOLD
    {
        [Key]
        [Column("MANUALHOLDID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MANUALHOLDID { get; set; }

        [Column("COMPANYID")]
        [Required]
        public decimal COMPANYID { get; set; }

        [Column("ENDSAT")]
        public DateTime? ENDSAT { get; set; }

        [Column("LASTMODBYUSERID")]
        public decimal? LASTMODBYUSERID { get; set; }

        [Column("LASTMODDATETIME")]
        [Required]
        public DateTime LASTMODDATETIME { get; set; }

        // Navigation Properties
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
