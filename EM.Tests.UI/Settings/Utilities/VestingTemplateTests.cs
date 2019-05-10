using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Utilities
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class VestingTemplateTests : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        public void VestingTemplateDelete_TC20484()
        {
            var vestingTemplate = VestingTemplateFactory.CreateOneMonth(GetNextName());
            ApiClient.SaveVestingTemplate(vestingTemplate, false).CheckSuccess();

            var page = VestingTemplatesList.Reload();
            page.FilterByName(vestingTemplate.ScheduleName).SelectByName(vestingTemplate.ScheduleName);
            var list = VestingTemplatesListActions.DeleteSelectedAndConfirm();
            list.FilterByName(vestingTemplate.ScheduleName);
            Assert.That(list.Grid.Count, Is.Zero);
        }

        [Test]
        [Priority(2)]
        public void VestingTemplateModificationDownTo0days_TC24306()
        {
            var numb = 0;
            var unit = CommonDateType.Days;
            var freq = VestFrequency.OnceAtEnd;
            var perc = 100;
            var name = GetNextName();
            var desc = GetNextName();

            DashboardPage.Load();
            NewVestingTemplate.Load();
            NewVestingTemplate.EnterTemplateName(name);
            NewVestingTemplate.EnterDescription(desc);
            NewVestingTemplate.Add(numb, unit, freq, perc);

            var list = VestingTemplateDetailsActions.SaveAndExit();
            TestTemporaryEntities.QueueDisposal(c => c.DeleteVestingTemplate(name, desc));
            var page = list.FilterByName(name).Open();

            Assert.That(page.Segments, Has.Count.EqualTo(1));
            var segment = page.Segments.First();
            Assert.That(segment.PeriodicUnitsAsInt, Is.EqualTo(numb));
            Assert.That(segment.Unit, Is.EqualTo(unit.GetDescription()));
            Assert.That(segment.Frequency, Is.EqualTo(freq.GetDescription()));
            Assert.That(segment.VestingPercentAsInt, Is.EqualTo(perc));

            segment.EnterNumber("1");
            page = VestingTemplateDetailsActions.SaveAndRecalculateAndConfirm().FilterByName(name).Open();
            page.Segments.First().EnterNumber("0");
            VestingTemplateDetailsActions.SaveAndRecalculateAndConfirm();
        }

        [Test] // Bug 22308:UX - Diablo UAT Vesting Template for 0 days to allow for immediate vesting.
        [Priority(2)]
        public void VestingTemplateWith0TimeUnits_TC22249()
        {
            var numberOfUnits = 0;
            var unit = CommonDateType.Days;
            var frequency = VestFrequency.OnceAtEnd;
            var percent = 100;
            var name = GetNextName();
            var desc = GetNextName();

            DashboardPage.Load();
            NewVestingTemplate.Load();
            NewVestingTemplate.EnterTemplateName(name);
            NewVestingTemplate.EnterDescription(desc);
            NewVestingTemplate.Add(numberOfUnits, unit, frequency, percent);

            var scheduleList = VestingTemplateDetailsActions.SaveAndExit();
            TestTemporaryEntities.QueueDisposal(c => c.DeleteVestingTemplate(name, desc));
            var scheduleDetailsPage = scheduleList.FilterByName(name).Open();

            Assert.That(scheduleDetailsPage.Segments, Has.Count.EqualTo(1));
            var scheduleDetailsItem = scheduleDetailsPage.Segments.First();
            Assert.That(scheduleDetailsItem.PeriodicUnitsAsInt, Is.EqualTo(numberOfUnits));
            Assert.That(scheduleDetailsItem.Unit, Is.EqualTo(unit.GetDescription()));
            Assert.That(scheduleDetailsItem.Frequency, Is.EqualTo(frequency.GetDescription()));
            Assert.That(scheduleDetailsItem.VestingPercentAsInt, Is.EqualTo(percent));
        }

        [Test]
        [Category(TestCategory.Bvt)]
        [Priority(2)]
        public void VestingTemplateCreate4Year25_TC25364()
        {
            var number = 12;
            var percentage = 25;
            var name = GetNextName();
            var desc = GetNextName();

            DashboardPage.Load();
            NewVestingTemplate.Load();
            NewVestingTemplate.EnterTemplateName(name);
            NewVestingTemplate.EnterDescription(desc);
            NewVestingTemplate.Add(number, CommonDateType.Months, VestFrequency.OnceAtEnd, percentage);
            NewVestingTemplate.Add(number, CommonDateType.Months, VestFrequency.OnceAtEnd, percentage);
            NewVestingTemplate.Add(number, CommonDateType.Months, VestFrequency.OnceAtEnd, percentage);
            NewVestingTemplate.Add(number, CommonDateType.Months, VestFrequency.OnceAtEnd, percentage);

            var list = VestingTemplateDetailsActions.SaveAndExit();
            TestTemporaryEntities.QueueDisposal(c => c.DeleteVestingTemplate(name, desc));
            var page = list.FilterByName(name).Open();

            Assert.That(page.TemplateName, Is.EqualTo(name));
            Assert.That(page.Description, Is.EqualTo(desc));

            foreach (var segment in page.Segments)
            {
                Assert.That(segment.PeriodicUnitsAsInt, Is.EqualTo(number));
                Assert.That(segment.UnitAsCommonDateType, Is.EqualTo(CommonDateType.Months));
                Assert.That(segment.FrequencyAsVestFrequency, Is.EqualTo(VestFrequency.OnceAtEnd));
                Assert.That(segment.VestingPercentAsInt, Is.EqualTo(percentage));
            }
        }

        [Priority(2)]
        [TestCase(26742, 60, CommonDateType.Days, VestFrequency.OnceAtEnd)]
        [TestCase(26743, 60, CommonDateType.Months, VestFrequency.OnceAtEnd)]
        [TestCase(26744, 12, CommonDateType.Quarters, VestFrequency.OnceAtEnd)]
        [TestCase(26745, 5, CommonDateType.Years, VestFrequency.OnceAtEnd)]
        [TestCase(26746, 60, CommonDateType.Days, VestFrequency.Periodically)]
        [TestCase(26747, 60, CommonDateType.Months, VestFrequency.Periodically)]
        [TestCase(26748, 12, CommonDateType.Quarters, VestFrequency.Periodically)]
        [TestCase(26749, 5, CommonDateType.Years, VestFrequency.Periodically)]
        public void VestingTemplateCreate(int TC, int units, CommonDateType unitType, VestFrequency frequency)
        {
            var percentage = 100;
            var name = GetNextName();
            var desc = GetNextName();

            DashboardPage.Load();
            var page = NewVestingTemplate.Load();
            page.EnterTemplateName(name);
            page.EnterDescription(desc);
            page.Add(units, unitType, frequency, percentage);
            page.UseAsDefault.Select();

            var list = VestingTemplateDetailsActions.SaveAndExit();
            TestTemporaryEntities.QueueDisposal(c => c.DeleteVestingTemplate(name, desc));
            page = list.FilterByName(name).Open();

            Assert.That(page.TemplateName, Is.EqualTo(name));
            Assert.That(page.Description, Is.EqualTo(desc));

            foreach (var segment in page.Segments)
            {
                Assert.That(segment.PeriodicUnitsAsInt, Is.EqualTo(units));
                Assert.That(segment.UnitAsCommonDateType, Is.EqualTo(unitType));
                Assert.That(segment.FrequencyAsVestFrequency, Is.EqualTo(frequency));
                Assert.That(segment.VestingPercentAsInt, Is.EqualTo(percentage));
            }
        }

        [Test]
        [Priority(3)]
        public void VestingTemplateCreateAndOpen_TC18058_TC18054()
        {
            const int numberOfUnits = 6;
            const CommonDateType unit = CommonDateType.Days;
            const VestFrequency frequency = VestFrequency.OnceAtEnd;
            const int percentage = 100;
            var name = GetNextName();
            var desc = GetNextName();

            // Create a vesting template
            var newVestingTemplatePage = VestingTemplatesList.Load().Actions.NewVestingTemplate();
            newVestingTemplatePage.EnterTemplateName(name);
            newVestingTemplatePage.EnterDescription(desc);
            newVestingTemplatePage.Add(numberOfUnits, unit, frequency, percentage);
            VestingTemplateDetailsActions.Load().SaveAndExit();

            TestTemporaryEntities.QueueDisposal(c => c.DeleteVestingTemplate(name, desc));

            // Open the created template from the list page
            var vestingTemplatePage = VestingTemplatesList.FilterByName(name).Open();

            // Check that the fields on the vesting template page match the values it was created with
            Assert.That(vestingTemplatePage.TemplateName, Is.EqualTo(name));
            Assert.That(vestingTemplatePage.Description, Is.EqualTo(desc));
            Assert.That(vestingTemplatePage.Segments, Has.Exactly(1).Items);
            Assert.That(vestingTemplatePage.Segments.Single().PeriodicUnitsAsInt, Is.EqualTo(numberOfUnits));
            Assert.That(vestingTemplatePage.Segments.Single().UnitAsCommonDateType, Is.EqualTo(unit));
            Assert.That(vestingTemplatePage.Segments.Single().FrequencyAsVestFrequency, Is.EqualTo(frequency));
            Assert.That(vestingTemplatePage.Segments.Single().VestingPercentAsInt, Is.EqualTo(percentage));
        }

        [Test]
        [Priority(3)]
        public void VestingTemplateDontAllowIdenticalNamesWhenCreating_TC18060()
        {
            var name = GetNextName();
            var desc = GetNextName();

            var vestingTemplate2 = VestingTemplateFactory.CreateOneMonth(name);
            vestingTemplate2.Id = TestTemporaryEntities.CreateVestingTemplate(vestingTemplate2);

            var newVestingTemplatePage = VestingTemplatesList.Load().Actions.NewVestingTemplate();
            newVestingTemplatePage.EnterTemplateName(name);
            newVestingTemplatePage.EnterDescription(desc);
            newVestingTemplatePage.Add(1, CommonDateType.Days, VestFrequency.OnceAtEnd, 100);
            var alert = newVestingTemplatePage.Actions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.Contain("A Vesting template already exists with this name."));
        }

        [Test]
        [Priority(100)]
        public void VestingTemplateExitWithoutSaving_T36786()
        {
            NewVestingTemplate.Reload();
            NewVestingTemplate.Actions.ExitWithoutSaving();
        }

        [Test]
        [Priority(100)]
        public void VestingTemplateSaveAndExitWithError_T36786()
        {
            NewVestingTemplate.Reload();
            var alert = NewVestingTemplate.Actions.SaveAndExitExpectingError();
            Assert.That(alert.MessageText, Does.StartWith("There are a few fields missing required for save. See the field(s) indicated below"));
            Assert.That(NewVestingTemplate.TemplateNameFlagged);
            Assert.That(NewVestingTemplate.Segments.First().UnitsFlagged);
            Assert.That(NewVestingTemplate.Segments.First().FrequencyFlagged);
        }
    }
}