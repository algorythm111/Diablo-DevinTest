using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.VestingTemplates;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;

namespace EM.Tests.UI.Integrations
{
    public class VestingSchedules : BaseDiabloTest
    {
        EquityHolder equityHolder;
        string scheduleName;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [SetUp]
        public void SetUp()
        {
            scheduleName = GetNextName();
        }

        [TearDown]
        public void TearDown()
        {
            var template = ApiClient.GetVestingTemplates().FirstOrDefault(x => x.ScheduleName == scheduleName);

            if (template != null)
            {
                ApiClient.DeleteVestingTemplate(template.Id);
            }
        }

        [Priority(1)]
        [TestCase(12, CommonDateType.Months, VestFrequency.OnceAtEnd, "RSA", 20485)]
        [TestCase(1, CommonDateType.Years, VestFrequency.OnceAtEnd, "RSA", 20486)]
        [TestCase(4, CommonDateType.Quarters, VestFrequency.OnceAtEnd, "RSA", 20487)]
        [TestCase(12, CommonDateType.Months, VestFrequency.Periodically, "RSA", 20488)]
        [TestCase(1, CommonDateType.Years, VestFrequency.Periodically, "RSA", 20489)]
        [TestCase(4, CommonDateType.Quarters, VestFrequency.Periodically, "RSA", 20490)]
        [TestCase(12, CommonDateType.Months, VestFrequency.OnceAtEnd, "RSU", 20491)]
        [TestCase(1, CommonDateType.Years, VestFrequency.OnceAtEnd, "RSU", 20492)]
        [TestCase(4, CommonDateType.Quarters, VestFrequency.OnceAtEnd, "RSU", 20493)]
        [TestCase(12, CommonDateType.Months, VestFrequency.Periodically, "RSU", 20494)]
        [TestCase(1, CommonDateType.Years, VestFrequency.Periodically, "RSU", 20495)]
        [TestCase(4, CommonDateType.Quarters, VestFrequency.Periodically, "RSU", 20496)]
        [TestCase(12, CommonDateType.Months, VestFrequency.OnceAtEnd, "ISO", 20497)] // create button disabled
        [TestCase(1, CommonDateType.Years, VestFrequency.OnceAtEnd, "ISO", 20498)]
        [TestCase(4, CommonDateType.Quarters, VestFrequency.OnceAtEnd, "ISO", 20499)]
        [TestCase(12, CommonDateType.Months, VestFrequency.Periodically, "ISO", 20500)]
        [TestCase(1, CommonDateType.Years, VestFrequency.Periodically, "ISO", 20501)]
        [TestCase(4, CommonDateType.Quarters, VestFrequency.Periodically, "ISO", 20502)]
        [TestCase(12, CommonDateType.Months, VestFrequency.OnceAtEnd, "NQSO", 20503)]
        [TestCase(1, CommonDateType.Years, VestFrequency.OnceAtEnd, "NQSO", 20504)]
        [TestCase(4, CommonDateType.Quarters, VestFrequency.OnceAtEnd, "NQSO", 20505)]
        [TestCase(12, CommonDateType.Months, VestFrequency.Periodically, "NQSO", 20506)]
        [TestCase(1, CommonDateType.Years, VestFrequency.Periodically, "NQSO", 20507)]
        [TestCase(4, CommonDateType.Quarters, VestFrequency.Periodically, "NQSO", 20508)]

        public void VestScheduleInGrant(int number, CommonDateType unit, VestFrequency frequency, string grantType, int TC)
        {
            var page = NewVestingTemplate.Load();
            page.EnterNameAndDescription(scheduleName, TC.ToString());
            page.UseDefault = true;
            page.Add(number, unit, frequency, 33);
            page.Add(number, unit, frequency, 33);
            page.Add(number, unit, frequency, 34);
            Assert.AreEqual("100", page.Total);
            var list = VestingTemplateDetailsActions.SaveAndExit();
            list.FilterByName(scheduleName);
            Assert.AreEqual(1, list.Grid.Count);

            var grantManager = new GrantManager(Driver, output, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                VestingTemplate = scheduleName,
                GrantPrice = StaticRandom.GetString(10, 50),
                SharesGranted = StaticRandom.GetString(1, 333),
            };

            var grant = grantManager.Create(grantType).Open();
            Assume.That(grant.VestingTemplate, Is.EqualTo(scheduleName), "Bug 32015:UX - Vesting schedule name not updating to show 'custom' sometimes");

            var schedule = GrantDetailsTabBar.OpenVestingSchedule();
            var segments = schedule.GetSegments();
            var asOfDate = schedule.AsOfDate;
            var actualTotalShares = 0;
            for (int i = 0; i < segments.Count; i++)
            {
                var segment = segments[i];
                actualTotalShares += segment.SharesInt;

                var expectedDate = GetVestDateForSegment(asOfDate, number, unit, frequency, segment.SegmentNumberAsInt);
                Assert.AreEqual(expectedDate, segment.Date);
                Assert.AreEqual((i + 1).ToString(), segment.SegmentNumber);
                Assert.AreEqual("Once at End", segment.Frequiency);
            }

            var expectedSegmentsNum = 3 * ((frequency.Equals(VestFrequency.Periodically)) ? number : 1);
            Assert.AreEqual(expectedSegmentsNum, segments.Count);
            Assert.AreEqual(grantManager.SharesGrantedAsInt, actualTotalShares);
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
