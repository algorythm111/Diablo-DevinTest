using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.TransactionAttribute;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    /// <summary>
    /// Expose the contract for working with transaction attribute database operation.
    /// </summary>
    public interface ITransactionAttributeRepository
    {
        /// <summary>
        /// Create a new transaction attribute.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newTransactionAttribute"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateTransactionAttributeAsync(long userId, long companyId, TransactionAttributeToCreate newTransactionAttribute);

        /// <summary>
        /// Returns all the transaction attributes of a specified company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<TransactionAttributeResult>> GetAllTransactionAttributesAsync(long companyId, CancellationToken ct);

        /// <summary>
        /// Gets a transaction attribute by Id
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<TransactionAttributeResult> GetTransactionAttributeByIdAsync(long Id, long companyId);

        /// <summary>
        /// Update display order of Transaction Attribute
        /// </summary>
        /// <param name="newTransactionAttributeDisplayOrders"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateAttributeDisplayOrderAsync(IList<TransactionAttributeDisplayOrderToUpdate> newTransactionAttributeDisplayOrders, long companyId, long userId, CancellationToken ct);

        Task<ISaveResult> UpdateTransactionAttributeAsync(TransactionAttributeToUpdate grantAttributeToUpdate, long userId, long companyId);

        Task<ISaveResult> DeleteTransactionAttributeAsync(decimal Id, long companyId);
    }
}
