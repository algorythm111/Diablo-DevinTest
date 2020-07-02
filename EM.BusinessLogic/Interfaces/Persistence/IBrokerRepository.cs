using EM.BusinessLogic.Brokers;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IBrokerRepository
    {
        List<Broker> GetBrokers();
        Broker GetBrokerById(int brokerId);
        CompanyBrokerSettings GetCompanyBrokerSettings(int companyBrokerId, int? companyId, bool? forceLoad);
        List<CompanyBrokerSettings> GetAvailableBrokerSettings(int companyId, int? brokerId);
        Advisor GetAdvisorById(int advisorId);
        BrokerRelation GetBrokerRelation(int companyId);
        EquityHolderAccountAndAdvisorId GetAccountNumberAndAdvisorId(int brokerId, decimal equityHolderId);
        int GetBrokerId(int companyId);
    }
}
