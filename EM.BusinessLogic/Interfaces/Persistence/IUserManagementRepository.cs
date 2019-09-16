using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Users.Enums;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IUserManagementRepository
    {
        User GetUser(int userId);
        int? GetUserIdByFederationId(int providerId, string federationId);
        ISaveResult CreateUser(User user, int userId);
        ISaveResult UpdateUser(User user, int userId);
        ISaveResult DeleteUser(int userId);

        ISaveResult AssignRoleToCompany(int roleId, int companyId, int? lastModUser = null);
        ISaveResult AssignUserToRole(int userId, int roleId, int? lastModUser = null);
        ISaveResult AssignUserAndRoleToCompany(int userId, int roleId, int companyId, LegacySecurityLevel securityLevel, int? lastModUser = null);

        ISaveResult RemoveRoleAndCompanyAssociation(int roleId, int companyId);
        ISaveResult RemoveUserAssociation(int userId, int? roleId = null);
        ISaveResult RemoveCompanyAssociation(int userId, int? roleId = null, int? companyId = null);

        int? FindSsoMapIdByEquityHolder(int equityHolderId, int companyId, int providerId);
        FederationMap GetFederationMap(int ssomapid);
        ISaveResult CreateFederationMap(FederationMap federationMap, int lastModUserId);
        ISaveResult UpdateFederationMap(FederationMap federationMap, int lastModUserId);
    }
}