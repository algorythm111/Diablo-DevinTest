using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.FxRates
{
    [Table("EMS_CURRENCY")]
    public partial class EMS_CURRENCY
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal ID { get; set; }

        public DateTime CREATEDDATE { get; set; }

        [StringLength(10)]
        public string SYMBOL { get; set; }

        [StringLength(150)]
        public string NAME { get; set; }

        [StringLength(200)]
        public string PLURAL { get; set; }

        [StringLength(1)]
        public string ACTIVE { get; set; }

        [StringLength(1)]
        public string DIGITAL { get; set; }

        [StringLength(200)]
        public string MESSAGE { get; set; }
    }
}