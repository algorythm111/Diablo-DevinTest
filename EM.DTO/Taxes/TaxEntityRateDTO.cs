using System;

namespace EM.DTO.Taxes
{
    public class TaxEntityRateDTO
    {
        public int TaxEntityId { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal StatutoryTaxRate { get; set; }
        public bool TaxDeductionAllowed { get; set; }
        public bool NOLPosition { get; set; }
    }
}
