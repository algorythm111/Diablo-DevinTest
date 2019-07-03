using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Globalization;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Plans
{
    public class PlanCreate : BaseDiabloTest
    {
        private readonly string securityName = TestData.SecurityName.AwardShares;

        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void PlanCreateNew_TC18466()
        {
            var planName = GetNextName();
            var effectiveDate = DateTime.Today;
            var reserverShares = 1000000;

            PlansList.Load();
            var planDetailsGeneral = PlansList.Actions.NewPlan();
            planDetailsGeneral.EnterPlanName(planName);
            planDetailsGeneral.SelectSecurity(securityName);
            planDetailsGeneral.EnterEffectiveOn(effectiveDate);
            planDetailsGeneral.EnterExpiresInYears("10");
            planDetailsGeneral.EnterPlanNumber("101");
            planDetailsGeneral.AddReserveShares(effectiveDate, reserverShares, GetNextName());
            var details = PlanDetailsActions.SaveOnCreate();
            var planId = details.Id;

            TestTemporaryEntities.QueueDisposal(c => c.DeletePlan(planId).CheckSuccess());

            PlansList.Load();
            PlansList.Grid.FilterBy(PlansList.Column.PlanName, planName);
            Assert.Multiple(() =>
            {
                Assert.That(PlansList.Grid.Count, Is.EqualTo(1));
                var row = PlansList.Grid.GetRow(0);
                Assert.That(row[PlansList.Column.PlanName], Is.EqualTo(planName));
                Assert.That(row[PlansList.Column.SecurityName], Is.EqualTo(securityName));
                Assert.That(DiabloHelper.ParseDate(row[PlansList.Column.EffectiveDate]), Is.EqualTo(effectiveDate));
                Assert.That(decimal.Parse(row[PlansList.Column.CurrentReserveShares]), Is.EqualTo(reserverShares));
            });
        }

        [Test]
        [Priority(2)]
        public void PlanCreateAndUpdate()
        {
            var planName = GetNextName();
            var effectiveDate = DateTime.Today;
            var reserveShareAsOfDate = DateTime.Now.AddMonths(-2);
            var reserverShares = 1000000;

            // Create plan
            var page = PlansList.Load().Actions.NewPlan();
            page.EnterPlanName(planName);
            page.SelectSecurity(securityName);
            page.EnterEffectiveOn(effectiveDate);
            page.EnterExpiresInYears("10");
            page.EnterPlanNumber("101");
            page.AddReserveShares(reserveShareAsOfDate, reserverShares, GetNextName());
            var details = PlanDetailsActions.SaveOnCreate();
            var planId = details.Id;

            TestTemporaryEntities.QueueDisposal(c => c.DeletePlan(planId).CheckSuccess());

            var newPlanName = GetNextName();
            var newEffectiveDate = DateTime.Today.AddDays(-10);
            var newReserveShareAsOfDate = DateTime.Now.AddMonths(-1);
            var newReserveShares = 2000000;

            // Edit plan
            details.EnterPlanName(newPlanName);
            details.SelectSecurity(securityName);
            details.EnterEffectiveOn(newEffectiveDate);
            page.EnterExpiresInYears("20");
            page.EnterPlanNumber("202");
            NewPlanGeneral.AddReserveShares(newReserveShareAsOfDate, newReserveShares, newPlanName);
            var list = PlanDetailsActions.SaveAndExit();

            list.Grid.FilterBy(PlansList.Column.PlanName, newPlanName);
            Assert.That(PlansList.Grid.Count, Is.EqualTo(1));
            var row = PlansList.Grid.GetRow(0);
            Assert.That(row[PlansList.Column.PlanName], Is.EqualTo(newPlanName));
            Assert.That(row[PlansList.Column.SecurityName], Is.EqualTo(securityName));
            Assert.That(DiabloHelper.ParseDate(row[PlansList.Column.EffectiveDate]), Is.EqualTo(newEffectiveDate));
            Assert.That(int.Parse(row[PlansList.Column.CurrentReserveShares], NumberStyles.Number), Is.EqualTo(newReserveShares));
        }

        [Test]
        [Priority(2)]
        public void PlanCreateWithPrefixSuffixSettings()
        {
            var planNumber = "1";
            var nqsoPrefix = "2";
            var isoPrefix = "3";
            var date = DateTime.Today.AddYears(-5);

            var newPlanPage = PlansList.Load().Actions.NewPlan();
            newPlanPage.EnterPlanName(GetNextName());
            newPlanPage.SelectSecurity(securityName);
            newPlanPage.EnterEffectiveOn(date);
            newPlanPage.EnterExpiresInYears("10");
            newPlanPage.AddReserveShares(date, 10000, GetNextName());
            newPlanPage.EnterPlanNumber(planNumber);
            newPlanPage.EnterNqsoPrefix(nqsoPrefix);
            newPlanPage.EnterIsoPrefix(isoPrefix);

            var fmvPage = new PlanDetailsTabBar(Driver).OpenFmv();
            foreach (var item in fmvPage.Items)
                item.SelectBasis(FMVBasis.Close);

            var transactionPage = new PlanDetailsTabBar(Driver).OpenTransactions();
            transactionPage.NqsoGrantCashCheck.Select();
            transactionPage.NqsoGrantFromAccount.Select();
            transactionPage.NqsoSellAll.Select();
            transactionPage.NqsoSellRemaining.Select();
            transactionPage.IsoGrantLoan.Select();
            transactionPage.IsoGrantPayrollWithholding.Select();
            transactionPage.IsoSellAll.Select();
            transactionPage.IsoSellRemaining.Select();

            var terminationPage = new PlanDetailsTabBar(Driver).OpenTermination();
            foreach (var termReason in new[] { TermReason.DueToDeath, TermReason.DueToDisability, TermReason.DueToRetirement, TermReason.Involuntary, TermReason.Voluntary })
            {
                terminationPage.Iso().Set(termReason, TerminationAction.Forfeit, TerminationExercisePeriod.Days, 90);
                terminationPage.Nqso().Set(termReason, TerminationAction.Forfeit, TerminationExercisePeriod.Days, 90);
            }
            terminationPage.Iso().Set(TermReason.ForCause, TerminationAction.Forfeit, TerminationExercisePeriod.Days, 0);
            terminationPage.Nqso().Set(TermReason.ForCause, TerminationAction.Forfeit, TerminationExercisePeriod.Days, 0);

            new PlanDetailsTabBar(Driver).OpenGeneral();
            var planDetailsPage = PlanDetailsActions.SaveOnCreate();
            var planId = planDetailsPage.Id;

            TestTemporaryEntities.QueueDisposal(c => c.DeletePlan(planId).CheckSuccess());

            Assert.That(planDetailsPage.PlanNumberValue, Is.EqualTo(planNumber));
            Assert.That(planDetailsPage.NQSOPrefixValue, Is.EqualTo(nqsoPrefix));
            Assert.That(planDetailsPage.ISOPrefixValue, Is.EqualTo(isoPrefix));
        }

        [Test]
        public void GrantTypesInGrantNamingSettings()
        {
            var expectedGrantTypes = new[] { AwardType.ISO, AwardType.NQSO, AwardType.CSAR, AwardType.SSAR, AwardType.PNQ };

            // Open the plan creation page and check that prefixes and suffixes
            // can only be selected for certain grant types (no UKA/UKU/PSA)
            var newPlanDetails = PlansList.Load().Actions.NewPlan();
            Assert.That(newPlanDetails.GrantNamingRules.Select(r => r.AwardType), Is.EquivalentTo(expectedGrantTypes));

            // Fill the necessary fields and save the plan
            newPlanDetails.EnterPlanName(GetNextName());
            newPlanDetails.SelectSecurity(securityName);
            newPlanDetails.EnterEffectiveOn(DateTime.Today);
            newPlanDetails.EnterExpiresInYears("10");
            newPlanDetails.EnterPlanNumber("101");
            var savedPlanDetails = PlanDetailsActions.SaveOnCreate();
            var planId = savedPlanDetails.Id;

            TestTemporaryEntities.QueueDisposal(c => c.DeletePlan(planId).CheckSuccess());

            // Check the same on the profile page of an existing plan
            savedPlanDetails.Reload();
            Assert.That(savedPlanDetails.GrantNamingRules.Select(r => r.AwardType), Is.EquivalentTo(expectedGrantTypes));
        }

        [Test]
        public void PlanCreateWithFractionalReserveShares()
        {
            var planName = GetNextName();
            var reserveShares = StaticRandom.GetDecimal(100000, 1000000);

            NewPlanGeneral.Load();
            NewPlanGeneral.EnterPlanName(planName);
            NewPlanGeneral.SelectSecurity(securityName);
            NewPlanGeneral.EnterEffectiveOn(DateTime.Today.AddYears(-1));
            NewPlanGeneral.EnterExpiresInYears("10");
            NewPlanGeneral.EnterPlanNumber("101");
            NewPlanGeneral.AddReserveShares(DateTime.Today.AddYears(-1), reserveShares, GetNextName());
            var newPlanRounding = NewPlanGeneral.TabBar.OpenRounding();
            newPlanRounding.SetSharePrecision(3);
            var planDetailsPage = PlanDetailsTabBar.OpenGeneral().Actions.SaveOnCreate();

            var planId = planDetailsPage.Id;
            TestTemporaryEntities.QueueDisposal(c => c.DeletePlan(planId).CheckSuccess());

            Assert.That(planDetailsPage.ReservedShares.Single().SharesAsDecimal, Is.EqualTo(reserveShares).Within(1e-3));
            Assert.That(planDetailsPage.CurrentReserveSharesAsDecimal, Is.EqualTo(reserveShares).Within(1e-3));

            PlansList.Load();
            PlansList.FilterByName(planName);
            Assert.That(PlansList.Grid.Count, Is.EqualTo(1));
            decimal actualReserveSharesInList = decimal.Parse(PlansList.Grid.GetRow(0)[PlansList.Column.CurrentReserveShares], NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands);
            Assert.That(actualReserveSharesInList, Is.EqualTo(reserveShares).Within(1e-3));
        }
    }
}