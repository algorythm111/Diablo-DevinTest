using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeToCreate : ParticipantAttributeBase
    {
        private const string ParticipantAttributeExists = "Participant attribute is already exists.";
        private const string ParticipantAttributeLimitReached = "Only 150 participant attributes can be defined.";

        public string Code { get; set; }
        public decimal DisplayOrder { get; set; }

        [Transaction]
        public virtual async Task<ISaveResult> SaveAsync(IParticipantAttributeRepository repo, int companyId, int userId)
        {
            var validationResult = await Validate(repo, companyId);
            if (validationResult.IsValid)
            {
                return await repo.CreateParticipantAttributeAsync(userId, companyId, this);
            }
            var errorFactor = new ResultErrorFactory();
            return errorFactor.GetErrorResult(validationResult);
        }

        [Trace]
        private async Task<ValidationResult> Validate(IParticipantAttributeRepository repo, int companyId)
        {
            var validator = new ParticipantAttributeCreateValidator();
            var boValidated = await validator.ValidateAsync(this);
            if (!boValidated.IsValid) return boValidated;

            //Validating if already participant attribute is created.
            var participantAttribute = await repo.GetParticipantAttributeByCodeAsync(companyId, Code);
            if (participantAttribute != null)
            {
                boValidated.Errors.Add(new ValidationFailure(nameof(Code), ParticipantAttributeExists));
            }

            //Validating if participant attribute limit reached.
            var participantAttributeCount = await repo.GetParticipantAttributeCountAsync(companyId);
            if (participantAttributeCount == 150)
            {
                boValidated.Errors.Add(new ValidationFailure(nameof(Name), ParticipantAttributeLimitReached));
            }
            return boValidated;
        }
    }
}
