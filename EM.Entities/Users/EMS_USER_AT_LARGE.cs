using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("EMS_USER_AT_LARGE")]
    public partial class EMS_USER_AT_LARGE
    {
        [Key]
        public decimal USERID { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
