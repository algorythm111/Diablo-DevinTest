using EM.BusinessLogic.TransactionAttribute;
using EM.BusinessLogic.Transactions.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    public interface ITransactionAttributeMappingRepository
    {
        List<TransactionAttributeMapping> GetOptionExerciseTransactionAttributeMappings(decimal transactionId, int companyId);
        List<TransactionAttributeMapping> GetRsEventTransactionAttributeMappings(decimal transactionId, int companyId);
        void SaveTransactionAttributeOptionExerciseMappings(List<TransactionAttributeMapping> transactionAttributeMappings, int companyId, int userId);
        void SaveTransactionAttributeRsEventMappings(List<TransactionAttributeMapping> transactionAttributeMappings, int companyId, int userId);
    }
}
