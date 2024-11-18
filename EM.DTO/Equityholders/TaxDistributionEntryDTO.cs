using System;

namespace EM.DTO.Equityholders
{
    public class TaxDistributionEntryDTO
    {
        public decimal Id { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.DistributionAmount)]
        public decimal DistributionAmount { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.DistributionDate)]
        public DateTime DistributionDate { get; set; }
    }
}
