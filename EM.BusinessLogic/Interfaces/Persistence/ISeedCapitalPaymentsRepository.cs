using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.SeedCapital;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Defines a repository for creating, reading, updating and deleting <see cref="SeedCapitalPayment"/> objects.
    /// </summary>
    /// <inheritdoc cref="IDisposable"/>
    /// <seealso cref="IDisposable"/>
    public interface ISeedCapitalPaymentsRepository : IDisposable
    {
        /// <summary>
        /// Asynchronously gets the number of payments for the specified company.
        /// </summary>
        /// <param name="companyId">An <see cref="int"/> value representing the unique ID of the company to get
        /// the number of payments records for.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation.</returns>
        Task<int> Count(int companyId, CancellationToken token);

        /// <summary>
        /// Asynchronously creates a new Seed Capital Issuance payment entity.
        /// </summary>
        /// <param name="payments">An <see cref="NewSeedCapitalPayments"/> instance containing data used to create
        /// the payment entity or entities.</param>
        /// <param name="roleId"></param>
        /// <param name="userId"></param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The
        /// <see cref="Task{TResult}.Result"/> property contains the <see cref="ISaveResult"/> instance which contains
        /// information regarding the result of the create operation.</returns>
        Task<ISaveResult> Create(NewSeedCapitalPayments payments, int roleId, int userId, CancellationToken token);

        /// <summary>
        /// Asynchronously delete a Seed Capital Issuance payment entity with the specified ID.
        /// </summary>
        /// <param name="ids">An array of <see cref="int"/> values containing the IDs of the
        /// <see cref="SeedCapitalPayment"/> entities to delete.</param>
        /// <param name="companyId">The ID of the company associated with the payment entity.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The
        /// <see cref="Task{TResult}.Result"/> property contains the <see cref="ISaveResult"/> instance which contains
        /// information regarding the result of the delete operation.</returns>
        Task<ISaveResult> Delete(int[] ids, int companyId, CancellationToken token);

        /// <summary>
        /// Asynchronously gets a Seed Capital Issuance payment entity with the specified ID.
        /// </summary>
        /// <param name="id">The ID of the <see cref="SeedCapitalPayment"/> entity to get.</param>
        /// <param name="companyId">The ID of the company associated with the payment entity.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The
        /// <see cref="Task{TResult}.Result"/> property contains the requested <see cref="SeedCapitalPayment"/>
        /// instance (or <c>null</c> if not found).</returns>
        Task<SeedCapitalPayment> Get(int id, int companyId, CancellationToken token);

        /// <summary>
        /// Asynchronously gets the collection of payment entities associated with a Seed Capital Issuance
        /// with the specified ID.
        /// </summary>
        /// <param name="issuanceId">The ID of the <see cref="SeedCapitalIssuance"/> entity to get payments for.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The
        /// <see cref="Task{TResult}.Result"/> property contains a collection of requested <see cref="SeedCapitalPayment"/>
        /// instances (or an empty list, if applicable).</returns>
        Task<List<SeedCapitalPayment>> Get(int issuanceId, CancellationToken token);

        /// <summary>
        /// Gets a collection of Seed Capital Issuance payment entities for the specified company ID.
        /// </summary>
        /// <param name="companyId">The ID of the company to retrieve <see cref="SeedCapitalPayment"/> entities for.</param>
        /// <param name="filters">An optional <see cref="IDictionary{TKey,TValue}"/> whose keys are
        /// <see cref="SeedCapitalPayment"/> property names and whose values are a list of objects used to filter on
        /// the associated property. The type of filtering used is basic, all inclusive usign an 'equals' check.</param>
        /// <param name="sortColumn">An optional <see cref="SeedCapitalPayment"/> property name used to sort the result set.</param>
        /// <param name="sortDescending">An optional <see cref="bool"/> value used to enable sort in descending order.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The
        /// <see cref="Task{TResult}.Result"/> property contains a collection of requested <see cref="SeedCapitalPayment"/>
        /// instances (or an empty list, if applicable).</returns>
        Task<List<SeedCapitalPayment>> Get(int companyId, int pageSize, int page, IDictionary<string, List<object>> filters = null,
            string sortColumn = "", bool sortDescending = false, CancellationToken token = default(CancellationToken));

        /// <summary>
        /// Asynchronously updates the specified Seed Capital Issuance payment entity.
        /// </summary>
        /// <param name="payment">The <see cref="SeedCapitalPayment"/> entity to updated.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The
        /// <see cref="Task{TResult}.Result"/> property contains the <see cref="ISaveResult"/> which contains data regarding
        /// the result of the update operation.</returns>
        Task<ISaveResult> Update(SeedCapitalPayment payment, CancellationToken token);

        /// <summary>
        ///  Set Restriction Predicate
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        void SetRestrictionPredicate(int userId, int companyId);
    }
}