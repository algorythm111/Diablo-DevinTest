using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.EquityHolderAttribute;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Defining the contract for working with participant attribute business operation.
    /// </summary>
    public class EquityHolderAttributeService : IEquityHolderAttributeService
    {
        private const string ParticipantExistInMapping = "The Participant Attribute cannot be deleted as it contains participant data.";
        private const string InvalidEquityHolderAttributeDefinition = "Invalid participant attribute definition.";
        private const string EquityHolderExistInMasking = "Participant Attribute is utilized in Security Admin Masking";
        private const string EquityHolderExistInFiltering = "Participant Attribute is utilized in Security Admin Filtering";


        private readonly IEquityHolderAttributeRepository _equityHolderAttributeRepo;
        private readonly IEquityHolderAttributeMappingRepository _equityHolderAttributeMappingRepo;
        private readonly IFieldLevelRestrictionMaskingRepository _fieldLevelRestrictionMaskingRepository;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;

        public EquityHolderAttributeService(IEquityHolderAttributeRepository equityHolderAttributeRepo,
        IEquityHolderAttributeMappingRepository equityHolderAttributeMappingRepo,
        IFieldLevelRestrictionMaskingRepository fieldLevelRestrictionMaskingRepository,
        IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository)
        {
            _equityHolderAttributeRepo = equityHolderAttributeRepo;
            _equityHolderAttributeMappingRepo = equityHolderAttributeMappingRepo;
            _fieldLevelRestrictionMaskingRepository = fieldLevelRestrictionMaskingRepository;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
        }

        /// <inheritdoc cref="IEquityHolderAttributeService.CreateEquityHolderAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateEquityHolderAttributeAsync(EquityHolderAttributeToCreate newEquityHolderAttribute, int companyId, int userId)
        {
            var result = await _equityHolderAttributeRepo.CreateEquityHolderAttributeAsync(userId, companyId, newEquityHolderAttribute);
            return result;
        }

        [Transaction]
        public async Task<ISaveResult> UpdateEquityHolderAttributeAsync(EquityHolderAttributeToUpdate newEquityHolderAttribute, int companyId, int userId)
        {
            var allParticipants = await _equityHolderAttributeRepo.GetAllEquityHolderAttributesAsync(companyId);
            var oldParticipantAttribute = allParticipants.FirstOrDefault(s => s.Id == newEquityHolderAttribute.Id);

            if (oldParticipantAttribute is null)
                return ResultErrorFactory.GetErrorResult(InvalidEquityHolderAttributeDefinition);

            if (oldParticipantAttribute.SecurityMatrixEnabled && !newEquityHolderAttribute.SecurityMatrixEnabled)
            {
                var errorMsg = new List<string>();
                var filteringRes = await _fieldLevelRestrictionFilterRepository.GetFilterValuesByParticipantAttributeId(newEquityHolderAttribute.Id);
                if (filteringRes.Any())
                {
                    var errMsg = EquityHolderExistInFiltering + ": " + string.Join(", ", filteringRes.Take(2));
                    errMsg = filteringRes.Count > 2 ? errMsg + "..." : errMsg;
                    errorMsg.Add(errMsg);
                }

                var maskingRes = await _fieldLevelRestrictionMaskingRepository.GetMaskValuesByParticipantAttributeId(newEquityHolderAttribute.Id);
                if (maskingRes.Any())
                {
                    var errMsg = EquityHolderExistInMasking + ": " + string.Join(", ", maskingRes.Take(2));
                    errMsg = maskingRes.Count > 2 ? errMsg + "..." : errMsg;
                    errorMsg.Add(errMsg);
                }
                if (errorMsg.Any())
                    return ResultErrorFactory.GetErrorResult(errorMsg.ToArray());
            }

            var result = await _equityHolderAttributeRepo.UpdateEquityHolderAttributeAsync(userId, companyId, newEquityHolderAttribute);
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeService.UpdateEquityHolderAttributeDisplayOrderAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdateEquityHolderAttributeDisplayOrderAsync(IList<EquityHolderAttributeDisplayOrderToUpdate> equityHolderAttributeDisplayOrderToUpdate, int companyId, int userId)
        {
            var result = await _equityHolderAttributeRepo.UpdateEquityHolderAttributeDisplayOrderAsync(equityHolderAttributeDisplayOrderToUpdate, companyId, userId);
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeService.GetEquityHolderAttributesAsync"/>
        [Transaction]
        public async Task<IList<EquityHolderAttributeResult>> GetEquityHolderAttributesAsync(int companyId)
        {
            var attributes = await _equityHolderAttributeRepo.GetAllEquityHolderAttributesAsync(companyId);
            return attributes;
        }

        /// <inheritdoc cref="IEquityHolderAttributeService.GetEquityHolderAttributeByIdAsync"/>
        [Transaction]
        public async Task<EquityHolderAttributeResult> GetEquityHolderAttributeByIdAsync(decimal id, int companyId)
        {
            var attribute = await _equityHolderAttributeRepo.GetEquityHolderAttributeByIdAsync(id, companyId);
            return attribute;
        }

        [Transaction]
        public async Task<ISaveResult> DeleteEquityHolderAttributeAsync(decimal id, int companyId)
        {
            var paMapping = await _equityHolderAttributeMappingRepo.GetEquityHolderAttributeMappingByParticipantIdAsync(id, companyId);
            if (paMapping.Any())
                return ResultErrorFactory.GetErrorResult(ParticipantExistInMapping);

            var errorMsg = new List<string>();
            var maskingRes = await _fieldLevelRestrictionMaskingRepository.GetMaskValuesByParticipantAttributeId(id);
            if (maskingRes.Any())
            {
                var errMsg = EquityHolderExistInFiltering + ": " + string.Join(", ", maskingRes.Take(2));
                errMsg = maskingRes.Count > 2 ? errMsg + "..." : errMsg;
                errorMsg.Add(errMsg);
            }
            var filteringRes = await _fieldLevelRestrictionFilterRepository.GetFilterValuesByParticipantAttributeId(id);
            if (filteringRes.Any())
            {
                var errMsg = EquityHolderExistInMasking + ": " + string.Join(", ", filteringRes.Take(2));
                errMsg = filteringRes.Count > 2 ? errMsg + "..." : errMsg;
                errorMsg.Add(errMsg);
            }

            if (errorMsg.Any())
                return ResultErrorFactory.GetErrorResult(errorMsg.ToArray());

            var result = await _equityHolderAttributeRepo.DeleteEquityHolderAttributeAsync(id, companyId);
            return result;
        }

        [Transaction]
        public async Task<IList<EquityHolderAttributeNameResult>> GetParticipantAttributeNamesAsync(decimal companyId)
        {
            var attributes = await _equityHolderAttributeRepo.GetParticipantAttributeNamesAsync(companyId);
            return attributes;
        }
    }
}
