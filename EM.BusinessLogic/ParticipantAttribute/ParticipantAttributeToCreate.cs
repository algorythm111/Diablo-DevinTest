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

        public string Code { get; set; }
        public decimal DisplayOrder { get; set; }
        public string IsTracked { get; set; }

        [Transaction]
        public virtual async Task<ISaveResult> SaveAsync(IParticipantAttributeRepository repo, int companyId, int userId)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return await repo.CreateParticipantAttributeAsync(userId, companyId, this);
            }
            var errorFactor = new ResultErrorFactory();
            return errorFactor.GetErrorResult(validationResult);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new ParticipantAttributeCreateValidator();
            return validator.Validate(this);
        }
    }
}
