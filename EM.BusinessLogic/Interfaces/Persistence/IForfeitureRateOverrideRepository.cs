using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IForfeitureRateOverrideRepository
    {
        /// <summary>
        /// Fetch all Grant Forfeiture Rate override data from database based on company, awards, & options And return to client.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="optionIds"></param>
        /// <returns><list type="ForfeitureRateOverride"</returns>
        Task<IList<ForfeitureRateOverride>> GetForfeitureRateOverrideAsync(long companyId, long[] awardIds, long[] optionIds);
    }
}
