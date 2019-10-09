using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Notifications
{
    [Table("NOTIFICATION_EMAILSANDBOX")]
    public partial class NOTIFICATION_EMAILSANDBOX
    {
        public NOTIFICATION_EMAILSANDBOX() { }

        [Key]
        public decimal EMAILID { get; set; }
        public DateTime SENTAT { get; set; }
        [StringLength(200)]
        public string SENTFROM { get; set; }
        [StringLength(200)]
        public string SENTTO { get; set; }
        [StringLength(200)]
        public string EMAILBCC { get; set; }
        [StringLength(500)]
        public string EMAILSUBJECT { get; set; }
        public string EMAILBODY { get; set; }

    }
}
