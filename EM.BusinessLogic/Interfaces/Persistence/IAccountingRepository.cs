using EM.BusinessLogic.Accounting;
using EM.BusinessLogic.Accounting.LockDowns;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Accounting.PeriodsEndClose;
using EM.BusinessLogic.Accounting.RechargeDetails;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IAccountingRepository
    {
        List <ForfeiturePercentage> GetForfeiturePercetagesList(int companyId);
        ForfeiturePercentage GetForfeiturePercentage(int companyId, int forfeiturePercentageId);
        decimal CalculateStatisticalForfeitureExperiencePercentage(ForfeiturePercentage forfeiturePercentage,
            DateTime beginDate, int companyId);
        ISaveResult SaveForfeiturePercentage(ForfeiturePercentage forfeiturePercentage, bool createNew);
        ISaveResult DeleteForfeiturePercentage(int forfeiturePercentageId, int companyId);

        List<PricingTermExpectedLife> GetExpectedLivesList(int companyId);
        PricingTermExpectedLife GetExpectedLife(int companyId, int expectedLifeId);
        ISaveResult SavePricingTermExpectedLife(PricingTermExpectedLife expectedLife, int userId);
        ISaveResult DeletePricingTermExpectedLife(int expectedLifeId);

        List<DividendRate> GetDividendRates(int companyId);
        ISaveResult SaveDividendRate(DividendRate dividendRate, bool createNew);
        ISaveResult DeleteDividendRate(int securityId, DateTime asOfDate, string accountingStandard);

        List<VolatilityRate> GetVolatilityRatesList(int companyId);
        VolatilityRate GetVolatilityRate(int securityId, DateTime asOfDate);
        ISaveResult SaveVolatilityRate(VolatilityRate volatilityRate, bool createFlag);
        ISaveResult DeleteVolatilityRate(int volatilityRateId);
        ICalculationResult CalculateStatisticalVolatilityRate(StatisticalVolatilityRateCalculationValues values);


        List<PeerGroupVolatility> GetPeerGroupVolatilitiesList(int companyId);
        PeerGroupVolatility GetPeerGroupVolatility(int companyId, int peerGroupVolatilityId);
        List<PeerGroupProfile> GetPeerGroupProfile(int companyId);
        ISaveResult AddProfileTicker(string newTickerSymbol, string newXIExchangeId, int companyId, int userId);
        ISaveResult RemoveTicker(int companyId, int peerGroupTickerId);
        ISaveResult SavePeerGroupProfile(PeerGroupProfile peerGroupProfile, int userId);
        ISaveResult SavePeerGroupCalculation(PeerGroupVolatility peerGroupVolatility, int userId, int sessionId);
        ISaveResult DeletePeerGroupCalculation(int peerGroupVolCalcId, int companyId);
        List<PeerGroupTickerPrice> GetPeerGroupTickerPrices(int peerGroupVolatilityCalculationId);


        List<AnalyticsPerformanceFactor> GetAnalyticsPerformanceFactorsList(int companyId);
        AnalyticsPerformanceFactor GetAnalyticsPerformanceFactor(int companyId, int APFId);
        ISaveResult SaveAnalyticsPerformanceFactor(AnalyticsPerformanceFactor performanceFactor);
        ISaveResult DeleteAnalyticsPerformanceFactor(int performanceFactorId);


        List<EVFPerformanceFactor> GetEvfPerformanceFactorsList(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "GrantDate", bool sortDescending = false);
        EVFPerformanceFactor GetEvfPerformanceFactor(int companyId, int EVFId);
        ISaveResult SaveEVFPerformanceFactor(EVFPerformanceFactor performanceFactor, int userId = 0);
        ISaveResult DeleteEVFPerformanceFactor(int performanceFactorId);
        int GetEVFPerformanceFactorsListCount(int companyId, Dictionary<string, List<string>> filters = null);
        (decimal? min, decimal? max) GetMinMaxPerformanceFactors(string awardNumber, int companyId, DateTime grantDate, AwardType awardType, decimal? metricNumber, decimal? perfScheduleId);


        List<ExpectedPerformanceFactor> GetExpectedPerformanceFactorsList(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "GrantDate", bool sortDescending = false);
        ExpectedPerformanceFactor GetExpectedPerformanceFactor(int companyId, int performanceFactorId);
        ISaveResult SaveExpectedPerformanceFactor(ExpectedPerformanceFactor expectedPerformanceFactor, int userId = 0);
        ISaveResult DeleteExpectedPerformanceFactor(int expectedPerformanceFactorId);
        int GetEPFPerformanceFactorsListCount(int companyId, Dictionary<string, List<string>> filters = null);

        List<PerformanceFlag> GetExpectedPerformanceFlagsList(int companyId);
        PerformanceFlag GetExpectedPerformanceFlag(int companyId, int performanceFlagsId);
        ISaveResult SavePerformanceFlag(PerformanceFlag performanceFlag);
        ISaveResult DeletePerformanceFlag(int PerformanceFlagId);

        AccountingSetup GetAccountingSetupDetails(int companyId);
        ISaveResult SaveAccountingSetup(AccountingSetup accountingSetupDetails);


        List<FiscalPeriod> GetFiscalPeriods(int companyId);
        FiscalPeriod GetFiscalPeriod(int companyId, int fiscalPeriodId);
        ISaveResult SaveFiscalPeriod(FiscalPeriod fiscalPeriod, int companyId, bool createNew);
        ISaveResult DeleteFiscalPeriod(int fiscalPeriodId);

        List<TaxEntity> GetTaxEntities(int companyId);
        TaxEntity GetTaxEntity(int companyId, int taxEntityId);
        TaxEntity GetTaxEntityByCode(int companyId, string taxEntityCode);
        ISaveResult SaveTaxEntity(TaxEntity taxEntity, int companyId, bool createNew);
        ISaveResult DeleteTaxEntity(int taxEntityId);


        List<TaxEntityRate> GetTaxEntityRates(int taxEntity);
        ISaveResult CreateTaxEntityRate(TaxEntityRate taxEntityRate);
        ISaveResult SaveTaxEntityRate(TaxEntityRate taxEntityRate);
        ISaveResult DeleteTaxEntityRate(int taxEntityId, DateTime asOfDate);
        TaxRateDriverDTO GetTaxRateDriver(int companyId);
        ISaveResult SetTaxRateDriver(int attributeId, int companyId, int userId);

        AccountingOptions GetAccountingOptions(int companyId);

        Tuple<int, List<ExerciseMarketValue>> GetExerciseMarketValues(int companyId, int pageSize, int pageNum, Dictionary<string, List<string>> filters = null, string sortColumn = "EFFECTIVEDATE", bool sortDescending = true);
        Dictionary<string, string> GetEmvCountries(int companyId);
        List<LegalEntity> GetAllLegalEntities(int companyId);
        List<LegalEntity> GetEligibleLegalEntities(int companyId);
        ISaveResult SaveLegalEntity(LegalEntity entity);
        List<CountryRule> GetCountryRules(int companyId);
        Dictionary<string, string> GetTaxationRules();
        ISaveResult DeleteExerciseMarketValue(int emvId);
        ISaveResult SaveExerciseMarketValue(ExerciseMarketValue emv, int companyId);
        ISaveResult DeleteCountryRule(int allocId);
        ISaveResult SaveCountryRule(CountryRule rule, int companyId);
        List<PeriodEndClose> GetPeriodEndCloseList(int companyId, bool includeIsLive);
        PeriodEndClose GetPeriodEndCloseOrDefault(int id);
        bool HasNextPeriodEndClose(int id, bool? active);
        ISaveResult CreatePeriodEndClose(PeriodEndClose periodEndClose);
        ISaveResult UpdatePeriodEndClose(PeriodEndClose periodEndClose);
        ISaveResult RemovePeriodEndClose(PeriodEndClose periodEndClose);
        ISaveResult RemovePeriodEndCloseFromTransactionUsedTables(PeriodEndClose periodEndClose);
        List<PeriodEndClose> GetPrevPeriodEndCloseList(int fiscalPeriodId, int companyId);
        List<LockDown> GetLockDownList(int periodEndCloseId, int companyId);
        List<LockDown> GetLockDownList(int companyId);
        bool ExistsLockDownName(string name);
        ISaveResult CreateLockdown(LockDown lockdown);
        ISaveResult DeleteLockDown(int id);
        List<FiscalPeriod> GetNextFiscalPeriod(int periodEndCloseId, int companyId);
        int? GetParticipantAttributeId(int companyId);
    }
}
