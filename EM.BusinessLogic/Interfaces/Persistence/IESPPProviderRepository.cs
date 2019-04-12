using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPProviderRepository
    {
        List<ESPPProvider.ESPPProvider> GetProviderList();
        ISaveResult SaveConfiguration(ESPPProvider.ESPPProvider provider);
    }
}
