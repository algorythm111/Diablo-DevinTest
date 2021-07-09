using System.Collections.Generic;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Awards
{
    public class VestingTemplate : BaseEntity
    {
        public string ScheduleName { get; set; }
        public string Description { get; set; }
        public bool IsDefault { get; set; }
        public bool IsAwardDepend { get; set; }
        public List<VestingTemplateSegment> VestingTemplateSegments { get; set; }
        public int NumberOfSegments => VestingTemplateSegments.Count;

        public VestingTemplate()
        {
            VestingTemplateSegments = new List<VestingTemplateSegment>();
        }

        [Transaction]
        public ISaveResult Save(IAwardRepository awardRepository, IAwardValidationRepository awardValidationRepository,
            int companyId, int userId, int roleId, int equityholderId, bool recalculate)
        {
            var result = Validate(awardValidationRepository, companyId);
            if (IsValid)
            {
                return awardRepository.SaveVestingTemplate(this, companyId, userId, roleId, recalculate);
            }

            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        [Transaction]
        public ValidationResult Validate(IAwardValidationRepository awardValidationRepository, int companyId)
        {
            var validator = new VestingTemplateValidator(awardValidationRepository, companyId);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
