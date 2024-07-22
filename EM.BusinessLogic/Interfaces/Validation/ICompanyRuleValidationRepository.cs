using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface ICompanyRuleValidationRepository
    {
        bool IsDuplicateName(string name, int companyId, Guid ruleUId);
    }
}
