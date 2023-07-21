using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IStockIncentivePlanValidationRepository
    {
        bool IsDuplicateGrantNumber(string grantNumber, int planId);
    }
}
