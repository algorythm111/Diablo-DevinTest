using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    /// <summary>
    /// Expose the contract for working with equity-holder attribute mapping database operation.
    /// </summary>
    public interface IEquityHolderAttributeMappingRepository
    {
        /// <summary>
        /// Returns all the equity-holder attribute labels of a specified company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="equityHolderId"></param>
        /// <returns></returns>
        IList<EquityHolderAttributeMappingResult> GetAllEquityHolderAttributesLabels(int companyId,
            int equityHolderId);

        /// <summary>
        /// Updating equity-holder attribute mapping value of a specified company & participant.
        /// </summary>
        /// <param name="equityHolder"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        ISaveEquityHolderResult UpdateEquityHolderAttribute(EquityHolder equityHolder, int userId, int companyId);

        /// <summary>
        /// Get equity-holder attribute Mapping from equity-holder Attribute Id.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="equityHolderAttributeId"></param>
        /// <returns></returns>
        Task<IList<EquityHolderAttributeMappingResult>> GetEquityHolderAttributeMappingByIdAsync(decimal equityHolderAttributeId, decimal companyId);

        /// <summary>
        /// Get equity-holder attribute Mapping value including historical values.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="equityHolderId"></param>
        /// <param name="attributeId"></param>
        /// <returns></returns>
        Task<IList<EquityHolderAttributeHistoryResult>> GetAllEquityHolderAttributeMappingForHistoryAsync(int companyId, decimal equityHolderId, decimal attributeId);

        /// <summary>
        /// Update historic data of equity-holder Mapping.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="historyToUpdate"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> UpdateEquityHolderAttributeMappingHistoricalDataAsync(int userId, EquityHolderAttributeHistoryToUpdate historyToUpdate, decimal companyId);

        /// <summary>
        /// Delete historic data of equity-holder Mapping.
        /// </summary>
        /// <param name="historyIds"></param>
        /// <param name="mappingId"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<ISaveResult> DeleteEquityHolderAttributeMappingHistoryAsync(decimal mappingId, IList<EquityHolderAttributeValueType> historyIds, int userId, decimal companyId);

        /// <summary>
        /// Get equity-holder attribute Mapping from Eqity-Holder Attribute Id for autocomplete.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<EquityHolderAttributeAutoCompleteResult>> GetEquityHolderAttributeForAutocomplete(int companyId);

        /// <summary>
        /// Returns all the participant attribute mapping values of a specified participant attribute and company.
        /// </summary>
        /// <param name="participantAttributeId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        Task<IList<EquityHolderAttributeEquityHolderMappingResult>> GetEquityHolderAttributeValuesByIdAsync(decimal equityholderAttributeId, decimal companyId);

        /// <summary>
        /// Get equityholderid from mappingId.
        /// </summary>
        /// <param name="mappingId"></param>
        /// <returns></returns>
        decimal GetEquityHolderIdFromMappingId(decimal mappingId);

        /// <summary>
        /// Get calculated Retirement eligibility date bases on partcipant attribute update
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        string GrantUpdateRETaxREDate(long equityHolderId, decimal companyId);
    }
}
