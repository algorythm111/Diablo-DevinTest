using System.ComponentModel.DataAnnotations;

namespace EM.DTO.FxRates
{
    public class FxRateToUpdateDTO : FxRateBase
    {
        [Required]
        public decimal Id { get; set; }
        [Required]
        public decimal CompanyId { get; set; }
    }
}
