using System;
using System.ComponentModel.DataAnnotations;

namespace EM.BusinessLogic.FxRates
{
    public class FxRateCreateRequest: FxRateBase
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
