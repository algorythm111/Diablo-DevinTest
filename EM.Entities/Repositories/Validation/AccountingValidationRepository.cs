using EM.BusinessLogic.Interfaces.Validation;
using System;
using System.Linq;
using Datadog.Trace.Annotations;
using EM.DTO.Companies;
using System.Collections.Generic;

namespace EM.Entities.Repositories.Validation
{
    public class AccountingValidationRepository : SessionInfoRepository, IAccountingValidationRepository
    {
        public AccountingValidationRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        [Trace]
        public bool IsUniqueEVF(int companyId, string awardType, DateTime grantDate, DateTime asOfDate, string awardNumber, decimal evf, int planId, int grantPackageCodeId, DateTime? vestingDate, decimal? metricNumber, List<EquityHolderAttributeDTO> participantAttributes)
        {
            var count = 0;
            
           // if (awardNumber == null)
           //     count = context.Database.SqlQuery<int>("select count(*) from EMS_EXPECTED_VEST_FACTOR where companyid = :company and EXPECTEDVESTFACTOR = :evf and awardtype = :awardType and grantdate = :grantdate and awardnumber is null", companyId, evf, awardType, grantDate).FirstOrDefault();

           // else

            //modify this
                count = context.Database.SqlQuery<int>("select count(*) from EMS_EXPECTED_VEST_FACTOR where companyid = :company and EXPECTEDVESTFACTOR = :evf and awardtype = :awardType and grantdate = :grantdate and ((:awardnumber is null and (awardnumber is null or awardnumber = 0)) or awardnumber = :awardnumber) and ((:stockplanid is null and (stockoptionplanid=0 or stockoptionplanid is null)) or stockoptionplanid = :stockplanid) and ((:grantpackagecodeid is null and (grantpackagecodeid=0 or grantpackagecodeid is null)) or grantpackagecodeid = :grantpackagecodeid) and asofdate = :asofdate", companyId, evf, awardType, grantDate, awardNumber, awardNumber, planId, planId, grantPackageCodeId, grantPackageCodeId, asOfDate).FirstOrDefault();

            return count == 0;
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
