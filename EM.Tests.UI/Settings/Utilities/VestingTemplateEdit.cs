using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.VestingTemplates;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;
using TestContext = NUnit.Framework.TestContext;

namespace EM.Tests.UI.Settings.Utilities
{
    public class VestingTemplateEdit : BaseDiabloTest
    {
        private VestingTemplate vestingTemplate;
        private VestingTemplateDetails vestingTemplateDetails;

        [SetUp]
        public void SetUp()
        {
            vestingTemplate = VestingTemplateFactory.CreateOneMonth(GetNextName());
            vestingTemplate.Id = TestTemporaryEntities.CreateVestingTemplate(vestingTemplate);
            vestingTemplateDetails = new VestingTemplateDetails(Driver, SecuredPage, vestingTemplate.Id.ToString());
        }

        [Test]
        [Priority(3)]
        public void VestingTemplateUpdate_TC18059()
        {
            var newName = GetNextName();
            var newDescription = GetNextName();
            var newNumber = TestContext.CurrentContext.Random.Next(5, 20);
            var newUnit = CommonDateType.Days;
            var newFrequency = VestFrequency.Periodically;

            vestingTemplateDetails.Reload();
            vestingTemplateDetails.EnterTemplateName(newName);
            vestingTemplateDetails.EnterDescription(newDescription);
            var vestingScheduleSegment = vestingTemplateDetails.Segments.First();
            vestingScheduleSegment.EnterNumber(newNumber);
            vestingScheduleSegment.SelectUnit(newUnit);
            vestingScheduleSegment.SelectFrequency(newFrequency);
            VestingTemplateDetailsActions.Load().SaveAndRecalculateAndConfirm();

            vestingTemplateDetails = VestingTemplatesList.Load().FilterByName(newName).Open();
            Assert.That(vestingTemplateDetails.TemplateName, Is.EqualTo(newName));
            Assert.That(vestingTemplateDetails.Description, Is.EqualTo(newDescription));
            Assert.That(vestingTemplateDetails.Segments, Has.Exactly(1).Items);
            Assert.That(vestingTemplateDetails.Segments.Single().PeriodicUnitsAsInt, Is.EqualTo(newNumber));
            Assert.That(vestingTemplateDetails.Segments.Single().UnitAsCommonDateType, Is.EqualTo(newUnit));
            Assert.That(vestingTemplateDetails.Segments.Single().FrequencyAsVestFrequency, Is.EqualTo(newFrequency));
        }

        [Test]
        [Priority(3)]
        public void VestingTemplateDontAllowIdenticalNamesWhenUpdating_TC18060()
        {
            var name2 = GetNextName();

            var vestingTemplate2 = VestingTemplateFactory.CreateOneMonth(name2);
            vestingTemplate2.Id = TestTemporaryEntities.CreateVestingTemplate(vestingTemplate2);

            DashboardPage.Load();
            VestingTemplatesList.Load();
            var vestingTemplatePage = VestingTemplatesList.FilterByName(vestingTemplate.ScheduleName).Open();
            vestingTemplatePage.EnterTemplateName(name2);
            var alert = VestingTemplateDetailsActions.Load().SaveAndRecalculateAndConfirmExpectingError();
            Assert.That(alert.MessageText, Does.Contain("A Vesting template already exists with this name."));
        }

        [Test]
        [Priority(100)]
        public void VestingTemplateExitWithoutSavingWhenUpdating_T36786()
        {
            vestingTemplateDetails.Reload();
            vestingTemplateDetails.EnterTemplateName(GetNextName());
            vestingTemplateDetails.EnterDescription(GetNextName());
            vestingTemplateDetails.Actions.ExitWithoutSaving();

            vestingTemplateDetails.Load();
            Assert.That(vestingTemplateDetails.TemplateName, Is.EqualTo(vestingTemplate.ScheduleName));
            Assert.That(vestingTemplateDetails.Description, Is.EqualTo(vestingTemplate.Description));
        }
    }
}
