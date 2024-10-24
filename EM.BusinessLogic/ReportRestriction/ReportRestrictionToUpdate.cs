using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ReportRestriction.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.EnterpriseServices.Internal;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ReportRestriction
{
    public class ReportRestrictionToUpdate
    {
        public string RestrictionName { get; set; }
        public decimal RestrictionId { get; set; }

        [Trace]
        public virtual async Task<ISaveResult> UpdateNameAsync(IReportRestrictionService service, int userId, int companyId)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return await service.UpdateReportRestrictionNameAsync(this, userId, companyId);
            }
            var errorFactor = new ResultErrorFactory();
            return errorFactor.GetErrorResult(validationResult);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new ReportRestrictionUpdateValidator();
            return validator.Validate(this);
        }
    }
}
