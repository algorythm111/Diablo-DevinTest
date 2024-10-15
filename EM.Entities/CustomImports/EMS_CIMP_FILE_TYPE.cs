using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.CustomImports
{
    [Table("EMS_CIMP_FILE_TYPE")]
    public class EMS_CIMP_FILE_TYPE
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal CIMPFILETYPEID { get; set; }

        [Required, MaxLength(100)]
        public string CODE { get; set; }

        [Required, MaxLength(100)]
        public string DISPLAYNAME { get; set; }
    }
}
