using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.CustomImports
{
    [Table("EMS_CIMP_LAYOUT_COLUMN")]
    public class EMS_CIMP_LAYOUT_COLUMN
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal CIMPLAYOUTCOLUMNID { get; set; }

        [Required]
        public decimal CIMPFILETYPEID { get; set; }

        [Required]
        public decimal CIMPLAYOUTID { get; set; }

        [Required]
        public decimal CIMPCOLUMNID { get; set; }

        [Required]
        public int COLUMNORDER { get; set; }

        [MaxLength(1000)]
        public string TITLE { get; set; }

        [MaxLength(100)]
        public string FORMAT { get; set; }

        [StringLength(1)]
        public string UPDATEWITHNULL { get; set; }

        [Required]
        public DateTime LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? EQUITYHOLDERATTRIBUTEID { get; set; }

        public decimal? EQUITYHOLDERATTRIBUTEIDASOFDATE { get; set; }

        public decimal? GRANTATTRIBUTEID { get; set; }

        [ForeignKey("CimpFileTypeId")]
        public virtual EMS_CIMP_FILE_TYPE EMS_CIMP_FILE_TYPE { get; set; }

        [ForeignKey("CimpLayoutId, CimpFileTypeId")]
        public virtual EMS_CIMP_LAYOUT EMS_CIMP_LAYOUT { get; set; }

        [ForeignKey("CimpColumnId, CimpFileTypeId")]
        public virtual EMS_CIMP_COLUMN EMS_CIMP_COLUMN { get; set; }
    }

}
