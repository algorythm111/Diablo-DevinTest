using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Awards;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Exercises;
using EM.Entities.Taxes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess
{
    public class TransactionDal : ITransactionDal
    {
        public Expression<Func<EMS_STOCK_REPURCHASE, TransactionType>> PiuRepurchaseTransactionTypeSelector()
        {
            throw new NotImplementedException();
        }

        public Expression<Func<EMS_RS_TAXABLE_EVENT, TransactionType>> RsEventTransactionTypeSelector()
        {
            throw new NotImplementedException();
        }

        public Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, ExerciseStatus>> StockOptionExerciseStatusSelector()
        {
            throw new NotImplementedException();
        }

        public Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, TransactionType>> StockOptionTransactionTypeSelector()
        {
            throw new NotImplementedException();
        }
    }
}
