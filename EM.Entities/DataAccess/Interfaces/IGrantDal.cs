using EM.BusinessLogic.Awards.Enums;
using EM.Entities.Awards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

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
