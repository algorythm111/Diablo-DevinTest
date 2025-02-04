using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.DTO.Companies;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IAccountingValidationRepository
    {
        bool IsUniqueEVF(EVFPerformanceFactor performanceFactor);

        bool IsUniqueAnalyticsPerformanceFactor(int companyId, string awardType, DateTime grantDate, string awardNumber, decimal apf, int planId);
    }
}
