using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.FieldLevelRestriction.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.FieldLevelRestriction;
using FluentValidation;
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
        private const string MaskEntityNotFound = "Could not find the mask entity to delete.";
        private const string EntityCanNotBeDeleted = "Entity cannot be deleted.";

        public FieldLevelRestrictionMaskingService(IFieldLevelRestrictionMaskingRepository fieldLevelRestrictionRepo, IMaskEntitiesValidationRepository maskEntitiesValidationRepository)
        {
            _fieldLevelRestrictionRepo = fieldLevelRestrictionRepo;
            _maskEntitiesValidationRepository = maskEntitiesValidationRepository;
        }
        public async Task<ISaveResult> CreateEntity(MaskEntitiesDTO maskEntitiesDTO, int userId)
        {
            MaskEntitiesValidator validator = new MaskEntitiesValidator(_maskEntitiesValidationRepository);
            FluentValidation.Results.ValidationResult result = validator.Validate(maskEntitiesDTO);
            if (result.IsValid)
            {
                return await _fieldLevelRestrictionRepo.CreateEntity(maskEntitiesDTO, userId);
            }
            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }
        public async Task<ISaveResult> UpdateEntity(MaskEntitiesDTO maskEntitiesDTO, int userId)
        {
            MaskEntitiesValidator validator = new MaskEntitiesValidator(_maskEntitiesValidationRepository);
            FluentValidation.Results.ValidationResult result = validator.Validate(maskEntitiesDTO);
            if (result.IsValid)
            {
                validator.ValidateAndThrow(maskEntitiesDTO);
                return await _fieldLevelRestrictionRepo.UpdateEntity(maskEntitiesDTO, userId);
            }
            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        [Transaction]
        public async Task<IList<MaskEntitiesDTO>> GetMaskEntitiesAsync(int companyId)
        {
            var entities = await _fieldLevelRestrictionRepo.GetAllMaskingEntitiesAsync(companyId);
            return entities;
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

        public async Task<ISaveResult> DeleteMaskEntities(int companyId, int userId, List<int> maskIds)
        {
            var errResult = new ResultErrorFactory();
            foreach (var maskId in maskIds)
            {
                var (id, maskName) = await _fieldLevelRestrictionRepo.GetMaskEntityAsync(companyId, maskId);
                if (id == 0)
                {
                    return errResult.GetErrorResult(new[] { MaskEntityNotFound });
                }
            }
            return await _fieldLevelRestrictionRepo.DeleteMaskEntities(companyId, userId, maskIds);
        }

    }
}
