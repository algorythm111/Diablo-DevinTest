using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.CustomImports
{
    [Table("EMS_CIMP_FILE_TYPE_CONFIG")]
    public class EMS_CIMP_FILE_TYPE_CONFIG
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal CIMPFILETYPECONFIGID { get; set; }

        [Required]
        public decimal CIMPFILETYPEID { get; set; }

        [Required, MaxLength(50)]
        public string CONFIGCODE { get; set; }

        [Required, MaxLength(1)]
        public string ENABLED { get; set; }

        public virtual EMS_CIMP_FILE_TYPE EMS_CIMP_FILE_TYPE { get; set; }
    }
}
