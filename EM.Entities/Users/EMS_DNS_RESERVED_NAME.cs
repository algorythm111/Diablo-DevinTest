using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Users
{
    [Table("EMS_DNS_RESERVED_NAME")]
    public partial class EMS_DNS_RESERVED_NAME
    {
        [Key]
        [StringLength(255)]
        public string NAME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }
    }
}
