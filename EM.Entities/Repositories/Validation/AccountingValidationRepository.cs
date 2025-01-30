using EM.BusinessLogic.Interfaces.Validation;
using System;
using System.Linq;
using Datadog.Trace.Annotations;
using EM.DTO.Companies;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Text;

namespace EM.Entities.Repositories.Validation
{
    public class AccountingValidationRepository : SessionInfoRepository, IAccountingValidationRepository
    {
        private readonly IAccountingRepository _accountingRepository;

        public AccountingValidationRepository(IOracleContext dbContext, IAccountingRepository accountingRepository) : base(dbContext)
        {
            _accountingRepository = accountingRepository;
        }

        [Trace]
        public bool IsUniqueEVF(int companyId, string awardType, DateTime grantDate, DateTime asOfDate, string awardNumber, decimal evf, int planId, int grantPackageCodeId, DateTime? vestingDate, decimal? metricNumber, List<EquityHolderAttributeDTO> participantAttributes)
        {
            var expectedVestFactorIds = context.Database.SqlQuery<int>("select expectedvestfactorid from EMS_EXPECTED_VEST_FACTOR where companyid = :company and EXPECTEDVESTFACTOR = :evf and awardtype = :awardType and grantdate = :grantdate and ((:awardnumber is null and (awardnumber is null or awardnumber = 0)) or awardnumber = :awardnumber) and ((:stockplanid is null and (stockoptionplanid=0 or stockoptionplanid is null)) or stockoptionplanid = :stockplanid) and ((:grantpackagecodeid is null and (grantpackagecodeid=0 or grantpackagecodeid is null)) or grantpackagecodeid = :grantpackagecodeid) and asofdate = :asofdate and ((:vestingDate is null and cycle is null) or cycle = :vestingDate) and ((:metricNumber is null and (metric=0 or metric is null)) or metric = :metricNumber)", companyId, evf, awardType, grantDate, awardNumber, awardNumber, planId, planId, grantPackageCodeId, grantPackageCodeId, asOfDate, vestingDate, vestingDate, metricNumber, metricNumber).ToList();

            foreach (var evfId in expectedVestFactorIds)
            {
                var perfFactors = _accountingRepository.GetEvfPerformanceFactor(companyId, evfId);
                bool allMatch = true;
                if (perfFactors.ParticipantAttributes.Count == participantAttributes.Count)
                {
                    foreach (var pa in perfFactors.ParticipantAttributes)
                    {
                        var matchingPA = participantAttributes.FirstOrDefault(i => i.ParticipantAttributeId == pa.ParticipantAttributeId);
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
        public bool IsUniqueAnalyticsPerformanceFactor(int companyId, string awardType, DateTime grantDate, string awardNumber, decimal apf, int planId)
        {
            var count = 0;

            count = context.Database.SqlQuery<int>("select count(*) from EMS_ANALYTICS_PERFORMANCE_FACTOR where companyid = :company and ANALYTICSPERFORMANCEFACTOR = :apf and awardtype = :awardType and grantdate = :grantdate and ((:awardnumber is null and (awardnumber is null or awardnumber = 0)) or awardnumber = :awardnumber) and ((:stockplanid is null and (stockoptionplanid=0 or stockoptionplanid is null)) or stockoptionplanid = :stockplanid)", companyId, apf, awardType, grantDate, awardNumber, awardNumber, planId, planId).FirstOrDefault();

            return count == 0;
        }
    }
}
