using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Importer
{
    [Table("IMP_RUNLOGSTATE")]
    public partial class IMP_RUNLOGSTATE
    {
        [Key]
        public decimal RUNLOGSTATEID { get; set; }

        [StringLength(25)]
        [Required]
        public string STATECODE { get; set; }

        [StringLength(150)]
        public string DESCRIPTION { get; set; }
    }
}
