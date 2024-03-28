using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.ParticipantAttribute.Validation;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.FieldLevelRestriction.Validation
{
    internal class FieldLevelRestrictionCreateValidator : AbstractValidator<FieldLevelRestrictionToCreate>
    {
        public FieldLevelRestrictionCreateValidator()
        {
           
        }
    }
}
