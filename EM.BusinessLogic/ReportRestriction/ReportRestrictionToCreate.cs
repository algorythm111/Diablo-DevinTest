using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute.Validation;
using EM.BusinessLogic.ReportRestriction.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ReportRestriction
{
    public class ReportRestrictionToCreate
    {
        public decimal RestrictionId { get; set; }
        public string RestrictionName { get; set; }
        public decimal CompanyId { get; set; }
        public string IsDeleted { get; set; }
        public decimal LastModUserId { get; set; }
        public DateTime LastModDateTime { get; set; }

        [Transaction]
        public virtual async Task<ISaveResult> CreateAsync(IReportRestrictionService service, int companyId, int userId)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return await service.CreateReportRestrictionAsync(this, companyId, userId);
            }
            var errorFactor = new ResultErrorFactory();
            return errorFactor.GetErrorResult(validationResult);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new ReportRestrictionCreateValidator();
            return validator.Validate(this);
        }
    }
}
