using System;
using System.ComponentModel.DataAnnotations;

namespace EM.DTO.FxRates
{
    public class FxRateToCreateDTO : FxRateBase
    {
        [Required]
        public DateTime AsOfDate { get; set; }

        [Required]
        [StringLength(3)]
        public string FromCurrency { get; set; }

        [Required]
        [StringLength(3)]
        public string ToCurrency { get; set; }
    }
}
