using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Plans;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.NewGrant;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class CreateGrantErrors : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void IsoDefaultsWith4yr25NonEmployee_TC15865()
        {
            var shares = "100";
            var price = "100";
            var date = DiabloHelper.Today();
            var plan = TestData.PlanName.OptionPlan;

            // Create a temporary non-employee
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.EquityHolderCompanyInfo.Relationship = EquityHolderRelationship.NonEmployee;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            NewGrantParticipant.Reload();
            NewGrantParticipant.Select(equityHolder.EquityHolderCode);
            var basic = NewGrantParticipant.Next();
            basic.SelectIsoGrantType()
                .EnterSharesGranted(shares)
                .EnterGrantPrice(price);
            basic.SelectPlan(plan)
                .EnterGrantDate(date);
            basic.SelectAnyVestingTemplate();
            var alert = basic.NextExpectingError();

            Assert.That(alert.MessageText, Does.Contain("ISO cannot be granted to a non-employee"));
        }

        [Priority(3)]
        [TestCase("ISO", 15880)]
        [TestCase("NQSO", 15887)]
        [TestCase("CSAR", 15894)]
        [TestCase("SSAR", 15899)]
        [TestCase("RSA", 15904)]
        [TestCase("RSU", 15912)]
        public void DefaultWithMoreSharesThanAvailable(string type, int TC)
        {
            var grantees = NewGrantParticipant.Load();
            grantees.Grid.FilterBy(GrantsList.Column.ParticipantId, TestData.EquityHolderCode.Lorgana);
            grantees.Grid.SelectAllWhere(GrantsList.Column.ParticipantId, TestData.EquityHolderCode.Lorgana);
            var basic = grantees.Next();
            basic.SelectIsoGrantType()
                .EnterSharesGranted("10000000")
                .EnterGrantPrice("1");
            basic.SelectPlan(TestData.PlanName.OptionPlan)
                .EnterGrantDate(DiabloHelper.Today())
                .SelectVestingTemplate(TestData.VestingTemplateName.Cliff);
            var confirmPage = basic.Next();
            log.Debug($"Verify that for {type} grants impossible assign more shares than avaliable in plan");
            Assert.That(confirmPage.Grantees[0].ErrorMessage, Is.EqualTo("Insufficient reserve shares"));
        }

        [Priority(3)]
        [TestCase(AwardType.PSSM, 19628)]
        public void DefaultWithMorePotentialSharesThanAvailable_TC19628(AwardType type, int tc)
        {
            const int reserveShares = 1000;
            const int sharesGranted = 700;
            const int maxPerformanceFactor = 200;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.ReserveShares.Add(new ReserveShares
            {
                AsOfDate = DateTime.Today.AddYears(-5),
                Shares = reserveShares
            });
            FixtureTemporaryEntities.CreatePlan(plan);

            var grantees = NewGrantParticipant.Load();
            grantees.Grid.FilterBy(GrantsList.Column.ParticipantId, TestData.EquityHolderCode.Lorgana);
            grantees.Grid.SelectAllWhere(GrantsList.Column.ParticipantId, TestData.EquityHolderCode.Lorgana);

            var basic = grantees.Next();
            basic.SelectGrantType(type)
                .EnterSharesGranted(sharesGranted)
                .SelectPlan(plan.PlanName)
                .EnterGrantDate(DiabloHelper.Today())
                .SelectVestingTemplate(TestData.VestingTemplateName.OneMonth)
                .SelectPerformanceThreatmentType(PerformanceTreatmentType.Market)
                .EnterMaximumPerfFactor(maxPerformanceFactor.ToString());
            if (type == AwardType.PNQ)
                basic.EnterGrantPrice("1");
            else
                basic.EnterMarketPrice("1");
            if (type == AwardType.PSSM)
                basic.EnterMetricName("metric");

            var confirmPage = basic.Next();
            Assume.That(confirmPage.Grantees[0].ErrorMessage, Is.EqualTo("Insufficient reserve shares"),
                "Bug 32032:Number of shares released can exceed Reserve Shares");
        }

        [Test]
        [Priority(3)]
        public void PNQWithMorePotentialSharesThanAvailable_TC19627()
        {
            const int reserveShares = 1000;
            const int sharesGranted = 700;
            const int maxPerformanceFactor = 200;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.ReserveShares.Add(new ReserveShares
            {
                AsOfDate = DateTime.Today.AddYears(-5),
                Shares = reserveShares
            });
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            PerformanceCycleParameter performanceCycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            performanceCycle.PerformanceCycleSegments[0].PerformanceMetricSegments[0].MaximumPerformanceFactor = maxPerformanceFactor;
            FixtureTemporaryEntities.CreatePerformanceCycleParameter(performanceCycle);

            var grantees = NewGrantParticipant.Reload();
            grantees.Grid.FilterReset();
            grantees.Grid.FilterBy(GrantsList.Column.ParticipantId, TestData.EquityHolderCode.Lorgana);
            grantees.Grid.SelectAllWhere(GrantsList.Column.ParticipantId, TestData.EquityHolderCode.Lorgana);

            var basic = grantees.Next();
            basic.SelectGrantType(AwardType.PNQ)
                .EnterSharesGranted(sharesGranted)
                .SelectPlan(plan.PlanName)
                .EnterGrantDate(DiabloHelper.Date(DateTime.Today.AddMonths(-3)))
                .SelectVestingTemplate(TestData.VestingTemplateName.OneMonth)
                .SelectPerformanceThreatmentType(PerformanceTreatmentType.Market)
                .SelectPerformanceCycle(performanceCycle.CycleScheduleName)
                .EnterGrantPrice("1");

            var confirmPage = basic.Next();

            Assume.That(confirmPage.Grantees[0].ErrorMessage, Is.EqualTo("Insufficient reserve shares"),
                "Bug 32032:Number of shares released can exceed Reserve Shares");
        }

        /// <summary>
        /// Testing ISO Default Where Plan is NOT Approved by Shareholders (Uncheck Approved by Shareholders in Option Plan)
        /// 
        /// Settings Plans Profile Approved by Shareholders	
        /// Grant ISO To Employee	
        /// 4 yr 25% Vest
        /// Receive Error Plan is not Approved  
        /// 
        /// Verify Error Message
        /// </summary>
        [Test]
        [Priority(1)]
        public void CreateGrantWherePlanNotApprovedByShareholders_TC19623()
        {
            Assert.Inconclusive("Bug 22606:UX - Can create ISO using plan not approved by shareholders (1 test)");

            //TODO CreateGrantWherePlanNotApprovedByShareholders_TC19623
            throw new NotImplementedException();
        }

        [Test]
        [Priority(3)]
        public void GrantCreateISOWherePlanIsApprovedByShareholders_19624()
        {
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);
            var planDetails = new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            planDetails.Load();
            planDetails.ApprovedByShareholders.Select();
            planDetails.Actions.Save();

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                Plan = plan.PlanName,
                EquityHolderCode = equityHolder.EquityHolderCode,
            };

            grantManager.CreateIso();
        }

        /// <summary>
        /// Reserve Shares Less than Shares Granted
        /// 
        /// Reserve shares set to 1000	
        /// Create NQ Granted shares 10000	
        /// save
        /// Error stating insufficient reserve Shares
        /// </summary>
        [TestCase(19635, AwardType.NQSO)]
        [TestCase(16141, AwardType.PSSM)]
        [TestCase(16141, AwardType.PSSB)]
        [TestCase(16141, AwardType.PSUM)]
        [TestCase(16141, AwardType.PSUB)]
        [TestCase(16141, AwardType.CPSUB)]
        [TestCase(16141, AwardType.CPSUM)]
        [Priority(1)]
        public void ReserveSharesLessThanSharesGranted(int tc, AwardType awardType)
        {
            var reservedShares = 100;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.ReserveShares = new List<ReserveShares>() { new ReserveShares() { AsOfDate = plan.EffectiveDate, Shares = reservedShares } };
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var cycleName = GetNextName();
            if (awardType.IsBankingModel())
            {
                var cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
                cycle.CycleScheduleName = cycleName;
                cycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(cycle);
            }

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            NewGrantParticipant.Reload();
            NewGrantParticipant.Grid.FilterReset();
            NewGrantParticipant.Select(equityHolder.EquityHolderCode);
            var basic = NewGrantParticipant.Next();
            basic.SelectGrantType(awardType);
            basic.SelectPlan(plan.PlanName);
            basic.EnterGrantDate(DateTime.Today);
            basic.SelectVestingTemplate(TestData.VestingTemplateName.OneMonth);
            basic.EnterSharesGranted(reservedShares + 1);
            if (awardType.IsOptionGrant())
                basic.EnterGrantPrice(1);
            if (awardType.IsPerformance())
            {
                basic.SelectPerformanceThreatmentType(PerformanceTreatmentType.Market);
                if (awardType.IsBankingModel())
                    basic.SelectPerformanceCycle(cycleName);
                else
                    basic.EnterMetricName("metric");
                basic.EnterMarketPrice(10);
            }

            var page = basic.Next();

            Assert.False(page.CreateButtonEnabled, "Create button must be disabled");
            Assert.That(page.Grantees.Select(g => g.ErrorMessage), Does.Contain("Insufficient reserve shares"));
        }

        [Test]
        [Priority(2)]
        public void GrantDateBeforePlanEffectiveDate_TC16143()
        {
            var planName = GetNextName();
            var reserveSharesDate = DateTime.Today.AddYears(-12);
            var awardDate = DateTime.Today.AddYears(-11);
            var effectiveDate = DateTime.Today.AddYears(-10);

            var newPlanDetails = PlansList.Load().Actions.NewPlan();
            newPlanDetails.EnterPlanName(planName);
            newPlanDetails.SelectSecurity(TestData.SecurityName.OptionShares);
            newPlanDetails.EnterEffectiveOn(effectiveDate);
            newPlanDetails.EnterExpiresInYears("100");
            newPlanDetails.EnterPlanNumber("101");
            newPlanDetails.AddReserveShares(reserveSharesDate, 1000000, GetNextName());
            var savedPlanDetails = PlanDetailsActions.SaveOnCreate();
            var planId = savedPlanDetails.Id;

            TestTemporaryEntities.QueueDisposal(c => c.DeletePlan(planId));

            NewGrantParticipant.Reload();
            NewGrantParticipant.Select(TestData.EquityHolderCode.Lcalresien);
            var newGrantPage = NewGrantParticipant.Next();
            newGrantPage.SelectGrantType(AwardType.NQSO);
            newGrantPage.SelectPlan(planName);
            newGrantPage.EnterGrantDate(awardDate);
            newGrantPage.SelectVestingTemplate(TestData.VestingTemplateName.OneMonth);
            newGrantPage.EnterSharesGranted(1);
            newGrantPage.EnterGrantPrice(1);
            var newGrantConfirmationPage = newGrantPage.Next();

            Assume.That(newGrantConfirmationPage.CreateButtonEnabled, Is.False,
                "TODO: A grant can be created on a date before the plan effective date, without any warning");
        }
    }
}
