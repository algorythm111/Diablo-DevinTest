using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.DTO.Companies;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IAccountingValidationRepository
    {
        bool IsUniqueEVF(EVFPerformanceFactor performanceFactor);
        bool IsUniqueAnalyticsPerformanceFactor(AnalyticsPerformanceFactor performanceFactor);
        bool IsPerformanceHybridModelEnabled(int companyId);
        (decimal? min, decimal? max) GetMinMaxPerformanceFactors(object performanceFactor);
    }
}
