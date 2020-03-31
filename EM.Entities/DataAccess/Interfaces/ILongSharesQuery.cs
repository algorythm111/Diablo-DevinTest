using EM.BusinessLogic.LongShares.Enums;
using EM.Entities.LongShares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface ILongSharesQuery
    {
        IQueryable<EMS_LONG_SHARES_LOT> GetActiveLotsQuery(LotSource lotSourceCode);
    }
}
