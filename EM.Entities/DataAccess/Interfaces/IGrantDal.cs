using System;
using System.Linq.Expressions;
using EM.Entities.Awards;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface IGrantDal
    {
        Expression<Func<BS__EMS_OPTION_GRANT, DateTime, string>> StockOptionGrantStatusString();
        Expression<Func<EMS_RS_AWARD, DateTime, string>> RsAwardGrantStatusString();
        Expression<Func<EMS_RS_AWARD, string>> RsAwardAwardTypeSelector();
        Expression<Func<BS__EMS_OPTION_GRANT, string>> StockOptionAwardTypeSelector();
    }
}
