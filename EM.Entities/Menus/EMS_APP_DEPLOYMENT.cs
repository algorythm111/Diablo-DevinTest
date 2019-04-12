using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Menus
{
    [Table("EMS_APP_DEPLOYMENT")]
    public partial class EMS_APP_DEPLOYMENT
    {
        [Key]
        [StringLength(25)]
        public string KEYNAME { get; set; }

        [Required]
        [StringLength(100)]
        public string KEYVALUE { get; set; }

        [StringLength(200)]
        public string KEYDESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public string KEYDATA { get; set; }
    }
}
