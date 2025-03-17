using EM.Entities.Features;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.CustomImports
{
    [Table("EMS_CIMP_COLUMN_FEATURE_RELATION")]
    public partial class EMS_CIMP_COLUMN_FEATURE_RELATION
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal CIMPCOLUMNFEATURERELATIONID { get; set; }

        [Required]
        public decimal CIMPCOLUMNID { get; set; }

        [Required]
        public decimal COMPANYFEATUREID { get; set; }
    }
}
