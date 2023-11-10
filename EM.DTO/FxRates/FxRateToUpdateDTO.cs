using System.ComponentModel.DataAnnotations;

namespace EM.DTO.FxRates
{
    public class FxRateToUpdateDTO : FxRateBase
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
    }
}
