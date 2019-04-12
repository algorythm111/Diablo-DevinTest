using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("EMS_CERTENT_INTERNAL_USER")]
    public partial class EMS_CERTENT_INTERNAL_USER
    {
        [Key]
        public decimal USERID { get; set; }

        [StringLength(1)]
        public string ALLOWADMINACCESS { get; set; }

        public DateTime? DATECREATED { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
