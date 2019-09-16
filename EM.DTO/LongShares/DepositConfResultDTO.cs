using System.Collections.Generic;

namespace EM.DTO.LongShares
{
    public class DepositConfResultDTO
    {
        public int DepositID { get; set; }
        public int LotId { get; set; }
        public int Result { get; set; }
        public List<int> ResultDetail { get; set; }
    }
}
