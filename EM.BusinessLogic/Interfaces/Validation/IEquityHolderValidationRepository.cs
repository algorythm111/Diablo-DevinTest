using EM.BusinessLogic.Equityholders;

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
    }
}
