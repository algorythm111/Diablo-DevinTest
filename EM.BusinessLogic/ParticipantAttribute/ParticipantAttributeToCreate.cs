using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using NewRelic.Api.Agent;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeToCreate : ParticipantAttributeBase
    {
        public decimal DisplayOrder { get; set; }

        [Transaction]
        public virtual async Task<ISaveResult> SaveAsync(IParticipantAttributeService service, int companyId, int userId)
        {
            return await service.CreateParticipantAttributeAsync(this, companyId, userId);
        }
    }
}
