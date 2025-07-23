using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IESPPValidationRepository
    {
        bool IsValidOfferingPeriodBeginDate(DateTime beginDate, int planId);
        bool IsOfferingPeriodUniqueUnderPlan(int planId, string offeringPeriodNumber, int offeringPeriodId);
        bool IsEnrollmentNumberUnique(int? enrollmentPeriodId, decimal enrollmentNumber, int companyId);
        bool IsCloseDateValid(int offeringPeriodId, DateTime endDate, int? purchasePeriodId);
        bool IsPlanNumberUnique(int planNumber, int companyId, int planId);
        bool IsVolatilityRateUnique(int securityId, DateTime volatilityDate, int planId, int opId, int ppId);
        bool IsNotDuplicateEnrollment(int equityholderId, int offeringPeriodId, DateTime enrollmentDate);
        bool IsNoActiveEnrollment(int equityholderId, int offeringPeriodId);
        bool IsNotOverSingleContributionLimit(int offeringPeriodId, decimal ElectionAmount);
        bool IsPayrollDataUnique(int equityholderId, DateTime asOfDate);
        bool IsForfeitureExpPercentUnique(DateTime asofdate, int companyId, int experiencegroupId, int ppmonths);
        bool IsContributionDateWithinPurchasePeriod(DateTime contributionDate, int purchasePeriodId);
        bool IsContributiongreaterthanSingleContributionLimit(decimal contributionAmount, int purchasePeriodId);
        bool HasContributionBeenUsedToPurchase(int purchasePeriodId, int equityHolderId);
        bool IsDispositionNumberUnique(string dispNumber, int eqhId, int dispId);
        bool IsUnqiueForEligibilityForNew(string equitHolderCode, decimal? enrollmentNumber, int companyId);
        bool IsUnqiueForEligibilityForUpdate(string equitHolderCode, decimal? enrollmentNumber, int companyId, int eligibilityId);
        bool IsElectiongreaterthanOPorPlanSetting(decimal? Election, ElectionContributionMethod electiontype, int? enrollmentPeriodId);
        bool IsValidElectionDate(int offeringPeriodId, int? enrollmentPeriodId, DateTime electionDate);
        bool IsPurchaseonLastDateOfOP(int offeringPeriodId, DateTime electionDate);
        bool IsAuthenticationFieldValid(int authenticationFieldNumber, int companyId, string val);
        bool isAnotherActiveEnrollmentPeriodPresent(int offeringPeriodId, DateTime enrollmentPeriodOpenDate, DateTime enrollmentPeriodCloseDate, int? enrollmentPeriodId);
        bool IsMultiCurrencyEnabled(int companyId);
        bool IsValidPlanCurrency(string planCurrency, int companyId);
        IsFeatureEnabledResult IsFeatureEnabled(FeatureCode featureCode, decimal companyId);
    }
}
