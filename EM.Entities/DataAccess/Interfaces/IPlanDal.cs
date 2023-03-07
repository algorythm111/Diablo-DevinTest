using EM.Entities.Plans;
using System;
using System.Linq.Expressions;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface IPlanDal
    {
        Expression<Func<BS__EMS_STOCK_OPTION_PLAN, decimal>> GetCurrentReserveSharesSelector();
    }
}