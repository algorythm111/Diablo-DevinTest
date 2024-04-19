using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ReportRestriction.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;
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
        public string RestrictionId { get; set; }
        public string RestrictionName { get; set; }
        public IList<ReportRestrictionCategory> Categories { get; set; }

        [Transaction]
        public virtual async Task<ISaveResult> UpdateAsync(IReportRestrictionService service, int companyId, int userId)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return await service.UpdateReportRestrictionAsync(this, companyId, userId);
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
