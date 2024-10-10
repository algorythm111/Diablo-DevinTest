using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.SeedCapital;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Defines a repository for creating, reading, updating and deleting <see cref="SeedCapitalIssuance"/> objects.
    /// </summary>
    public interface ISeedCapitalTransactionRepository
    {
        /// <summary>
        /// Asynchronously changes the status of the issuance with the specified ID from "pending" to "active."
        /// </summary>
        /// <param name="id">The ID of the <see cref="SeedCapitalIssuance"/> to activate.</param>
        /// <param name="companyId">The ID of the company to which the issuance belongs.</param>
        /// <param name="userId">The ID of the user currently logged in to the system who is activating the
        /// issuance.</param>
        /// <param name="roleId">The ID of the role whom the user is currently logged in as.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{ISaveResult}"/> representing the asynchronous operation.</returns>
        Task<ISaveResult> ActivatePending(int id, int companyId, int userId, int roleId, CancellationToken token);

        /// <summary>
        /// Gets the number of <see cref="SeedCapitalIssuance"/> objects for the specified company.
        /// </summary>
        /// <param name="companyId">The ID of the company to get the number of Seed Capital issuances for.</param>
        /// <returns>An <see cref="int"/> representing the number of Seed Capital issuances for the specified company
        /// given the specified filter(s).</returns>
        int Count(int companyId);

        /// <summary>
        /// Asynchronously gets the number of <see cref="SeedCapitalIssuance"/> objects for the specified company.
        /// </summary>
        /// <param name="companyId">The ID of the company to get the number of Seed Capital issuances for.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The task result
        /// contains the number of Seed Capital issuances for the specified company given the specified filter(s).</returns>
        Task<int> CountAsync(int companyId, CancellationToken token);

        /// <summary>
        /// Asynchronously creates a new Seed Capital Issuance entity in the underlying data store.
        /// </summary>
        /// <param name="issuance">A <see cref="SeedCapitalIssuance"/> instance containing the data used to create
        /// the new entity.</param>
        /// <param name="userId">The unique ID of the user who is performing the current operation.</param>
        /// <param name="roleId">The unique ID of the role whom the user is logged in as that is performing the
        /// current operation.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The
        /// <see cref="Task{TResult}.Result"/> property contains the <see cref="ISaveResult"/> instance which contains
        /// information regarding the result of the save operation.</returns>
        Task<ISaveResult> Create(SeedCapitalIssuance issuance, int userId, int roleId, CancellationToken token);

        /// <summary>
        /// Asynchronously creates a new Seed Capital Issuance entity or updates an existing Seed Capital Issuance entity
        /// with the specified data.
        /// </summary>
        /// <param name="issuance">The <see cref="SeedCapitalIssuance"/> instance containing the data used to create or
        /// update the new entity.</param>
        /// <param name="userId">The unique ID of the user who is performing the current operation.</param>
        /// <param name="roleId">The unique ID of the role whom the user is logged in as that is performing the
        /// current operation.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The
        /// <see cref="Task{TResult}.Result"/> property contains the <see cref="ISaveResult"/> instance which contains
        /// information regarding the result of the save operation.</returns>
        Task<ISaveResult> CreateOrUpdate(SeedCapitalIssuance issuance, int userId, int roleId, CancellationToken token);

        /// <summary>
        /// Asynchronously deletes the Seed Capital Issuance with the specified ID.
        /// </summary>
        /// <param name="id">The ID of the Seed Capital issuance to delete.</param>
        /// <param name="companyId">The ID of the company to which the issuance to delete belongs.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The
        /// <see cref="Task{TResult}.Result"/> property contains the <see cref="ISaveResult"/> instance which contains
        /// information regarding the result of the delete operation.</returns>
        Task<ISaveResult> Delete(int id, int companyId, CancellationToken token);

        /// <summary>
        /// Asynchronously gets the Seed Capital Issuance with the specified ID.
        /// </summary>
        /// <param name="id">The ID of the Seed Capital issuance to retrieve.</param>
        /// <param name="companyId">The ID of the company to which the issuance to get belongs.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <param name="includeProperties">An optional array of <see cref="string"/> instances representing property
        /// names on the underlying entity type to include in the query results (i.e. navigation properties to
        /// eagerly load).</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The
        /// <see cref="Task{TResult}.Result"/> property contains the <see cref="SeedCapitalIssuance"/> instance
        /// retrieved from the underlying data store.</returns>
        Task<SeedCapitalIssuance> Get(int id, int companyId, CancellationToken token, string[] includeProperties = null);

        /// <summary>
        /// Asynchronously gets one or more Seed Capital Issuance objects.
        /// </summary>
        /// <param name="companyId">The ID of the company to which the issuances to get belongs.</param>
        /// <param name="pageSize">An <see cref="int"/> value representing the maximum number of
        /// <see cref="SeedCapitalIssuance"/> objects to return in a single request.</param>
        /// <param name="page">Used for server-side filtering, an <see cref="int"/> value representing the page number
        /// of the result set to retrieve.</param>
        /// <param name="filters">An optional <see cref="IDictionary{TKey,TValue}"/> reresenting a collection of
        /// filters to apply to the query operation.</param>
        /// <param name="sortColumn">An optional <see cref="string"/> value used to specify the name of the column to
        /// sort the results on.</param>
        /// <param name="sortDescending">An optional <see cref="bool"/> value representing whether or not to sort
        /// the results in descening order. Default value is <c>false</c>.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The
        /// <see cref="Task{TResult}.Result"/> property contains the collection of <see cref="SeedCapitalIssuance"/>
        /// instances retrieved from the underlying data store.</returns>
        Task<List<SeedCapitalIssuance>> Get(int companyId, int pageSize, int page,
            IDictionary<string, List<object>> filters = null, string sortColumn = "Id", bool sortDescending = false,
            CancellationToken token = default(CancellationToken));

        /// <summary>
        /// Asynchronously saves changes to the specified Seed Capital Issuance.
        /// </summary>
        /// <param name="userId">The ID of the user currently logged in to the system who is saving changes to
        /// the specified issuance.</param>
        /// <param name="roleId">The ID of the role whom the user is currently logged in as.</param>
        /// <param name="issuance">A <see cref="SeedCapitalIssuance"/> instance containing the updated data.</param>
        /// <param name="token">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation. The
        /// <see cref="Task{TResult}.Result"/> property contains the <see cref="ISaveResult"/> instance which contains
        /// information regarding the result of the update operation.</returns>
        Task<ISaveResult> Update(SeedCapitalIssuance issuance, int userId, int roleId, CancellationToken token);
        void SetRestrictionPredicate(int userId, int companyId);
    }
}