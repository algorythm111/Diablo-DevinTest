using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    //[Category(TestCategory.TakesLongTime)] // improved CountGrants method
    public class CreateAwardDefaults : BaseDiabloTest
    {
        private EquityHolder equityHolder;
        private GrantManager grantManager;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [SetUp]
        public void SetUp()
        {
            grantManager = new GrantManager(Driver, SecuredPage)
            {
                SharesGranted = StaticRandom.GetIntAsString(50, 500),
                EquityHolderCode = equityHolder.EquityHolderCode,
            };
        }

        [TearDown]
        public void TearDown()
        {
            var filters = new Dictionary<string, List<string>>
            {
                { "equityHolder.equityHolderCode", new List<string> { equityHolder.EquityHolderCode } }
            };

            var awards = ApiClient.GetAllAwards(filters);
            foreach (var award in awards)
            {
                ApiClient.DeleteAward(award.AwardType, award.Id).CheckSuccess();
            }
        }

        [Priority(3)]
        [TestCase(15877, AwardType.ISO)]
        [TestCase(15884, AwardType.NQSO)]
        [TestCase(15891, AwardType.CSAR)]
        [TestCase(15896, AwardType.SSAR)]
        [TestCase(15901, AwardType.RSA)]
        [TestCase(15907, AwardType.RSU)]
        [TestCase(15914, AwardType.CRSU)]
        [TestCase(15919, AwardType.PSS)]
        [TestCase(15933, AwardType.PNQ)]
        public void DefaultWithFutureVestingDate(int TC, AwardType type)
        {
            grantManager.VestingStartDate = DiabloHelper.Date(DateTime.Now.AddMonths(3));

            if (type == AwardType.PNQ)
            {
                grantManager.VestingTemplate = TestData.VestingTemplateName.OneYear;
            }
            grantManager.Create(type);
            Assert.That(CountGrants(grantManager), Is.EqualTo(1));
        }

        [Priority(3)]
        [TestCase(15878, AwardType.ISO)]
        [TestCase(15885, AwardType.NQSO)]
        [TestCase(15892, AwardType.CSAR)]
        [TestCase(15897, AwardType.SSAR)]
        [TestCase(15902, AwardType.RSA)]
        [TestCase(15908, AwardType.RSU)]
        [TestCase(15915, AwardType.CRSU)]
        [TestCase(15918, AwardType.PSS)]
        [TestCase(15932, AwardType.PNQ)]
        public void DefaultWithFutureGrantDate(int TC, AwardType type)
        {
            grantManager.GrantDate = DiabloHelper.Date(DateTime.Now.AddMonths(3));

            if (type == AwardType.PNQ)
            {
                grantManager.VestingTemplate = TestData.VestingTemplateName.OneYear;
            }
            grantManager.Create(type);
            Assert.That(CountGrants(grantManager), Is.EqualTo(1));
        }

        [Priority(3)]
        [TestCase(15879, AwardType.ISO)]
        [TestCase(15886, AwardType.NQSO)]
        [TestCase(15893, AwardType.CSAR)]
        [TestCase(15898, AwardType.SSAR)]
        [TestCase(15903, AwardType.RSA)]
        [TestCase(15909, AwardType.RSU)]
        [TestCase(15916, AwardType.CRSU)]
        [TestCase(15920, AwardType.PSS)]
        [TestCase(15934, AwardType.PNQ)]
        public void DefaultWithFutureAccountCreationDate(int TC, AwardType type)
        {
            grantManager.AccountingStartDate = DiabloHelper.Date(DateTime.Now.AddMonths(3));

            if (type == AwardType.PNQ)
            {
                grantManager.VestingTemplate = TestData.VestingTemplateName.OneYear;
            }
            grantManager.Create(type);
            Assert.That(CountGrants(grantManager), Is.EqualTo(1));
        }

        [Priority(3)]
        [TestCase("ISO", 15882)]
        //[TestCase("ISO", 15883)] // TODO: same params as 15882 ?
        [TestCase("NQSO", 15888)]
        [TestCase("CSAR", 15895)]
        [TestCase("SSAR", 15900)]
        [TestCase("RSA", 15905)]
        [TestCase("RSU", 15906)]
        [TestCase("CRSU", 15913)]
        [TestCase("PSS", 15928)]
        public void DefaultWithFutureDifferentVestTemplate(string type, int TC)
        {
            grantManager.VestingTemplate = TestData.VestingTemplateName.Cliff;
            grantManager.Create(type);
            var details = grantManager.Open();
            details.SelectVestingTemplate(TestData.VestingTemplateName.OneMonth);
            details.EnterGrantNumber(GetNextName());
            GrantDetailsActions.SaveAndConfirm();
            Assert.That(CountGrants(grantManager), Is.EqualTo(1));
        }

        [Priority(3)]
        [TestCase("NQSO", 15889)]
        public void DefaultWithGrantPackageCodeOfficers(string type, int TC)
        {
            grantManager.GrantPackageCode = TestData.GrantPackageCode.Officers;
            grantManager.Create(type);
            Assert.That(CountGrants(grantManager), Is.EqualTo(1));
        }

        [Priority(3)]
        [TestCase("NQSO", 15890)]
        [TestCase("RSU", 15910)]
        public void DefaultWithGrantActionSetup(string type, int TC)
        {
            grantManager.GrantActionSetup = "Acceptance Requested";
            grantManager.Create(type);
            Assert.That(CountGrants(grantManager), Is.EqualTo(1));
        }

        [Priority(3)]
        [TestCase("RSU", 15911)]
        public void DefaultWithSpecialInstructions(string type, int TC)
        {
            grantManager.SpecialInstructions = "Bypass";
            grantManager.Create(type);
            Assert.That(CountGrants(grantManager), Is.EqualTo(1));
        }

        [Priority(3)]
        [TestCase("CRSU", 15917)]
        public void DefaultWithAwardLabels(string type, int TC)
        {
            grantManager.AwardLabels = new List<string> { TestData.GrantLabel.HceLabel };
            grantManager.Create(type);
            Assert.That(CountGrants(grantManager), Is.EqualTo(1));
        }

        [Priority(3)]
        [TestCase("PSS", 15922)]
        [TestCase("PSU", 15926)]//Vest with Release at Termination
        [TestCase("CPSU", 15930)]
        [TestCase("PNQ", 15936)]
        public void DefaultWithPerfAwardTypeBankingAndPerfCyclePerformanceVest(string type, int TC)
        {
            grantManager.VestingTemplate = TestData.VestingTemplateName.OneMonth;
            grantManager.PerformanceCycle = TestData.PerformanceCycleName.OneMonthCycle;
            if (type == "PSU")
            {
                grantManager.ReleaseAtTermination = true;
            }
            grantManager.Create(type);
            Assert.That(CountGrants(grantManager), Is.EqualTo(1));
        }

        [Priority(3)]
        [TestCase("PSS", 15921)]
        [TestCase("PSU", 15925)]//Vest with Release Date After Deferral
        [TestCase("CPSU", 15929)]
        [TestCase("PNQ", 15935)]
        public void DefaultWithPerfAwardTypeBankingAndPerfCycle5050Grant(string type, int TC)
        {
            grantManager.VestingTemplate = TestData.VestingTemplateName.And50;
            if (type == "PSU")
                grantManager.ReleaseDateAfterDeferral = DiabloHelper.Date(DateTime.Now.AddYears(5));
            if (type == "PNQ")
            {
                grantManager.VestingTemplate = TestData.VestingTemplateName.OneMonth;
                grantManager.PerformanceCycle = TestData.PerformanceCycleName.OneMonthCycle;
            }
            grantManager.Create(type);
            Assert.That(CountGrants(grantManager), Is.EqualTo(1));
        }

        [Priority(3)]
        [TestCase("PSS", 15923)]
        [TestCase("PSU", 15927)]
        [TestCase("CPSU", 15931)]
        [TestCase("PNQ", 15937)]
        public void DefaultWithPerformanceTreatmentTypeMarketBased(string type, int TC)
        {
            grantManager.PerformanceTreatmentType = PerformanceTreatmentType.Market;
            if (type == "PNQ")
            {
                grantManager.VestingTemplate = TestData.VestingTemplateName.OneYear;
            }
            grantManager.Create(type);
            Assert.That(CountGrants(grantManager), Is.EqualTo(1));
        }

        [Priority(3)]
        [TestCase("PSS", 15924)]
        [TestCase("PNQ", 15938)]// "Bad test case": it is impossible to setup Min Max perf factor for PNQ
        public void DefaultWithMiximumMaxPerfFactor(string type, int TC)
        {
            grantManager.PerformanceTreatmentType = PerformanceTreatmentType.Market;
            grantManager.PerformanceAward = PerformanceAwardType.Multiplier.ToString();
            grantManager.MetricName = "Metric";
            grantManager.MinimumPerfFactor = "25";
            grantManager.MaximumPerfFactor = "250";
            if (type == "PNQ")
            {
                grantManager.VestingTemplate = TestData.VestingTemplateName.OneYear;
            }
            grantManager.Create(type);
            Assert.That(CountGrants(grantManager), Is.EqualTo(1));
        }

        private int CountGrants(GrantManager grantManager)
        {
            /*
            GrantsList.Load()
                .FilterReset()
                .FilterBySharesGranted(grantManager.SharesGranted)
                .FilterByParticipantId(grantManager.EquityHolderCode)
                .FilterByGrantType(grantManager.GrantType);
            return GrantsList.Grid.Count;
            */

            // Use API method rather than UI to improve test fixture performance
            var filters = new Dictionary<string, List<string>>
            {
                { "sharesGranted", new List<string> () { grantManager.SharesGranted } },
                { "equityHolder.equityHolderCode", new List<string> { equityHolder.EquityHolderCode } },
                { "awardType", new List<string> () { grantManager.GrantType } },
            };

            return ApiClient.GetAllAwards(filters).Count;
        }

        [Test]
        [Priority(2)]
        public void CreateGrant_TC16157()
        {
            grantManager.GrantDate = DiabloHelper.Today();
            grantManager.VestingTemplate = TestData.VestingTemplateName.FourYear25;
            var page = grantManager.CreatePsum().Open();
            Assert.That(page.SharesGrantedAsDecimal, Is.EqualTo(grantManager.SharesGrantedAsDecimal));
            Assert.That(page.GrantDate, Is.EqualTo(grantManager.GrantDate));
            Assert.That(page.VestingTemplate, Is.EqualTo(grantManager.VestingTemplate));
        }
    }
}
