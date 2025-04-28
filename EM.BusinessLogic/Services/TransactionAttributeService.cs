using Datadog.Trace.Annotations;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.TransactionAttribute;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with transaction attribute business operation.
    /// </summary>
    public class TransactionAttributeService : ITransactionAttributeService
    {
        private readonly ITransactionAttributeRepository _transactionAttributeRepo;

        public TransactionAttributeService(ITransactionAttributeRepository transactionAttributeRepo)
        {
            _transactionAttributeRepo = transactionAttributeRepo;
        }

        /// <inheritdoc cref="ITransactionAttributeService.CreateTransactionAttributeAsync"/>
        [Trace]
        public async Task<ISaveResult> CreateTransactionAttributeAsync(TransactionAttributeToCreate newTransactionAttribute, long companyId, long userId)
        {
            return await _transactionAttributeRepo.CreateTransactionAttributeAsync(userId, companyId, newTransactionAttribute);
        }

        /// <inheritdoc cref="ITransactionAttributeService.GetTransactionAttributesAsync"/>
        [Trace]
        public async Task<TransactionAttributeResult> GetTransactionAttributeByIdAsync(long Id, long companyId)
        {
            var transactionAttribute = await _transactionAttributeRepo.GetTransactionAttributeByIdAsync(Id, companyId);
            return transactionAttribute;
        }

        /// <inheritdoc cref="ITransactionAttributeService.GetTransactionAttributesAsync"/>
        [Trace]
        public async Task<IList<TransactionAttributeResult>> GetTransactionAttributesAsync(long companyId, CancellationToken ct)
        {
            var attributes = await _transactionAttributeRepo.GetAllTransactionAttributesAsync(companyId, ct);
            return attributes;
        }

        /// <inheritdoc cref="ITransactionAttributeService.UpdateAttributeDisplayOrderAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateAttributeDisplayOrderAsync(IList<TransactionAttributeDisplayOrderToUpdate> newTransactionAttributeDisplayOrders, long companyId, long userId, CancellationToken ct)
        {
            var result = await _transactionAttributeRepo.UpdateAttributeDisplayOrderAsync(newTransactionAttributeDisplayOrders, companyId, userId, ct);
            return result;
        }

        [Trace]
        public async Task<ISaveResult> UpdateTransactionAttributeAsync(TransactionAttributeToUpdate tranAttributeToUpdate, long companyId, long userId)
        {
            var result = await _transactionAttributeRepo.UpdateTransactionAttributeAsync(tranAttributeToUpdate, userId, companyId);
            return result;
        }
        [Trace]
        public async Task<ISaveResult> DeleteTransactionAttributeAsync(decimal Id, long companyId)
        {
            return await _transactionAttributeRepo.DeleteTransactionAttributeAsync(Id, companyId);
        }
    }
}
