using EM.BusinessLogic.ESPP;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;


namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPForfeitureExpPercentRepository
    {
        List<ESPPForfeitureExpPercent> GetEsppForfeitureExpPercents(int companyId);
        ESPPForfeitureExpPercent GetEsppForfeitureExpPercent(int companyId, int forfeitureExpPctId);
        ISaveResult SaveEsppForfeitureExpPercent(int companyId, int userId,ESPPForfeitureExpPercent forfeitureExpPercent);
        ISaveResult DeleteEsppForfeitureExpPercent(int forfeitureExpPctId);
        ESPPForfeitureOptions GetEsppForfeitureOptions(int companyId);
    }
}
