using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Equityholders
{
    public class ParticipantLongSharesData
    {
        public bool ProhibitEsppLongShares   { get; set; }
        public bool ProhibitOptionLongShares { get; set; }
        public bool ProhibitRsLongShares     { get; set; }

        [Transaction]
        public ISaveResult Save(IEquityHolderRepository equityHolderRepo, int equityholderId,int companyId, int userId)
        {
            var result = equityHolderRepo.UpdateLongSharesData(this, equityholderId, companyId, userId);
            return result;
        }

    }
}
