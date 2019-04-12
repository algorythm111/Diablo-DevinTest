using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Taxes;
using EM.Tests.UI.TestBase;
using System;

namespace EM.Tests.UI.Factory
{
    public static class AccountingFactory
    {
        public static FiscalPeriod CreateFiscalPeriod(int companyId, DateTime startDate, DateTime endDate, FiscalPeriodFrequency fiscalPeriodFrequency, string code = null)
        {
            code = code ?? StaticRandom.GetString().Substring(0, 8);

            return new FiscalPeriod
            {
                StartDate = startDate,
                EndDate = endDate,
                FiscalPeriodCode = code,
                FiscalPeriodFrequency = fiscalPeriodFrequency,
                CompanyId = companyId
            };
        }

        public static TaxEntity CreateTaxEntity(string code = null, string description = null, bool corporateDefault = false)
        {
            code = code ?? StaticRandom.GetString().Substring(0, 8);
            description = description ?? StaticRandom.GetString();

            return new TaxEntity()
            {
                TaxEntityCode = code,
                TaxEntityDescription = description,
                CorporateDefault = corporateDefault,
            };
        }

        public static PeerGroupVolatility CreatePeerGroupVolatility(int companyId)
        {
            return new PeerGroupVolatility()
            {
                CompanyId = companyId,
                DurationYears = 4,
                CalculationEndDate = DateTime.Today,
                Frequency = VolatilityCalculationFrequency.Daily,
            };
        }

        public static ForfeiturePercentage CreateForfeiturePercentage(int CompanyId, string ExperienceGroup, DateTime AsOfDate, decimal VestingPeriod, AwardType AwardType, decimal ForfeitureExperiencePercentage)
        {
            return new ForfeiturePercentage()
            {
                CompanyId = CompanyId,
                ExperienceGroup = ExperienceGroup,
                AsOfDate = AsOfDate,
                VestingPeriod = VestingPeriod,
                AwardType = AwardType,
                ForfeitureExperiencePercentage = ForfeitureExperiencePercentage,
            };
        }

        public static EVFPerformanceFactor CreateEvfPerformanceFactor(int companyId, AwardType awardType, DateTime grantDate, DateTime asOfDate, decimal expectedVestFactor)
        {
            return new EVFPerformanceFactor()
            {
                AsOfDate = asOfDate,
                AwardType = awardType,
                ExpectedVestFactor = expectedVestFactor,
                GrantDate = grantDate,
                CompanyId = companyId,
            };
        }
    }
}
