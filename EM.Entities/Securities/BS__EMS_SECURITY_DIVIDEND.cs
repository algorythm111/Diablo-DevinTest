using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    [Table("BS__EMS_SECURITY_DIVIDEND")]
    public partial class BS__EMS_SECURITY_DIVIDEND
    {
        [Key]
        [Column(Order = 0)]
        public decimal SECURITYID { get; set; }
        

    }
}
