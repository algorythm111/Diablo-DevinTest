using EM.Entities.Awards;
using EM.Entities.Exercises;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using System;
using System.Linq.Expressions;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface ITransactionDal
    {
        Expression<Func<BS__EMS_SECURITY_ISSUE, string>> CertificateNumberSelector();
        Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, string>> StockOptionExerciseStatusSelector();
        Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, string>> StockOptionTransactionTypeSelector();
        Expression<Func<EMS_RS_TAXABLE_EVENT, string>> RsEventTransactionTypeSelector();
        Expression<Func<EMS_STOCK_REPURCHASE, string>> PiuRepurchaseTransactionTypeSelector();
    }
}
