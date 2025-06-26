using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.FieldLevelRestriction.Validation;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ReportRestriction.Validation;
using EM.DTO.FieldLevelRestriction.Enums;
using FluentValidation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;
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

        [Trace]
        public virtual async Task<ISaveResult> SaveAsync(IRestrictionService service, int userId, int companyId)
        {
            return await service.SaveUserRestrictionAsync(this, userId, companyId);
        }
    }

    public class RestrictionToSave
    {
        public RestrictionType Type { get; set; }
        public int? Id { get; set; }
    }
}
