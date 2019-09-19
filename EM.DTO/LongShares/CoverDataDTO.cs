using System.Collections.Generic;

namespace EM.DTO.LongShares
{
    public class CoverDataDTO
    {
        public int DepositId { get; set; }
        public decimal TaxFundingAmount { get; set; }
        public decimal ExerciseFundingAmount { get; set; }
        public int Result { get; set; }
        public List<int> ResultDetail { get; set; }
    }
}
