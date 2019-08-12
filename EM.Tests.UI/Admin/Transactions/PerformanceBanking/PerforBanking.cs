using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    [Category(TestCategory.TakesLongTime)]
    public class PerforBanking : BaseDiabloTest
    {
        string OneCycle = "PerforBanking1_" + StaticRandom.GetString();
        string DoubleCycle = "PerforBanking2_" + StaticRandom.GetString();
        int FirstCycleId;
        int SecondCycleId;

        PerformanceCycleParameter perfCycle;
        PerformanceCycleParameter perfCycle2;

        EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var plan = ApiClient.GetPlan(TestData.PlanId.OptionPlan);

            var metric = new PerformanceMetricSegment()
            {
                MetricNumber = 1,
                MetricName = "Metric1",
                PercentOfCycleSegmentShares = 100,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 9999
            };

            var segment = new PerformanceCycleSegment()
            {
                CycleNumber = 1,
                PercentSharesGranted = 100,
                Time = 1,
                Unit = "Month(s)",
            };
            perfCycle = new PerformanceCycleParameter()
            {
                PerformanceAwardType = PerformanceAwardType.Banking,
                CycleScheduleName = OneCycle,
                UseGrantDateForCycleStartFlag = "Y"
            };
            perfCycle.StockOptionPlans.Add(plan.Id, plan.PlanName);
            perfCycle.PerformanceCycleSegments.Add(segment);
            perfCycle.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(metric);
            FirstCycleId = FixtureTemporaryEntities.CreatePerformanceCycleParameter(perfCycle);


            var metric21 = new PerformanceMetricSegment()
            {
                MetricNumber = 1,
                MetricName = "Metric1",
                PercentOfCycleSegmentShares = 100,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 9999
            };
            var metric22 = new PerformanceMetricSegment()
            {
                MetricNumber = 1,
                MetricName = "Metric1",
                PercentOfCycleSegmentShares = 100,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 9999
            };
            var segment21 = new PerformanceCycleSegment()
            {
                CycleNumber = 1,
                PercentSharesGranted = 50,
                Time = 14, // was 15
                Unit = "Day(s)",
            };
            var segment22 = new PerformanceCycleSegment()
            {
                CycleNumber = 2,
                PercentSharesGranted = 50,
                Time = 14, // was 15
                Unit = "Day(s)",
            };
            perfCycle2 = new PerformanceCycleParameter()
            {
                PerformanceAwardType = PerformanceAwardType.Banking,
                CycleScheduleName = DoubleCycle,
                UseGrantDateForCycleStartFlag = "Y"
            };
            perfCycle2.StockOptionPlans.Add(plan.Id, plan.PlanName);
            perfCycle2.PerformanceCycleSegments.Add(segment21);
            perfCycle2.PerformanceCycleSegments.Add(segment22);
            perfCycle2.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(metric21);
            perfCycle2.PerformanceCycleSegments[1].PerformanceMetricSegments.Add(metric22);
            SecondCycleId = FixtureTemporaryEntities.CreatePerformanceCycleParameter(perfCycle2);
        }

        [SetUp]
        public void SetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Test]
        [Priority(1)]
        public void CreatePendingPnq_TC16166()
        {
            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Today(),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                GrantPackageCode = TestData.GrantPackageCode.Officers,
                GrantActionSetup = "Acceptance Requested",
                SpecialInstructions = "Bypass",
                PerformanceCycle = OneCycle
            };
            var details = grant.CreatePnq().Open();
            Assert.That(details.GrantStatus, Is.EqualTo("Pending"));
            Assert.That(details.GrantPackage, Is.EqualTo(grant.GrantPackageCode));
            Assert.That(details.GrantActionSetup, Is.EqualTo(grant.GrantActionSetup));
            Assert.That(details.SpecialInstructions, Is.EqualTo(grant.SpecialInstructions));
        }

        [Test]
        [Priority(1)]
        public void UpdatePerfcycleForPnq_TC16167()
        {
            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Today(),
                VestingTemplate = TestData.VestingTemplateName.Cliff5Years,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceCycle = TestData.PerformanceCycleName.PerformanceVest2
            };
            var details = grant.CreatePnq().Open();
            Assert.That(details.PerformanceCycle, Is.EqualTo(TestData.PerformanceCycleName.PerformanceVest2));
            details.SelectPerformanceCycle(TestData.PerformanceCycleName.DiabloProject);
            GrantDetailsActions.SaveAndExit();
            details = grant.Open();
            Assert.That(details.PerformanceCycle, Is.EqualTo(TestData.PerformanceCycleName.DiabloProject));

        }


        [Priority(1)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSB)]
        public void ProcessForLessThenMinimum_TC16176(AwardType type)
        {
            var grantNumber = GetNextName();

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddMonths(-2)),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceCycle = TestData.PerformanceCycleName.OneMonthCycle,// from 10 to 9999
                PerformanceAward = PerformanceAwardType.Banking.ToString()
            };
            var details = grant.Create(type).ActivateAndOpen();
            details.EnterGrantNumber(grantNumber);
            grant.GrantNumber = grantNumber;
            var message = GrantDetailsActions.Save();
            message.Close();
            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.PerformanceBanking);
            ProcessPerformanceEvents.EnterPerformanceFactor(5);
            ProcessPerformanceEvents.ClickViewRecords();
            var gridDisplayed = ProcessPerformanceEvents.GridDisplayed;
            if (gridDisplayed)
            {
                ProcessPerformanceEvents.Grid.FilterBy(ProcessPerformanceEvents.Column.GrantNumber, grant.GrantNumber);
                Assert.That(ProcessPerformanceEvents.Grid.Count, Is.EqualTo(0));
            }
            else
            {
                Assert.True(ProcessPerformanceEvents.NoRecordsDisplayed);
            }
        }


        [Priority(1)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSB)]
        public void ProcessForMoreThenMaximum_TC16177(AwardType type)
        {
            var grantNumber = GetNextName();

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddMonths(-2)),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceCycle = TestData.PerformanceCycleName.OneMonthCycle,// from 25 to 150
                PerformanceAward = PerformanceAwardType.Banking.ToString()
            };
            var details = grant.Create(type).ActivateAndOpen();
            details.EnterGrantNumber(grantNumber);
            grant.GrantNumber = grantNumber;
            var message = GrantDetailsActions.Save();
            message.Close();
            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.PerformanceBanking);
            ProcessPerformanceEvents.EnterPerformanceFactor(10000);
            ProcessPerformanceEvents.ClickViewRecords();
            var gridDisplayed = ProcessPerformanceEvents.GridDisplayed;
            if (gridDisplayed)
            {
                ProcessPerformanceEvents.Grid.FilterBy(ProcessPerformanceEvents.Column.GrantNumber, grant.GrantNumber);
                Assert.That(ProcessPerformanceEvents.Grid.Count, Is.EqualTo(0));
            }
            else
            {
                Assert.True(ProcessPerformanceEvents.NoRecordsDisplayed);
            }

        }

        // fails
        [Priority(1)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSB)]
        public void ProcessOneCycleBankingEqual100_TC16168_TC16178(AwardType type)
        {
            var grantNumber = GetNextName();

            var date = DateTime.Now.AddMonths(-2);
            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(date),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceCycle = OneCycle,
                PerformanceAward = PerformanceAwardType.Banking.ToString()
            };
            var details = grant.Create(type).ActivateAndOpen();
            details.EnterGrantNumber(grantNumber);
            grant.GrantNumber = grantNumber;
            GrantDetailsActions.Save();
            ProcessPerformanceEvents.Load().PerformanceBanking(grantNumber, 100);
            details = grant.Open();
            Assert.That(details.VestedBalanceAsDecimal, Is.EqualTo(grant.SharesGrantedAsDecimal));
            if (type == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceNqVesting(grantNumber);
                details = grant.Open();
                Assert.That(details.ExercisableSharesAsDecimal, Is.EqualTo(grant.SharesGrantedAsDecimal));
            }
            else
            {
                ProcessPerformanceEvents.Load().VestWithReleaseBanking(grantNumber);
                details = grant.Open();
                Assert.That(details.VestedReleasedAsDecimal, Is.EqualTo(grant.SharesGrantedAsDecimal));
            }
        }


        [Priority(1)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSB)]
        public void ProcessOneCycleBankingLess100_TC16169_TC16179(AwardType type)
        {
            var date = DateTime.Now.AddMonths(-2);
            var factor = 50;
            var sharesGranted = 666;
            var grantNumber = GetNextName();


            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                SharesGranted = sharesGranted.ToString(),
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(date),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceCycle = OneCycle,
                PerformanceAward = PerformanceAwardType.Banking.GetDescription()
            };
            var details = grant.Create(type).ActivateAndOpen();
            details.EnterGrantNumber(grantNumber);
            grant.GrantNumber = grantNumber;
            GrantDetailsActions.Save();
            ProcessPerformanceEvents.Load().PerformanceBanking(grantNumber, factor);
            details = grant.Open();
            var checkValue = sharesGranted * factor / 100;
            if (type == AwardType.PNQ)
            {
                Assert.That(details.OutstandingSharesAsDecimal, Is.EqualTo(checkValue));
                ProcessPerformanceEvents.Load().PerformanceNqVesting(grantNumber);
                details = grant.Open();
                Assert.That(details.ExercisableSharesAsDecimal, Is.EqualTo(checkValue));
            }
            else
            {
                Assert.That(details.CancelledSharesAsDecimal, Is.EqualTo(checkValue));
                ProcessPerformanceEvents.Load().VestWithReleaseBanking(grantNumber);
                details = grant.Open();
                Assert.That(details.VestedReleasedAsDecimal, Is.EqualTo(checkValue));
            }
        }


        [Priority(1)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSB)]
        public void ProcessOneCycleBankingMore100_TC16170_TC16180(AwardType type)
        {
            var date = DateTime.Now.AddMonths(-2);
            var factor = 150;
            var sharesGranted = 666;
            var grantNumber = GetNextName();

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                SharesGranted = sharesGranted.ToString(),
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(date),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceCycle = OneCycle,
                PerformanceAward = PerformanceAwardType.Banking.GetDescription()
            };
            var details = grant.Create(type).ActivateAndOpen();
            details.EnterGrantNumber(grantNumber);
            grant.GrantNumber = grantNumber;
            GrantDetailsActions.Save();
            ProcessPerformanceEvents.Load().PerformanceBanking(grantNumber, factor);
            details = grant.Open();
            var checkValue = sharesGranted * factor / 100;
            if (type == AwardType.PNQ)
            {
                Assert.That(details.OutstandingSharesAsDecimal, Is.EqualTo(sharesGranted));
                //CompleteCycle(PerformanceEventType.PerformanceNqVesting, grantNumber, factor);
                ProcessPerformanceEvents.Load().PerformanceNqVesting(grantNumber);
                details = grant.Open();
                Assert.That(details.ExercisableSharesAsDecimal, Is.EqualTo(checkValue));
            }
            else
            {
                Assert.That(details.OutstandingSharesAsDecimal, Is.EqualTo(0));
                //CompleteCycle(PerformanceEventType.VestWithRelease, grantNumber, factor);
                ProcessPerformanceEvents.Load().VestWithReleaseBanking(grantNumber);
                details = grant.Open();
                Assert.That(details.VestedReleasedAsDecimal, Is.EqualTo(checkValue));
            }
        }


        [Priority(1)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSB)]
        public void ProcessOneCycleBankingZero_TC16171_TC16181(AwardType type)
        {
            var date = DateTime.Now.AddMonths(-1).AddDays(-7);

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(date),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceCycle = OneCycle,
                PerformanceAward = PerformanceAwardType.Banking.GetDescription()
            };
            var details = grant.Create(type).ActivateAndOpen();
            var grantNumber = details.GrantNumber;

            ProcessPerformanceEvents.Load().PerformanceBanking(grantNumber, 0);
            details = grant.Open();
            if (type == AwardType.PNQ)
            {
                Assert.That(details.VestedBalanceAsDecimal, Is.Zero);
                Assert.That(details.ExercisableSharesAsDecimal, Is.Zero);
                ProcessPerformanceEvents.Load().CompleteCycleExpectingNoRecords(PerformanceEventType.PerformanceNqVesting, grantNumber, 0);
            }
            else
            {
                Assert.That(details.CancelledSharesAsDecimal, Is.EqualTo(grant.SharesGrantedAsDecimal));
                Assert.That(details.VestedReleasedAsDecimal, Is.Zero);
                ProcessPerformanceEvents.Load().CompleteCycleExpectingNoRecords(PerformanceEventType.VestWithRelease, grantNumber, 0);
            }
        }


        [Priority(1)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSB)]
        public void ProcessTwoCycleBankingEqual100_TC16172_TC16182(AwardType type)
        {
            var grantNumber = GetNextName();

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                SharesGranted = "664",
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddMonths(-1)),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceCycle = DoubleCycle,
                PerformanceAward = PerformanceAwardType.Banking.ToString()
            };
            var details = grant.Create(type).ActivateAndOpen();
            details.EnterGrantNumber(grantNumber);
            grant.GrantNumber = grantNumber;
            var message = GrantDetailsActions.Save();
            message.Close();

            ProcessPerformanceEvents.Load().PerformanceBanking(grantNumber, 100);
            ProcessPerformanceEvents.Load().PerformanceBanking(grantNumber, 100);
            details = grant.Open();
            Assert.That(details.VestedBalanceAsDecimal, Is.EqualTo(grant.SharesGrantedAsDecimal));
            if (type == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceNqVesting(grantNumber);
                details = grant.Open();
                Assert.That(details.ExercisableSharesAsDecimal, Is.EqualTo(grant.SharesGrantedAsDecimal));
            }
            else
            {
                ProcessPerformanceEvents.Load().VestWithReleaseBanking(grantNumber);
                details = grant.Open();
                Assert.That(details.VestedReleasedAsDecimal, Is.EqualTo(grant.SharesGrantedAsDecimal));
            }
        }


        [Priority(1)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSB)]
        public void ProcessTwoCycleBankingLess100_TC16173_TC16183(AwardType type)
        {
            var grantNumber = GetNextName();

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                SharesGranted = "664",
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddMonths(-1)),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceCycle = DoubleCycle,
                PerformanceAward = PerformanceAwardType.Banking.ToString()
            };
            var details = grant.Create(type).ActivateAndOpen();
            grant.Open();
            details.EnterGrantNumber(grantNumber);
            grant.GrantNumber = grantNumber;
            var message = GrantDetailsActions.Save();
            message.Close();
            var checkValue = 332;
            ProcessPerformanceEvents.Load().PerformanceBanking(grantNumber, 50);
            ProcessPerformanceEvents.Load().PerformanceBanking(grantNumber, 50);
            details = grant.Open();
            if (type == AwardType.PNQ)
            {
                Assert.That(details.VestedBalanceAsDecimal, Is.EqualTo(checkValue));
                ProcessPerformanceEvents.Load().PerformanceNqVesting(grantNumber);
                details = grant.Open();
                Assert.That(details.ExercisableSharesAsDecimal, Is.EqualTo(checkValue));
            }
            else
            {
                Assert.That(details.CancelledSharesAsDecimal, Is.EqualTo(checkValue));
                ProcessPerformanceEvents.Load().VestWithReleaseBanking(grantNumber);
                details = grant.Open();
                Assert.That(details.VestedReleasedAsDecimal, Is.EqualTo(checkValue));
            }
        }


        [Priority(1)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSB)]
        public void ProcessTwoCycleBankingMore100_TC16174_TC16184(AwardType type)
        {
            var date = DateTime.Now.AddMonths(-1).AddDays(-7);
            var grantNumber = GetNextName();

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                SharesGranted = "664",
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(date),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceCycle = DoubleCycle,
                PerformanceAward = PerformanceAwardType.Banking.ToString()
            };
            var details = grant.Create(type).ActivateAndOpen();
            details.EnterGrantNumber(grantNumber);
            grant.GrantNumber = grantNumber;
            GrantDetailsActions.Save();

            ProcessPerformanceEvents.Load().PerformanceBanking(grantNumber, 150);
            ProcessPerformanceEvents.Load().PerformanceBanking(grantNumber, 150);
            details = grant.Open();
            var checkValue = 996;
            Assert.That(details.VestedBalanceAsDecimal, Is.EqualTo(664));
            if (type == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceNqVesting(grantNumber);
                details = grant.Open();
                Assert.That(details.ExercisableSharesAsDecimal, Is.EqualTo(checkValue));
            }
            else
            {
                ProcessPerformanceEvents.Load().VestWithReleaseBanking(grantNumber);
                details = grant.Open();
                Assert.That(details.VestedReleasedAsDecimal, Is.EqualTo(checkValue));
            }
        }


        [Priority(1)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSB)]
        public void ProcessTwoCycleBankingZero_TC16175_TC16185(AwardType type)
        {
            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(DateTime.Now.AddMonths(-1)),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceCycle = DoubleCycle,
                PerformanceAward = PerformanceAwardType.Banking.ToString()
            };
            var details = grant.Create(type).ActivateAndOpen();
            var grantNumber = details.GrantNumber;
            ProcessPerformanceEvents.Load().CompleteCycle(PerformanceEventType.PerformanceBanking, grantNumber, 0);
            ProcessPerformanceEvents.Load().CompleteCycle(PerformanceEventType.PerformanceBanking, grantNumber, 0);
            details = grant.Open();
            if (type == AwardType.PNQ)
            {
                /*
                Assert.AreEqual("0", details.VestedBalance);
                CompleteCycle(PerformanceEventType.PerformanceNqVesting, grantNumber, 0);
                details = grant.Open();
                Assert.AreEqual("0", details.ExercisableShares);
                */

                Assert.That(details.VestedBalanceAsDecimal, Is.Zero);
                Assert.That(details.ExercisableSharesAsDecimal, Is.Zero);
                ProcessPerformanceEvents.Load().CompleteCycleExpectingNoRecords(PerformanceEventType.PerformanceNqVesting, grantNumber, 0);
            }
            else
            {
                Assert.That(details.CancelledSharesAsDecimal, Is.EqualTo(grant.SharesGrantedAsDecimal));
                Assert.That(details.VestedReleasedAsDecimal, Is.Zero);
                ProcessPerformanceEvents.Load().CompleteCycleExpectingNoRecords(PerformanceEventType.VestWithRelease, grantNumber, 0);
            }
        }

        [Test]
        [Priority(1)]
        public void ExercisePnqShares_TC16189()
        {
            var date = DateTime.Now.AddMonths(-1).AddDays(-7);
            var grantNumber = GetNextName();

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(date),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceCycle = OneCycle,
                PerformanceAward = PerformanceAwardType.Banking.GetDescription()
            };
            var details = grant.Create(AwardType.PNQ).ActivateAndOpen();
            details.EnterGrantNumber(grantNumber);
            grant.GrantNumber = grantNumber;
            GrantDetailsActions.Save();
            ProcessPerformanceEvents.Load().PerformanceBanking(grantNumber, 100);
            ProcessPerformanceEvents.Load().PerformanceNqVesting(grantNumber);
            details = grant.Open();
            Assert.That(details.ExercisableSharesAsDecimal, Is.EqualTo(grant.SharesGrantedAsDecimal));
            var page = GrantDetailsActions.NewOptionExercise();
            page.EnterExerciseDate(DateTime.Today);
            page.EnterSharesToExercise(grant.SharesGranted);
            page.SelectExerciseMode(ExerciseStatus.Transacted);
            page.SelectGrantPricePaymentMethod(SoePayments.Cashless);
            page.EnterFmvForExerciseDate(20);
            page.EnterSalePrice(20);
            page.SaveExercise();
        }

        [Test]
        [Priority(1)]
        public void DontAllowToDeleteBankingEventAfterRelease_TC30847()
        {
            var date = DateTime.Now.AddMonths(-1).AddDays(-7);
            int sharesGranted = 575;
            var factor = 100;

            var award = AwardFactory.CreatePSSB(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, FirstCycleId, date);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            // Complete a banking event
            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.PerformanceBanking(award.AwardNumber, factor);

            // Check that the banking event can be selected in the list for deletion
            BankingCycleEvents.Load();
            BankingCycleEvents.Grid.FilterReset();
            BankingCycleEvents.Grid.FilterBy(EquityTransactionsList.Column.GrantNumber, award.AwardNumber);
            Assert.That(BankingCycleEvents.Grid.Count, Is.EqualTo(1));
            Assert.True(BankingCycleEvents.Grid.IsRowSelectable(0));

            // Complete a release event
            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.VestWithReleaseBanking(award.AwardNumber);

            // Check that the banking event cannot be selected for deletion anymore
            BankingCycleEvents.Load();
            BankingCycleEvents.Grid.FilterReset();
            BankingCycleEvents.Grid.FilterBy(EquityTransactionsList.Column.GrantNumber, award.AwardNumber);
            Assert.That(BankingCycleEvents.Grid.Count, Is.EqualTo(1));
            Assert.False(BankingCycleEvents.Grid.IsRowSelectable(0));
        }

        [Test]
        [Priority(1)]
        public void CancelAndReplaceIsAvailableAfterBankingAndVesting_TC32080()
        {
            var date = DateTime.Now.AddMonths(-1).AddDays(-7);
            int sharesGranted = 575;
            var factor = 100;

            var award = AwardFactory.CreatePSSB(TestData.EquityHolderId.Aveers, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, FirstCycleId, date);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesGranted;
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, factor);
            ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);

            new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            GrantDetailsActions.CancelReplaceGrant();
        }

        [Test]
        [Priority(2)]
        public void DeletingPnqVestingEvents_TC31289()
        {
            // Create a PNQ grant
            var award = AwardFactory.CreatePNQ(TestData.EquityHolderId.Aveers, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process a banking event and a vesting event
            ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 100);
            ProcessPerformanceEvents.Load().PerformanceNqVesting(award.AwardNumber);

            // The banking event should not be deletable because there is a vesting event
            BankingCycleEvents.Load();
            BankingCycleEvents.Grid.FilterReset();
            BankingCycleEvents.Grid.FilterBy(BankingCycleEvents.Column.GrantNumber, award.AwardNumber);
            Assert.That(BankingCycleEvents.Grid.Count, Is.EqualTo(1));
            Assert.That(BankingCycleEvents.Grid.IsRowSelectable(0), Is.False);

            // Delete the vesting event
            PnqVestingEvents.Load();
            PnqVestingEvents.Grid.FilterReset();
            PnqVestingEvents.Grid.FilterBy(PnqVestingEvents.Column.GrantNumber, award.AwardNumber);
            Assert.That(PnqVestingEvents.Grid.Count, Is.EqualTo(1));
            Assert.That(PnqVestingEvents.Grid.IsRowSelectable(0), Is.True);
            PnqVestingEvents.Grid.SelectRow(0);
            PnqVestingEvents.Actions.DeleteSelectedAndConfirm();

            // Once the vesting event is deleted, the banking event should also become deletable
            BankingCycleEvents.Load();
            BankingCycleEvents.Grid.FilterReset();
            BankingCycleEvents.Grid.FilterBy(BankingCycleEvents.Column.GrantNumber, award.AwardNumber);
            Assert.That(BankingCycleEvents.Grid.Count, Is.EqualTo(1));
            Assert.That(BankingCycleEvents.Grid.IsRowSelectable(0), Is.True);
            BankingCycleEvents.Grid.SelectRow(0);
            BankingCycleEvents.Actions.DeleteSelectedAndConfirm();
        }

        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUM)]
        public void DeletePerformanceEventAndProcessAgain_TC30784(AwardType awardType)
        {
            // Create an award
            var award = AwardFactory.CreateAward(awardType, TestData.EquityHolderId.Aveers, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process Vest with Release
            ProcessPerformanceEvents.Reload().VestWithReleaseMultiplier(award.AwardNumber, 100);

            // Delete the transaction
            EquityTransactionsList.Load().FilterByGrantNumberAndTransactionType(award.AwardNumber, TransactionType.FullRSTax);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(1));
            EquityTransactionsList.Grid.SelectRow(0);
            EquityTransactionsList.Actions.DeleteSelectedAndConfirm();

            // Process Vest with Release again
            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 100);
        }

        [Priority(2)]
        [TestCase(AwardType.PSSM, null)]
        [TestCase(AwardType.PSUM, null)]
        [TestCase(AwardType.PSSM, "Rank and File")]
        [TestCase(AwardType.PSUM, "Rank and File")]
        public void AwardLabelsOnProcessPerformanceEventPage_TC24304(AwardType awardType, string label)
        {
            var awardNumber = GetNextName();

            // Create an award
            var grantDetailsPage = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = TestData.PlanName.OptionPlan,
                GrantDate = DiabloHelper.Date(DateTime.Today.AddMonths(-7)),
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceCycle = TestData.PerformanceCycleName.OneMonthCycle,
            }.Create(awardType).ActivateAndOpen();
            if (!string.IsNullOrEmpty(label))
                grantDetailsPage.SetAwardLabels(label);
            grantDetailsPage.EnterGrantNumber(awardNumber);
            grantDetailsPage.Actions.Save();

            // Start processing Vest with Release
            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.VestWithRelease);
            ProcessPerformanceEvents.EnterFromVestBeginDate(DateTime.Today.AddYears(-50));
            ProcessPerformanceEvents.EnterToVestBeginDate(DateTime.Today.AddYears(50));
            ProcessPerformanceEvents.SelectPerformanceModel(PerformanceAwardType.Multiplier);
            ProcessPerformanceEvents.EnterPerformanceFactor(100);
            ProcessPerformanceEvents.ViewRecords();
            ProcessPerformanceEvents.FilterByGrantNumber(awardNumber);

            // Check the value in the Award Labels column
            Assert.That(ProcessPerformanceEvents.Grid.Count, Is.EqualTo(1), "The award is not in the list of awards available for Vest With Release");
            ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.AwardLabels);
            var awardLabels = ProcessPerformanceEvents.Grid.GetColumn(ProcessPerformanceEvents.Column.AwardLabels).Single();
            if (string.IsNullOrEmpty(label))
                Assume.That(awardLabels, Is.Empty, "Bug 35335:UX - Award Labels On Process Performance Event Page");
            else
                Assert.That(awardLabels, Does.Contain(label));
        }

        [TestCase(AwardType.PSUM, 75)]
        [TestCase(AwardType.PSUM, 125)]
        [TestCase(AwardType.PSSM, 75)]
        [TestCase(AwardType.PSSM, 125)]
        public void ShowNumberOfSharesWhenProcessingPerformanceVesting_TC24305(AwardType awardType, decimal performanceFactor)
        {
            var sharesGranted = 180;
            var expectedSharesEarned = sharesGranted * performanceFactor / 100;

            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, TestData.EquityHolderId.Aveers, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle, DateTime.Today.AddMonths(-6));
            award.SharesGranted = sharesGranted;
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessPerformanceEvents.Reload();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.VestWithRelease);
            ProcessPerformanceEvents.SelectPerformanceModel(PerformanceAwardType.Multiplier);
            ProcessPerformanceEvents.EnterPerformanceFactor(performanceFactor);
            ProcessPerformanceEvents.EnterFromVestBeginDate(DateTime.Today.AddYears(-15));
            ProcessPerformanceEvents.EnterToVestBeginDate(DateTime.Today.AddYears(15));
            ProcessPerformanceEvents.ViewRecords();

            ProcessPerformanceEvents.FilterByGrantNumber(award.AwardNumber);
            ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.GrantNumber);
            Assert.That(ProcessPerformanceEvents.Grid.GetData().AsEnumerable().Single().
                StringField(ProcessPerformanceEvents.Column.GrantNumber),
                Is.EqualTo(award.AwardNumber));
            ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.TargetSharesAwarded);
            Assert.That(ProcessPerformanceEvents.Grid.GetData().AsEnumerable().Single().
                DecimalField(ProcessPerformanceEvents.Column.TargetSharesAwarded),
                Is.EqualTo(award.SharesGranted));
            ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.TargetSharesScheduledToVest);
            Assert.That(ProcessPerformanceEvents.Grid.GetData().AsEnumerable().Single().
                DecimalField(ProcessPerformanceEvents.Column.TargetSharesScheduledToVest),
                Is.EqualTo(award.SharesGranted));
            ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.NoOfSharesToBeEarnedAndVesting);
            Assert.That(ProcessPerformanceEvents.Grid.GetData().AsEnumerable().Single().
                DecimalField(ProcessPerformanceEvents.Column.NoOfSharesToBeEarnedAndVesting),
                Is.EqualTo(expectedSharesEarned));
            ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.NoOfSharesToCancel);
            Assert.That(ProcessPerformanceEvents.Grid.GetData().AsEnumerable().Single().
                DecimalField(ProcessPerformanceEvents.Column.NoOfSharesToCancel),
                Is.EqualTo(performanceFactor > 100 ? 0 : sharesGranted - expectedSharesEarned));
            ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.NoOfIncrementalShares);
            Assert.That(ProcessPerformanceEvents.Grid.GetData().AsEnumerable().Single().
                DecimalField(ProcessPerformanceEvents.Column.NoOfIncrementalShares),
                Is.EqualTo(performanceFactor < 100 ? 0 : expectedSharesEarned - sharesGranted));
        }

        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.CPSUB)]
        public void DontAllowToCreateMultiTrancheBankingAward(AwardType awardType)
        {
            // Create a performance cycle matching the Four Years 25% vesting template
            var vestingTemplate = ApiClient.GetVestingTemplate(TestData.VestingTemplateId.FourYear25);
            var cycle = PerformanceCycleFactory.CreatePerformanceCycle(ApiClient.GetPlan(TestData.PlanId.OptionPlan), vestingTemplate, GetNextName());
            cycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            var page = NewGrantParticipant.Reload().Select(equityHolder.EquityHolderCode).Next();

            page.SelectGrantType(awardType);
            Assert.That(page.VestingTemplateOptions, Does.Not.Contain(TestData.VestingTemplateName.FourYear25));
        }

        [TestCase(AwardType.PSUM, 60)]
        [TestCase(AwardType.PSSM, 60)]
        [TestCase(AwardType.CPSUM, 60)]
        [TestCase(AwardType.PSUM, 130)]
        [TestCase(AwardType.PSSM, 130)]
        [TestCase(AwardType.CPSUM, 130)]
        public void ReleasingMultiTranchePerformanceAward(AwardType awardType, decimal performanceFactor)
        {
            var awardDate = new DateTime(2013, 8, 15);
            var sharesPerTranche = 250;
            var expectedSharesIssuedPerTranche = sharesPerTranche * performanceFactor / 100m;

            // Create a participant without residence address (to ensure there will be no taxes)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IPerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesPerTranche * 4;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process vesting
            if (awardType.IsCashSettled())
                ProcessPerformanceEvents.Load().CpsuPayoutWithReleaseMultiplier(award.AwardNumber, performanceFactor);
            else
                ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, performanceFactor);

            // Open Transactions tab in the award details and verify the number of shares issued
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();
            var taxableEventRows = awardTransactionsPage.TaxableEventsGrid.GetData().AsEnumerable();
            var eventShares = taxableEventRows.Where(r => r.EnumField<TaxEventType>("Event Type") == TaxEventType.VestWithRelease || r.EnumField<TaxEventType>("Event Type") == TaxEventType.CPSUPayoutWithRelease)
                .Select(r => r.DecimalField("Award Shares Taxed"));
            var securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            var securityShares = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.RestrictedStock)
                .Select(r => r.DecimalField("Shares Issued"));

            Assert.Multiple(() =>
            {
                Assert.That(eventShares, Is.EquivalentTo(Enumerable.Repeat(expectedSharesIssuedPerTranche, 4)), "Award Shares Taxed");

                if (awardType.IsCashSettled())
                    Assert.That(securityShares, Is.Empty);
                else
                    Assert.That(securityShares.Sum(), Is.EqualTo(expectedSharesIssuedPerTranche * 4), "Shares Issued: " + string.Join("; ", securityShares));
            });

            // Open the transaction detail page and verify the number of shares
            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, awardType.IsCashSettled() ? TransactionType.CPSUPayout : TransactionType.FullRSTax);
            Assert.Multiple(() =>
            {
                Assert.That(transactionPage.GrantNumber, Is.EqualTo(award.AwardNumber), "Grant Number");
                Assert.That(transactionPage.SharesGrantedAsDecimal, Is.EqualTo(award.SharesGranted), "Shares Granted");
                Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesIssuedPerTranche), "Event Shares");
                if (!awardType.IsCashSettled())
                {
                    Assert.That(transactionPage.PerformanceFactorAsDecimal, Is.EqualTo(performanceFactor), "Performance Factor");
                    Assert.That(transactionPage.PerformanceSharesCancelledAsDecimal, Is.EqualTo(Math.Max(0, sharesPerTranche - expectedSharesIssuedPerTranche)), "Performance Shares Cancelled");
                    Assert.That(transactionPage.IncrementalSharesAsDecimal, Is.EqualTo(Math.Max(0, expectedSharesIssuedPerTranche - sharesPerTranche)), "Incremental Shares");
                }
            });
        }

        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PSSM)]
        //[TestCase(AwardType.PSUB)]
        //[TestCase(AwardType.PSSB)]
        public void MultiTranchePerformanceVestingWithDifferentFactors(AwardType awardType)
        {
            var awardDate = new DateTime(2013, 8, 15);
            var sharesPerTranche = 250;
            var performanceFactors = new[] { 80, 90, 120, 130 };
            var expectedSharesIssued = performanceFactors.Select(f => sharesPerTranche * f / 100m).ToArray();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IPerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesPerTranche * 4;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var trancheDates = award.VestingSchedules.Single().VestingSegments.Select(vs => vs.VestDate).ToArray();

            // Process vesting
            for (int trancheIndex = 0; trancheIndex < 4; ++trancheIndex)
                ProcessPerformanceEvents.Reload().VestWithReleaseMultiplier(award.AwardNumber, performanceFactors[trancheIndex], trancheDates[trancheIndex], trancheDates[trancheIndex]);

            // Open Transactions tab in the award details and verify the number of shares issued
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();
            var taxableEventRows = awardTransactionsPage.TaxableEventsGrid.GetData().AsEnumerable();
            var eventShares = taxableEventRows.Where(r => r.EnumField<TaxEventType>("Event Type") == TaxEventType.VestWithRelease || r.EnumField<TaxEventType>("Event Type") == TaxEventType.CPSUPayoutWithRelease)
                .Select(r => r.DecimalField("Award Shares Taxed"));
            var securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            var securityShares = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.RestrictedStock)
                .Select(r => r.DecimalField("Shares Issued"));

            Assert.Multiple(() =>
            {
                Assert.That(eventShares, Is.EqualTo(expectedSharesIssued), "Award Shares Taxed");
                Assert.That(securityShares.Sum(), Is.EqualTo(expectedSharesIssued.Sum()), "Shares Issued: " + string.Join("; ", securityShares));
            });

            // Open the detail page for each transaction and verify the number of shares
            Assert.Multiple(() =>
            {
                for (int trancheIndex = 0; trancheIndex < 4; ++trancheIndex)
                {
                    EquityTransactionsList.Load();
                    EquityTransactionsList.FilterByGrantNumber(award.AwardNumber);
                    //EquityTransactionsList.Grid.SortBy(EquityTransactionsList.Column.EventDate, UiGrid.SortMode.Ascending);
                    Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(4), "Grid.Count");
                    //var transactionPage = EquityTransactionsList.OpenTransactionDetails(trancheIndex);
                    var transactionPage = EquityTransactionsList.OpenTransactionWhere(row => DiabloHelper.ParseDate(row[EquityTransactionsList.Column.EventDate]) == trancheDates[trancheIndex]);
                    Assert.That(transactionPage.GrantNumber, Is.EqualTo(award.AwardNumber), $"Tranche {trancheIndex + 1} - Grant Number");
                    Assert.That(transactionPage.SharesGrantedAsDecimal, Is.EqualTo(award.SharesGranted), $"Tranche {trancheIndex + 1} - Shares Granted");
                    Assert.That(transactionPage.ScheduledDateAsDateTime, Is.EqualTo(trancheDates[trancheIndex]), $"Tranche {trancheIndex + 1} - Scheduled Date");
                    Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesIssued[trancheIndex]), $"Tranche {trancheIndex + 1} - Event Shares");
                    Assert.That(transactionPage.PerformanceFactorAsDecimal, Is.EqualTo(performanceFactors[trancheIndex]), $"Tranche {trancheIndex + 1} - Performance Factor");
                    Assert.That(transactionPage.PerformanceSharesCancelledAsDecimal, Is.EqualTo(Math.Max(0, sharesPerTranche - expectedSharesIssued[trancheIndex])), $"Tranche {trancheIndex + 1} - Performance Shares Cancelled");
                    Assert.That(transactionPage.IncrementalSharesAsDecimal, Is.EqualTo(Math.Max(0, expectedSharesIssued[trancheIndex] - sharesPerTranche)), $"Tranche {trancheIndex + 1} - Incremental Shares");
                }
            });
        }

        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSSB)]
        public void MultiMetricPerformanceVestingWithDifferentFactors(AwardType awardType)
        {
            var awardDate = new DateTime(2016, 2, 10);
            var sharesPerTranche = 320;
            var performanceFactors = new[] { new[] { 60, 70 }, new[] { 80, 130 }, new[] { 120, 90 }, new[] { 140, 110 } };
            var expectedSharesIssued = performanceFactors.Select(ff => ff.Select(f => sharesPerTranche * f / 100m).ToArray()).ToArray();
            var expectedSharesCancelled = expectedSharesIssued.Select(ss => ss.Select(s => Math.Max(0, sharesPerTranche - s)).ToArray()).ToArray();
            var expectedSharesIncremental = expectedSharesIssued.Select(ss => ss.Select(s => Math.Max(0, s - sharesPerTranche)).ToArray()).ToArray();
            var expectedTotalSharesIssued = expectedSharesIssued.Sum(x => x.Sum());
            var expectedTotalSharesCancelled = expectedSharesCancelled.Sum(x => x.Sum());
            var expectedTotalSharesIncremental = expectedSharesIncremental.Sum(x => x.Sum());

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a performance cycle
            var metrics = new List<PerformanceMetricSegment>() {
                new PerformanceMetricSegment
                {
                    MetricNumber = 1,
                    MetricName = "Metric A",
                    PercentOfCycleSegmentShares = 50,
                    MinimumPerformanceFactor = 10,
                    MaximumPerformanceFactor = 500
                },
                new PerformanceMetricSegment
                {
                    MetricNumber = 2,
                    MetricName = "Metric B",
                    PercentOfCycleSegmentShares = 50,
                    MinimumPerformanceFactor = 10,
                    MaximumPerformanceFactor = 500
                }
            };
            var performanceCycleSegments = Enumerable.Range(1, 4).Select(i =>
                new PerformanceCycleSegment
                {
                    CycleNumber = i,
                    Time = 1,
                    Unit = "Quarter(s)",
                    PercentSharesGranted = 25,
                    PerformanceMetricSegments = metrics
                }
            );
            var performanceCycle = new PerformanceCycleParameter()
            {
                PerformanceAwardType = PerformanceAwardType.Banking,
                CycleScheduleName = GetNextName(),
                UseGrantDateForCycleStartFlag = "Y",
                CycleStartDate = null,
                StockOptionPlans = new Dictionary<int, string> { { plan.Id, plan.PlanName } },
                PerformanceCycleSegments = performanceCycleSegments.ToList()
            };
            performanceCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(performanceCycle);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IPerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, performanceCycle.Id, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesPerTranche * 8;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var cycleEndDates = award.PerformanceCycleSegments.Select(pcs => pcs.CycleEndDate).ToArray();

            // Process vesting
            for (int cycleIndex = 0; cycleIndex < 4; ++cycleIndex)
            {
                for (int metricIndex = 0; metricIndex < 2; ++metricIndex)
                {
                    ProcessPerformanceEvents.Reload();
                    ProcessPerformanceEvents.SelectEventType(PerformanceEventType.PerformanceBanking);
                    ProcessPerformanceEvents.ClearCycleDateRange();
                    ProcessPerformanceEvents.EnterPerformanceFactor(performanceFactors[cycleIndex][metricIndex]);
                    ProcessPerformanceEvents.ViewRecords();
                    ProcessPerformanceEvents.FilterByGrantNumber(award.AwardNumber);
                    ProcessPerformanceEvents.Grid.FilterBy(ProcessPerformanceEvents.Column.MetricName, metrics[metricIndex].MetricName);
                    var numSelected = ProcessPerformanceEvents.Grid.SelectAllWhere(row => DiabloHelper.ParseDate(row[ProcessPerformanceEvents.Column.EndDate]) == cycleEndDates[cycleIndex]);
                    Assert.That(numSelected, Is.EqualTo(1));
                    ProcessPerformanceEvents.Actions.ProcessSelectedAndConfirm();
                }
            }
            ProcessPerformanceEvents.Reload().VestWithReleaseBanking(award.AwardNumber);

            // Open Transactions tab in the award details and verify the number of shares issued
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();
            var taxableEventRows = awardTransactionsPage.TaxableEventsGrid.GetData().AsEnumerable();
            var eventShares = taxableEventRows.Where(r => r.EnumField<TaxEventType>("Event Type") == TaxEventType.VestWithRelease || r.EnumField<TaxEventType>("Event Type") == TaxEventType.CPSUPayoutWithRelease)
                .Select(r => r.DecimalField("Award Shares Taxed"));
            var securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            var securityShares = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.RestrictedStock)
                .Select(r => r.DecimalField("Shares Issued"));

            Assert.Multiple(() =>
            {
                Assert.That(eventShares, Is.EqualTo(new[] { expectedTotalSharesIssued }), "Award Shares Taxed");
                Assert.That(securityShares.Sum(), Is.EqualTo(expectedTotalSharesIssued), "Shares Issued");
            });

            // Open the detail page for the taxable event and verify the number of shares
            EquityTransactionsList.Load();
            EquityTransactionsList.FilterByGrantNumber(award.AwardNumber);
            Assert.That(EquityTransactionsList.Grid.Count, Is.EqualTo(1), "Grid.Count");
            var transactionPage = EquityTransactionsList.OpenTransactionDetails();
            Assert.That(transactionPage.GrantNumber, Is.EqualTo(award.AwardNumber), $"Grant Number");
            Assert.That(transactionPage.SharesGrantedAsDecimal, Is.EqualTo(award.SharesGranted), $"Shares Granted");
            Assert.That(transactionPage.ScheduledDateAsDateTime, Is.EqualTo(cycleEndDates.Last()), $"Scheduled Date");
            Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedTotalSharesIssued), $"Event Shares");
            //Assert.That(transactionPage.PerformanceFactorAsDecimal, Is.EqualTo(), $"Performance Factor");
            Assert.That(transactionPage.PerformanceSharesCancelledAsDecimal, Is.EqualTo(expectedTotalSharesCancelled), $"Performance Shares Cancelled");
            Assert.That(transactionPage.IncrementalSharesAsDecimal, Is.EqualTo(expectedTotalSharesIncremental), $"Incremental Shares");

            BankingCycleEvents.Load();
            BankingCycleEvents.Grid.FilterReset(BankingCycleEvents.Column.GrantNumber, award.AwardNumber);
            Assert.That(BankingCycleEvents.Grid.Count, Is.EqualTo(8), "Grid.Count");
            var gridEventTargetShares = BankingCycleEvents.Grid.GetColumnOfDecimals(BankingCycleEvents.Column.EventTargetShares);
            var gridPerformanceFactor = BankingCycleEvents.Grid.GetColumnOfDecimals(BankingCycleEvents.Column.FinalPerfFactor);
            var gridCancelledShares = BankingCycleEvents.Grid.GetColumnOfDecimals(BankingCycleEvents.Column.CancelledShares);
            var gridIncrementalShares = BankingCycleEvents.Grid.GetColumnOfDecimals(BankingCycleEvents.Column.IncrementalShares);
            var gridEarnedShares = BankingCycleEvents.Grid.GetColumnOfDecimals(BankingCycleEvents.Column.SharesAfterFactorApplied);

            Assert.That(gridEventTargetShares, Is.All.EqualTo(sharesPerTranche));
            Assert.Multiple(() =>
            {
                for (int cycleIndex = 0; cycleIndex < 4; ++cycleIndex)
                {
                    for (int metricIndex = 0; metricIndex < 2; ++metricIndex)
                    {
                        var rowIndex = BankingCycleEvents.Grid.IndexOf(row => row[BankingCycleEvents.Column.MetricName] == metrics[metricIndex].MetricName && DiabloHelper.ParseDate(row[BankingCycleEvents.Column.EndDate]) == cycleEndDates[cycleIndex]);
                        Assert.That(gridPerformanceFactor[rowIndex], Is.EqualTo(performanceFactors[cycleIndex][metricIndex]));
                        Assert.That(gridCancelledShares[rowIndex], Is.EqualTo(expectedSharesCancelled[cycleIndex][metricIndex]));
                        Assert.That(gridIncrementalShares[rowIndex], Is.EqualTo(expectedSharesIncremental[cycleIndex][metricIndex]));
                        Assert.That(gridEarnedShares[rowIndex], Is.EqualTo(expectedSharesIssued[cycleIndex][metricIndex]));
                    }
                }
            });
        }

        [TestCase(AwardType.PSSB, 100, 100, 75, 125)]
        [TestCase(AwardType.PSSB, 75, 140, 100, 100)]
        [TestCase(AwardType.PSSB, 75, 80, 85, 90)]
        [TestCase(AwardType.PSSB, 90, 130, 85, 90)]
        [TestCase(AwardType.PSSB, 95, 85, 90, 90)]
        [TestCase(AwardType.PSSB, 140, 120, 130, 150)]
        [TestCase(AwardType.PSSB, 90)]
        [TestCase(AwardType.PSSB, 120)]
        public void MultiCyclePerformanceBankingSecurityTransactions(AwardType awardType, params int[] performanceFactors)
        {
            var awardDate = new DateTime(2016, 2, 10);
            var numSegments = performanceFactors.Length;
            var sharesPerSegment = 1000;
            var expectedSharesEarned = performanceFactors.Select(f => sharesPerSegment * f / 100m).ToArray();
            var expectedTotalSharesIssued = expectedSharesEarned.Sum();
            var expectedPurchases = performanceFactors.Where(pf => pf < 100)
                .Select(pf => sharesPerSegment * (100 - pf) / 100m).ToArray();

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a performance cycle
            var performanceCycle =
                PerformanceCycleFactory.CreatePerformanceCycleSingleMetricMultipleSegments(plan.Id, plan.PlanName,
                    1, "Quarter(s)", numSegments, GetNextName());
            performanceCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(performanceCycle);
            var metricName = performanceCycle.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricName;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IPerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, performanceCycle.Id, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesPerSegment * numSegments;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var cycleEndDates = award.PerformanceCycleSegments.Select(pcs => pcs.CycleEndDate).ToArray();

            // Process banking and vesting
            for (int cycleIndex = 0; cycleIndex < numSegments; ++cycleIndex)
            {
                ProcessPerformanceEvents.Reload();
                ProcessPerformanceEvents.SelectEventType(PerformanceEventType.PerformanceBanking);
                ProcessPerformanceEvents.ClearCycleDateRange();
                ProcessPerformanceEvents.EnterPerformanceFactor(performanceFactors[cycleIndex]);
                ProcessPerformanceEvents.ViewRecords();
                ProcessPerformanceEvents.FilterByGrantNumber(award.AwardNumber);
                ProcessPerformanceEvents.Grid.FilterBy(ProcessPerformanceEvents.Column.MetricName, metricName);
                var numSelected = ProcessPerformanceEvents.Grid.SelectAllWhere(row => DiabloHelper.ParseDate(row[ProcessPerformanceEvents.Column.EndDate]) == cycleEndDates[cycleIndex]);
                Assert.That(numSelected, Is.EqualTo(1));
                ProcessPerformanceEvents.Actions.ProcessSelectedAndConfirm();
            }
            ProcessPerformanceEvents.Reload().VestWithReleaseBanking(award.AwardNumber);

            // Open Transactions tab in the award details and verify the number of shares issued
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();
            var taxableEventRows = awardTransactionsPage.TaxableEventsGrid.GetData().AsEnumerable();
            var eventShares = taxableEventRows.Where(r => r.EnumField<TaxEventType>("Event Type") == TaxEventType.VestWithRelease || r.EnumField<TaxEventType>("Event Type") == TaxEventType.CPSUPayoutWithRelease)
                .Select(r => r.DecimalField("Award Shares Taxed")).ToArray();
            var securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            var activeSharesIssued = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.RestrictedStock)
                .Select(r => r.DecimalField("Shares Issued")).ToArray();
            var purchases = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.Purchase)
                .Select(r => r.DecimalField("Shares Issued")).ToArray();

            Assert.Multiple(() =>
            {
                Assert.That(eventShares, Is.EqualTo(new[] { expectedTotalSharesIssued }), "Award Shares Taxed");
                Assert.That(activeSharesIssued.Sum(), Is.EqualTo(expectedTotalSharesIssued), "Shares Issued");
                Assert.That(purchases, Is.EqualTo(expectedPurchases), "Award Shares Taxed");
            });
        }

        [Test]
        [Priority(2)]
        public void PerformanceBankingAtZeroPercent_TC45320()
        {
            var awardDate = new DateTime(2016, 2, 10);
            var sharesPerTranche = 125;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a performance cycle
            var performanceCycle =
                PerformanceCycleFactory.CreatePerformanceCycleSingleMetricMultipleSegments(plan.Id, plan.PlanName,
                    1, "Quarter(s)", 4, GetNextName());
            performanceCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(performanceCycle);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = (IPerformanceRestrictedAward)AwardFactory.CreateAward(AwardType.PSSB, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, performanceCycle.Id, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesPerTranche * 4;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var cycleEndDates = award.PerformanceCycleSegments.Select(pcs => pcs.CycleEndDate).ToArray();

            // Process a banking event at 0%
            ProcessPerformanceEvents.Reload();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.PerformanceBanking);
            ProcessPerformanceEvents.ClearCycleDateRange();
            ProcessPerformanceEvents.EnterPerformanceFactor(0);
            ProcessPerformanceEvents.ViewRecords();
            ProcessPerformanceEvents.FilterByGrantNumber(award.AwardNumber);
            ProcessPerformanceEvents.Grid.FilterBy(ProcessPerformanceEvents.Column.MetricName, performanceCycle.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricName);
            var numSelected = ProcessPerformanceEvents.Grid.SelectAllWhere(row => DiabloHelper.ParseDate(row[ProcessPerformanceEvents.Column.EndDate]) == cycleEndDates[0]);
            Assert.That(numSelected, Is.EqualTo(1));
            ProcessPerformanceEvents.Actions.ProcessSelectedAndConfirm();

            // Open Transactions tab in the award details
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, AwardType.PSSB, award.Id, SecuredPage).Load();
            var securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();

            // Check the security transaction grid
            Assert.That(securityTransactionRows, Has.Exactly(3).Items);
            Assert.That(securityTransactionRows, Has.One.Matches<DataRow>(r =>
                    r.EnumField<IssueStatus>("Status") == IssueStatus.Repurchased &&
                    r.EnumField<IssueType>("Type") == IssueType.RestrictedStock &&
                    r.DecimalField("Shares Issued") == sharesPerTranche * 4),
                "The initial security issuance must be repurchased");
            Assert.That(securityTransactionRows, Has.One.Matches<DataRow>(r =>
                    r.EnumField<IssueStatus>("Status") == IssueStatus.Active &&
                    r.EnumField<IssueType>("Type") == IssueType.Purchase &&
                    r.DecimalField("Shares Issued") == sharesPerTranche),
                "There must be a purchase of the shares from the first tranche");
            Assert.That(securityTransactionRows, Has.One.Matches<DataRow>(r =>
                    r.EnumField<IssueStatus>("Status") == IssueStatus.Active &&
                    r.EnumField<IssueType>("Type") == IssueType.RestrictedStock &&
                    r.DecimalField("Shares Issued") == sharesPerTranche * 3),
                "There must be an active security transaction for the remaining shares");

            // Delete the banking event
            BankingCycleEvents.Load();
            BankingCycleEvents.Grid.FilterReset(BankingCycleEvents.Column.GrantNumber, award.AwardNumber);
            Assert.That(BankingCycleEvents.Grid.Count, Is.EqualTo(1));
            Assert.That(BankingCycleEvents.Grid.IsRowSelectable(0), Is.True);
            BankingCycleEvents.Grid.SelectRow(0);
            BankingCycleEvents.Actions.DeleteSelectedAndConfirm();

            // Go back to the Transactions tab
            awardTransactionsPage = new GrantDetailsTransactions(Driver, AwardType.PSSB, award.Id, SecuredPage).Load();
            securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();

            // Check the security transaction grid again
            Assert.That(securityTransactionRows, Has.Exactly(1).Items);
            Assert.That(securityTransactionRows, Has.One.Matches<DataRow>(r =>
                    r.EnumField<IssueStatus>("Status") == IssueStatus.Active &&
                    r.EnumField<IssueType>("Type") == IssueType.RestrictedStock &&
                    r.DecimalField("Shares Issued") == sharesPerTranche * 4),
                "The initial security issuance must be active");
        }

        [TestCase(91, 85, 70, 95)]
        [TestCase(120, 85, 70, 111)]
        [TestCase(120, 125, 130, 80)]
        public void PerformanceBankingDeletion(params int[] performanceFactors)
        {
            var awardDate = new DateTime(2016, 2, 10);
            var numSegments = performanceFactors.Length;
            var sharesPerSegment = 300;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a performance cycle
            var performanceCycle =
                PerformanceCycleFactory.CreatePerformanceCycleSingleMetricMultipleSegments(plan.Id, plan.PlanName,
                    1, "Quarter(s)", numSegments, GetNextName());
            performanceCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(performanceCycle);
            var metricName = performanceCycle.PerformanceCycleSegments.First().PerformanceMetricSegments.First().MetricName;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreatePSSB(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, performanceCycle.Id, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesPerSegment * numSegments;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process all banking events
            for (int cycleIndex = 0; cycleIndex < numSegments; ++cycleIndex)
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, new[] { metricName }, performanceFactors[cycleIndex]);

            // Delete the banking events one by one and check the remaining security transactions after each deletion
            for (var eventIndexToDelete = 3; eventIndexToDelete >= 0; --eventIndexToDelete)
            {
                BankingCycleEvents.Load();
                BankingCycleEvents.Grid.FilterReset(BankingCycleEvents.Column.GrantNumber, award.AwardNumber);
                Assert.That(BankingCycleEvents.Grid.Count, Is.EqualTo(eventIndexToDelete + 1));
                Assert.That(BankingCycleEvents.Grid.IsRowSelectable(eventIndexToDelete), Is.True);
                BankingCycleEvents.Grid.SelectRow(eventIndexToDelete);
                BankingCycleEvents.Actions.DeleteSelectedAndConfirm();

                var awardTransactionsPage = new GrantDetailsTransactions(Driver, AwardType.PSSB, award.Id, SecuredPage).Load();
                var securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
                var activeSharesIssued = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.RestrictedStock)
                    .Select(r => r.DecimalField("Shares Issued")).ToArray();
                var purchases = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.Purchase)
                    .Select(r => r.DecimalField("Shares Issued")).ToArray();

                var remainingPerformanceFactors = performanceFactors.Take(eventIndexToDelete).ToArray();
                var expectedPurchases = remainingPerformanceFactors.Where(pf => pf < 100).Select(pf => sharesPerSegment * (100 - pf) / 100m).ToArray();
                Assert.That(purchases, Is.EqualTo(expectedPurchases));
                Assert.That(activeSharesIssued.Sum(), Is.EqualTo(sharesPerSegment * numSegments - expectedPurchases.Sum()));
            }
        }

        [TestCase(91, 85, 70, 95)]
        [TestCase(90, 115, 120, 70)]
        [TestCase(120, 125, 130, 80)]
        [TestCase(115)]
        [TestCase(85)]
        public void PssbVestWithReleaseWithholdToCover(params int[] performanceFactors)
        {
            var awardDate = new DateTime(2016, 2, 10);
            var numSegments = performanceFactors.Length;
            var sharesPerSegment = 500;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares, GetNextName());
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a performance cycle
            var performanceCycle =
                PerformanceCycleFactory.CreatePerformanceCycleSingleMetricMultipleSegments(plan.Id, plan.PlanName,
                    1, "Quarter(s)", numSegments, GetNextName());
            performanceCycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(performanceCycle);

            // Create a tax item
            var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.Utah);
            taxItem.Name = GetNextName();
            taxItem.AddRate(DateTime.Today.AddYears(-10), 5);
            taxItem.Id = TestTemporaryEntities.CreateTaxItemForTransactionType(taxItem, "FullRSTax");

            // Create a participant the tax item applies to
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.WithAddress(AddressType.Residential, taxItem.Country, taxItem.StateOrProvince);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreatePSSB(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, performanceCycle.Id, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = sharesPerSegment * numSegments;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Set tax election for Vest with Release to Withhold to Cover
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            // Process all banking events
            for (int cycleIndex = 0; cycleIndex < numSegments; ++cycleIndex)
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, performanceFactors[cycleIndex]);

            // Open award details and look at the number of shares issued
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, AwardType.PSSB, award.Id, SecuredPage).Load();
            var securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            var activeSharesIssued = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.RestrictedStock)
                .Select(r => r.DecimalField("Shares Issued")).ToArray();
            var purchases = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.Purchase)
                .Select(r => r.DecimalField("Shares Issued")).ToArray();

            // At this point, the banking cancellations should be repurchased, but not the WTC cancellation.
            // Also, the incremental shares shouldn't be issued yet. See the Bug 34968.
            var expectedPurchasesAfterBanking = performanceFactors.Where(pf => pf < 100).Select(pf => sharesPerSegment * (100 - pf) / 100m).ToArray();
            Assert.That(purchases, Is.EqualTo(expectedPurchasesAfterBanking));
            Assert.That(activeSharesIssued.Sum(), Is.EqualTo(sharesPerSegment * numSegments - expectedPurchasesAfterBanking.Sum()));

            // All the banking cancellations should be in the cancellation list
            var awardCancellationsPage = new GrantDetailsCancellations(Driver, AwardType.PSSB, award.Id, SecuredPage).Load();
            Assert.That(awardCancellationsPage.Items.Select(x => x.SharesCancelled), Is.EqualTo(expectedPurchasesAfterBanking));

            // Process Vest with Release
            ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);

            // Find the number of shares withheld
            EquityTransactionsList.Load();
            var transactionDetails = EquityTransactionsList.OpenTransaction(award.AwardNumber);
            var sharesWithheld = transactionDetails.SharesWithheldAsDecimal;
            Assert.That(sharesWithheld, Is.Positive);

            // Open award details and look at the number of shares issued again
            awardTransactionsPage = new GrantDetailsTransactions(Driver, AwardType.PSSB, award.Id, SecuredPage).Load();
            securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            activeSharesIssued = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.RestrictedStock)
                .Select(r => r.DecimalField("Shares Issued")).ToArray();
            purchases = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.Purchase)
                .Select(r => r.DecimalField("Shares Issued")).ToArray();

            // Now the WTC shares should be repurchased and incremental shared issued
            var expectedPurchasesAfterVesting = expectedPurchasesAfterBanking.Concat(new[] { sharesWithheld });
            var expectedIncrementalShares = performanceFactors.Where(pf => pf > 100).Select(pf => sharesPerSegment * (pf - 100) / 100m).Sum();
            var expectedTotalSharesIssued = sharesPerSegment * numSegments - expectedPurchasesAfterVesting.Sum() + expectedIncrementalShares;
            Assert.That(purchases, Is.EqualTo(expectedPurchasesAfterVesting));
            Assert.That(activeSharesIssued.Sum(), Is.EqualTo(expectedTotalSharesIssued));

            // Delete the Vest with Release event
            awardTransactionsPage.TaxableEventsGrid.SelectAll();
            awardTransactionsPage.DeleteTaxableEventsAndConfirm();

            // Security transactions should go back to the state before the vesting event
            securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            activeSharesIssued = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.RestrictedStock)
                .Select(r => r.DecimalField("Shares Issued")).ToArray();
            purchases = securityTransactionRows.Where(r => r.EnumField<IssueStatus>("Status") == IssueStatus.Active && r.EnumField<IssueType>("Type") == IssueType.Purchase)
                .Select(r => r.DecimalField("Shares Issued")).ToArray();
            Assert.That(purchases, Is.EqualTo(expectedPurchasesAfterBanking));
            Assert.That(activeSharesIssued.Sum(), Is.EqualTo(sharesPerSegment * numSegments - expectedPurchasesAfterBanking.Sum()));

            // All the banking cancellations should still be in the cancellation list
            awardCancellationsPage = new GrantDetailsCancellations(Driver, AwardType.PSSB, award.Id, SecuredPage).Load();
            Assert.That(awardCancellationsPage.Items.Select(x => x.SharesCancelled), Is.EqualTo(expectedPurchasesAfterBanking));
        }

        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSSB)]
        [Priority(1)]
        public void DeletingTaxableEventShouldDeleteSecurityTransactions_TC32854(AwardType awardType)
        {
            var awardDate = new DateTime(2016, 8, 15);

            // Create a participant located in California (to ensure there will be taxes)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.ResidentialAddress.Country = TestData.Country.UnitedStates;
            equityHolder.ResidentialAddress.State = TestData.State.California;
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            IPerformanceRestrictedAward award;

            if (awardType.IsBankingModel())
            {
                var metricSegment = new PerformanceMetricSegment
                {
                    MetricNumber = 1,
                    MetricName = "Metric",
                    PercentOfCycleSegmentShares = 100,
                    MinimumPerformanceFactor = 0,
                    MaximumPerformanceFactor = 200,
                };

                var cycle = new PerformanceCycleParameter()
                {
                    PerformanceAwardType = PerformanceAwardType.Banking,
                    CycleScheduleName = GetNextName(),
                    UseGrantDateForCycleStartFlag = "Y",
                    CycleStartDate = null,
                    StockOptionPlans = new Dictionary<int, string> { { TestData.PlanId.OptionPlan, TestData.PlanName.OptionPlan } },
                    PerformanceCycleSegments = new List<PerformanceCycleSegment>
                    {
                        new PerformanceCycleSegment
                        {
                            CycleNumber = 1,
                            PercentSharesGranted = 25,
                            Time = 1,
                            Unit = "Quarter(s)",
                            PerformanceMetricSegments = new List<PerformanceMetricSegment>{ metricSegment }
                        },
                        new PerformanceCycleSegment
                        {
                            CycleNumber = 2,
                            PercentSharesGranted = 25,
                            Time = 1,
                            Unit = "Quarter(s)",
                            PerformanceMetricSegments = new List<PerformanceMetricSegment>{ metricSegment }
                        },
                        new PerformanceCycleSegment
                        {
                            CycleNumber = 3,
                            PercentSharesGranted = 25,
                            Time = 1,
                            Unit = "Quarter(s)",
                            PerformanceMetricSegments = new List<PerformanceMetricSegment>{ metricSegment }
                        },
                        new PerformanceCycleSegment
                        {
                            CycleNumber = 4,
                            PercentSharesGranted = 25,
                            Time = 1,
                            Unit = "Quarter(s)",
                            PerformanceMetricSegments = new List<PerformanceMetricSegment>{ metricSegment }
                        },
                    }
                };
                cycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(cycle);
                award = (IPerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, cycle.Id, awardDate);
            }
            else
            {
                award = (IPerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, null, awardDate);
            }

            award.AwardNumber = GetNextName();
            award.SharesGranted = 1000;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            if (awardType.IsBankingModel())
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 130);
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 130);
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 130);
                ProcessPerformanceEvents.Load().PerformanceBanking(award.AwardNumber, 130);
                ProcessPerformanceEvents.Load().VestWithReleaseBanking(award.AwardNumber);
            }
            else
            {
                ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 130);
            }

            var awardTransactionsPage = new GrantDetailsTransactions(Driver, AwardType.PSSB, award.Id, SecuredPage).Load();
            var securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            var sharesIssued = securityTransactionRows.Where(r => r.EnumField<IssueType>("Type") == IssueType.RestrictedStock).Select(r => r.DecimalField("Shares Issued"));
            var sharesWithheld = securityTransactionRows.Where(r => r.EnumField<IssueType>("Type") == IssueType.Purchase).Select(r => r.DecimalField("Shares Issued"));
            Assert.That(securityTransactionRows, Has.Exactly(4).Items);

            awardTransactionsPage.TaxableEventsGrid.SelectRow(0);
            awardTransactionsPage.DeleteTaxableEventsAndConfirm();
            securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            Assert.That(securityTransactionRows, Has.Exactly(1).Items);
            Assert.That(securityTransactionRows.Single().EnumField<IssueType>("Type"), Is.EqualTo(IssueType.RestrictedStock));
            Assert.That(securityTransactionRows.Single().DecimalField("Shares Issued"), Is.EqualTo(award.SharesGranted));
        }

        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUM)]
        [Priority(1)]
        public void DeletingMultiTrancheTaxableEventsShouldDeleteSecurityTransactions_TC32854(AwardType awardType)
        {
            var awardDate = new DateTime(2016, 8, 15);

            // Create a participant located in California (to ensure there will be taxes)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.ResidentialAddress.Country = TestData.Country.UnitedStates;
            equityHolder.ResidentialAddress.State = TestData.State.California;
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = (IPerformanceRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 1000;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(award.AwardNumber, 130);

            // For PSSM awards, deleting each taxable event causes deletion of 3 security transactions, down to 1 (original issuance)
            // For PSUM awards, deleting each taxable event causes deletion of a single security transactions, down to 0
            int[] expectedNumbersOfSecurityTransactions;
            if (awardType == AwardType.PSSM)
                expectedNumbersOfSecurityTransactions = new[] { 13, 10, 7, 4, 1 };
            else
                expectedNumbersOfSecurityTransactions = new[] { 4, 3, 2, 1, 0 };

            var awardTransactionsPage = new GrantDetailsTransactions(Driver, AwardType.PSSB, award.Id, SecuredPage).Load();
            var securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            var sharesIssued = securityTransactionRows.Where(r => r.EnumField<IssueType>("Type") == IssueType.RestrictedStock).Select(r => r.DecimalField("Shares Issued"));
            var sharesWithheld = securityTransactionRows.Where(r => r.EnumField<IssueType>("Type") == IssueType.Purchase).Select(r => r.DecimalField("Shares Issued"));
            Assert.That(securityTransactionRows.Count(), Is.EqualTo(expectedNumbersOfSecurityTransactions[0]));

            var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            transactionPage.AddTaxItem(TestData.TaxItem.Federal, TaxItemType.Amount, 300);
            transactionPage.Actions.Save();

            awardTransactionsPage = new GrantDetailsTransactions(Driver, AwardType.PSSB, award.Id, SecuredPage).Load();
            securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            var sharesIssued2 = securityTransactionRows.Where(r => r.EnumField<IssueType>("Type") == IssueType.RestrictedStock).Select(r => r.DecimalField("Shares Issued"));
            Assert.That(securityTransactionRows, Has.Exactly(expectedNumbersOfSecurityTransactions[0]).Items);
            Assert.That(sharesIssued2.Sum(), Is.LessThan(sharesIssued.Sum()));
            if (awardType == AwardType.PSSM)
            {
                var sharesWithheld2 = securityTransactionRows.Where(r => r.EnumField<IssueType>("Type") == IssueType.Purchase).Select(r => r.DecimalField("Shares Issued"));
                Assert.That(sharesWithheld2.Sum(), Is.GreaterThan(sharesWithheld.Sum()));
            }

            awardTransactionsPage.TaxableEventsGrid.SelectRow(awardTransactionsPage.TaxableEventsGrid.Count - 1);
            awardTransactionsPage.DeleteTaxableEventsAndConfirm();
            securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            Assert.That(securityTransactionRows, Has.Exactly(expectedNumbersOfSecurityTransactions[1]).Items);

            awardTransactionsPage.TaxableEventsGrid.SelectRow(awardTransactionsPage.TaxableEventsGrid.Count - 1);
            awardTransactionsPage.DeleteTaxableEventsAndConfirm();
            securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            Assert.That(securityTransactionRows, Has.Exactly(expectedNumbersOfSecurityTransactions[2]).Items);

            awardTransactionsPage.TaxableEventsGrid.SelectRow(awardTransactionsPage.TaxableEventsGrid.Count - 1);
            awardTransactionsPage.DeleteTaxableEventsAndConfirm();
            securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            Assert.That(securityTransactionRows, Has.Exactly(expectedNumbersOfSecurityTransactions[3]).Items);

            awardTransactionsPage.TaxableEventsGrid.SelectRow(awardTransactionsPage.TaxableEventsGrid.Count - 1);
            awardTransactionsPage.DeleteTaxableEventsAndConfirm();
            securityTransactionRows = awardTransactionsPage.SecurityTransactionsGrid.GetData().AsEnumerable();
            Assert.That(securityTransactionRows, Has.Exactly(expectedNumbersOfSecurityTransactions[4]).Items);
        }

        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.CPSUM)]
        [Priority(2)]
        public void ViewAwardsOutsidePerformanceRange_TC32479(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.FourYear25, null, DateTime.Today);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessPerformanceEvents.Reload();
            var eventType = awardType.IsCashSettled() ? PerformanceEventType.CpsuPayoutWithRelease : PerformanceEventType.VestWithRelease;
            ProcessPerformanceEvents.SelectEventType(eventType);
            ProcessPerformanceEvents.EnterFromVestBeginDate(DateTime.Today.AddYears(-50));
            ProcessPerformanceEvents.EnterToVestBeginDate(DateTime.Today.AddYears(50));
            ProcessPerformanceEvents.SelectPerformanceModel(PerformanceAwardType.Multiplier);
            ProcessPerformanceEvents.EnterPerformanceFactor(500);
            ProcessPerformanceEvents.ViewRecordsOrNoRecords();
            if (ProcessPerformanceEvents.GridDisplayed)
            {
                ProcessPerformanceEvents.FilterByGrantNumber(award.AwardNumber);
                Assert.That(ProcessPerformanceEvents.Grid.Count, Is.Zero);
            }

            var awardsModal = ProcessPerformanceEvents.ViewAwardsOutsideRange();
            awardsModal.FilterByGrantNumber(award.AwardNumber);
            Assert.That(awardsModal.Grid.Count, Is.Positive);

            awardsModal.Exit();
        }

        [TestCase(AwardType.PSSM, 77, false)]
        [TestCase(AwardType.PSSM, 131, false)]
        [TestCase(AwardType.PSSM, 77, true)]
        [TestCase(AwardType.PSSM, 131, true)]
        [TestCase(AwardType.PSUM, 77, true)]
        [TestCase(AwardType.PSUM, 131, true)]
        [TestCase(AwardType.CPSUM, 77, true)]
        [TestCase(AwardType.CPSUM, 131, true)]
        //[TestCase(AwardType.PSSB, 77, false)]
        //[TestCase(AwardType.PSSB, 131, false)]
        //[TestCase(AwardType.PSUB, 77, false)]
        //[TestCase(AwardType.PSUB, 131, false)]
        //[TestCase(AwardType.CPSUB, 77, false)]
        //[TestCase(AwardType.CPSUB, 131, false)]
        //[TestCase(AwardType.PSSB, 77, true)]
        //[TestCase(AwardType.PSSB, 131, true)]
        public void PerformanceVestingFractionalShares(AwardType awardType, decimal performanceFactor, bool multiTranche = true)
        {
            var sharesGranted = StaticRandom.GetDecimal(100, 200);
            var expectedSharesEarned = sharesGranted * performanceFactor / 100;
            var expectedIncrementalShares = performanceFactor < 100 ? 0 : expectedSharesEarned - sharesGranted;
            var expectedCancelledShares = performanceFactor > 100 ? 0 : sharesGranted - expectedSharesEarned;

            var sharesGrantedPerTranche = multiTranche ? sharesGranted / 4 : sharesGranted;
            var expectedSharesEarnedPerTranche = sharesGrantedPerTranche * performanceFactor / 100;
            var expectedIncrementalSharesPerTranche = performanceFactor < 100 ? 0 : expectedSharesEarnedPerTranche - sharesGrantedPerTranche;
            var expectedCancelledSharesPerTranche = performanceFactor > 100 ? 0 : sharesGrantedPerTranche - expectedSharesEarnedPerTranche;
            var vestingTemplateId = multiTranche ? TestData.VestingTemplateId.FourYear25 : TestData.VestingTemplateId.OneMonth;
            var performanceCycleId = multiTranche ? (int?)null : TestData.PerformanceCycleId.OneMonthCycle;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.SharePrecision = 6;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplateId, performanceCycleId, DateTime.Today.AddYears(-4).AddMonths(-4));
            award.SetSharesGranted(sharesGranted);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (multiTranche)
            {
                var vestingSegments = award.VestingSchedules.Last().VestingSegments;
                foreach (var vestingSegment in vestingSegments)
                    vestingSegment.Shares = sharesGrantedPerTranche;
                //ApiClient.UpdateAward(award);
                ApiClient.ModifyVestingSegments(award.AwardType, award.Id, vestingSegments);
            }

            if (awardType.IsBankingModel())
            {
                ProcessPerformanceEvents.Reload();
                ProcessPerformanceEvents.SelectEventType(PerformanceEventType.PerformanceBanking);
                ProcessPerformanceEvents.EnterPerformanceFactor(performanceFactor);
                ProcessPerformanceEvents.ClearCycleDateRange();
                ProcessPerformanceEvents.ViewRecords();
                ProcessPerformanceEvents.FilterByGrantNumber(award.AwardNumber);

                ProcessPerformanceEvents.Grid.CustomizeColumns().MakeAllColumnsSelected().Ok();

                Assert.Multiple(() =>
                {
                    ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.EventTargetShares);
                    Assert.That(ProcessPerformanceEvents.Grid.
                        GetColumnOfDecimals(ProcessPerformanceEvents.Column.EventTargetShares),
                        Is.All.EqualTo(sharesGrantedPerTranche).Within(1e-6),
                        ProcessPerformanceEvents.Column.EventTargetShares);
                    ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.SharesToCancel);
                    Assert.That(ProcessPerformanceEvents.Grid.
                        GetColumnOfDecimals(ProcessPerformanceEvents.Column.SharesToCancel),
                        Is.All.EqualTo(expectedCancelledSharesPerTranche).Within(1e-6),
                        ProcessPerformanceEvents.Column.SharesToCancel);
                    ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.IncrementalShares);
                    Assert.That(ProcessPerformanceEvents.Grid.
                        GetColumnOfDecimals(ProcessPerformanceEvents.Column.IncrementalShares),
                        Is.All.EqualTo(expectedIncrementalSharesPerTranche).Within(1e-6),
                        ProcessPerformanceEvents.Column.IncrementalShares);
                    ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.FactoredShares);
                    Assert.That(ProcessPerformanceEvents.Grid.
                        GetColumnOfDecimals(ProcessPerformanceEvents.Column.FactoredShares),
                        Is.All.EqualTo(expectedSharesEarnedPerTranche).Within(multiTranche ? 4e-6 : 1e-6),
                        ProcessPerformanceEvents.Column.FactoredShares);
                });

                Driver.ScrollToTop();
                ProcessPerformanceEvents.Grid.SelectAll();
                ProcessPerformanceEvents.Actions.ProcessSelectedAndConfirm();
            }

            ProcessPerformanceEvents.Reload();
            ProcessPerformanceEvents.SelectEventType(awardType.IsCashSettled() ? PerformanceEventType.CpsuPayoutWithRelease : PerformanceEventType.VestWithRelease);
            if (awardType.IsBankingModel())
            {
                ProcessPerformanceEvents.SelectPerformanceModel(PerformanceAwardType.Banking);
            }
            else
            {
                ProcessPerformanceEvents.SelectPerformanceModel(PerformanceAwardType.Multiplier);
                ProcessPerformanceEvents.EnterPerformanceFactor(performanceFactor);
            }
            ProcessPerformanceEvents.EnterFromVestBeginDate(DateTime.Today.AddYears(-15));
            ProcessPerformanceEvents.EnterToVestBeginDate(DateTime.Today.AddYears(15));
            ProcessPerformanceEvents.ViewRecords();
            ProcessPerformanceEvents.FilterByGrantNumber(award.AwardNumber);

            ProcessPerformanceEvents.Grid.CustomizeColumns().MakeAllColumnsSelected().Ok();

            Assume.That(ProcessPerformanceEvents.Grid.
                GetColumnOfDecimals(ProcessPerformanceEvents.Column.TargetSharesAwarded),
                Is.All.EqualTo(sharesGranted).Within(1e-6), ProcessPerformanceEvents.Column.TargetSharesAwarded + " / $/EM/Features/FractionalShares");

            Assert.Multiple(() =>
            {
                ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.TargetSharesAwarded);
                Assert.That(ProcessPerformanceEvents.Grid.
                    GetColumnOfDecimals(ProcessPerformanceEvents.Column.TargetSharesAwarded),
                    Is.All.EqualTo(sharesGranted).Within(1e-6), ProcessPerformanceEvents.Column.TargetSharesAwarded);
                ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.TargetSharesScheduledToVest);
                Assert.That(ProcessPerformanceEvents.Grid.
                    GetColumnOfDecimals(ProcessPerformanceEvents.Column.TargetSharesScheduledToVest),
                    Is.All.EqualTo(sharesGrantedPerTranche).Within(1e-6), ProcessPerformanceEvents.Column.TargetSharesScheduledToVest);
                ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.NoOfSharesToBeEarnedAndVesting);
                Assert.That(ProcessPerformanceEvents.Grid.
                    GetColumnOfDecimals(ProcessPerformanceEvents.Column.NoOfSharesToBeEarnedAndVesting),
                    Is.All.EqualTo(expectedSharesEarnedPerTranche).Within(1e-6), ProcessPerformanceEvents.Column.NoOfSharesToBeEarnedAndVesting);
                ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.NoOfSharesToCancel);
                Assert.That(ProcessPerformanceEvents.Grid.
                    GetColumnOfDecimals(ProcessPerformanceEvents.Column.NoOfSharesToCancel),
                    Is.All.EqualTo(expectedCancelledSharesPerTranche).Within(1e-6), ProcessPerformanceEvents.Column.NoOfSharesToCancel);
                ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.NoOfIncrementalShares);
                Assert.That(ProcessPerformanceEvents.Grid.
                    GetColumnOfDecimals(ProcessPerformanceEvents.Column.NoOfIncrementalShares),
                    Is.All.EqualTo(expectedIncrementalSharesPerTranche).Within(1e-6), ProcessPerformanceEvents.Column.NoOfIncrementalShares);
            });

            Driver.ScrollToTop();
            ProcessPerformanceEvents.Grid.SelectAll();
            ProcessPerformanceEvents.Actions.ProcessSelectedAndConfirm();

            EquityTransactionsList.FilterByGrantNumber(award.AwardNumber);
            Assert.That(EquityTransactionsList.Grid.
                GetColumnOfDecimals(EquityTransactionsList.Column.SharesGranted),
                Is.All.EqualTo(sharesGranted).Within(1e-6));
            Assert.That(EquityTransactionsList.Grid.
                GetColumnOfDecimals(EquityTransactionsList.Column.EventShares),
                Is.All.EqualTo(expectedSharesEarnedPerTranche).Within(1e-6));

            var transactionPage = EquityTransactionsList.OpenTransactionDetails();
            Assert.Multiple(() =>
            {
                Assert.That(transactionPage.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted).Within(1e-6), "SharesGranted");
                Assert.That(transactionPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesEarnedPerTranche).Within(1e-6), "VestedReleased");
                if (!awardType.IsCashSettled())
                {
                    Assert.That(transactionPage.IncrementalSharesAsDecimal, Is.EqualTo(expectedIncrementalSharesPerTranche).Within(1e-6), "IncrementalShares");
                    Assert.That(transactionPage.PerformanceSharesCancelledAsDecimal, Is.EqualTo(expectedCancelledSharesPerTranche).Within(1e-6), "PerformanceSharesCancelled");
                    Assert.That(transactionPage.GrossShares, Is.EqualTo(expectedSharesEarnedPerTranche).Within(1e-6), "GrossShares");
                    Assert.That(transactionPage.NetSharesIssuedAsDecimal, Is.EqualTo(expectedSharesEarnedPerTranche).Within(1e-6), "NetSharesIssued");
                }

                if (awardType.IsBankingModel())
                {
                    BankingCycleEvents.Load();
                    BankingCycleEvents.Grid.FilterBy(EquityTransactionsList.Column.GrantNumber, award.AwardNumber);
                    Assert.That(BankingCycleEvents.Grid.GetColumnOfDecimals(BankingCycleEvents.Column.EventTargetShares), Is.All.EqualTo(sharesGrantedPerTranche).Within(1e-6), "EventTargetShares");
                    Assert.That(BankingCycleEvents.Grid.GetColumnOfDecimals(BankingCycleEvents.Column.CancelledShares), Is.All.EqualTo(expectedCancelledSharesPerTranche).Within(1e-6), "CancelledShares");
                    Assert.That(BankingCycleEvents.Grid.GetColumnOfDecimals(BankingCycleEvents.Column.IncrementalShares), Is.All.EqualTo(expectedIncrementalSharesPerTranche).Within(1e-6), "IncrementalShares");
                    Assert.That(BankingCycleEvents.Grid.GetColumnOfDecimals(BankingCycleEvents.Column.SharesAfterFactorApplied), Is.All.EqualTo(expectedSharesEarnedPerTranche).Within(1e-6), "SharesAfterFactorApplied");
                }
            });

            var awardPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.Multiple(() =>
            {
                Assert.That(awardPage.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted).Within(1e-6), "SharesGranted");
                Assert.That(awardPage.VestedBalanceAsDecimal, Is.EqualTo(expectedSharesEarned).Within(multiTranche ? 4e-6 : 1e-6), "VestedBalance");
                //Assert.That(awardPage.VestedBalanceAsDecimal, Is.EqualTo(sharesGranted - expectedCancelledShares).Within(1e-6), "VestedBalance");
                //Assert.That(awardPage.VestedBalanceAsDecimal, Is.EqualTo(sharesGranted).Within(1e-6), "VestedBalance");
                Assert.That(awardPage.CancelledSharesAsDecimal, Is.EqualTo(expectedCancelledShares).Within(multiTranche ? 4e-6 : 1e-6), "CancelledShares");
                if (!awardType.IsCashSettled())
                    Assert.That(awardPage.VestedReleasedAsDecimal, Is.EqualTo(expectedSharesEarned).Within(multiTranche ? 4e-6 : 1e-6), "VestedReleased");
            });

            var awardPerformancePage = new GrantDetailsPerformance(Driver, awardType, award.Id, SecuredPage).Load();
            var cycleSegments = awardPerformancePage.CycleSegmentRows;
            var metricSegments = awardPerformancePage.MetricSegmentRows;
            Assert.Multiple(() =>
            {
                Assert.That(awardPerformancePage.ActualSharesEarnedAsDecimal, Is.EqualTo(expectedSharesEarned).Within(multiTranche ? 4e-6 : 1e-6), "ActualSharesEarned");
                Assert.That(awardPerformancePage.IncrementalSharesAsDecimal, Is.EqualTo(expectedIncrementalShares).Within(multiTranche ? 4e-6 : 1e-6), "IncrementalShares");
                Assert.That(awardPerformancePage.CancelledSharesAsDecimal, Is.EqualTo(expectedCancelledShares).Within(multiTranche ? 4e-6 : 1e-6), "CancelledShares");
                Assert.That(cycleSegments.Select(x => x.CycleTargetShares), Is.All.EqualTo(sharesGrantedPerTranche).Within(1e-6));
                Assert.That(cycleSegments.Select(x => x.CycleSharesCancelled), Is.All.EqualTo(expectedCancelledSharesPerTranche).Within(1e-6));
                Assert.That(cycleSegments.Select(x => x.CycleIncrementalShares), Is.All.EqualTo(expectedIncrementalSharesPerTranche).Within(1e-6));
                Assert.That(cycleSegments.Select(x => x.BankedSharesForCycle), Is.All.EqualTo(expectedSharesEarnedPerTranche).Within(1e-6));
                Assert.That(metricSegments.Select(x => x.MetricTargetShares), Is.All.EqualTo(sharesGrantedPerTranche).Within(1e-2));
                Assert.That(metricSegments.Select(x => x.MetricCancelledShares), Is.All.EqualTo(expectedCancelledSharesPerTranche).Within(1e-6));
                Assert.That(metricSegments.Select(x => x.MetricIncrementalShares), Is.All.EqualTo(expectedIncrementalSharesPerTranche).Within(1e-6));
            });

            var awardTransactionsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(awardTransactionsPage.TaxableEventsGrid.GetColumnOfDecimals("Award Shares Taxed"), Is.All.EqualTo(expectedSharesEarnedPerTranche).Within(1e-6));

            GrantsList.Load();
            GrantsList.FilterByGrantNumber(award.AwardNumber);
            Assert.Multiple(() =>
            {
                Assert.That(GrantsList.Grid.GetColumnOfDecimals(GrantsList.Column.SharesGranted).Single(), Is.EqualTo(sharesGranted).Within(1e-6));
                Assert.That(GrantsList.Grid.GetColumnOfDecimals(GrantsList.Column.SharesVested).Single(), Is.EqualTo(expectedSharesEarned).Within(multiTranche ? 4e-6 : 1e-6));
                if (!awardType.IsCashSettled())
                    Assert.That(GrantsList.Grid.GetColumnOfDecimals(GrantsList.Column.SharesReleased).Single(), Is.EqualTo(expectedSharesEarned).Within(multiTranche ? 4e-6 : 1e-6));
            });

            if (!awardType.IsCashSettled())
            {
                SecurityTransactionsList.Load();
                SecurityTransactionsList.FilterByParticipant(equityHolder.EquityHolderCode);
                var totalSharesIssued = SecurityTransactionsList.Grid.GetData().AsEnumerable()
                    .Where(r => r.EnumField<IssueStatus>(SecurityTransactionsList.Column.Status) == IssueStatus.Active &&
                        r.EnumField<IssueType>(SecurityTransactionsList.Column.IssueType) != IssueType.Purchase)
                    .Sum(r => r.DecimalField(SecurityTransactionsList.Column.SharesIssued));
                Assert.That(totalSharesIssued, Is.EqualTo(expectedSharesEarned).Within(multiTranche ? 4e-6 : 1e-6));
            }
        }

        [TestCase(77)]
        [TestCase(131)]
        public void PnqVestingFractionalShares(decimal performanceFactor)
        {
            var sharesGranted = Math.Round(StaticRandom.GetDecimal(100, 200), 8, MidpointRounding.AwayFromZero);
            var expectedSharesEarned = sharesGranted * performanceFactor / 100;
            var expectedIncrementalShares = performanceFactor < 100 ? 0 : expectedSharesEarned - sharesGranted;
            var expectedCancelledShares = performanceFactor > 100 ? 0 : sharesGranted - expectedSharesEarned;
            var vestingTemplateId = TestData.VestingTemplateId.OneMonth;
            var performanceCycleId = TestData.PerformanceCycleId.OneMonthCycle;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.SharePrecision = 8;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreatePNQ(equityHolder.Id, plan.Id, vestingTemplateId, performanceCycleId, DateTime.Today.AddYears(-4).AddMonths(-4));
            award.SetSharesGranted(sharesGranted);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessPerformanceEvents.Reload();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.PerformanceBanking);
            ProcessPerformanceEvents.EnterPerformanceFactor(performanceFactor);
            ProcessPerformanceEvents.ClearCycleDateRange();
            ProcessPerformanceEvents.ViewRecords();
            ProcessPerformanceEvents.FilterByGrantNumber(award.AwardNumber);

            ProcessPerformanceEvents.Grid.CustomizeColumns().MakeAllColumnsSelected().Ok();

            Assume.That(ProcessPerformanceEvents.Grid.
                GetColumnOfDecimals(ProcessPerformanceEvents.Column.EventTargetShares),
                Is.All.EqualTo(sharesGranted).Within(1e-8),
                ProcessPerformanceEvents.Column.EventTargetShares + " / User Story 40296 - Partial cancellations");

            Assert.Multiple(() =>
            {
                ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.EventTargetShares);
                Assert.That(ProcessPerformanceEvents.Grid.
                    GetColumnOfDecimals(ProcessPerformanceEvents.Column.EventTargetShares),
                    Is.All.EqualTo(sharesGranted).Within(1e-8),
                    ProcessPerformanceEvents.Column.EventTargetShares);
                ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.SharesToCancel);
                Assert.That(ProcessPerformanceEvents.Grid.
                    GetColumnOfDecimals(ProcessPerformanceEvents.Column.SharesToCancel),
                    Is.All.EqualTo(expectedCancelledShares).Within(1e-8),
                    ProcessPerformanceEvents.Column.SharesToCancel);
                ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.IncrementalShares);
                Assert.That(ProcessPerformanceEvents.Grid.
                    GetColumnOfDecimals(ProcessPerformanceEvents.Column.IncrementalShares),
                    Is.All.EqualTo(expectedIncrementalShares).Within(1e-8),
                    ProcessPerformanceEvents.Column.IncrementalShares);
                ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.FactoredShares);
                Assert.That(ProcessPerformanceEvents.Grid.
                    GetColumnOfDecimals(ProcessPerformanceEvents.Column.FactoredShares),
                    Is.All.EqualTo(expectedSharesEarned).Within(1e-8),
                    ProcessPerformanceEvents.Column.FactoredShares);
            });

            Driver.ScrollToTop();
            ProcessPerformanceEvents.Grid.SelectAll();
            ProcessPerformanceEvents.Actions.ProcessSelectedAndConfirm();

            ProcessPerformanceEvents.Reload();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.PerformanceNqVesting);
            ProcessPerformanceEvents.EnterFromVestBeginDate(DateTime.Today.AddYears(-15));
            ProcessPerformanceEvents.EnterToVestBeginDate(DateTime.Today.AddYears(15));
            ProcessPerformanceEvents.ViewRecords();
            ProcessPerformanceEvents.FilterByGrantNumber(award.AwardNumber);

            ProcessPerformanceEvents.Grid.CustomizeColumns().MakeAllColumnsSelected().Ok();

            Assert.Multiple(() =>
            {
                ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.TargetSharesGranted);
                Assert.That(ProcessPerformanceEvents.Grid.
                    GetColumnOfDecimals(ProcessPerformanceEvents.Column.TargetSharesGranted),
                    Is.All.EqualTo(sharesGranted).Within(1e-8));
                ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.CancelledShares);
                Assert.That(ProcessPerformanceEvents.Grid.
                    GetColumnOfDecimals(ProcessPerformanceEvents.Column.CancelledShares),
                    Is.All.EqualTo(expectedCancelledShares).Within(1e-8));
                ProcessPerformanceEvents.Grid.ScrollToColumn(ProcessPerformanceEvents.Column.IncrementalShares);
                Assert.That(ProcessPerformanceEvents.Grid.
                    GetColumnOfDecimals(ProcessPerformanceEvents.Column.IncrementalShares),
                    Is.All.EqualTo(expectedIncrementalShares).Within(1e-8));
            });

            Driver.ScrollToTop();
            ProcessPerformanceEvents.Grid.SelectAll();
            ProcessPerformanceEvents.Actions.ProcessSelectedAndConfirm();

            var awardPage = new GrantDetailsProfile(Driver, AwardType.PNQ, award.Id, SecuredPage).Load();
            Assert.Multiple(() =>
            {
                Assert.That(awardPage.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted).Within(1e-8), "SharesGranted");
                Assert.That(awardPage.VestedBalanceAsDecimal, Is.EqualTo(sharesGranted - expectedCancelledShares).Within(1e-8), "VestedBalance");
                //Assert.That(awardPage.VestedBalanceAsDecimal, Is.EqualTo(sharesGranted).Within(1e-8), "VestedBalance");
                Assert.That(awardPage.CancelledSharesAsDecimal, Is.EqualTo(expectedCancelledShares).Within(1e-8), "CancelledShares");
                Assert.That(awardPage.ExercisableSharesAsDecimal, Is.EqualTo(expectedSharesEarned).Within(1e-8), "VestedReleased");
            });

            var awardPerformancePage = new GrantDetailsPerformance(Driver, AwardType.PNQ, award.Id, SecuredPage).Load();
            var cycleSegments = awardPerformancePage.CycleSegmentRows;
            var metricSegments = awardPerformancePage.MetricSegmentRows;
            Assert.Multiple(() =>
            {
                Assert.That(awardPerformancePage.ActualSharesEarnedAsDecimal, Is.EqualTo(expectedSharesEarned).Within(1e-8));
                Assert.That(awardPerformancePage.IncrementalSharesAsDecimal, Is.EqualTo(expectedIncrementalShares).Within(1e-8));
                Assert.That(awardPerformancePage.CancelledSharesAsDecimal, Is.EqualTo(expectedCancelledShares).Within(1e-8));
                Assert.That(cycleSegments.Select(x => x.CycleTargetShares), Is.All.EqualTo(sharesGranted).Within(1e-8));
                Assert.That(cycleSegments.Select(x => x.CycleSharesCancelled), Is.All.EqualTo(expectedCancelledShares).Within(1e-8));
                Assert.That(cycleSegments.Select(x => x.CycleIncrementalShares), Is.All.EqualTo(expectedIncrementalShares).Within(1e-8));
                Assert.That(cycleSegments.Select(x => x.BankedSharesForCycle), Is.All.EqualTo(expectedSharesEarned).Within(1e-8));
                Assert.That(metricSegments.Select(x => x.MetricTargetShares), Is.All.EqualTo(sharesGranted).Within(1e-2));
                Assert.That(metricSegments.Select(x => x.MetricCancelledShares), Is.All.EqualTo(expectedCancelledShares).Within(1e-8));
                Assert.That(metricSegments.Select(x => x.MetricIncrementalShares), Is.All.EqualTo(expectedIncrementalShares).Within(1e-8));
            });

            GrantsList.Load();
            GrantsList.FilterByGrantNumber(award.AwardNumber);
            Assert.Multiple(() =>
            {
                Assert.That(GrantsList.Grid.GetColumnOfDecimals(GrantsList.Column.SharesGranted).Single(), Is.EqualTo(sharesGranted).Within(1e-8), GrantsList.Column.SharesGranted);
                Assert.That(GrantsList.Grid.GetColumnOfDecimals(GrantsList.Column.SharesVested).Single(), Is.EqualTo(sharesGranted - expectedCancelledShares).Within(1e-8), GrantsList.Column.SharesVested);
                Assert.That(GrantsList.Grid.GetColumnOfDecimals(GrantsList.Column.ExercisableShares).Single(), Is.EqualTo(expectedSharesEarned).Within(1e-8), GrantsList.Column.ExercisableShares);
            });

            PnqVestingEvents.Load();
            PnqVestingEvents.Grid.FilterReset(PnqVestingEvents.Column.GrantNumber, award.AwardNumber);
            Assert.Multiple(() =>
            {
                Assert.That(GrantsList.Grid.GetColumnOfDecimals(PnqVestingEvents.Column.SharesGranted).Single(), Is.EqualTo(sharesGranted).Within(1e-8));
                Assert.That(GrantsList.Grid.GetColumnOfDecimals(PnqVestingEvents.Column.IncrementalShares).Single(), Is.EqualTo(expectedIncrementalShares).Within(1e-8));
                Assert.That(GrantsList.Grid.GetColumnOfDecimals(PnqVestingEvents.Column.PerformanceCancelledShares).Single(), Is.EqualTo(expectedCancelledShares).Within(1e-8));
            });
        }

        [Category(TestCategory.SelfTest)]
        [Test]
        // Bug 32062:UX - Unable to complete a performance event when vesting start date is in the last two days of month
        public void TestPerformanceBankingOnEveryDayOfYear(
            [Values(AwardType.PSUB, AwardType.CPSUB, AwardType.PSSB, AwardType.PSUM, AwardType.CPSUM, AwardType.PSSM)] AwardType awardType,
            [Range(1, 12)] int month)
        {
            string awardNumberPrefix = GetNextName();
            int daysInMonth = DateTime.DaysInMonth(2016, month);
            for (int day = 1; day <= daysInMonth; ++day)
            {
                var awardDate = new DateTime(2016, month, day);
                var award = AwardFactory.CreateAward(awardType, equityHolder.Id, awardDate: awardDate);
                award.AwardNumber = $"{awardNumberPrefix}_day_{month}-{day:D2}_";
                award = TestTemporaryEntities.CreateAndGetAward(award, true);
            }

            ProcessPerformanceEvents.Reload();
            if (awardType.IsBankingModel())
            {
                ProcessPerformanceEvents.SelectEventType(PerformanceEventType.PerformanceBanking);
            }
            else if (awardType == AwardType.CPSUM)
            {
                ProcessPerformanceEvents.SelectEventType(PerformanceEventType.CpsuPayoutWithRelease);
                ProcessPerformanceEvents.SelectPerformanceModel(PerformanceAwardType.Multiplier);
            }
            else
            {
                ProcessPerformanceEvents.SelectEventType(PerformanceEventType.VestWithRelease);
                ProcessPerformanceEvents.SelectPerformanceModel(PerformanceAwardType.Multiplier);
            }
            ProcessPerformanceEvents.EnterPerformanceFactor(100);
            ProcessPerformanceEvents.ViewRecords();
            ProcessPerformanceEvents.Grid.FilterReset();

            Assert.Multiple(() =>
            {
                for (int day = 1; day <= daysInMonth; ++day)
                {
                    var awardNumber = $"{awardNumberPrefix}_day_{month}-{day:D2}_";
                    var awardDate = new DateTime(2016, month, day);
                    ProcessPerformanceEvents.Grid.FilterBy(ProcessPerformanceEvents.Column.GrantNumber, awardNumber);
                    Assert.That(ProcessPerformanceEvents.Grid.Count, Is.GreaterThan(0), $"Unable to complete banking event for the award {awardNumber} created on {awardDate:yyyy-MM-dd}");
                }
            });
        }

        EquityTransactionsList CompleteCycle(PerformanceEventType perfEvent, string GrantNumber, int performance)
        {
            // Set bacis event parameters
            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.SetProcessingEventBasicDetails(perfEvent, performance, false);
            // Filter by grant number
            ProcessPerformanceEvents.Grid.FilterBy(ProcessPerformanceEvents.Column.GrantNumber, GrantNumber);
            // Select all metrics for cycle. In case, when you need select only defined metrics - please use another method (filter by metric)
            ProcessPerformanceEvents.Grid.SelectAllWhere(ProcessPerformanceEvents.Column.GrantNumber, GrantNumber);
            // After processing events - automatically redirected to Equity transactions page
            return new ProcessEventsActions(Driver).ProcessSelectedAndConfirm();
        }
    }
}
