using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Users;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IUserRepository
    {
        ISaveResult ResetPassword(string loginId, string resetPasswordToken, string newPassword);
        bool IsUserExist(string loginId);
        RouteSecurity GetRoleAccessLevel(string incomingRoute, int roleId);
        void ClearSessionEntries(string suid);
        Role GetRoleById(int roleId);
        Role GetRoleBySUID(string suid);
        Role GetParentRoleBySUID(string suid);
        Company GetCompanyBySUID(string suid);
        Company GetProxyCompanyBySUID(string suid);
        EquityHolder GetProxyEquityHolderBySUID(string suid);
        ICollection<Role> GetAvailableRoles(int userId);
        ICollection<Role> GetAvailableRolesForSignIn(int userId);
        ICollection<Role> GetAvailableRolesByLogin(string loginId);
        bool IsRoleAvailable(int userId, int roleId);
        int GetRoleCount(int userId);
        int GetWebsiteSessionTimeout(string suid);
        string GetUserEmail(int userId);
        bool SaveRefreshToken(string tokenId, byte[] authTicket, DateTime issued, DateTime expires);
        byte[] RetrieveRefreshToken(string tokenId);
        bool ResetUserRole(string suid);
        bool AssignRoleToUser(string suid, int roleId);
        UserSession FindUserSessionDetailBySUID(string suid);
        Task<UserSessionDTO> GetUserSession(string suid, CancellationToken ct = default);
        UserSessionUIDetailDTO GetAccountUI(string suid, int roleId, int companyId);
        ICollection<Company> GetAvailableCompanies(int userId, int roleId);
        bool IsCompanyAvailable(int userId, int roleId, int companyId);
        CompanyAccessResult GetCompanyAccess(int userId, int roleId, string tickerSymbol, out int companyId);
        CompanyAccessResult GetCompanyAccess(int userId, int roleId, int equityHolderId, out int? companyId);
        int GetCompanyCount(int userId, int roleId);
        ICollection<Company> GetAvailableProxyCompaniesBySUID(string suid, int roleId);
        ICollection<int> GetAvailableProxyEquityHolderIds(int proxyCompanyId);
        ICollection<int> GetAvailableProxyEquityHolderIdsByBroker(int companyId, int proxyCompanyId, int userId);
        bool AssignCompanyToUser(string suid, int companyId);
        ICollection<EquityHolder> GetAvailableProxyEquityHolders(List<int> idCollection, string searchTerm, int limit);
        SSOProvider GetSSOProvider(int companyId);
        SSOProvider GetSSOProvider(string liveSUID);
        int GetSSOCompanyID(string issuer);
        bool CheckSSO(string loginId);
        bool CheckEmployeeOnlyRole(decimal userId);
        bool ShouldUseLegacyPortal(decimal userId, int companyId);
        int GetParticipantCompanyId(string loginId);
        SSOCertificate GetPrivateCertificate(int privateCertID);
        bool HasSAMLTokenBeenUsed(string tokenString);
        void SaveSAMLToken(string tokenString);
        string GetLoginIdByAccount(string accountNumber, int companyId);
        string LookupFederatedLoginId(string federationUserId, string providerUniqueId);
        int MapFederatedCompanyId(string federationCompany);
        string MapFederatedLoginId(int companyId, string federationUser);
        string MapFederatedLoginInByBroker(int companyId, string accountNumber);
        bool VerifySSOCompanyRelation(int ssoCompanyId, int companyId);
        bool VerifySSOUserRelation(string loginId, int providerId);
        string GetPassword(string loginId);
        SSOUserCompanyRelations GetSsoUserCompanyRelations(string loginId, string issuer);
        int RegisterSSOSession(string suid, string issuer, int companyId);
        string RegisterManualSession(string loginId, int maxLogins, int passwordExpireDays, string ipAddress);
        void UpdateFailedManualSession(string loginId, int maxLogins);
        void LogoutStaleSSOSessions(string suid);
        string GetCommunityEncryptionKey();
        int RegisterCommunityUser(int userId, int companyId);
        NetSuiteMapping GetNetSuiteMapping(int userId, int roleId, int companyId);
        void SetNetSuiteMapping(int userId, int roleId, int companyId, string email, string netSuiteRole);
        List<UserMessage> GetUserMessages(int userId, int roleId, int companyId);
        void MakeUserMessageAsRead(int emailId, int userId);
        void SetSecurityLevel(string suid, int securityLevel);
        LegacySecurityLevel GetSecurityLevel(int userId, int roleId, int companyId);
        string ForgotPassword(string loginId, string currentUrl);
        ISaveResult ChangePassword(string loginId, string newPassword);
        bool PasswordMustChange(string loginId);
        List<string> AllowableIPAddresses(int roleId, int companyId);
        bool IsSessionExpired(string suid);
        bool IsUXFlagSet(string suid);
        void LogoutOtherSessions(string suid, string loginId);

        /// <summary>
        /// Updates the session timestamp with Oracle's SYSDATE and marks the session with LOGFLAG set to 'N'.
        /// </summary>
        /// <remarks>
        /// This method updates the session only if it's a valid and non-expired session.
        /// </remarks>
        /// <param name="suid">The session identifier (SUID).</param>
        /// <returns>True if the session was successfully updated, false otherwise.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the suid argument is null.</exception>
        bool UpdateSessionTimestamp(string suid);
        ISaveResult LogLogin(SessionValues suid, string url, string browserinfo, string reportCode);
        List<UserAccount> GetUserAccounts(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "UserId", bool sortDescending = false);
        int CountAllUserAccounts(int companyId, Dictionary<string, List<string>> filters);
        string GetFullUserName(string loginId, int companyId);
        string GetFullUserName(int userId, int companyId);
        ISaveResult UpdateUserAccounts(List<SimpleUserAccount> userAccounts, int companyId, int lastModifiedUserId);
        ISaveResult SendNotification(List<int> filterUserIds, int companyId, string fromEmailAddress, string subject, string emailBody, string targetGroup, string currentUrl);
        UserAccountOptions GetUserAccountOptions(int comapnyId);
        bool IsSalesforceSamlSSOEnabled(int userID);
        List<EquityHolder> GetAvailableProxyEquityHoldersByBroker(int companyId, int proxyCompanyId, int userId, string searchTerm, int limit);
        List<EquityHolder> GetAvailableProxyEquityHoldersByCompany(int proxyCompanyId, string searchTerm, int limit);
        void LogSsoUpdate(int ID,
                           String Provider = "",
                           int? ProviderID = null,
                           int? CompanyID = null,
                           int? EquityHolderID = null,
                           String PostSAML = null,
                           String LoginID = null,
                           String FedMap = null,
                           String CertificateAssertion = null,
                           String CertificateResponse = null,
                           String CertificateEncrypt = null,
                           String AttributeCompany = null,
                           String AttributeRole = null,
                           String AttributeParticipant = null,
                           Boolean? AssertionSigned = null,
                           Boolean? ResponseSigned = null,
                           Boolean? AssertionVerified = null,
                           Boolean? ResponseVerified = null,
                           Boolean? AssertionEncrypted = null,
                           Boolean? PostSuccess = null);

        bool IsUserSA(int userId);
        bool IsCapTableAnalyticsEnabled(int userId);
        Task<UserProfileDTO> GetUserProfileInfoAsync(int userId, int roleId, int companyId, string suid, CancellationToken token = default);
        Task<bool> CheckForMultipleCompanyAccess(int userId, int roleId);
        int GetRoleIdByName(string roleName);
        string GetFeatureFlagByName(string displayName);
        bool IsFeatureFlagEnabledForCompany(string flagName, int companyId); 
        bool UserHasRoleInCompany(int userId, int roleId, int companyId);
        /// <summary>
        /// Clears the LogiSessionId and DataDiscoverySessionId for a given SUID.
        /// </summary>
        /// <param name="suid"></param>
        void ClearLogiSessionIdAndDataDiscoverySessionId(string suid);
    }
}
