using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    /// <summary>
    /// Expose the contract for working with expense override bulk update database operation..
    /// </summary>
    public interface IExpenseOverrideRepository
    {
        /// <summary>
        /// Returns all the expense overrides of the selected grants.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns></returns>
        Task<IList<BulkExpenseOverride>> GetExpenseOverrides(long companyId, List<long> awardIds, List<long> optionIds);

        /// <summary>
        /// Adds new expense override to the grant in the database
        /// </summary>
        /// <param name="expenseOverrides"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ISaveResult> AddExpenseOverridesAsync(IList<BulkExpenseOverride> expenseOverrides, long companyId, int userId);

        /// <summary>
        /// Deletes the selected expense override(s)
        /// </summary>
        /// <param name="deleteExpenseOverrides"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteExpenseOverridesAsync(IList<BulkExpenseOverrideDelete> deleteExpenseOverrides, long companyId);
    }
}
