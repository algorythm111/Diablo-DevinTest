using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes.Enums;
using EM.DTO.Companies;
using FluentValidation;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Companies.Validation
{
    public class CompanyRuleValidator :  AbstractValidator<CompanyRuleDTO>
    {
        public const string uniqueRule = "Please add unique name to Rule, this name is already in use";
        public CompanyRuleValidator(ICompanyRuleValidationRepository repo)
        {
            RuleFor(x => x.RuleId).NotEmpty().MaximumLength(10);
            RuleFor(x => x.CompanyId).NotEmpty();
            RuleFor(x => x).Must(x => IsNameUnique(repo, x.RuleId, x.CompanyId, x.RuleUID)).WithMessage(uniqueRule);
        }

        [Transaction]
        public bool IsNameUnique(ICompanyRuleValidationRepository repo, string name, int companyId, Guid ruleUId)
        {
            return !repo.IsDuplicateName(name, companyId, ruleUId);
        }
    }
}
