using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.FieldLevelRestriction.Validation;
using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO.FieldLevelRestriction;
using EM.DTO.Logi;
using EM.Utilities.Extensions;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;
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
        private readonly ILogiAccountService _logiAccountService;
        private readonly ILogiReportService _logiReportService;
        private const string MaskEntityNotFound = "Could not find the mask entity to delete.";
        private const string EntityCanNotBeDeleted = "Entity cannot be deleted.";

        private const string DataCubeFolderMemberType = "D";
        private const decimal DatacubeFolderParentMemberId = 1164;

        public FieldLevelRestrictionMaskingService(IFieldLevelRestrictionMaskingRepository fieldLevelRestrictionRepo, IMaskEntitiesValidationRepository maskEntitiesValidationRepository,
                ILogiAccountService logiAccountService, ILogiReportService logiReportService)
        {
            _fieldLevelRestrictionRepo = fieldLevelRestrictionRepo;
            _maskEntitiesValidationRepository = maskEntitiesValidationRepository;
            _logiAccountService = logiAccountService;
            _logiReportService = logiReportService;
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
                return await _fieldLevelRestrictionRepo.UpdateEntity(maskEntitiesDTO, userId);
            }
            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        [Trace]
        public async Task<IList<MaskEntitiesDTO>> GetMaskEntitiesAsync(int companyId)
        {
            var entities = await _fieldLevelRestrictionRepo.GetAllMaskingEntitiesAsync(companyId);
            return entities;
        }

        [Trace]
        public async Task<IList<MaskMemberDTO>> GetMaskMembers(decimal maskId, int companyId, string logiSessionId)
        {

            // 1. Get default project details
            LogiProjectDataDto projectData = await _logiAccountService.GetDefaultProject();

            // 2. Get project detail
            var datacubes = await _logiReportService.GetDatacubeFoldersFromManagedDashboard(new LogiProjectDTO(projectData.Id), logiSessionId);
            
            var maskedMembersFromRepo = await _fieldLevelRestrictionRepo.GetMaskMembers(maskId, companyId);
            var maskedMembers = maskedMembersFromRepo.ToList();

            datacubes.Result?.ForEach(datacube =>
            {
                datacube.Folders?.ForEach(folder =>
                {
                    var g = new MaskMemberDTO
                    {
                        //MemberId = folder.Id,
                        DisplayName = folder.Name,
                        MemberType = DataCubeFolderMemberType,
                        ParentMemberId = DatacubeFolderParentMemberId,
                        //IsSelected = grp.Selected,
                        //IsChildrenSelectable = grp.ShowIndividualFields == "Y",
                        //RestrictionDefined = grp.RestrictionDefined,
                        //RestrictionValue = grp.RestrictioValue
                    };
                    maskedMembers.Add(g);
                });
            });

            return maskedMembers;
        }

        [Trace]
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
