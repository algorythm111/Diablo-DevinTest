using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Lookups
{
    [Table("EMS_APP_VERSION")]
    public partial class EMS_APP_VERSION
    {
        [Key]
        [Column(Order = 0)]
        public DateTime INSTALL_DATE { get; set; }

        public DateTime RELEASE_DATE { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(60)]
        public string RELEASE_VERSION { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(1)]
        public string RECTYPE { get; set; }

        [StringLength(120)]
        public string NOTES { get; set; }
    }
}
