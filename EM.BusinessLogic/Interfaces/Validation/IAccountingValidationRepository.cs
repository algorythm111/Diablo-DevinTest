using EM.DTO.Companies;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IAccountingValidationRepository
    {
        bool IsUniqueEVF(int companyId, string awardType, DateTime grantDate, DateTime asOfDate, string awardNumber, decimal evf, int planId, int grantPackageCodeId, DateTime? vestingDate, decimal? metricNumber, List<EquityHolderAttributeDTO> participantAttributes);

        bool IsUniqueAnalyticsPerformanceFactor(int companyId, string awardType, DateTime grantDate, string awardNumber, decimal apf, int planId);
    }
}
