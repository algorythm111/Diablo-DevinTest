using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.GrantAttribute.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System.Threading.Tasks;

namespace EM.BusinessLogic.GrantAttribute
{
    public class GrantAttributeToCreate : GrantAttributeBase
    {
        public decimal DisplayOrder { get; set; }

        [Transaction]
        public virtual async Task<ISaveResult> SaveAsync(IGrantAttributeService service, int companyId, int userId)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return await service.CreateGrantAttributeAsync(this, companyId, userId);
            }
            var errorFactor = new ResultErrorFactory();
            return errorFactor.GetErrorResult(validationResult);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new GrantAttributeCreateValidator();
            return validator.Validate(this);
        }
    }
}
