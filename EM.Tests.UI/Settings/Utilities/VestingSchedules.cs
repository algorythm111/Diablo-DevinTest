using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.VestingTemplates;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using EM.Tests.Core;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    public class VestingSchedules : BaseDiabloTest
    {
        private StockIncentivePlan plan;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(1)]
        [TestCase(20485, AwardType.RSA, 12, CommonDateType.Months, VestFrequency.OnceAtEnd)]
        [TestCase(20486, AwardType.RSA, 1, CommonDateType.Years, VestFrequency.OnceAtEnd)]
        [TestCase(20487, AwardType.RSA, 4, CommonDateType.Quarters, VestFrequency.OnceAtEnd)]
        [TestCase(20488, AwardType.RSA, 12, CommonDateType.Months, VestFrequency.Periodically)]
        [TestCase(20489, AwardType.RSA, 1, CommonDateType.Years, VestFrequency.Periodically)]
        [TestCase(20490, AwardType.RSA, 4, CommonDateType.Quarters, VestFrequency.Periodically)]
        [TestCase(20491, AwardType.RSU, 12, CommonDateType.Months, VestFrequency.OnceAtEnd)]
        [TestCase(20492, AwardType.RSU, 1, CommonDateType.Years, VestFrequency.OnceAtEnd)]
        [TestCase(20493, AwardType.RSU, 4, CommonDateType.Quarters, VestFrequency.OnceAtEnd)]
        [TestCase(20494, AwardType.RSU, 12, CommonDateType.Months, VestFrequency.Periodically)]
        [TestCase(20495, AwardType.RSU, 1, CommonDateType.Years, VestFrequency.Periodically)]
        [TestCase(20496, AwardType.RSU, 4, CommonDateType.Quarters, VestFrequency.Periodically)]
        [TestCase(20497, AwardType.ISO, 12, CommonDateType.Months, VestFrequency.OnceAtEnd)]
        [TestCase(20498, AwardType.ISO, 1, CommonDateType.Years, VestFrequency.OnceAtEnd)]
        [TestCase(20499, AwardType.ISO, 4, CommonDateType.Quarters, VestFrequency.OnceAtEnd)]
        [TestCase(20500, AwardType.ISO, 12, CommonDateType.Months, VestFrequency.Periodically)]
        [TestCase(20501, AwardType.ISO, 1, CommonDateType.Years, VestFrequency.Periodically)]
        [TestCase(20502, AwardType.ISO, 4, CommonDateType.Quarters, VestFrequency.Periodically)]
        [TestCase(20503, AwardType.NQSO, 12, CommonDateType.Months, VestFrequency.OnceAtEnd)]
        [TestCase(20504, AwardType.NQSO, 1, CommonDateType.Years, VestFrequency.OnceAtEnd)]
        [TestCase(20505, AwardType.NQSO, 4, CommonDateType.Quarters, VestFrequency.OnceAtEnd)]
        [TestCase(20506, AwardType.NQSO, 12, CommonDateType.Months, VestFrequency.Periodically)]
        [TestCase(20507, AwardType.NQSO, 1, CommonDateType.Years, VestFrequency.Periodically)]
        [TestCase(20508, AwardType.NQSO, 4, CommonDateType.Quarters, VestFrequency.Periodically)]

        public void VestingScheduleTest(int TC, AwardType grantType, int number, CommonDateType unit, VestFrequency frequency)
        {
            var scheduleName = GetNextName();

            NewVestingTemplate.Reload();
            NewVestingTemplate.EnterTemplateName(scheduleName);
            NewVestingTemplate.EnterDescription(TC.ToString());
            NewVestingTemplate.UseAsDefault.Select();
            NewVestingTemplate.Add(number, unit, frequency, 33);
            NewVestingTemplate.Add(number, unit, frequency, 33);
            NewVestingTemplate.Add(number, unit, frequency, 34);
            Assert.That(NewVestingTemplate.Total, Is.EqualTo("100"));
            var list = VestingTemplateDetailsActions.SaveAndExit();

            var vestingTemplate = ApiClient.GetVestingTemplates().Single(x => x.ScheduleName == scheduleName);
            TestTemporaryEntities.QueueDisposal(c => c.DeleteVestingTemplate(vestingTemplate.Id));

            list.FilterByName(scheduleName);
            Assert.That(list.Grid.Count, Is.EqualTo(1));

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                Plan = plan.PlanName,
                EquityHolderCode = equityHolder.EquityHolderCode,
                VestingTemplate = scheduleName,
                GrantPrice = StaticRandom.GetIntAsString(10, 50) + 100,
                SharesGranted = StaticRandom.GetIntAsString(1, 333),
            };

            var grant = grantManager.Create(grantType).Open();

            Assume.That(grant.VestingTemplate, Is.EqualTo(scheduleName),
                "Bug 32015:UX - Vesting schedule name not updating to show 'custom' sometimes");

            var schedule = GrantDetailsTabBar.OpenVestingSchedule();
            var segments = schedule.GetSegments();
            var asOfDate = schedule.AsOfDate;
            var actualTotalShares = 0m;
            for (int i = 0; i < segments.Count; i++)
            {
                var segment = segments[i];
                actualTotalShares += segment.SharesAsDecimal;

                var expectedDate = GetVestDateForSegment(asOfDate, number, unit, frequency, segment.SegmentNumberAsInt);
                Assert.That(segment.Date, Is.EqualTo(expectedDate));
                Assert.That(segment.SegmentNumber, Is.EqualTo((i + 1).ToString()));
                Assert.That(segment.Frequency, Is.EqualTo(VestFrequency.OnceAtEnd.GetDescription()));
            }

            var expectedSegmentsNum = 3 * ((frequency.Equals(VestFrequency.Periodically)) ? number : 1);
            Assert.That(segments.Count, Is.EqualTo(expectedSegmentsNum));
            Assert.That(actualTotalShares, Is.EqualTo(grantManager.SharesGrantedAsDecimal));
        }

        private DateTime GetVestDateForSegment(DateTime asOfDate, int number, CommonDateType unit, VestFrequency frequency, int segment)
        {
            int shift;
            switch (unit)
            {
                case CommonDateType.Months: shift = 1; break;
                case CommonDateType.Quarters: shift = 3; break;
                case CommonDateType.Years: shift = 12; break;
                default: throw new ArgumentException();
            }
            shift = frequency.Equals(VestFrequency.Periodically) ? shift : shift * number;
            return asOfDate.AddMonths(shift * segment);
        }
    }
}
