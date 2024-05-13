using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using FluentValidation;
using FluentValidation.Results;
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
        private const string ParticipantTracktoUntrack = "The Participant Attribute cannot be updated to untracked as it contains participant tracked data.";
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
            try
            {
                var allParticipants = await _participantAttributeRepo.GetAllParticipantAttributesAsync(companyId);

                //Validating if participant attribute limit reached.
                if (allParticipants.Count >= LimitReached)
                    throw new ValidationException(LimitReachedMessage);

                //Validating if participant attribute name already exists.
                newParticipantAttribute.Name = newParticipantAttribute.Name.Trim();//Trimming name to maintain uniqueness.
                if (allParticipants.Any(s => s.Name.Equals(newParticipantAttribute.Name, StringComparison.OrdinalIgnoreCase)))
                    throw new ValidationException(NameAlreadyExists);

                var displayOrder = allParticipants.Select(s => s.DisplayOrder).ToList();
                newParticipantAttribute.DisplayOrder = displayOrder.Any() ? displayOrder.Max() + 1 : 1;

                var result = await _participantAttributeRepo.CreateParticipantAttributeAsync(userId, companyId, newParticipantAttribute);

                return result;
            }
            catch (ValidationException ex)
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new[] { ex.Message });
            }

        }

        [Transaction]
        public async Task<ISaveResult> UpdateParticipantAttributeAsync(ParticipantAttributeToUpdate newParticipantAttribute, int companyId, int userId)
        {
            try
            {
                var allParticipants = await _participantAttributeRepo.GetAllParticipantAttributesAsync(companyId);
                bool defaultAsOfDate = false;
                var errorMsg = new List<ValidationFailure>();
                var oldParticipantAttribute = allParticipants.FirstOrDefault(s => s.Id == newParticipantAttribute.Id);
                if (oldParticipantAttribute is null)
                {
                    throw new ValidationException(InvalidParticipantAttributeDefinition);
                }
                var paMapping = await _participantAttributeMappingRepo.GetParticipantAttributeMappingByParticipantIdAsync(newParticipantAttribute.Id);
                if (oldParticipantAttribute.IsTracked == "Y" && newParticipantAttribute.IsTracked == "N" && paMapping.Any(x => x.AsOfDate.HasValue))
                {
                    throw new ValidationException(ParticipantTracktoUntrack);
                }
                if (oldParticipantAttribute.IsTracked == "N" && newParticipantAttribute.IsTracked == "Y" && !paMapping.Any(x => x.AsOfDate.HasValue))
                {
                    defaultAsOfDate = true;
                }

                if (oldParticipantAttribute.SecurityMatrixEnabled == "Y" && newParticipantAttribute.SecurityMatrixEnabled == "N")
                {
                    var filteringRes = await _fieldLevelRestrictionFilterRepository.GetFilterValuesByParticipantAttributeId(newParticipantAttribute.Id);
                    if(filteringRes.Any())
                    {
                        var errMsg = ParticipantExistInFiltering + ": " + string.Join(", ", filteringRes.Take(2));
                        errMsg = filteringRes.Count > 2 ? errMsg + "..." : errMsg;
                        errorMsg.Add(new ValidationFailure("Filtering Error", errMsg));
                    }

                    var maskingRes = await _fieldLevelRestrictionMaskingRepository.GetMaskValuesByParticipantAttributeId(newParticipantAttribute.Id);
                    if (maskingRes.Any())
                    {
                        var errMsg = ParticipantExistInMasking + ": " + string.Join(", ", maskingRes.Take(2));
                        errMsg = maskingRes.Count > 2 ? errMsg + "..." : errMsg;
                        errorMsg.Add(new ValidationFailure("Masking Error", errMsg));
                    }
                    if (errorMsg.Any())
                    {
                        throw new ValidationException(errorMsg);
                    }

                }

                //Validating if participant attribute name already exists.
                newParticipantAttribute.Name = newParticipantAttribute.Name.Trim();//Trimming name to maintain uniqueness.
                if (allParticipants.Any(s => s.Id != newParticipantAttribute.Id && s.Name.Equals(newParticipantAttribute.Name, StringComparison.OrdinalIgnoreCase)))
                    throw new ValidationException(NameAlreadyExists);

                var result = await _participantAttributeRepo.UpdateParticipantAttributeAsync(userId, companyId, newParticipantAttribute, defaultAsOfDate);

                return result;
            }
            catch (ValidationException ex)
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new[] { ex.Message });
            }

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
            try
            {
                var paMapping = await _participantAttributeMappingRepo.GetParticipantAttributeMappingByParticipantIdAsync(id);
                var errorMsg = new List<ValidationFailure>();
                if (paMapping.Any())
                {
                    throw new ValidationException(ParticipantExistInMapping);
                }
                var maskingRes = await _fieldLevelRestrictionMaskingRepository.GetMaskValuesByParticipantAttributeId(id);
                if (maskingRes.Any())
                {
                    var errMsg = ParticipantExistInMasking + ": " + string.Join(", ", maskingRes.Take(2));
                    errMsg = maskingRes.Count > 2 ? errMsg + "..." : errMsg;
                    errorMsg.Add(new ValidationFailure("MaskingAlreadyExist",errMsg));
                }
                var filteringRes = await _fieldLevelRestrictionFilterRepository.GetFilterValuesByParticipantAttributeId(id);
                if (filteringRes.Any())
                {
                    var errMsg = ParticipantExistInFiltering + ": " + string.Join(", ", filteringRes.Take(2));
                    errMsg = filteringRes.Count > 2 ? errMsg + "..." : errMsg;
                    errorMsg.Add(new ValidationFailure("FilteringAlreadyExist", errMsg));
                }
                if(errorMsg.Count > 0)
                {
                    throw new ValidationException(errorMsg);
                }
                var result = await _participantAttributeRepo.DeleteParticipantAttributeAsync(id);
                return result;
            }
            catch (ValidationException vx)
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new[] { vx.Message });
            }
            catch (Exception ex)
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(new[] { ex.Message });
            }
        }
    }
}
