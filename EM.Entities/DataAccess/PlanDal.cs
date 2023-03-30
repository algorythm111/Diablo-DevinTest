using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Plans;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.DataAccess
{
    public class PlanDal : IPlanDal
    {
        public Expression<Func<BS__EMS_STOCK_OPTION_PLAN, decimal>> GetCurrentReserveSharesSelector()
        {
            return x => x.BS__EMS_PLAN_RESERVE_SHARES
                        .Where(x1 => x1.RESERVEDATE < DateTime.Now)
                        .OrderByDescending(x1 => x1.RESERVEDATE)
                        .Select(x1 => x1.RESERVESHARES == null ? 0 : x1.RESERVESHARES.Value)
                        .FirstOrDefault();
        }
    }
}
