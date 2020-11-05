using EM.BusinessLogic.Transactions.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Translators
{
    public interface ITransactionEnumTranslator
    {
        TransactionType TranslateTransactionType(string code, bool useOracleCode = false);
        string TranslateTransactionType(TransactionType code, bool useOracleCode = false, string oracleTable = "");
    }
}
