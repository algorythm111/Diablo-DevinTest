using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.Entities.LongShares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface ILongSharesQueryFactory
    {
        IQueryable<HasLongShareLotDetails> GetHasLsLotsQry(LotSource? lotSourceCode = null);
    }
}
