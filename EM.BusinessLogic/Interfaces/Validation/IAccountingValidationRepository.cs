using System;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IAccountingValidationRepository
    {
        bool IsUniqueEVF(int companyId, string awardType, DateTime grantDate, DateTime asOfDate, string awardNumber, decimal evf, int planId, int grantPackageCodeId);

        bool IsUniqueAnalyticsPerformanceFactor(int companyId, string awardType, DateTime grantDate, string awardNumber, decimal apf, int planId);
    }
}
