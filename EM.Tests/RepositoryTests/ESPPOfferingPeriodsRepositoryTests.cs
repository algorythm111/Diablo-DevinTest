using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities;
using EM.Entities.Equityholders;
using EM.Entities.ESPP;
using EM.Entities.Repositories;
using EM.Entities.Results;
using EM.Tests.DataGeneration;
using NSubstitute;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class ESPPOfferingPeriodsRepositoryTests : BaseTest
    {
        private const int _companyId = 153774;
        private const int _userId = -2;
        private const int _offeringPeriodId = 40868;
        private readonly IOracleContext _dbContextMock;
        private readonly IEquityHolderRepository _equityHolderRepositoryMock;
        private readonly IAwardRepository _awardRepositoryMock;
        private readonly IESPPPlansRepository _eSPPPlansRepositoryMock;
        private readonly ICompanyRepository _companyRepositoryMock;
        private readonly IFeatureRepository _featureRepositoryMock;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepositoryMock;
        public ESPPOfferingPeriodsRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _equityHolderRepositoryMock = Substitute.For<IEquityHolderRepository>();
            _awardRepositoryMock = Substitute.For<IAwardRepository>();
            _eSPPPlansRepositoryMock = Substitute.For<IESPPPlansRepository>();
            _companyRepositoryMock = Substitute.For<ICompanyRepository>();
            _featureRepositoryMock = Substitute.For<IFeatureRepository>();
            _fieldLevelRestrictionFilterRepositoryMock = Substitute.For<IFieldLevelRestrictionFilterRepository>();
          }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPOfferingPeriodsTest()
        {
            var offeringPeriods = EsppOfferingPeriodsRepository.GetEsppOfferingPeriodsList(_companyId);
            Assert.True(offeringPeriods.Count != 0);
            Assert.Contains(offeringPeriods, x => x.Plan.PlanName == "ESPP Test Plan");
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppOfferingPeriodDetailsTest()
        {
            var beginDate = new DateTime(2017, 1, 1);
            var endDate = new DateTime(2017, 12, 31);
            var offeringPeriod = EsppOfferingPeriodsRepository.GetEsppOfferingPeriod(_companyId, _offeringPeriodId); 
            Assert.True(offeringPeriod.Plan.PlanName == "ESPP Test Plan");
            Assert.True(offeringPeriod.OfferingPeriodDuration == 12);
            Assert.False(offeringPeriod.UseCertentForEligibility);
            Assert.True(offeringPeriod.FairMarketValueAtGrant == 2.628M);
            Assert.True(offeringPeriod.BeginDate == beginDate);
            Assert.True(offeringPeriod.EndDate == endDate);
            Assert.True(offeringPeriod.PurchasePeriodDuration == 6);
            Assert.True(offeringPeriod.PurchasesAndContributions.DiscountRate == 15M);
            Assert.True(offeringPeriod.PurchasesAndContributions.PurchaseTotalCashLimit == 10000000M);
            Assert.True(offeringPeriod.PurchasesAndContributions.OfferingShareLimit == 100000M);
            Assert.True(offeringPeriod.PurchasesAndContributions.PurchaseShareLimit == 1000000M);
            Assert.True(offeringPeriod.RollForwardEnrollments == "Y");
            Assert.True(offeringPeriod.PurchasesAndContributions.TerminationContributionTreatment == TerminationContributionTreatment.Refund);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppPurchasePeriodsTest()
        {
            var beginDate = new DateTime(2017, 1, 1);
            var endDate = new DateTime(2017, 6, 30);
            var purchaseDate = new DateTime(2017, 6, 30);
            var purchasePeriods = EsppOfferingPeriodsRepository.GetPurchasePeriods(_companyId, _offeringPeriodId);
            Assert.True(purchasePeriods.Count != 0);
            Assert.Contains(purchasePeriods, x => x.PurchasePeriodNum == 1);
            Assert.Contains(purchasePeriods, x => x.PurchasePeriodNum == 2);
            Assert.Contains(purchasePeriods, x => x.BeginDate == beginDate);
            Assert.Contains(purchasePeriods, x => x.PurchaseDate == purchaseDate);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SavePurchasePeriodTest()
        {
            var period =
                EsppOfferingPeriodsRepository.GetPurchasePeriods(_companyId, _offeringPeriodId)
                    .First(x => x.Id == 40546);
            period.EndDate = new DateTime(2017, 6, 29); // original is 6/30/2017
            period.FairMarketValueAtGrant = 2.5M;
            period.PurchaseDate = new DateTime(2017, 7, 1); //original is 6/30/2017
            try
            {
                var result = EsppOfferingPeriodsRepository.SavePurchasePeriod(_companyId, _offeringPeriodId, period);
                Assert.True(result.Successful);
                var savedPeriod = EsppOfferingPeriodsRepository.GetPurchasePeriods(_companyId, _offeringPeriodId)
                        .First(x => x.Id == 40546);
                Assert.True(savedPeriod.EndDate == new DateTime(2017, 6, 29));
                Assert.True(savedPeriod.FairMarketValueAtGrant == 2.5m);
                Assert.True(savedPeriod.PurchaseDate == new DateTime(2017, 7, 1));
            }
            finally
            {
                period.EndDate = new DateTime(2017, 6, 30);
                period.FairMarketValueAtGrant = 2.628m;
                period.PurchaseDate = new DateTime(2017, 6, 30);
                EsppOfferingPeriodsRepository.SavePurchasePeriod(_companyId, _offeringPeriodId, period);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppEnrollmentPeriodsTest()
        {
            var beginDate = new DateTime(2016, 12, 1);
            var endDate = new DateTime(2016, 12, 31);
            var enrollmentPeriods = EsppOfferingPeriodsRepository.GetEnrollmentPeriods(_companyId, _offeringPeriodId);
            Assert.True(enrollmentPeriods.Count != 0);
            Assert.Contains(enrollmentPeriods, x => x.Description == "Initial Enrollment");
            Assert.Contains(enrollmentPeriods, x => x.Prefix == "T");
            Assert.Contains(enrollmentPeriods, x => x.BeginDate == beginDate);
            Assert.Contains(enrollmentPeriods, x => x.EndDate == endDate);
            Assert.Contains(enrollmentPeriods, x => x.EnrollmentNumber == 1);
            Assert.Contains(enrollmentPeriods, x => x.PurchasePeriodId == 40547);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateEnrollmentPeriodTest()
        {
            var generator = new ESPPGenerator(EsppOfferingPeriodsRepository);
            var period = generator.CreateEnrollmentPeriodObject();
            ISaveResult result = null;
            try
            {
                result = EsppOfferingPeriodsRepository.SaveEnrollmentPeriod(_companyId, _offeringPeriodId, period);
                Assert.True(result.Successful);
                var savedPeriod = EsppOfferingPeriodsRepository.GetEnrollmentPeriods(_companyId, _offeringPeriodId).FirstOrDefault(x => x.Id == result.CreatedIds[0]);
                Assert.True(savedPeriod != null);
                Assert.True(savedPeriod.BeginDate == period.BeginDate);
                Assert.True(savedPeriod.EndDate == period.EndDate);
                Assert.True(savedPeriod.EnrollmentNumber == period.EnrollmentNumber);
                Assert.True(savedPeriod.Description == period.Description);
                Assert.True(savedPeriod.CloseDayCutOffTime == period.CloseDayCutOffTime);
                Assert.True(savedPeriod.Prefix == period.Prefix);
            }
            finally
            {
                if (result != null)
                {
                    EsppOfferingPeriodsRepository.DeleteEnrollmentPeriod(_companyId, _offeringPeriodId,
                        result.CreatedIds[0]);
                }
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateEnrollmentPeriodTest()
        {
            var period =
                EsppOfferingPeriodsRepository.GetEnrollmentPeriods(_companyId, _offeringPeriodId).First();
            period.Description = "Updated";
            period.Prefix = "1234";
            period.EnrollmentNumber = 23;
            period.BeginDate = period.BeginDate.AddDays(7);
            period.EndDate = period.EndDate.AddDays(7);
            period.CloseDayCutOffTime = "02:30P";
            try
            {
                var result = EsppOfferingPeriodsRepository.SaveEnrollmentPeriod(_companyId, _offeringPeriodId, period);
                Assert.True(result.Successful);
                var savedPeriod =
                    EsppOfferingPeriodsRepository.GetEnrollmentPeriods(_companyId, _offeringPeriodId)
                        .First(x => x.Id == period.Id);
                Assert.True(savedPeriod.BeginDate == period.BeginDate);
                Assert.True(savedPeriod.EndDate == period.EndDate);
                Assert.True(savedPeriod.Prefix == period.Prefix);
                Assert.True(savedPeriod.Description == period.Description);
                Assert.True(savedPeriod.EnrollmentNumber == period.EnrollmentNumber);
            }
            finally
            {
                period.Description = "Current Enrollment";
                period.Prefix = "T";
                period.EnrollmentNumber = 2;
                period.BeginDate = new DateTime(2017, 10, 1);
                period.EndDate = new DateTime(2017, 10, 31);
                period.CloseDayCutOffTime = "00:00a";
                EsppOfferingPeriodsRepository.SaveEnrollmentPeriod(_companyId, _offeringPeriodId, period);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteEnrollmentPeriodTest()
        {

            var generator = new ESPPGenerator(EsppOfferingPeriodsRepository);
            var period = generator.CreateEnrollmentPeriodObject();
            var result = EsppOfferingPeriodsRepository.SaveEnrollmentPeriod(_companyId, _offeringPeriodId, period);
            var deleteResult = EsppOfferingPeriodsRepository.DeleteEnrollmentPeriod(_companyId, _offeringPeriodId, result.CreatedIds[0]);
            Assert.True(deleteResult.Successful);
            var deletedOfferingPeriod = EsppOfferingPeriodsRepository.GetEnrollmentPeriods(_companyId, _offeringPeriodId).FirstOrDefault(x => x.Id ==
                result.CreatedIds[0]);
            Assert.True(deletedOfferingPeriod == null);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteEnrollmentPeriodWithEnrollmentsTest()
        {
            var generator = new ESPPGenerator(EsppOfferingPeriodsRepository);
            var enrollmentPeriod = generator.CreateEnrollmentPeriodObject();
            var enrollmentCreateResult = EsppOfferingPeriodsRepository.SaveEnrollmentPeriod(_companyId,
                _offeringPeriodId, enrollmentPeriod);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateEsppOfferingPeriodTest()
        {
            ISaveResult result = new SaveResult();
            var generator = new ESPPGenerator(EsppOfferingPeriodsRepository);
            var offeringPeriod = generator.CreateOfferingPeriodObject();
            offeringPeriod.PurchasesAndContributions.TerminationContributionTreatment = TerminationContributionTreatment.Purchase;
            try
            {
                result = EsppOfferingPeriodsRepository.SaveOfferingPeriod(_companyId, offeringPeriod);
                Assert.True(result.Successful);
                var newOfferingPeriod = EsppOfferingPeriodsRepository.GetEsppOfferingPeriod(_companyId,
                    result.CreatedIds[0]);
                Assert.True(newOfferingPeriod != null);
                Assert.True(result.CreatedIds[0] == newOfferingPeriod.Id);
                Assert.True(newOfferingPeriod.BeginDate == offeringPeriod.BeginDate);
                Assert.True(newOfferingPeriod.EndDate == offeringPeriod.EndDate);
                Assert.True(
                    newOfferingPeriod.PurchasesAndContributions.DiscountRate ==
                        offeringPeriod.PurchasesAndContributions.DiscountRate);
            }
            finally
            {
                    EsppOfferingPeriodsRepository.DeleteOfferingPeriod(_companyId, result.CreatedIds[0]);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateEsppOfferingPeriodPassTest()
        {
            var offeringPeriod = EsppOfferingPeriodsRepository.GetEsppOfferingPeriod(_companyId, _offeringPeriodId);
            offeringPeriod.UseCertentForEligibility = true;
            offeringPeriod.OfferingPeriodNumber = "FOOBAR";
            offeringPeriod.PurchasesAndContributions.DiscountRate = 12.4m;
            offeringPeriod.PurchasesAndContributions.AggregateShareLimit = 12345;
            try
            {
                var result = EsppOfferingPeriodsRepository.SaveOfferingPeriod(_companyId, offeringPeriod);
                Assert.True(result.Successful);
                var savedOfferingPeriod = EsppOfferingPeriodsRepository.GetEsppOfferingPeriod(_companyId,
                    _offeringPeriodId);
                Assert.True(savedOfferingPeriod.UseCertentForEligibility);
                Assert.True(savedOfferingPeriod.OfferingPeriodNumber == "FOOBAR");
                Assert.True(savedOfferingPeriod.PurchasesAndContributions.DiscountRate == 12.4m);
                Assert.True(savedOfferingPeriod.PurchasesAndContributions.AggregateShareLimit == 12345);
            }
            finally
            {
                offeringPeriod.UseCertentForEligibility = false;
                offeringPeriod.OfferingPeriodNumber = "1";
                offeringPeriod.PurchasesAndContributions.DiscountRate = 15m;
                offeringPeriod.PurchasesAndContributions.AggregateShareLimit = 100000;
                EsppOfferingPeriodsRepository.SaveOfferingPeriod(_companyId, offeringPeriod);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void NonExistentOfferingPeriodUpdateTest()
        {
            var offeringPeriod = EsppOfferingPeriodsRepository.GetEsppOfferingPeriod(_companyId, _offeringPeriodId);
            offeringPeriod.Id = 123;
            var result = EsppOfferingPeriodsRepository.SaveOfferingPeriod(_companyId, offeringPeriod);
            Assert.True(!result.Successful);
            Assert.True(result.Errors.Count > 0);
        }


        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteOfferingPeriodTest()
        {
            var generator = new ESPPGenerator(EsppOfferingPeriodsRepository);
            var period = generator.CreateOfferingPeriodObject();
            var result = EsppOfferingPeriodsRepository.SaveOfferingPeriod(_companyId, period);
            var deleteResult = EsppOfferingPeriodsRepository.DeleteOfferingPeriod(_companyId, result.CreatedIds[0]);
            Assert.True(deleteResult.Successful);
            var deletedOfferingPeriod = EsppOfferingPeriodsRepository.GetEsppOfferingPeriod(_companyId,
                result.CreatedIds[0]);
            Assert.True(deletedOfferingPeriod == null);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppEnrollmentsTest()
        {
            var asOfDate = new DateTime(2017, 1, 1);
            var enrollments = EsppOfferingPeriodsRepository.GetOfferingPeriodEnrollments(_companyId, _offeringPeriodId, null);
            Assert.True(enrollments.Count != 0);
            Assert.Contains(enrollments, x => x.AsOfDate == asOfDate);
            Assert.Contains(enrollments, x => x.Equityholder.EquityHolderCode == "epicsaucefoofoo");
            Assert.Contains(enrollments, x => x.OfferingPeriodId == _offeringPeriodId);
            Assert.Contains(enrollments, x => x.WithdrawDate == null);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetOfferingPeriodEnrollmentHistoryTest()
        {
            const string enrollmentCurrency = "USD";
            MockOfferingPeriodEnrollmentHistory(enrollmentCurrency);
            var offeringPeriodsRepository = CreateSubjectUnderTest();
            var enrollmentElections = offeringPeriodsRepository.GetOfferingPeriodEnrollmentHistory(_companyId, _offeringPeriodId, 1, 1, 0);
            Assert.True(enrollmentElections.Count != 0);
            Assert.Contains(enrollmentElections, x => x.EnrollmentCurrency == enrollmentCurrency);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetESPPEligibilityTest()
        {
            var eligibilities = EsppOfferingPeriodsRepository.GetOfferingPeriodEligibilities(_companyId, _offeringPeriodId);
            Assert.True(eligibilities.Count > 1);
            Assert.Contains(eligibilities, x => x.EligibilityStatus == ESPPEligibilityStatus.EligibleToEnroll);
            //Assert.True(eligibilities.Any(x => x.EquityHolder.FirstName == "Epic"));
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateEligibilityTest()
        {
            var generator = new ESPPGenerator(EsppOfferingPeriodsRepository);
            var eqhGenerator = new EquityHolderGenerator(EquityHolderRepository);
            var enrollmentPeriod = generator.StageEnrollmentPeriodInDb(_companyId, _offeringPeriodId);
            var equityholder = eqhGenerator.GenerateEquityHolder(_companyId);
            var eligbility = generator.CreateEligibilityObject(equityholder, enrollmentPeriod, _companyId);
            try
            {
                var result = EsppOfferingPeriodsRepository.AddEligibility(_companyId, _userId, eligbility);
                Assert.True(result.Successful);
                var createdEligbility = EsppOfferingPeriodsRepository.GetEligibilityDetails(_companyId, result.CreatedIds[0]);
                Assert.True(createdEligbility.ContributionGroup == 1);
                Assert.True(createdEligbility.EnrollmentPeriod.Id == enrollmentPeriod.Id);
                //Assert.True(createdEligbility.EquityHolder.Id == equityholder.Id);
                Assert.True(createdEligbility.EligibilityDate == new DateTime(2017, 1, 1));
            }
            finally
            {
                generator.CleanupEnrollmentPeriod(_companyId, _offeringPeriodId, enrollmentPeriod);
                eqhGenerator.CleanupGeneratedData(equityholder);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateEligibiltyTest()
        {
            var eligibility = EsppOfferingPeriodsRepository.GetEligibilityDetails(_companyId, 362993);
            Assert.True(eligibility != null);
            eligibility.EligibilityStatus = ESPPEligibilityStatus.NotEligibleToEnroll;
            eligibility.EligibilityDate = new DateTime(2018, 2, 2);
            eligibility.EnrollmentPeriod.EnrollmentNumber = 2;
            try
            {
                var result = EsppOfferingPeriodsRepository.UpdateEligibilty(_companyId, _userId, eligibility);
                Assert.True(result.Successful);
                var updatedEligibility = EsppOfferingPeriodsRepository.GetEligibilityDetails(_companyId, 362993);
                Assert.True(updatedEligibility.EligibilityStatus == ESPPEligibilityStatus.NotEligibleToEnroll);
                Assert.True(updatedEligibility.EligibilityDate == new DateTime(2018, 2, 2));
                Assert.True(eligibility.EnrollmentPeriod.EnrollmentNumber == 2);
            }
            finally
            {
                eligibility.EligibilityStatus = ESPPEligibilityStatus.EligibleToEnroll;
                eligibility.EligibilityDate = new DateTime(2017, 10, 1);
                eligibility.EnrollmentPeriod.EnrollmentNumber = 1;
                EsppOfferingPeriodsRepository.UpdateEligibilty(_companyId, _userId, eligibility);
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeleteEligibilityTest()
        {
            var generator = new ESPPGenerator(EsppOfferingPeriodsRepository);
            var eqhGenerator = new EquityHolderGenerator(EquityHolderRepository);
            var eqh = eqhGenerator.GenerateEquityHolder(_companyId);
            var enrollmentPeriod = generator.StageEnrollmentPeriodInDb(_companyId, _offeringPeriodId);
            var eligibility = generator.StageEligibilityInDb(eqh, enrollmentPeriod, _companyId, _userId);
            try
            {
                var result = EsppOfferingPeriodsRepository.DeleteEligibilty(_companyId, eligibility.Id);
                Assert.True(result.Successful);
            }
            finally
            {
                generator.CleanupEnrollmentPeriod(_companyId, _offeringPeriodId, enrollmentPeriod);
                eqhGenerator.CleanupGeneratedData(eqh);
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPurchasePeriodContributions()
        {
            var purchasePeriodId = 40547;
            var contributions = EsppOfferingPeriodsRepository.GetPurchasePeriodContributions(_companyId,
                purchasePeriodId,100,1,null,"Id",false);
            Assert.True(contributions.Any());
            Assert.Contains(contributions, x => x.Amount == 100);
            Assert.Contains(contributions, x => x.EsppContributionType == ESPPContributionType.LumpSum);
            Assert.Contains(contributions, x => x.ContributionDate == new DateTime(2017, 11, 7));
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void AddNewPurchasePeriodContributions()
        {
            var purchasePeriodId = 40547;
            var generator = new ESPPGenerator(EsppOfferingPeriodsRepository);
            var contribution = generator.CreateESPPContribution(purchasePeriodId, 3784351);
            ISaveResult result = null;
            try
            {
                result = EsppOfferingPeriodsRepository.SavePurchasePeriodContribution(_companyId, contribution, 0);
                Assert.True(result.Successful);
                var savedContribution =
                    EsppOfferingPeriodsRepository.GetPurchasePeriodContributions(_companyId, purchasePeriodId, 100, 1, null, "Id", false)
                        .First(x => x.Id == result.CreatedIds[0]);
                Assert.True(savedContribution != null);
                Assert.True(savedContribution.Amount == contribution.Amount);
                Assert.True(savedContribution.ContributionDate == contribution.ContributionDate);
                Assert.True(savedContribution.EquityHolder.Id == contribution.EquityHolder.Id);
                Assert.True(savedContribution.PurchasePeriodId == contribution.PurchasePeriodId);
                Assert.True(savedContribution.EsppContributionType == contribution.EsppContributionType);
            }
            finally
            {
                if (result != null)
                {
                    EsppOfferingPeriodsRepository.DeletePurchasePeriodContribution(_companyId, result.CreatedIds[0]);
                }
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void DeletePurchasePeriodContribution()
        {
            var purchasePeriodId = 40547;
            var generator = new ESPPGenerator(EsppOfferingPeriodsRepository);
            var contribution = generator.CreateESPPContribution(purchasePeriodId, 3784351);
            ISaveResult result = null;
            try
            {
                result = EsppOfferingPeriodsRepository.SavePurchasePeriodContribution(_companyId, contribution, 0);
                var deletedResult = EsppOfferingPeriodsRepository.DeletePurchasePeriodContribution(_companyId,
                    result.CreatedIds[0]);
                Assert.True(deletedResult.Successful);
                var deletedContribution =
                    EsppOfferingPeriodsRepository.GetPurchasePeriodContributions(_companyId, purchasePeriodId, 100, 1, null, "Id", false)
                        .First(x => x.Id == result.CreatedIds[0]);
                Assert.True(deletedContribution == null);
            }
            finally
            {
                if(result != null) {
                    EsppOfferingPeriodsRepository.DeletePurchasePeriodContribution(_companyId, result.CreatedIds[0]);}
            }
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPurchasePeriodPurchasesTest()
        {
            var purchasePeriodId = 35905;
            var purchaes = EsppOfferingPeriodsRepository.GetPurchasePeriodPurchases(_companyId, purchasePeriodId, 100, 1,
                new Dictionary<string, List<string>>());
            Assert.True(purchaes.Count > 0);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEnrollmentParticipantListTest()
        {
            var t = EsppOfferingPeriodsRepository.GetEnrollmentParticipantList(106371,123, 1280, 1700, "");
        }
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void TestPreviewActivation()
        {
            var t = EsppOfferingPeriodsRepository.PreviewActivationResult(62088, 62089, "ER", 1, 0, 0, 100, 1, null);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetEsppOfferingPeriodsListByEquityHolderIdTest()
        {
            int companyId = 151898;
            int equityHolderId = 3766409;
            var offeringPeriods = EsppOfferingPeriodsRepository.GetEsppOfferingPeriodsListByEquityHolderId(companyId, equityHolderId);
            Assert.NotNull(offeringPeriods);
            Assert.True(offeringPeriods.Count > 0);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetEnrollmentCurrencyForEquityHolderTest()
        {
            MockData_GetEnrollmentCurrencyForEquityHolderTest();
            var testRepo = CreateSubjectUnderTest();
            string currency1 = testRepo.GetEnrollmentCurrencyForEquityHolder(333, 222, 111, 444);
            string currency2 = testRepo.GetEnrollmentCurrencyForEquityHolder(333, 222, 111, 555);
            Assert.True(currency1.Equals("INR") && currency2.Equals("OMR"));
        }

        private void MockData_GetEnrollmentCurrencyForEquityHolderTest()
        {
            _dbContextMock.WithMockData(x =>
                x.ESPP_PURCHASE_PERIODS, new List<ESPP_PURCHASE_PERIOD>
                {
                    new ESPP_PURCHASE_PERIOD
                    {
                        PURCHASEPERIODID = 111,
                        PERIODBEGINDATE = DateTime.Now.AddDays(-1)
                    }
                });
            _dbContextMock.WithMockData(x =>
                x.ESPP_EMPLOYEE_ENROLLMENTS, new List<ESPP_EMPLOYEE_ENROLLMENT>
                {
                    new ESPP_EMPLOYEE_ENROLLMENT
                    {
                        OFFERINGPERIODID = 222,
                        ENROLLMENTSTATUS = "Y",
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER { COMPANYID = 333 },
                        ASOFDATE = DateTime.Now.AddDays(-3),
                        EQUITYHOLDERID = 444,
                        ENROLLMENTID = 1
                    },
                    new ESPP_EMPLOYEE_ENROLLMENT
                    {
                        OFFERINGPERIODID = 222,
                        ENROLLMENTSTATUS = "Y",
                        EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER { COMPANYID = 333 },
                        ASOFDATE = DateTime.Now.AddDays(-5),
                        EQUITYHOLDERID = 555,
                        ENROLLMENTID = 2
                    }
                });
            _dbContextMock.WithMockData( x =>
                x.ESPP_PAYROLL_ELECTIONS, new List<ESPP_PAYROLL_ELECTION>
                {
                    new ESPP_PAYROLL_ELECTION
                    {
                        ENROLLMENTID = 1,
                        ENROLLMENTCURRENCY = "INR"
                    },
                    new ESPP_PAYROLL_ELECTION
                    {
                        ENROLLMENTID = 2,
                        ENROLLMENTCURRENCY = "OMR"
                    }
                });
        }

        private ESPPOfferingPeriodsRepository CreateSubjectUnderTest()
        {
            return new ESPPOfferingPeriodsRepository(_dbContextMock, _equityHolderRepositoryMock, _awardRepositoryMock, _eSPPPlansRepositoryMock, _companyRepositoryMock, _featureRepositoryMock, _fieldLevelRestrictionFilterRepositoryMock);
        }

        private void MockOfferingPeriodEnrollmentHistory(string enrollmentCurrency)
        {
            _dbContextMock.WithMockData(x =>
                x.ESPP_PAYROLL_ELECTION_HISTORY, new List<ESPP_PAYROLL_ELECTION_HISTORY>
            {
                new ESPP_PAYROLL_ELECTION_HISTORY
                {
                    PERCENTORDOLLAR = "$",
                    ENROLLMENTID = 1,
                    EQUITYHOLDERID = 2,
                    ASOFDATE = DateTime.Now.AddDays(-3),
                    LASTMODDATETIME = DateTime.Now.AddDays(-1),
                    ENROLLMENTCURRENCY = enrollmentCurrency
                }
            });
            _dbContextMock.WithMockData(x =>
                x.ESPP_PURCHASE_PERIODS, new List<ESPP_PURCHASE_PERIOD>
            {
                new ESPP_PURCHASE_PERIOD
                {
                    PURCHASEPERIODID = 1,
                    PERIODBEGINDATE = DateTime.Now.AddDays(-1)
                }
            });

        }
    }
}



