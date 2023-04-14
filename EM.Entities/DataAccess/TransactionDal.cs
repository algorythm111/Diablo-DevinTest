using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Awards;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Exercises;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using LinqKit;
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
        private readonly Expression<Func<string, string, string>> _f_concat;
        private readonly Expression<Func<decimal, string, string>> _f_to_char;

        public TransactionDal(IOracleFunctions oracleFunctions)
        {
            _f_concat = oracleFunctions.F_CONCAT;
            _f_to_char = oracleFunctions.F_TO_CHAR;
        }

        public Expression<Func<BS__EMS_SECURITY_ISSUE, string>> CertificateNumberSelector()
        {
            return x => x.ISSUETYPECODE == "P"
                ? "Treasury"
                : x.BS__EMS_SECURITIES.CERTIFICATEPREFIX != null
                    ? x.CERTIFICATENUMBER.HasValue
                        ? _f_concat.Invoke(x.BS__EMS_SECURITIES.CERTIFICATEPREFIX, _f_to_char.Invoke(x.CERTIFICATENUMBER.Value, null))
                        : x.BS__EMS_SECURITIES.CERTIFICATEPREFIX
                    : x.CERTIFICATENUMBER.HasValue
                        ? _f_to_char.Invoke(x.CERTIFICATENUMBER.Value, null)
                        : null;
        }

        public Expression<Func<EMS_STOCK_REPURCHASE, string>> PiuRepurchaseTransactionTypeSelector()
        {
            var translator = this.TransactionTypeTranslator();
            return x => translator.Invoke("PIU Repurchase");
        }

        public Expression<Func<EMS_RS_TAXABLE_EVENT, string>> RsEventTransactionTypeSelector()
        {
            var translator = this.TransactionTypeTranslator();
            return x => translator.Invoke(x.RSTAXEVENTTYPECODE);
        }

        public Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, string>> StockOptionExerciseStatusSelector()
        {
            var transactionStatusTranslator = this.TransactionStatusTranslator();
            return x => transactionStatusTranslator.Invoke(x.STATUS.ToUpper());
        }

        public Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, string>> StockOptionTransactionTypeSelector()
        {
            var translator = this.TransactionTypeTranslator();
            return x => translator.Invoke(x.TRANSACTIONTYPECODE);
        }

        private Expression<Func<string, string>> TransactionStatusTranslator()
        {
            return x =>
               x == "E" ? nameof(ExerciseStatus.Elected) :
               x == "M" ? nameof(ExerciseStatus.Modeled) :
               x == "T" ? nameof(ExerciseStatus.Transacted) :
               x == "TRANSACTED" ? nameof(ExerciseStatus.Transacted) :
               x == "S" ? nameof(ExerciseStatus.Settled) :
               x == "SETTLED" ? nameof(ExerciseStatus.Settled) :
               x == "F" ? nameof(ExerciseStatus.Final) :
               x == "C" ? nameof(ExerciseStatus.Cancelled) :
               x == "P" ? nameof(ExerciseStatus.Pending) :
               null;
        }

        private Expression<Func<string, string>> TransactionTypeTranslator()
        {
            Expression<Func<string, string>> dbCodeTranslator = x => x == "83b" ? "83bElection" :
               x == "NV" ? "FullRSTax" :
               x == "DV" ? "RSTaxAtDeferral" :
               x == "DR" ? "RSTaxAtRelease" :
               x == "RSUREDate" ? "RSUREDate" :
               x == "RSUREVestWRel" ? "RSUREVestWRel" :
               x == "RSUREVestWDef" ? "RSUREVestWDef" :
               x == "DEUVestNotRel" ? "RSTaxAtDeferral" :
               x;

            Expression<Func<string, string>> codeEnumTranslator = x =>
               x == "OptionExercise" ? nameof(TransactionType.OptionExercise) :
               x == "OptionGrant" ? nameof(TransactionType.OptionGrant) :
               x == "FullRSTax" ? nameof(TransactionType.FullRSTax) :
               x == "RSTaxAtDeferral" ? nameof(TransactionType.RSTaxAtDeferral) :
               x == "RSTaxAtRelease" ? nameof(TransactionType.RSTaxAtRelease) :
               x == "OptionExerciseSDS" ? nameof(TransactionType.OptionExerciseSDS) :
               x == "PerfPayment" ? nameof(TransactionType.PerfPayment) :
               x == "ISOExerciseNQSO" ? nameof(TransactionType.ISOExerciseNQSO) :
               x == "ISOExerciseSDS" ? nameof(TransactionType.ISOExerciseSDS) :
               x == "83bElection" ? nameof(TransactionType._83bElection) :
               x == "CRSUPayout" ? nameof(TransactionType.CRSUPayout) :
               x == "CPSUPayout" ? nameof(TransactionType.CPSUPayout) :
               x == "DividendTaxedAsDividend" ? nameof(TransactionType.DividendTaxedAsDividend) :
               x == "DividendTaxedAsOI" ? nameof(TransactionType.DividendTaxedAsOI) :
               x == "RSUREDate" ? nameof(TransactionType.RSUREDate) :
               x == "RSUREVestWRel" ? nameof(TransactionType.RSUREVestWRel) :
               x == "RSUREVestWDef" ? nameof(TransactionType.RSUREVestWDef) :
               x == "LongSharesSale" ? nameof(TransactionType.LongSharesSale) :
               x == "PIU Repurchase" ? nameof(TransactionType.PIURepurchase) :
               null;

            return x => codeEnumTranslator.Invoke(dbCodeTranslator.Invoke(x));
        }
    }
}
