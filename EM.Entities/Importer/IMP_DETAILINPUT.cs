using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Importer
{
    [Table("IMP_DETAILINPUT")]
    public partial class IMP_DETAILINPUT
    {
        [Key]
        public decimal DETAILINPUTID { get; set; }

        public decimal MASTERINPUTID { get; set; }

        [StringLength(50)]
        public string FIELDNAME { get; set; }

        [StringLength(1)]
        public string FIELDTYPE { get; set; }

        [StringLength(10)]
        public string FIELDFORMAT { get; set; }

        public decimal? STARTPOS { get; set; }

        public decimal? ENDPOS { get; set; }

        [Required]
        [StringLength(30)]
        public string STAGINGCOLUMNNAME { get; set; }

        [StringLength(1)]
        public string MANDATORY { get; set; }

        public decimal? COLUMNORDER { get; set; }

        [StringLength(50)]
        public string ALLOWEDVALUES { get; set; }

        public virtual IMP_MASTERINPUT IMP_MASTERINPUT { get; set; }
    }
}
