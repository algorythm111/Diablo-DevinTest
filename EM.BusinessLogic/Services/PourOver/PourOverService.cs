using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces.PourOver;
using EM.BusinessLogic.PourOver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.PourOver
{
    public class PourOverService : IPourOverService
    {
        private readonly IPourOverRepository _pourOverRepository;

        public PourOverService(IPourOverRepository pourOverRepository)
        {
            _pourOverRepository = pourOverRepository;
        }

        /// <inheritdoc cref="IPourOverService.GetPourOverActivityTypes"/>
        [Trace]
        public async Task<IList<PourOverActivityTypeResult>> GetPourOverActivityTypes()
        {
            return await _pourOverRepository.GetPourOverActivityTypes();
        }
    }
}
