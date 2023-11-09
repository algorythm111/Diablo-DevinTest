using System.ComponentModel.DataAnnotations;

namespace EM.BusinessLogic.FxRates
{
    public class FxRateUpdateRequest : FxRateBase
    {
        [Required]
        public decimal Id { get; set; }
        [Required]
        public decimal CompanyId { get; set; }
    }
}