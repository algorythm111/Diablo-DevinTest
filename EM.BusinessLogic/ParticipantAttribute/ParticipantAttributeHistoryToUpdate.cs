using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeHistoryToUpdate
    {
        public IEnumerable<History> Histories { get; set; }

        public ParticipantAttributeHistoryToUpdate()
        {
            Histories = new List<History>();
        }
        public class History
        {
            public decimal Id { get; set; }
            public decimal MappingId { get; set; }
            public string Value { get; set; }
            public ParticipantAttributeValue ValueType { get; set; }
        }

        [Transaction]
        public virtual async Task<ISaveResult> SaveAsync(int companyId, int userId, IParticipantAttributeMappingService service)
        {
            return await service.UpdatePaMappingHistoricalDataAsync(companyId, userId, this);
        }
    }
}
