using System.Collections.Generic;

namespace EM.BusinessLogic.LongShares
{
    public class UpdateLotResult
    {
        public int LotId { get; set; }
        public int Result { get; set; }
        public List<int> ResultDetail { get; set; }

    }
}
