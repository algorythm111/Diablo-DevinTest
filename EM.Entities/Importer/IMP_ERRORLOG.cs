using Syncfusion.DocIO.DLS;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Importer
{
    [Table("IMP_ERRORLOG")]
    public partial class IMP_ERRORLOG
    {
        [Key]
        public decimal ERRORLOGID { get; set; }

        public decimal RUNLOGID { get; set; }

        [StringLength(50)]
        public string KEYVALUE { get; set; }

        public decimal ROWNO { get; set; }

        [StringLength(50)]
        public string FIELDNAME { get; set; }

        [StringLength(50)]
        public string FIELDVALUE { get; set; }

        [Required]
        [StringLength(1)]
        public string ERRORTYPE { get; set; }

        [StringLength(512)]
        public string ERRMSG { get; set; }

        [StringLength(1)]
        public string STAGING { get; set; }

        public decimal? ERRCODE { get; set; }

        [StringLength(1)]
        public string DELETEDAWARD { get; set; }

        public decimal FILERECNUM { get; set; }

        public virtual IMP_RUNLOG IMP_RUNLOG { get; set; }
    }
}

