using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_WEB_SITE_OBJECT_CTL")]
    public partial class EMS_WEB_SITE_OBJECT_CTL
    {
        [Key]
        [Column(Order = 0)]
        public decimal OBJECTID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(1)]
        public string CONTROLTYPE { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(1)]
        public string ISREQUIRED { get; set; }

        [StringLength(250)]
        public string DEFAULTVALUE { get; set; }

        [StringLength(3000)]
        public string CONTROLVALUES { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(1)]
        public string ORIENTATION { get; set; }

        [Key]
        [Column(Order = 4)]
        public decimal CONTROLROWS { get; set; }

        [Key]
        [Column(Order = 5)]
        public decimal CONTROLCOLS { get; set; }

        [Key]
        [Column(Order = 6)]
        public decimal CONTROLWIDTH { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(1)]
        public string TEXTTYPE { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(1)]
        public string ISCHECKED { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(1)]
        public string ISMULTISELECT { get; set; }

        [StringLength(50)]
        public string CONTROLTRIGGER { get; set; }

        public virtual EMS_WEB_SITE_OBJECT EMS_WEB_SITE_OBJECT { get; set; }
    }
}