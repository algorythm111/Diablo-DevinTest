using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.FieldLevelRestriction;
using EM.DTO.FieldLevelRestriction.Enums;
using EM.Utilities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    public class RestrictionService : IRestrictionService
    {
        private readonly IRestrictionRepository _restrictionRepository;
        private readonly IFieldLevelRestrictionMaskingService _fieldLevelRestrictionMaskingService;
        public RestrictionService(IRestrictionRepository restrictionRepository, IFieldLevelRestrictionMaskingService fieldLevelRestrictionMaskingService)
        {
            this._restrictionRepository = restrictionRepository;
            _fieldLevelRestrictionMaskingService = fieldLevelRestrictionMaskingService;
        }

        public async Task<IList<UserRestrictionsToGet>> GetUserRestrictionsAsync(int companyId)
        {
            return await _restrictionRepository.GetUsers(companyId);
        }
        public async Task<ISaveResult> SaveUserRestrictionAsync(UserRestrictionsToSave request, int userId, int companyId)
        {
            await UpdateLogiUserReadPrivilegeAsync(request, companyId);
            return await _restrictionRepository.SaveRestrictions(request, userId);
        }

        private async Task UpdateLogiUserReadPrivilegeAsync(UserRestrictionsToSave request, int companyId)
        {
            var decimalUserIds = request.UserIds.Select(id => (decimal)id).ToList();

            await RemoveMaskingForLogiFoldersAsync(decimalUserIds, companyId);

            var maskingRequest = request.Restrictions.Where(res => res.Type == RestrictionType.ParticipantFieldMasking).ToList();
            foreach (var masking in maskingRequest)
            {
                if (masking.Id != null) // Apply masking 
                {
                    var dataCubeFolderIds = await _restrictionRepository.GetDatacubeFolderIdsForMaskIdAsync(masking.Id.Value, companyId);

                    IList<MaskMemberDTO> datacubeMasking = new List<MaskMemberDTO>();
                    MaskMemberDTO maskMember;
                    foreach (var dataCubeFolderId in dataCubeFolderIds)
                    {
                        maskMember = new MaskMemberDTO()
                        {
                            IsSelected = true,
                            LogiGuid = dataCubeFolderId.ToString("D"),
                            MemberType = ConstantProvider.DatacubeFolderMemberType,
                        };
                        datacubeMasking.Add(maskMember);
                    }

                    await _fieldLevelRestrictionMaskingService.UpdateLogiUserReadPrivilegeAsync(decimalUserIds, datacubeMasking);
                }
            }
        }

        private async Task RemoveMaskingForLogiFoldersAsync(IList<decimal> decimalUserIds, int companyId)
        {
            var userWiseDatacubeFolders = await _restrictionRepository.GetDatacubeFolderIdsByUserIdAsync(decimalUserIds, companyId);
            foreach (var userData in userWiseDatacubeFolders)
            {
                var dataCubeFolderIds = userData.Value;

                IList<MaskMemberDTO> datacubeMasking = new List<MaskMemberDTO>();
                MaskMemberDTO maskMember;
                foreach (var dataCubeFolderId in dataCubeFolderIds)
                {
                    maskMember = new MaskMemberDTO()
                    {
                        IsSelected = false,
                        LogiGuid = dataCubeFolderId.ToString("D"),
                        MemberType = ConstantProvider.DatacubeFolderMemberType,
                    };
                    datacubeMasking.Add(maskMember);
                }
                var userId = new List<decimal> { userData.Key };
                await _fieldLevelRestrictionMaskingService.UpdateLogiUserReadPrivilegeAsync(userId, datacubeMasking);
            }
        }
    }
}