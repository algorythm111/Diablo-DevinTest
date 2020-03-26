using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Home
{
    [Table("EMS_HOMEPAGE_MESSAGE")]
    public partial class EMS_HOMEPAGE_MESSAGE
    {
        [Key]
        public decimal HOMEPAGEMSGID { get; set; }

        [Required]
        public decimal ROLEID { get; set; }

        [Required]
        public DateTime FIRSTDISPLAYDATE { get; set; }

        [Required]
        public DateTime LASTDISPLAYDATE { get; set; }

        [Required]
        [StringLength(50)]
        public string MESSAGETITLE { get; set; }

        [Required]
        [StringLength(2000)]
        public string MESSAGE { get; set; }

        [StringLength(50)]
        public string WIDGET { get; set; }
    }
}
