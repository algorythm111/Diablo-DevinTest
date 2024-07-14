using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.EquityHolderAttribute;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    /// <summary>
    /// Expose the contract for working with equity-holder attribute mapping business operation.
    /// </summary>
    public interface IEquityHolderAttributeMappingService
    {
        /// <summary>
        /// Get Equity-Holder Attribute Mapping value including historical values.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="equityHolderId"></param>
        /// <param name="attributeId"></param>
        /// <returns></returns>
        Task<IList<EquityHolderAttributeHistoryResult>> GetAllEquityHolderAttributeMappingForHistoryAsync(int companyId, decimal equityHolderId, decimal attributeId);

        /// <summary>
        /// Update historic data of equity-holder attribute Mapping.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="historyToUpdate"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateEquityHolderAttributeMappingHistoricalDataAsync(int companyId, int userId, EquityHolderAttributeHistoryToUpdate historyToUpdate);

        /// <summary>
        /// Delete historic data of Equity-Holder Attribute Mapping.
        /// </summary>
        /// <param name="mappingId"></param>
        /// <param name="historyIds"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteEquityHolderAttributeMappingHistoryAsync(decimal mappingId, IList<EquityHolderAttributeValueType> historyIds, int userId, int companyId);

        /// <summary>
        /// Get Equity Holder attribute for the autocomplete
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<EquityHolderAttributeAutoCompleteResult>> GetEquityHolderAttributeForAutocomplete(int companyId);
        Task<IList<EquityHolderAttributeEquityHolderMappingResult>> GetEquityHolderAttributeValuesByIdAsync(decimal equityholderAttributeId, decimal companyID);
    }
}
