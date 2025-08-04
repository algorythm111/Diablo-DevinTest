using EM.BusinessLogic.Interfaces.Validation;
using System;
using System.Linq;
using Datadog.Trace.Annotations;
using EM.DTO.Companies;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Text;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Features.Enums;

namespace EM.Entities.Repositories.Validation
{
    public class AccountingValidationRepository : SessionInfoRepository, IAccountingValidationRepository
    {
        private readonly IAccountingRepository _accountingRepository;
        private readonly IFeatureRepository _featureRepository;

        public AccountingValidationRepository(IOracleContext dbContext, IAccountingRepository accountingRepository, IFeatureRepository featureRepository) : base(dbContext)
        {
            _accountingRepository = accountingRepository;
            _featureRepository = featureRepository;
        }

        [Trace]
        public bool IsUniqueEVF(EVFPerformanceFactor performanceFactor)
        {
            var expectedVestFactorIds = context.Database.SqlQuery<int>("select expectedvestfactorid from EMS_EXPECTED_VEST_FACTOR where companyid = :company and EXPECTEDVESTFACTOR = :evf and awardtype = :awardType and grantdate = :grantdate and ((:awardnumber is null and (awardnumber is null or awardnumber = 0)) or awardnumber = :awardnumber) and ((:stockplanid is null and (stockoptionplanid=0 or stockoptionplanid is null)) or stockoptionplanid = :stockplanid) and ((:grantpackagecodeid is null and (grantpackagecodeid=0 or grantpackagecodeid is null)) or grantpackagecodeid = :grantpackagecodeid) and asofdate = :asofdate and ((:vestingDate is null and vestdate is null) or vestDate = :vestingDate) and ((:cycle is null and (perfScheduleId=0 or perfScheduleId is null)) or perfScheduleId = :cycle) and ((:metricId is null and (metric=0 or metric is null)) or metric = :metricId)", performanceFactor.CompanyId, performanceFactor.ExpectedVestFactor, performanceFactor.AwardType.ToString(), performanceFactor.GrantDate, performanceFactor.AwardNumber, performanceFactor.AwardNumber, performanceFactor.Plan, performanceFactor.Plan, performanceFactor.GrantPackageCodeId, performanceFactor.GrantPackageCodeId, performanceFactor.AsOfDate, performanceFactor.VestingDate, performanceFactor.VestingDate, performanceFactor.PerfCycle, performanceFactor.PerfCycle, performanceFactor.MetricId, performanceFactor.MetricId).ToList();
            expectedVestFactorIds = expectedVestFactorIds.Where(x => x != performanceFactor.Id).ToList();

            foreach (var evfId in expectedVestFactorIds)
            {
                var perfFactors = _accountingRepository.GetEvfPerformanceFactor(performanceFactor.CompanyId, evfId);
                bool allMatch = true;
                if (perfFactors.ParticipantAttributes.Count == performanceFactor.ParticipantAttributes.Count)
                {
                    foreach (var pa in perfFactors.ParticipantAttributes)
                    {
                        var matchingPA = performanceFactor.ParticipantAttributes.FirstOrDefault(i => i.ParticipantAttributeId == pa.ParticipantAttributeId);
                        if (matchingPA == null)
                        {
                            allMatch = false;
                            break;
                        }

                        bool valuesMatch = pa.ParticipantAttributeValues.Count == matchingPA.ParticipantAttributeValues.Count && pa.ParticipantAttributeValues.OrderBy(v => v).SequenceEqual(matchingPA.ParticipantAttributeValues.OrderBy(v => v));
                        if (!valuesMatch)
                        {
                            allMatch = false;
                        }
                    }
                }
                else
                {
                    allMatch = false;
                }
                if (allMatch)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Checks if the Performance Hybrid Model feature is enabled for the specified company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public bool IsPerformanceHybridModelEnabled(int companyId)
        {
            var feature = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId);
            return feature != null && feature.Enabled;
        }

        [Trace]
        public bool IsUniqueAnalyticsPerformanceFactor(AnalyticsPerformanceFactor performanceFactor)
        {
            var analyticsPerformanceFactorIds = context.Database.SqlQuery<int>("select analyticsperformancefactorid from EMS_ANALYTICS_PERFORMANCE_FACTOR where companyid = :company and ANALYTICSPERFORMANCEFACTOR = :apf and awardtype = :awardType and grantdate = :grantdate and ((:awardnumber is null and (awardnumber is null or awardnumber = 0)) or awardnumber = :awardnumber) and ((:stockplanid is null and (stockoptionplanid=0 or stockoptionplanid is null)) or stockoptionplanid = :stockplanid) and ((:vestingDate is null and cycle is null) or cycle = :vestingDate) and ((:metricNumber is null and (metric=0 or metric is null)) or metric = :metricNumber)", performanceFactor.CompanyId, performanceFactor.AnalyticsPerfFactor, performanceFactor.AwardType.ToString(), performanceFactor.GrantDate, performanceFactor.AwardNumber, performanceFactor.AwardNumber, performanceFactor.Plan, performanceFactor.Plan, performanceFactor.VestingDate, performanceFactor.VestingDate, performanceFactor.MetricNumber, performanceFactor.MetricNumber).ToList();
            analyticsPerformanceFactorIds = analyticsPerformanceFactorIds.Where(x => x != performanceFactor.Id).ToList();

            foreach (var apfId in analyticsPerformanceFactorIds)
            {
                var perfFactors = _accountingRepository.GetAnalyticsPerformanceFactor(performanceFactor.CompanyId, apfId);
                bool allMatch = true;
                if (perfFactors.ParticipantAttributes.Count == performanceFactor.ParticipantAttributes.Count)
                {
                    foreach (var pa in perfFactors.ParticipantAttributes)
                    {
                        var matchingPA = performanceFactor.ParticipantAttributes.FirstOrDefault(i => i.ParticipantAttributeId == pa.ParticipantAttributeId);
                        if (matchingPA == null)
                        {
                            allMatch = false;
                            break;
                        }

                        bool valuesMatch = pa.ParticipantAttributeValues.Count == matchingPA.ParticipantAttributeValues.Count && pa.ParticipantAttributeValues.OrderBy(v => v).SequenceEqual(matchingPA.ParticipantAttributeValues.OrderBy(v => v));
                        if (!valuesMatch)
                        {
                            allMatch = false;
                        }
                    }
                }
                else
                {
                    allMatch = false;
                }
                if (allMatch)
                {
                    return false;
                }
            }

            return true;
        }

        [Trace]
        public (decimal? min, decimal? max) GetMinMaxPerformanceFactors(object performanceFactor)
        {
            switch (performanceFactor)
            {
                case EVFPerformanceFactor evf:
                    return _accountingRepository.GetMinMaxPerformanceFactors(
                        evf.AwardNumber, evf.CompanyId, evf.GrantDate,
                        evf.AwardType, evf.MetricId, evf.PerfCycle);

                case ExpectedPerformanceFactor epf:
                    return _accountingRepository.GetMinMaxPerformanceFactors(
                        epf.AwardNumber, epf.CompanyId, epf.GrantDate,
                        epf.AwardType, epf.MetricId, epf.PerfCycle);

                default:
                    throw new ArgumentException($"Unsupported type: {performanceFactor?.GetType()}");
            }
        }
    }
}
