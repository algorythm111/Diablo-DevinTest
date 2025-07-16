using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.FieldLevelRestriction.Validation;
using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Users;
using EM.DTO.FieldLevelRestriction;
using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Common;
using EM.LogiServices.Report.Interfaces;
using EM.Utilities;
using EM.Utilities.Extensions;
using FluentValidation;
using System;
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
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly ILogiUserRepository _logiUserRepository;
        private readonly ILogiApiReportService _logiApiReportService;
        private const string MaskEntityNotFound = "Could not find the mask entity to delete.";
        private const string RestrictionDefined = "r";

        public FieldLevelRestrictionMaskingService(IFieldLevelRestrictionMaskingRepository fieldLevelRestrictionRepo, IMaskEntitiesValidationRepository maskEntitiesValidationRepository,
                ILogiAccountService logiAccountService, ILogiReportService logiReportService, ILogiUserRepository logiUserRepository, ILogiApiReportService logiApiReportService, ILogiAPICallHelper logiAPICallHelper)
        {
            _fieldLevelRestrictionRepo = fieldLevelRestrictionRepo;
            _maskEntitiesValidationRepository = maskEntitiesValidationRepository;
            _logiAccountService = logiAccountService;
            _logiReportService = logiReportService;
            _logiUserRepository = logiUserRepository;
            _logiApiReportService = logiApiReportService;
            _logiAPICallHelper = logiAPICallHelper;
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
        public async Task<ISaveResult> UpdateEntity(MaskEntitiesDTO maskEntitiesDTO, int userID)
        {
            MaskEntitiesValidator validator = new MaskEntitiesValidator(_maskEntitiesValidationRepository);
            FluentValidation.Results.ValidationResult result = validator.Validate(maskEntitiesDTO);
            if (result.IsValid)
            {
                return await _fieldLevelRestrictionRepo.UpdateEntity(maskEntitiesDTO, userID);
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
        public async Task<IList<MaskMemberDTO>> GetMaskMembers(decimal maskId, int companyId)
        {

            // 1. Get default project details
            LogiProjectDataDto projectData = await _logiAccountService.GetDefaultProject();

            var adminToken = await _logiAPICallHelper.GetAdminLoginToken();

            // 2. Get project detail
            var datacubes = await _logiReportService.GetDatacubeFoldersFromManaged(new LogiProjectDTO(projectData.Id), adminToken);

            var maskedMembersFromRepo = await _fieldLevelRestrictionRepo.GetMaskMembers(maskId, companyId);
            var maskedMembers = maskedMembersFromRepo.ToList();

            datacubes.Result?.ForEach(datacube =>
            {
                datacube.Folders?.ForEach(folder =>
                {
                    var logiGuid = folder.Id.ToString("D");
                    var dbMember = maskedMembers.FirstOrDefault(m => m.LogiGuid == logiGuid);
                    if (dbMember != null)
                    {
                        dbMember.DisplayName = folder.Name;
                    }
                    else
                    {
                        var maskedMember = new MaskMemberDTO
                        {
                            LogiGuid = logiGuid,
                            DisplayName = folder.Name,
                            MemberType = ConstantProvider.DatacubeFolderMemberType,
                            ParentMemberId = ConstantProvider.DatacubeFolderParentMemberId,
                            RestrictionDefined = RestrictionDefined,
                        };
                        maskedMembers.Add(maskedMember);
                    }
                });
            });

            return maskedMembers.OrderBy(mm => mm.DisplayName).ToList();
        }

        [Trace]
        private async Task ApplyMaskingOnLogiForAllUsersAsync(IList<decimal> userIds, IList<MaskMemberDTO> datacubeMasking, Guid privilegeId)
        {

            var logiIds = await _logiUserRepository.GetLogiAccountIdAsync(userIds);
            foreach (var logiId in logiIds)
            {
                await ApplyMaskingOnLogiForUserWiseAsync(logiId, datacubeMasking, privilegeId);
            }
        }

        [Trace]
        private async Task ApplyMaskingOnLogiForUserWiseAsync(Guid logiDatacubeId, IList<MaskMemberDTO> datacubeMasking, Guid privilegeId)
        {
            foreach (var maskingItem in datacubeMasking)
            {
                var PrivilegeAssignments = new List<LogiPrivilegeAssignmentDataDto>();
                PrivilegeAssignments.Add(new LogiPrivilegeAssignmentDataDto()
                {
                    Assignee = new LogiGetMemberInfoDto
                    {
                        Id = logiDatacubeId,
                    },
                    AssignmentKind = maskingItem.IsSelected ? LogiPrivilegeAssignmentKind.Deny : LogiPrivilegeAssignmentKind.Grant,
                    AssigneeKind = LogiPrivilegeAssigneeKind.Account,
                    PrivilegeId = privilegeId,
                });
                // 4. update previlege for the user
                var privilegeOptions = new LogiSetPrivilegesOptionsDto()
                {
                    PrivilegeAssignments = PrivilegeAssignments,
                    PrivilegeInheritanceBehavior = LogiPrivilegeInheritanceBehavior.Inherit,
                    PrivilegePropagationBehavior = LogiPrivilegePropagationBehavior.None
                };
                await _logiApiReportService.AssignRolePrivileges(privilegeOptions, maskingItem.LogiGuid);
            }
        }

        [Trace]
        private async Task ApplyMaskingOnLogiAsync(SaveMaskingDTO masking, int companyId)
        {
            var datacubeMasking = masking?.MaskMembers.Where(member => member.MemberType == ConstantProvider.DatacubeFolderMemberType).ToList();
            if (datacubeMasking != null && datacubeMasking.Any())
            {
                // 1. get all user associated with maskid
                var userIds = await _fieldLevelRestrictionRepo.GetUserIdsForMaskId(masking.MaskId, companyId);
                var decimalUserIds = userIds.Select(id => (decimal)id).ToList();
                await UpdateLogiUserReadPrivilegeAsync(decimalUserIds, datacubeMasking);
            }
        }

        /// <inheritdoc cref="IFieldLevelRestrictionMaskingService.UpdateLogiUserReadPrivilegeAsync(IList{decimal}, IList{MaskMemberDTO})"/>
        [Trace]
        public async Task UpdateLogiUserReadPrivilegeAsync(IList<decimal> userIds, IList<MaskMemberDTO> datacubeMasking)
        {
            if (userIds.Count > 0)
            {
                var privileges = await _logiApiReportService.GetPrivileges();
                var readPrivilege = privileges.Result.FirstOrDefault(p => p.DisplayName == "Read");
                if (readPrivilege != null)
                {
                    await ApplyMaskingOnLogiForAllUsersAsync(userIds, datacubeMasking, readPrivilege.Id);
                }
            }
        }

        [Trace]
        public async Task<ISaveResult> SaveMasking(SaveMaskingDTO masking, int loggedInUserId, int companyId)
        {
            await ApplyMaskingOnLogiAsync(masking, companyId);
            return await _fieldLevelRestrictionRepo.SaveMasking(masking, loggedInUserId);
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
