using EM.Tests.UI.TestBase;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo;
using OpenQA.Selenium;
using EM.Tests.UI.Model.Components;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc
{
    public class ClipboardTests : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        [Category(TestCategory.Unstable)] // Pasting from clipboard doesn't work in headless mode
        public void GrantListPasteDateToFilter_TC24323()
        {
            var grantDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified).AddMonths(-1);

            var award = AwardFactory.CreateNQSO(TestData.EquityHolderId.Bmann, TestData.PlanId.OptionPlan, awardDate: grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award);

            GrantsList.Reload();
            var filterInputs = GrantsList.Grid.GetFilterInputs(GrantsList.Column.GrantDate);
            Assert.That(filterInputs, Has.Exactly(2).Items);

            Thread thread = new Thread(() => Clipboard.SetText(DiabloHelper.Date(grantDate)));
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            filterInputs[0].SendKeys(OpenQA.Selenium.Keys.Control + "a");
            filterInputs[0].SendKeys(OpenQA.Selenium.Keys.Control + "v");
            Driver.WaitForDiabloSpinner();
            GrantsList.Grid.WaitForFilterRefresh();

            filterInputs[1].SendKeys(OpenQA.Selenium.Keys.Control + "a");
            filterInputs[1].SendKeys(OpenQA.Selenium.Keys.Control + "v");
            Driver.WaitForDiabloSpinner();
            GrantsList.Grid.WaitForFilterRefresh();

            var filterDates = filterInputs.Select(e => DiabloHelper.ParseDate(e.Value()));
            Assert.That(filterDates, Is.EquivalentTo(new[] { grantDate, grantDate }));

            var dates = GrantsList.Grid.GetColumnOfDates(GrantsList.Column.GrantDate);
            Assert.That(dates, Is.Not.Empty.And.All.EqualTo(grantDate));
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.Unstable)] // Pasting from clipboard doesn't work in headless mode
        public void GrantListPasteDateToCurrentDate_TC24323()
        {
            var grantDate = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified).AddMonths(-1);

            var award = AwardFactory.CreateNQSO(TestData.EquityHolderId.Bmann, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award);

            GrantsList.Reload();
            GrantsList.FilterReset();
            GrantsList.FilterByGrantNumber(award.AwardNumber);

            Thread thread = new Thread(() => Clipboard.SetText(DiabloHelper.Date(grantDate)));
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            var currentDateElement = Driver.FindElement(By.CssSelector("[date-model='vm.currentSelectedDate'] input"));
            currentDateElement.SendKeys(OpenQA.Selenium.Keys.Control + "a");
            currentDateElement.SendKeys(OpenQA.Selenium.Keys.Control + "v");
            currentDateElement.SendKeys(OpenQA.Selenium.Keys.Tab);
            Driver.WaitForDiabloSpinner();
            GrantsList.Grid.WaitForFilterRefresh();

            Assert.That(GrantsList.Grid.CurrentSelectedDateAsDateTime, Is.EqualTo(grantDate));
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            Assert.That(GrantsList.Grid.GetColumnOfDecimals(GrantsList.Column.SharesVested).Single(), Is.EqualTo(0));

            var newCurrentDate = grantDate.AddMonths(1);
            thread = new Thread(() => Clipboard.SetText(DiabloHelper.Date(newCurrentDate)));
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            currentDateElement.SendKeys(OpenQA.Selenium.Keys.Control + "a");
            currentDateElement.SendKeys(OpenQA.Selenium.Keys.Control + "v");
            currentDateElement.SendKeys(OpenQA.Selenium.Keys.Tab);
            Driver.WaitForDiabloSpinner();
            GrantsList.Grid.WaitForFilterRefresh();

            Assert.That(GrantsList.Grid.CurrentSelectedDateAsDateTime, Is.EqualTo(newCurrentDate));
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            Assert.That(GrantsList.Grid.GetColumnOfDecimals(GrantsList.Column.SharesVested).Single(), Is.EqualTo(award.SharesGranted));
        }
    }
}
