using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with field level restriction business operation.
    /// </summary>
    public class FieldLevelRestrictionMaskingService : IFieldLevelRestrictionMaskingService
    {
        private readonly IFieldLevelRestrictionMaskingRepository _fieldLevelRestrictionRepo;

        public FieldLevelRestrictionMaskingService(IFieldLevelRestrictionMaskingRepository fieldLevelRestrictionRepo)
        {
            _fieldLevelRestrictionRepo = fieldLevelRestrictionRepo;
        }
        [Transaction]
        public async Task<IList<MaskEntitiesResult>> GetMaskEntitiesAsync(int companyId)
        {
            var entities = await _fieldLevelRestrictionRepo.GetAllMaskingEntitiesAsync(companyId);
            return (IList<MaskEntitiesResult>)entities;
        }
    }
}
