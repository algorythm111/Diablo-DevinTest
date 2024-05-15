using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Users;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICompanyRepository
    {
        Company GetCompanyById(int companyId);
        Company GetBasicCompanyById(int companyId);
        int GetCompanyIdByURL(string vanityUrl);
        Company GetCompanyByClientCompanyID(string clientCompanyId);
        CompanyExtendedShallow GetCompanyExtendedById(int companyId);
        string GetCompanyStatus(int companyId);
        string GetCompanyName(int companyId);
        string GetCompanyClientId(int companyId);
        Address GetCompanyAddress(int companyId);
        ISaveResult Create(Company company, int userId, int roleId);
        ISaveResult Update(Company company, int userId, int roleId);
        ISaveResult Delete(int companyId);
        CompanyOptions GetCompanyOptions(int companyId, bool hasSeedCapitalSetup, int? brokerId);
        bool IsPublicCompany(int companyId);
        int GetAccessCount(int userId);
        bool EnabledStatisticalVolatality(int companyId);
        BrokerPartner GetBrokerPartnerByCompanyId(int companyId);
        ISaveResult UpdateCompanyAndBrokerSettings(Company company, int userId, int roleId);
        int GetMaxPlanSharePrecision(int companyId);
        ISaveResult UploadLogo(int companyId, int userId, string fileName, byte[] imageAsByteArray);
        ISaveResult DeleteLogo(int companyID, int userID);
        bool IsSeedCapitalEnabled(int companyId, bool hasSeedCapitalSetup);
        bool IsAuditUIEnabled(int companyId);
        bool IsPIUEnabled(int companyId);
        bool IsForeignExchangeRateEnable(int companyId);
        bool IsEsppTradeRestrictionsEnabled(int companyId);
        bool IsPreClearanceEnabled(int companyId);
        bool IsCapTableAnalyticsEnabled(int companyId);
        bool IsExerciseAgreementTypeChanged(int companyId, string exerciseAgreementType);
        string GetTickerSymbol(int companyId);
        IDictionary<decimal, string> GetTickerSymbols(params decimal[] companyId);
        int UpdateCompanyDefaultLongShareSecurity(decimal securityId, bool isDefaultSecurity);
        string GetExerciseAgreementType(int companyId);
        bool IsUtxEnabled(int companyId);
        bool IsSetFMVWithDBJobEnabled(int companyId);
        IDictionary<string, string> GetCurrencySymbols(int companyId);
        ISet<string> GetCurrencySymbolsInUse(int companyId);
        bool IsCompanyCurrency(int companyId, string isoCurrencySymbol);
        bool IsMulticurrencyEnabled(int companyId);
        string CanDeselectMultiCurrency(int companyId, string isoSymbol = "");
        bool IsFeatureEnabled(FeatureCode featureCode, int companyId);
        Task<UserProfileDTO> GetCompanyProfileInfoAsync(int companyId, int userId, CancellationToken token);
    }
}