using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Persistence;

namespace EM.Tests.DataGeneration
{
    public class ESPPGenerator
    {
        private readonly IESPPOfferingPeriodsRepository _repo;
        public ESPPGenerator(IESPPOfferingPeriodsRepository repo)
        {
            _repo = repo;
        }

        public ESPPOfferingPeriod CreateOfferingPeriodObject()
        {
            var period = new ESPPOfferingPeriod();
            period.Plan = new ESPPSimplePlan() { Id = 34823 };
            period.BeginDate = new DateTime(2018, 1, 1);
            period.EndDate = new DateTime(2019, 12, 31);
            period.OfferingPeriodNumber = "Test123";
            period.OfferingPeriodDuration = 24;
            period.PurchasePeriodDuration = 6;
            period.UseCertentForEligibility = false;

            return period;
        }

        public ESPPEnrollmentPeriod CreateEnrollmentPeriodObject()
        {
            var period = new ESPPEnrollmentPeriod();
            period.BeginDate = new DateTime(2017, 1, 1);
            period.EndDate = new DateTime(2017, 1, 31);
            period.Prefix = "TEST";
            period.EnrollmentNumber = 12;
            period.Description = "UNIT TEST";
            period.CloseDayCutOffTime = "11:30p";
            return period;
        }

        public ESPPEnrollmentPeriod StageEnrollmentPeriodInDb(int companyId, int offeringPeriodId)
        {
            var period = CreateEnrollmentPeriodObject();
            var result = _repo.SaveEnrollmentPeriod(companyId, offeringPeriodId, period);
            return _repo.GetEnrollmentPeriods(companyId, offeringPeriodId).First(x => x.Id == result.CreatedIds[0]);
        }

        public void CleanupEnrollmentPeriod(int companyId, int offeringPeriodId, ESPPEnrollmentPeriod enrollmentPeriod)
        {
            _repo.DeleteEnrollmentPeriod(companyId, offeringPeriodId, enrollmentPeriod.Id);
        }

        public ESPPEnrollment CreateEnrollment(EquityHolder equityHolder, int planId, int offeringPeriodId, int enrollmentPeriodId, ESPPElection election)
        {
            
            var enrollment = new ESPPEnrollment();
            enrollment.Equityholder = equityHolder;
            enrollment.AsOfDate = DateTime.Now;
            enrollment.PlanId = planId;
            enrollment.OfferingPeriodId = offeringPeriodId;
            enrollment.EnrollmentPeriodId = enrollmentPeriodId;
            enrollment.PayrollElections.Add(election);
            return enrollment;
        }

        public ESPPElection CreateElection(int enrollmentId)
        {
            var election = new ESPPElection();
            election.ElectionAmount = 100;
            election.ElectionContributionMethod = ElectionContributionMethod.Dollar;
            election.ElectionDate = new DateTime(2017, 10, 28);
            election.ElectionTypes.Add(EnrollmentElectionType.PayrollChange);
            election.EnrollmentId = enrollmentId;
            return election;
        }

        public ESPPEligibility CreateEligibilityObject(EquityHolder equityHolder, ESPPEnrollmentPeriod enrollmentPeriod, int companyId)
        {
            var eligibility = new ESPPEligibility();
            //eligibility.EquityHolder = equityHolder;
            eligibility.EnrollmentPeriod = enrollmentPeriod;
            eligibility.ContributionGroup = 1;
            eligibility.EligibilityDate = new DateTime(2017, 1, 1);
            return eligibility;
        }

        public ESPPEligibility StageEligibilityInDb(EquityHolder equityHolder, ESPPEnrollmentPeriod enrollmentPeriod, int companyId, int userId)
        {
            var eligbility = CreateEligibilityObject(equityHolder, enrollmentPeriod, companyId);
            var result = _repo.AddEligibility(companyId, userId, eligbility);
            return _repo.GetEligibilityDetails(companyId, result.CreatedIds[0]);
        }

        public ESPPContribution CreateESPPContribution(int purchasePeriodId, int equityholderId)
        {
            var contribution = new ESPPContribution();
            contribution.Amount = 100;
            contribution.PurchasePeriodId = purchasePeriodId;
            contribution.ContributionDate = new DateTime(2017, 11, 7);
            contribution.EquityHolder.Id = equityholderId;
            contribution.EsppContributionType = ESPPContributionType.LumpSum;
            return contribution;
        }
    }
}

