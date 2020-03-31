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
        IQueryable<EMS_LONG_SHARES_LOT> GetActiveLotsQueryUntracked(LotSource lotSourceCode);
    }
}
