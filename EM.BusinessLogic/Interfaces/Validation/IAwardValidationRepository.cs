using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IAwardValidationRepository
    {
        bool IsDuplicateScheduleName(string name, int companyId);
        bool HasMarketPrice(int planId, DateTime marketDate);
        bool IsPublicCompany(int companyId);
        int VerifyScheduleEndDates(AwardType awardType, PerformanceAwardType performanceAwardType, int performanceScheduleId, int vestingTemplateId);
        void LoadEquityHolder(int equityHolderId, int companyId, DateTime grantDate);
        bool IsEmployee();
        bool ValidateHireDate(DateTime grantDate);
        bool ValidateTermDate(DateTime grantDate);
        bool Validate422dISO(int grantId);
        int ValidateNewVestingSchedule(int awardId, DateTime asOf);
        bool IsDuplicateVestingTemplateName(int id, string scheduleName, int companyId);
        decimal GetReserveShares(int planId, DateTime grantDate);
        bool IsDuplicateGrantNumber(BaseAward award);
        bool ValidateIfOriginalGrantCancelled(int awardId, string awardType);
        bool ValidateNewOptionExpirationDate(DateTime newExpirationDate, DateTime grantDate);
        ISaveResult Validate422ISOForNewISO(int companyId, int userId, IStockOption model);
        bool ValidateEnablePiu(int planId);
        bool IsCompanyCurrency(int companyId, string isoCurrencySymbol);
        bool IsMulticurrencyEnabled(int companyId);
        bool HasSecurityCurrency(int companyId, int planId);
        List<PerformanceCycleSegment> GetOriginalPerformanceCycles(int awardId, AwardType awardType);
        IsFeatureEnabledResult IsFeatureEnabled(FeatureCode featureCode, decimal companyId);
        bool IsChildGrant(int awardId, decimal companyId);
        TransferData GetTransferDataOfChild(int awardId, decimal companyId);
    }
}
