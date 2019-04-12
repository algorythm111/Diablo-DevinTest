using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Importer
{
    [Table("IMP_DELIMITER_VALIDATION")]
    public partial class IMP_DELIMITER_VALIDATION
    {
        public IMP_DELIMITER_VALIDATION()
        {
            IMP_MASTERINPUT = new HashSet<IMP_MASTERINPUT>();
        }

        [Key]
        [StringLength(3)]
        public string DELIMITER { get; set; }

        [Required]
        [StringLength(20)]
        public string DELIMITER_TRANSLATION { get; set; }

        [Required]
        [StringLength(3)]
        public string IMPORTER_TRANSLATION { get; set; }

        public virtual ICollection<IMP_MASTERINPUT> IMP_MASTERINPUT { get; set; }
    }
}
