using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ParticipantAttribute
{
    public class ParticipantAttributeToUpdate : ParticipantAttributeBase
    {
        public decimal Id { get; set; }

        [Transaction]
        public virtual async Task<ISaveResult> UpdateAsync(IParticipantAttributeService service, int companyId, int userId)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return await service.UpdateParticipantAttributeAsync(this, companyId, userId);
            }
            var errorFactor = new ResultErrorFactory();
            return errorFactor.GetErrorResult(validationResult);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new ParticipantAttributeUpdateValidator();
            return validator.Validate(this);
        }
    }
}
