using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls.Enum
{
    public enum TransactionTypes
    {
        IssueEquity = 1,
        CancelEquity = 2,
        TransferEquity = 3,
        IssueOption = 4,
        ExerciseOption = 5,
        CancelOption = 6,
        IssueWarrant = 8,
        CancelWarrant = 9,
        ExerciseWarrant = 10,
        DeletedEquity = 11,
        DeletedOption = 12,
        DeletedWarrant = 13,
        StockSplit = 14,
        IssueConvertibleDebt = 15,
        ConvertConvertibleDebt = 16,
        DeleteConvertibleDebt = 17,
        IssueStockAppreciationRight = 18,
        ExerciseStockAppreciationRight = 19,
        CancelStockAppreciationRight = 20,
        DeleteStockAppreciationRight = 21,
        IncreaseOwnership = 22,
        DecreaseOwnership = 23,
        ConvertConvertiblePreferred = 24,
        IssueNonConvertibleDebt = 25,
        DeleteNonConvertibleDebt26 = 26,    // Description is duplicated in TransactionTypeTable
        DeleteNonConvertibleDebt27 = 27,    // Description is duplicated in TransactionTypeTable
        DeleteCancel = 28
    }
}
