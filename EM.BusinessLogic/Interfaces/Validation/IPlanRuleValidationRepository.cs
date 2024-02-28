using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IPlanRuleValidationRepository
    {
        bool IsPriorityUnique(Guid ruleUId, int stockOptionPlanId, int priority);
    }
}
