using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Menus
{
    [Table("EMS_SCHEMA_PROPERTY")]
    public partial class EMS_SCHEMA_PROPERTY
    {
        [Key]
        [StringLength(50)]
        public string NAME { get; set; }

        [StringLength(1024)]
        public string VALUE { get; set; }

        [StringLength(200)]
        public string DESCRIPTION { get; set; }

        //public DateTime? LASTMODDATETIME { get; set; }
        public DateTime? LASTMODIFIEDDATETIME { get; set; }
    }
}
