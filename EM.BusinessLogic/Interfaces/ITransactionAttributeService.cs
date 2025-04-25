using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.TransactionAttribute;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    /// <summary>
    /// Expose the contract for working with transaction attribute business operation.
    /// </summary>
    public interface ITransactionAttributeService
    {
        /// <summary>
        /// Validating & processing business operation for creating a new transaction attribute.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="newTransactionAttribute"></param>
        /// <returns></returns>
        Task<ISaveResult> CreateTransactionAttributeAsync(TransactionAttributeToCreate newTransactionAttribute, long companyId, long userId);

        /// <summary>
        /// Returns all the transaction attributes of a specified company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="ct"></param>
        Task<IList<TransactionAttributeResult>> GetTransactionAttributesAsync(long companyId, CancellationToken ct);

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

        /// <summary>
        /// Update Transaction Attribute
        /// </summary>
        /// <param name="newTransactionAttributeDisplayOrders"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateGrantAttributeAsync(TransactionAttributeToUpdate updateTransactionAttribute, long companyId, long userId);

             /// <summary>
             /// Update Transaction Attribute
             /// </summary>
             /// <param name="newTransactionAttributeDisplayOrders"></param>
             /// <param name="companyId"></param>
             /// <param name="userId"></param>
             /// <param name="ct"></param>
             /// <returns></returns
        Task<ISaveResult> DeleteTransactionAttributeAsync(decimal Id, int companyId);

    }
}
