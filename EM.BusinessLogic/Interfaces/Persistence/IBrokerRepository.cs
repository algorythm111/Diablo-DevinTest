using EM.BusinessLogic.Brokers;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IBrokerRepository
    {
        List<Broker> GetBrokers();
        Broker GetBrokerById(int brokerId);
        CompanyBrokerSettings GetCompanyBrokerSettings(int companyBrokerId, int? companyId, bool? forceLoad);
        List<CompanyBrokerSettings> GetAvailableBrokerSettings(int companyId);
        Advisor GetAdvisorById(int advisorId);
        BrokerRelation GetBrokerRelation(int companyId);
    }
}
