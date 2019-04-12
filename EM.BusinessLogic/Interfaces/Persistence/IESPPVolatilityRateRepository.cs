using EM.BusinessLogic.ESPP;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;


namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPVolatilityRateRepository
    {
        List<ESPPVolatilityRate> GetEsppVolatilityRates(int companyId);
        ESPPVolatilityRate GetEsppVolatilityRate(int companyId,int volatilityRateId);
        ISaveResult SaveEsppVolatilityRate(int companyId, int userId, ESPPVolatilityRate volatilityRate);
        ISaveResult DeleteEsppVolatilityRate(int volatilityRateId);
        ESPPVolatilityRateOptions GetEsppVolatilityRateDetail(int companyId, int volatilityRateId);
    }
}
