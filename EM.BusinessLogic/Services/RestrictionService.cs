using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.FieldLevelRestriction;

namespace EM.BusinessLogic.Services
{
    public class RestrictionService : IRestrictionService
    {
        private readonly IRestrictionRepository _restrictionRepository;
        public RestrictionService(IRestrictionRepository restrictionRepository)
        {
            this._restrictionRepository = restrictionRepository;
        }

        public async Task<IList<UserRestrictionsToGet>> GetUserRestrictionsAsync(int companyId)
        {
            return await _restrictionRepository.GetUsers(companyId);
        }
        public async Task<ISaveResult> SaveUserRestrictionAsync(UserRestrictionsToSave request, int userId)
        {
            return await _restrictionRepository.SaveRestrictions(request, userId);
        }
    }
}