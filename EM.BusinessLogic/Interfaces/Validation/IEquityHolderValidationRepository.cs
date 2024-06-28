using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Lookup;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IEquityHolderValidationRepository
    {
        bool Exists(int equityHolderID, int companyId);
        bool IsUniqueTaxId(string taxId, int companyId, int equityHolderId);
        bool IsUniqueEquityholderCode(string equityholderCode, int companyId, int equityHolderId);
        bool IsTerminationDateBeforeCancellationDateForGrant(EquityHolder equityHolder);
        bool IsTerminationDateBeforeEventDateForGrant(EquityHolder equityHolder);
        bool IsTerminationDateBeforeRepurchaseDateForGrant(EquityHolder equityHolder);
        bool IsEquityHolderContactExists(int companyId, int equityHolderId);
        bool IsValidDistributionGroups(int companyId, IEnumerable<LookupValueDomain> lookups);
        bool IsValidJobTitle(int companyId, LookupValueDomain lookup);
        bool IsMultiCurrencyEnabled(int companyId);
        bool IsValidCompensationCurrencies(int equityHolderId, int companyId, List<CompensationEntry> compensationEntries);

        /// <summary>
        /// Check & return the participant attribute for tracked entity.
        /// </summary>
        /// <param name="attributeId"></param>
        /// <returns></returns>
        bool IsTrackedEntity(decimal attributeId);
        bool IsValueAvailableForSameDate(decimal attributeId, DateTime? asOfDate, decimal equityHolderId, string value);
    }
}
