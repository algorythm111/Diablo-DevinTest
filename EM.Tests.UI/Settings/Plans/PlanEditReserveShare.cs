using EM.BusinessLogic.Plans;
using EM.Tests.UI.Model.Diablo.Settings.Plans;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Plans
{
    [Priority(3)]
    public class PlanEditReserveShare : BaseDiabloTest
    {
        PlanDetailsGeneral planDetails;
        StockIncentivePlan plan;

        [OneTimeSetUp]
        public void PlanEditReserveShareSetup()
        {
            var PlanName = "PlanEditReserveShareN_" + StaticRandom.GetString();

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.EffectiveDate = DateTime.Today.AddYears(-2);
            plan.PlanName = PlanName;
            plan.ReserveShares = new List<ReserveShares> { new ReserveShares { Shares = 4000000, AsOfDate = DateTime.Today.AddMonths(-2), Comment = PlanName } };
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);
        }

        [SetUp]
        public void SetUp()
        {
            planDetails = new PlanDetailsGeneral(Driver, plan.Id.ToString(), SecuredPage);
        }

        [TearDown]
        public void TearDown()
        {
            // Use Reverse order to avoid StaleReferenceException problems
            var reservedShareRecords = planDetails.Load().ReservedShares.Reverse();
            foreach (var item in reservedShareRecords)
            {
                if (item.Comment.Contains("Automation Test Case"))
                {
                    item.Delete();
                }
            }
            PlanDetailsActions.SaveAndExit();
        }

        [Test]
        // [Trait("Category", "BVT")] // TODO BVT_DB removed because accesses DB
        public void ReserveShareChangeAddMany_TC18685()
        {
            const int shares = 10000000;

            planDetails.Load().AddReserveShares(DateTime.Today, shares, "Automation Test Case #18685");
            var list = PlanDetailsActions.SaveAndExit();
            list.Grid.FilterBy(PlansList.Column.PlanName, plan.PlanName);
            var currentReserveShares = list.GetPlan(0)[PlansList.Column.CurrentReserveShares];
            Assert.That(decimal.Parse(currentReserveShares, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint), Is.EqualTo(shares));
        }

        [Test]
        public void ReserveShareChangeAddFew_TC18686()
        {
            const int shares = 10;
            planDetails.Load().AddReserveShares(DateTime.Today, shares, "Automation Test Case #18686");
            var PlanList = PlanDetailsActions.SaveAndExit();
            PlanList.Grid.FilterBy(PlansList.Column.PlanName, plan.PlanName);
            var currentReserveShares = PlanList.GetPlan(0)[PlansList.Column.CurrentReserveShares];
            Assert.That(decimal.Parse(currentReserveShares, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint), Is.EqualTo(shares));
        }

        [Test]
        public void ReserveShareChangeAndDelete_TC18687()
        {
            var shares = 10;
            var comment = "Automation Test Case #18687";
            var date = DateTime.Today;

            planDetails.Load().AddReserveShares(date, shares, comment);
            var list = PlanDetailsActions.SaveAndExit();
            list.Grid.FilterBy(PlansList.Column.PlanName, plan.PlanName);
            var currentReserveShares = list.GetPlan(0)[PlansList.Column.CurrentReserveShares];
            Assert.That(decimal.Parse(currentReserveShares, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint), Is.EqualTo(shares));

            planDetails.Load();
            var reservedSharesRecord = planDetails.ReservedShares.Last();
            Assert.That(reservedSharesRecord.AsOfDateAsDateTime, Is.EqualTo(DateTime.Today));
            Assert.That(decimal.Parse(reservedSharesRecord.Shares, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint), Is.EqualTo(shares));
            Assert.That(reservedSharesRecord.Comment, Is.EqualTo(comment));
        }

        [Test]
        public void ReserveShareChangeFutureDate_TC18688()
        {
            const int strNumShares = 10000000;
            const int strOrigShares = 4000000;// Number of shares for plan before test start. Update this to getting from API when it would be possible
            var pastDate = DateTime.Today.AddDays(-5);
            var futureDate = DateTime.Today.AddDays(31);

            planDetails.Load();
            planDetails.AddReserveShares(pastDate, strOrigShares, "Automation Test Case #18688");
            planDetails.AddReserveShares(futureDate, strNumShares, "Automation Test Case #18688");

            var list = PlanDetailsActions.SaveAndExit();
            list.Grid.FilterBy(PlansList.Column.PlanName, plan.PlanName);
            var currentReserveShares = list.GetPlan(0)[PlansList.Column.CurrentReserveShares];
            Assert.That(decimal.Parse(currentReserveShares, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint), Is.EqualTo(strOrigShares));
        }

        [Test]
        public void ReserveShareChangePastDate_TC18689()
        {
            const int strTodayNumShares = 10000000;
            const int strPastNumShares = 90990;

            var today = DateTime.Today;
            var pastDate = today.AddDays(-270);

            planDetails.Load();
            planDetails.AddReserveShares(today, strTodayNumShares, "Automation Test Case #18689 - Today");
            planDetails.AddReserveShares(pastDate, strPastNumShares, "Automation Test Case #18689 - Past Date");

            var list = PlanDetailsActions.SaveAndExit();
            list.Grid.FilterBy(PlansList.Column.PlanName, plan.PlanName);
            var currentReserveShares = list.GetPlan(0)[PlansList.Column.CurrentReserveShares];
            Assert.That(decimal.Parse(currentReserveShares, NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint), Is.EqualTo(strTodayNumShares));
        }
    }
}
