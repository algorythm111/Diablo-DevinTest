using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override.CancellationExpenseTreatment;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Expose the contract for working with grant-cancellation database operation.
    /// </summary>
    public interface IGrantCancellationRepository
    {
        /// <summary>
        /// Fetch all cancellation expense treatment data from database based on company, awards, & options And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns><list type="CancellationExpenseTreatment"</returns>
        Task<IList<CancellationExpenseTreatment>> GetCancellationExpenseTreatmentAsync(long companyId, long[] awardIds, long[] optionIds);

        /// <summary>
        /// Updates cancellation expense treatment for selected grants
        /// </summary>
        /// <param name="bulkCancellationExpenseTreatmentToUpdate"></param>
        /// <param name="cancellationIds"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateCancellationExpenseTreatmentAsync(BulkCancellationExpenseTreatmentToUpdate bulkCancellationExpenseTreatmentToUpdate, long[] cancellationIds, long companyId, int userId);

    }
}
