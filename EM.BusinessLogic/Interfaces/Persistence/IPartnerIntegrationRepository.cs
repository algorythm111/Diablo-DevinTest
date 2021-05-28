using EM.BusinessLogic.PartnerIntegration;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IPartnerIntegrationRepository
    {
        IEnumerable<Partner> GetAllPartners();
        IList<int> GetCompanyPartnerIds(int companyId);
        Partner GetPartnerByUserId(int userId);
        Dictionary<string, string> GetPartnerDictionary(int partnerId);
        decimal? GetPartnerIdByCompanyId(decimal companyId);
        int? GetPartnerIdByUserId(int userId);
        bool HasPartnerRelationShip(int companyId, int partnerId);
        bool TryGetNotificationPartnerId(decimal typetemplateid, out Partner partner);
        bool ValidatePartnership(int userId, int companyId, out IList<string> errorMessages);
    }
}
