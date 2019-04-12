using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_IMP_ERROR_CODES")]
    public partial class EMS_IMP_ERROR_CODES
    {
        [Key]
        public decimal COLUMNID { get; set; }

        [StringLength(20)]
        public string FILETYPE { get; set; }

        public decimal? ERRORCODE { get; set; }

        [StringLength(100)]
        public string ERRORMESSAGE { get; set; }
    }
}
