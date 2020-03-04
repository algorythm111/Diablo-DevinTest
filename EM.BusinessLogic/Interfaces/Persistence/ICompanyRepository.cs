using System.Net;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Companies;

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

        Address GetCompanyAddress(int companyId);


        ISaveResult Create(Company company, int userId);
        ISaveResult Update(Company company, int userId);

        ISaveResult Delete(int companyId);
        CompanyOptions GetCompanyOptions(int companyId, bool hasSeedCapitalSetup, int? brokerId);
        bool IsPublicCompany(int companyId);
        int GetAccessCount(int userId);
        BrokerPartner GetBrokerPartnerByCompanyId(int companyId);
        ISaveResult UpdateCompanyBroker(CompanyBrokerSettings companyBrokerSettings, int userId);
        int GetMaxPlanSharePrecision(int companyId);
        
        ISaveResult UploadLogo(int companyId, int userId, string fileName, byte[] imageAsByteArray);
        ISaveResult DeleteLogo(int companyID, int userID);
        bool IsSeedCapitalEnabled(int companyId, bool hasSeedCapitalSetup);
        bool IsAuditUIEnabled(int companyId);
    }
}
