using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("BS__EMS_USER_PASSWORDS")]
    public partial class BS__EMS_USER_PASSWORDS
    {
        [Key]
        [Column(Order = 0)]
        public decimal USERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime PASSWORDDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [MaxLength(256)]
        public byte[] PASSWORD { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
