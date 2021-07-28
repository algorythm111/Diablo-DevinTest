using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Brokers
{
    [Table("EMS_BANK_HOLIDAY")]
    public partial class EMS_BANK_HOLIDAY
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string BANKHOLIDAYID { get; set; }

        [Required]
        [StringLength(50)]
        public string HOLIDAYNAME { get; set; }

        [Required]
        [StringLength(15)]
        public string HOLIDAYTYPE { get; set; }

        [Key]
        public DateTime DATETIME { get; set; }
    }
}
