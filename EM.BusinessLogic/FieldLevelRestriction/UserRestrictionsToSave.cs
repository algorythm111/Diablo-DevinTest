using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.FieldLevelRestriction.Validation;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ReportRestriction.Validation;
using EM.DTO.FieldLevelRestriction.Enums;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction
{
    public class UserRestrictionsToSave
    {
        public List<int> UserIds { get; set; }
        public List<RestrictionToSave> Restrictions { get; set; }

        [Transaction]
        public virtual async Task<ISaveResult> SaveAsync(IRestrictionService service, int userId)
        {
            var validationResult = Validate();
            if (validationResult.IsValid)
            {
                return await service.SaveUserRestrictionAsync(this, userId);
            }
            var errorFactor = new ResultErrorFactory();
            return errorFactor.GetErrorResult(validationResult);
        }

        [Trace]
        private ValidationResult Validate()
        {
            var validator = new UserRestrictionsToSaveValidator();
            return validator.Validate(this);
        }
    }

    public class RestrictionToSave
    {
        public RestrictionType Type { get; set; }
        public int? Id { get; set; }
    }
}
