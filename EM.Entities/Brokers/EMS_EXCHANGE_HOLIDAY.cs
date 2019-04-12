using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_EXCHANGE_HOLIDAY")]
    public partial class EMS_EXCHANGE_HOLIDAY
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(10)]
        public string EXCHANGEID { get; set; }

        [Required]
        [StringLength(50)]
        public string HOLIDAYNAME { get; set; }

        [Required]
        [StringLength(15)]
        public string HOLIDAYTYPE { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime DATETIME { get; set; }

        public virtual EMS_STOCK_EXCHANGE EMS_STOCK_EXCHANGE { get; set; }
    }
}
