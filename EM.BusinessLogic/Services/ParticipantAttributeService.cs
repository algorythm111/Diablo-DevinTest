using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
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
    public class ParticipantAttributeService : IParticipantAttributeService
    {
        private const string LimitReachedMessage = "Max 150 Participant Attributes definition limit reached.";
        private const string NameAlreadyExists = "Participant Attribute name already exists.";
        private const string ParticipantExistInMapping = "The Participant Attribute cannot be deleted as it contains participant data.";
        private const string InvalidParticipantAttributeDefinition = "Invalid participant attribute definition.";
        private const string ParticipantTrackToUntrack = "The Participant Attribute cannot be updated to untracked as it contains participant tracked data.";
        private const int LimitReached = 150;
        private const string ParticipantExistInMasking = "Participant Attribute is utilized in Security Admin Masking";
        private const string ParticipantExistInFiltering = "Participant Attribute is utilized in Security Admin Filtering";

        private readonly IParticipantAttributeRepository _participantAttributeRepo;
        private readonly IParticipantAttributeMappingRepository _participantAttributeMappingRepo;
        private readonly IFieldLevelRestrictionMaskingRepository _fieldLevelRestrictionMaskingRepository;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;

        public ParticipantAttributeService(IParticipantAttributeRepository participantAttributeRepo,
            IParticipantAttributeMappingRepository participantAttributeMappingRepo,
            IFieldLevelRestrictionMaskingRepository fieldLevelRestrictionMaskingRepository,
            IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository)
        {
            _participantAttributeRepo = participantAttributeRepo;
            _participantAttributeMappingRepo = participantAttributeMappingRepo;
            _fieldLevelRestrictionMaskingRepository = fieldLevelRestrictionMaskingRepository;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
        }

        /// <inheritdoc cref="IParticipantAttributeService.CreateParticipantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateParticipantAttributeAsync(ParticipantAttributeToCreate newParticipantAttribute, int companyId, int userId)
        {
            var allParticipants = await _participantAttributeRepo.GetAllParticipantAttributesAsync(companyId);

            //Validating if participant attribute limit reached.
            if (allParticipants.Count >= LimitReached)
                return ResultErrorFactory.GetErrorResult(LimitReachedMessage);

            //Validating if participant attribute name already exists.
            newParticipantAttribute.Name = newParticipantAttribute.Name.Trim();//Trimming name to maintain uniqueness.
            if (allParticipants.Any(s => s.Name.Equals(newParticipantAttribute.Name, StringComparison.OrdinalIgnoreCase)))
                return ResultErrorFactory.GetErrorResult(NameAlreadyExists);

            var displayOrder = allParticipants.Select(s => s.DisplayOrder).ToList();
            newParticipantAttribute.DisplayOrder = displayOrder.Any() ? displayOrder.Max() + 1 : 1;

            var result = await _participantAttributeRepo.CreateParticipantAttributeAsync(userId, companyId, newParticipantAttribute);

            return result;
        }

        [Transaction]
        public async Task<ISaveResult> UpdateParticipantAttributeAsync(ParticipantAttributeToUpdate newParticipantAttribute, int companyId, int userId)
        {
            var allParticipants = await _participantAttributeRepo.GetAllParticipantAttributesAsync(companyId);
            var defaultAsOfDate = false;
            var oldParticipantAttribute = allParticipants.FirstOrDefault(s => s.Id == newParticipantAttribute.Id);
            if (oldParticipantAttribute is null)
                return ResultErrorFactory.GetErrorResult(InvalidParticipantAttributeDefinition);

            var paMapping = await _participantAttributeMappingRepo.GetParticipantAttributeMappingByParticipantIdAsync(newParticipantAttribute.Id);
            switch (oldParticipantAttribute.IsTracked)
            {
                case true when !newParticipantAttribute.IsTracked && paMapping.Any(x => x.AsOfDate.HasValue):
                    return ResultErrorFactory.GetErrorResult(ParticipantTrackToUntrack);
                case false when newParticipantAttribute.IsTracked && !paMapping.Any(x => x.AsOfDate.HasValue):
                    defaultAsOfDate = true;
                    break;
            }

            if (oldParticipantAttribute.SecurityMatrixEnabled && !newParticipantAttribute.SecurityMatrixEnabled)
            {
                var errorMsg = new List<string>();
                var filteringRes = await _fieldLevelRestrictionFilterRepository.GetFilterValuesByParticipantAttributeId(newParticipantAttribute.Id);
                if (filteringRes.Any())
                {
                    var errMsg = ParticipantExistInFiltering + ": " + string.Join(", ", filteringRes.Take(2));
                    errMsg = filteringRes.Count > 2 ? errMsg + "..." : errMsg;
                    errorMsg.Add(errMsg);
                }

                var maskingRes = await _fieldLevelRestrictionMaskingRepository.GetMaskValuesByParticipantAttributeId(newParticipantAttribute.Id);
                if (maskingRes.Any())
                {
                    var errMsg = ParticipantExistInMasking + ": " + string.Join(", ", maskingRes.Take(2));
                    errMsg = maskingRes.Count > 2 ? errMsg + "..." : errMsg;
                    errorMsg.Add(errMsg);
                }
                if (errorMsg.Any())
                    return ResultErrorFactory.GetErrorResult(errorMsg.ToArray());

            }

            //Validating if participant attribute name already exists.
            newParticipantAttribute.Name = newParticipantAttribute.Name.Trim();//Trimming name to maintain uniqueness.
            if (allParticipants.Any(s => s.Id != newParticipantAttribute.Id && s.Name.Equals(newParticipantAttribute.Name, StringComparison.OrdinalIgnoreCase)))
                return ResultErrorFactory.GetErrorResult(NameAlreadyExists);

            var result = await _participantAttributeRepo.UpdateParticipantAttributeAsync(userId, companyId, newParticipantAttribute, defaultAsOfDate);

            return result;
        }

        [Transaction]
        public async Task<ISaveResult> UpdatePADisplayOrderAsync(IList<ParticipantAttributeDisplayOrderToUpdate> participantAttributeDisplayOrderToUpdate, int companyId, int userId)
        {
            var result = await _participantAttributeRepo.UpdatePADisplayOrderAsync(participantAttributeDisplayOrderToUpdate, companyId, userId);

            return result;

        }

        /// <inheritdoc cref="IParticipantAttributeService.GetParticipantAttributesAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeResult>> GetParticipantAttributesAsync(int companyId)
        {
            var attributes = await _participantAttributeRepo.GetAllParticipantAttributesAsync(companyId);
            return attributes;
        }

        /// <inheritdoc cref="IParticipantAttributeService.GetParticipantAttributeByIdAsync"/>
        [Transaction]
        public async Task<ParticipantAttributeResult> GetParticipantAttributeByIdAsync(decimal id)
        {
            var attribute = await _participantAttributeRepo.GetParticipantAttributeByIdAsync(id);
            return attribute;
        }

        [Transaction]
        public async Task<ISaveResult> DeleteParticipantAttributeAsync(decimal id)
        {
            var paMapping = await _participantAttributeMappingRepo.GetParticipantAttributeMappingByParticipantIdAsync(id);
            if (paMapping.Any())
                return ResultErrorFactory.GetErrorResult(ParticipantExistInMapping);

            var errorMsg = new List<string>();
            var maskingRes = await _fieldLevelRestrictionMaskingRepository.GetMaskValuesByParticipantAttributeId(id);
            if (maskingRes.Any())
            {
                var errMsg = ParticipantExistInMasking + ": " + string.Join(", ", maskingRes.Take(2));
                errMsg = maskingRes.Count > 2 ? errMsg + "..." : errMsg;
                errorMsg.Add(errMsg);
            }
            var filteringRes = await _fieldLevelRestrictionFilterRepository.GetFilterValuesByParticipantAttributeId(id);
            if (filteringRes.Any())
            {
                var errMsg = ParticipantExistInFiltering + ": " + string.Join(", ", filteringRes.Take(2));
                errMsg = filteringRes.Count > 2 ? errMsg + "..." : errMsg;
                errorMsg.Add(errMsg);
            }

            if (errorMsg.Any())
                return ResultErrorFactory.GetErrorResult(errorMsg.ToArray());

            var result = await _participantAttributeRepo.DeleteParticipantAttributeAsync(id);
            return result;
        }
    }
}
