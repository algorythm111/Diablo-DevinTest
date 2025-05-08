using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.CustomImports
{
    [Table("EMS_CIMP_FILE_TYPE_CATEGORY")]
    public class EMS_CIMP_FILE_TYPE_CATEGORY 
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal CIMPCATEGORYID { get; set; }

        [Required, MaxLength(100)]
        public string CODE { get; set; }

        [Required, MaxLength(100)]
        public string DISPLAYNAME { get; set; }
    }
}
