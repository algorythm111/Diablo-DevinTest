using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.FieldLevelRestriction.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.FieldLevelRestriction;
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
        private readonly IMaskEntitiesValidationRepository _maskEntitiesValidationRepository;

        public FieldLevelRestrictionMaskingService(IFieldLevelRestrictionMaskingRepository fieldLevelRestrictionRepo)
        {
            _fieldLevelRestrictionRepo = fieldLevelRestrictionRepo;
        }
        public Task<ISaveResult> CreateEntity(MaskEntitiesDTO maskEntitiesDTO, int userId)
        {
            //MaskEntitiesValidator validator = new MaskEntitiesValidator(_maskEntitiesValidationRepository);
            //FluentValidation.Results.ValidationResult result = validator.Validate(maskEntitiesDTO);
            //if (result.IsValid)
            //{
                return (Task<ISaveResult>)_fieldLevelRestrictionRepo.CreateEntity(maskEntitiesDTO, userId);
            //}
            //var errResult = new ResultErrorFactory();
            //return (Task<ISaveResult>)errResult.GetErrorResult(result);
        }
        [Transaction]
        public async Task<IList<MaskEntitiesResult>> GetMaskEntitiesAsync(int companyId)
        {
            var entities = await _fieldLevelRestrictionRepo.GetAllMaskingEntitiesAsync(companyId);
            return (IList<MaskEntitiesResult>)entities;
        }

        [Transaction]
        public async Task<IList<MaskMemberDTO>> GetMaskMembers(decimal maskId)
        {
            return await _fieldLevelRestrictionRepo.GetMaskMembers(maskId);
        }

        [Transaction]
        public async Task<ISaveResult> SaveMasking(SaveMaskingDTO masking, int userId)
        {
            return await _fieldLevelRestrictionRepo.SaveMasking(masking, userId);
        }
    }
}
