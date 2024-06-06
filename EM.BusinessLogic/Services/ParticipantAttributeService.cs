using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using FluentValidation;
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
        private const string ParticipantExistInRE = "Participant Attribute is utilized in RE Rule";
        private const int LimitReached = 150;

        private readonly IParticipantAttributeRepository _participantAttributeRepo;
        private readonly IParticipantAttributeMappingRepository _participantAttributeMappingRepo;
        private readonly ICompanyPlanRuleRepository _companyPlanRuleRepository;

        public ParticipantAttributeService(IParticipantAttributeRepository participantAttributeRepo,
                                           IParticipantAttributeMappingRepository participantAttributeMappingRepo,
                                           ICompanyPlanRuleRepository companyPlanRuleRepository)
        {
            _participantAttributeRepo = participantAttributeRepo;
            _participantAttributeMappingRepo = participantAttributeMappingRepo;
            _companyPlanRuleRepository = companyPlanRuleRepository;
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
            try
            {
                var paMapping = await _participantAttributeMappingRepo.GetParticipantAttributeMappingByParticipantIdAsync(id);
                if (paMapping.Any())
                {
                    throw new ValidationException(ParticipantExistInMapping);
                }

                var reRuleExist = await _companyPlanRuleRepository.GetRERuleByParticipantAttributeId(id);
                if (reRuleExist.Any())
                {
                    var errMsg = ParticipantExistInRE + ": " + string.Join(", ", reRuleExist.Take(2));
                    errMsg = reRuleExist.Count > 2 ? errMsg + "..." : errMsg;
                    throw new ValidationException(errMsg);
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

        /// <inheritdoc cref="IParticipantAttributeService.GetParticipantAttributeNamesAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeNameResult>> GetParticipantAttributeNamesAsync(decimal companyId)
        {
            var attributes = await _participantAttributeRepo.GetParticipantAttributeNamesAsync(companyId);
            return attributes;
        }


    }
}
