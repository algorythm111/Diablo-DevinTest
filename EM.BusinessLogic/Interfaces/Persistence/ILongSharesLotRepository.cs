using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ILongSharesLotRepository
    {
        ISaveResult RecalculateLotSharesForRSEvent(int rsEventId, int companyId);
        public void UpdateLotStatus(decimal lotId, LotStatus lotStatus);
    }
}
