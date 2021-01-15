using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Awards;
using EM.Entities.Exercises;
using EM.Entities.Taxes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface ITransactionDal
    {
        Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, ExerciseStatus>> StockOptionExerciseStatusSelector();
        Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, TransactionType>> StockOptionTransactionTypeSelector();
        Expression<Func<EMS_RS_TAXABLE_EVENT, TransactionType>> RsEventTransactionTypeSelector();
        Expression<Func<EMS_STOCK_REPURCHASE, TransactionType>> PiuRepurchaseTransactionTypeSelector();
    }
}
