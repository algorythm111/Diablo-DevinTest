using EM.Tests.UI.Model.Diablo.Administration.Status.EsppIntegration;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.SharedPages.UiGrid;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppTmpCompany : BaseDiabloTempCompanyTest
    {
        public EsppTmpCompany()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        /*[Priority(2)]
        [Test]
        public void EsppDashboardMilestonesWidget_TC34701()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            DashboardPage.Load();
            var m = DashboardPage.MilestoneMessages;

            Assert.Multiple(() =>
            {
                Assert.That(m[0].Date, Is.EqualTo(offeringPeriod.BeginDate).Within(TimeSpan.FromDays(1)), "Date 1");
                Assert.That(m[0].Message, Is.EqualTo($"Reminder to set PP begin date FMV for OP {offeringPeriod.OfferingPeriodNumber}, PP 1"), "Message 1");
                Assert.That(m[1].Date, Is.EqualTo(offeringPeriod.EndDate).Within(TimeSpan.FromDays(1)), "Date 2");
                Assert.That(m[1].Message, Is.EqualTo($"End date for OP {offeringPeriod.OfferingPeriodNumber}"), "Message 2");
            });
        }*/

        [Priority(2)]
        [Test]
        public void EsppDashboardMilestonesWidget_TC34052_TC34701()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan);
            offeringPeriod.BeginDate = DateTime.Today.AddMonths(1);
            offeringPeriod.EndDate = DateTime.Today.AddMonths(2);
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            DashboardPage.Load();
            var messages = DashboardPage.MilestoneMessages.Select(m => m.Message);
            Assert.That(messages, Does.Contain($"Begin date for OP {offeringPeriod.OfferingPeriodNumber}"));
            Assert.That(messages, Does.Contain($"Begin date for OP {offeringPeriod.OfferingPeriodNumber}, PP {purchasePeriod.PurchasePeriodNum}"));
            Assert.That(messages, Does.Contain($"Enrollment Period Begin date for OP {offeringPeriod.OfferingPeriodNumber}"));
            Assert.That(messages, Does.Contain($"Reminder to set PP begin date FMV for OP {offeringPeriod.OfferingPeriodNumber}, PP {purchasePeriod.PurchasePeriodNum}"));
            Assert.That(messages, Does.Contain($"Enrollment Period End date for OP {offeringPeriod.OfferingPeriodNumber}"));
            Assert.That(messages, Does.Contain($"Purchase Date for OP {offeringPeriod.OfferingPeriodNumber}, PP {purchasePeriod.PurchasePeriodNum}"));
            Assert.That(messages, Does.Contain($"Reminder to set purchase date FMV for OP {offeringPeriod.OfferingPeriodNumber}, PP {purchasePeriod.PurchasePeriodNum}"));
            Assert.That(messages, Does.Contain($"End date for OP {offeringPeriod.OfferingPeriodNumber}"));
            Assert.That(messages, Does.Contain($"End date for OP {offeringPeriod.OfferingPeriodNumber}, PP {purchasePeriod.PurchasePeriodNum}"));
        }

        [Priority(2)]
        [Category(TestCategory.BamlOnly)]
        [Test]
        public void EsppExportFileConfigurationLookBackDate_TC38051()
        {
            var fileIdentifier = GetNextName();
            var lookBackDate = new DateTime(2010, 1, 1);
            var lookBackTime = new TimeSpan(1, 40, 0); // 1:40:00 AM

            Db.AddBrokerConnector(CompanyId, "BAML Broker Company", "Boomi");

            var exportFiltersPage = EsppIntegrations.Load().Actions.ConfigureInterface();
            var addNewFileConfigurationModal = exportFiltersPage.Actions.AddNewFileConfiguration();
            addNewFileConfigurationModal.EnterFileIdentifier(fileIdentifier);
            addNewFileConfigurationModal.SelectType("Standard");
            addNewFileConfigurationModal.EnterFileName(GetNextName());
            addNewFileConfigurationModal.SelectFileFormat("TXT");
            addNewFileConfigurationModal.SelectSchedule("Daily");
            addNewFileConfigurationModal.SelectScheduleDay("Everyday");
            //addNewFileConfigurationModal.SelectHolidayProcessing("Deliver on Previous Business Day");
            addNewFileConfigurationModal.UseDateRangeLookback.Select();
            addNewFileConfigurationModal.EnterLookBackDate(lookBackDate);
            addNewFileConfigurationModal.LookBackTime.Enter(lookBackTime);
            addNewFileConfigurationModal.Filter.Load().SelectByText("Active Enrollments");
            addNewFileConfigurationModal.Save();

            var editFileConfigurationModal = exportFiltersPage.OpenByFileIdentifier(fileIdentifier);
            Assert.That(editFileConfigurationModal.UseDateRangeLookback.Selected, Is.True);
            Assert.That(editFileConfigurationModal.LookBackDate, Is.EqualTo(lookBackDate));
            Assert.That(editFileConfigurationModal.LookBackTime.Value(), Is.EqualTo(lookBackTime));
        }

        [Priority(2)]
        [Category(TestCategory.BamlOnly)]
        [Test]
        public void EsppExportFileConfigurationLookBackDateAndTime_TC40395()
        {
            var fileIdentifier = GetNextName();
            var lookBackDate = new DateTime(2010, 1, 1);
            var lookBackTime = new TimeSpan(1, 40, 0); // 1:40:00 AM

            Db.AddBrokerConnector(CompanyId, "BAML Broker Company", "Boomi");

            var exportFiltersPage = EsppIntegrations.Load().Actions.ConfigureInterface();
            var addNewFileConfigurationModal = exportFiltersPage.Actions.AddNewFileConfiguration();
            addNewFileConfigurationModal.EnterFileIdentifier(fileIdentifier);
            addNewFileConfigurationModal.SelectType("Standard");
            addNewFileConfigurationModal.EnterFileName(GetNextName());
            addNewFileConfigurationModal.SelectFileFormat("TXT");
            addNewFileConfigurationModal.SelectSchedule("Daily");
            addNewFileConfigurationModal.SelectScheduleDay("Everyday");
            addNewFileConfigurationModal.Filter.Load().SelectByText("Active Enrollments");
            new Actions(Driver).MoveToElement(Driver.FindElement(By.CssSelector(".modal-dialog .modal-header .modal-title"))).Click().Perform();

            Assert.That(addNewFileConfigurationModal.LookBackDateDisplayed, Is.False);
            Assert.That(addNewFileConfigurationModal.LookBackTimeDisplayed, Is.False);
            addNewFileConfigurationModal.UseDateRangeLookback.Select();
            Assert.That(addNewFileConfigurationModal.LookBackDateDisplayed, Is.True);
            Assert.That(addNewFileConfigurationModal.LookBackTimeDisplayed, Is.True);
            addNewFileConfigurationModal.UseDateRangeLookback.Deselect();
            Assert.That(addNewFileConfigurationModal.LookBackDateDisplayed, Is.False);
            Assert.That(addNewFileConfigurationModal.LookBackTimeDisplayed, Is.False);
            addNewFileConfigurationModal.UseDateRangeLookback.Select();
            Assert.That(addNewFileConfigurationModal.LookBackDateDisplayed, Is.True);
            Assert.That(addNewFileConfigurationModal.LookBackTimeDisplayed, Is.True);

            addNewFileConfigurationModal.SaveExpectingError();
            addNewFileConfigurationModal.EnterLookBackDate(lookBackDate);
            addNewFileConfigurationModal.SaveExpectingError();
            addNewFileConfigurationModal.LookBackTime.Enter(lookBackTime);
            addNewFileConfigurationModal.Save();

            var editFileConfigurationModal = exportFiltersPage.OpenByFileIdentifier(fileIdentifier);
            Assert.That(editFileConfigurationModal.UseDateRangeLookback.Selected, Is.True);
            Assert.That(editFileConfigurationModal.LookBackDate, Is.EqualTo(lookBackDate));
            Assert.That(editFileConfigurationModal.LookBackTime.Value(), Is.EqualTo(lookBackTime));
        }

        [Priority(2)]
        [Category(TestCategory.BamlOnly)]
        [Test]
        public void EsppExportFileConfigurationWithoutLookBackDate_TC40395()
        {
            var fileIdentifier = GetNextName();
            var lookBackDate = new DateTime(2010, 1, 1);
            var lookBackTime = new TimeSpan(1, 40, 0); // 1:40:00 AM

            Db.AddBrokerConnector(CompanyId, "BAML Broker Company", "Boomi");

            var exportFiltersPage = EsppIntegrations.Load().Actions.ConfigureInterface();
            var addNewFileConfigurationModal = exportFiltersPage.Actions.AddNewFileConfiguration();
            addNewFileConfigurationModal.EnterFileIdentifier(fileIdentifier);
            addNewFileConfigurationModal.SelectType("Standard");
            addNewFileConfigurationModal.EnterFileName(GetNextName());
            addNewFileConfigurationModal.SelectFileFormat("TXT");
            addNewFileConfigurationModal.SelectSchedule("Daily");
            addNewFileConfigurationModal.SelectScheduleDay("Everyday");
            addNewFileConfigurationModal.Filter.Load().SelectByText("Active Enrollments");
            addNewFileConfigurationModal.Save();

            var editFileConfigurationModal = exportFiltersPage.OpenByFileIdentifier(fileIdentifier);
            Assert.That(editFileConfigurationModal.UseDateRangeLookback.Selected, Is.False);
            Assert.That(editFileConfigurationModal.LookBackDateDisplayed, Is.False);
            Assert.That(editFileConfigurationModal.LookBackTimeDisplayed, Is.False);

            editFileConfigurationModal.UseDateRangeLookback.Select();
            Assert.That(editFileConfigurationModal.LookBackDateDisplayed, Is.True);
            Assert.That(editFileConfigurationModal.LookBackTimeDisplayed, Is.True);
            Assert.That(editFileConfigurationModal.LookBackDate, Is.Null);
            Assert.That(editFileConfigurationModal.LookBackTime.IsEmpty(), Is.True);
        }

        [TestCase("Daily", "Weekdays")]
        [TestCase("Weekly", "Wednesday")]
        [TestCase("Bi-weekly", "Friday")]
        [TestCase("Monthly", "Last Day")]
        [TestCase("Quarterly", "10")]
        [TestCase("Enrollment Window Close", null)]
        [TestCase("Prior to Purchase Date", "20")]
        [Priority(2)]
        [Category(TestCategory.BamlOnly)]
        public void EsppExportFileConfigurationScheduleType_TC37597(string schedule, string day)
        {
            var fileIdentifier = GetNextName();

            Db.AddBrokerConnector(CompanyId, "BAML Broker Company", "Boomi");

            var exportFiltersPage = EsppIntegrations.Reload().Actions.ConfigureInterface();
            var addNewFileConfigurationModal = exportFiltersPage.Actions.AddNewFileConfiguration();
            addNewFileConfigurationModal.EnterFileIdentifier(fileIdentifier);
            addNewFileConfigurationModal.SelectType("Standard");
            addNewFileConfigurationModal.EnterFileName(GetNextName());
            addNewFileConfigurationModal.SelectFileFormat("TXT");
            addNewFileConfigurationModal.SelectSchedule(schedule);
            if (day != null)
                addNewFileConfigurationModal.SelectScheduleDay(day);
            addNewFileConfigurationModal.Filter.Load().SelectByText("Active Enrollments");
            addNewFileConfigurationModal.Save();

            var editFileConfigurationModal = exportFiltersPage.OpenByFileIdentifier(fileIdentifier);
            Assert.That(editFileConfigurationModal.Schedule, Is.EqualTo(schedule));
            if (day != null)
                Assert.That(editFileConfigurationModal.ScheduleDay, Is.EqualTo(day));
            else
                Assert.That(editFileConfigurationModal.ScheduleDay, Is.Empty);
        }

        [Priority(2)]
        [Category(TestCategory.BamlOnly)]
        [Test]
        public void EsppExportFileConfigurationStartTime_TC37576()
        {
            var fileIdentifier = GetNextName();
            var newStartDate = DateTime.Today.AddMonths(2);

            Db.AddBrokerConnector(CompanyId, "BAML Broker Company", "Boomi");

            var exportFiltersPage = EsppIntegrations.Load().Actions.ConfigureInterface();
            var addNewFileConfigurationModal = exportFiltersPage.Actions.AddNewFileConfiguration();
            Assert.That(addNewFileConfigurationModal.StartDate, Is.EqualTo(DateTime.Today));

            addNewFileConfigurationModal.EnterFileIdentifier(fileIdentifier);
            addNewFileConfigurationModal.SelectType("Standard");
            addNewFileConfigurationModal.EnterFileName(GetNextName());
            addNewFileConfigurationModal.SelectFileFormat("TXT");
            addNewFileConfigurationModal.SelectSchedule("Daily");
            addNewFileConfigurationModal.SelectScheduleDay("Everyday");
            addNewFileConfigurationModal.Filter.Load().SelectByText("Active Enrollments");
            addNewFileConfigurationModal.EnterStartDate(newStartDate);

            var initialStartTime = addNewFileConfigurationModal.StartTime.Value();
            addNewFileConfigurationModal.StartTime.Enter(initialStartTime.Subtract(TimeSpan.FromMinutes(30)));
            var alert = addNewFileConfigurationModal.SaveExpectingError();
            Assert.That(alert.MessageText, Does.StartWith("Start Time should be between"));

            var newStartTime = initialStartTime.Add(TimeSpan.FromMinutes(30));
            addNewFileConfigurationModal.StartTime.Enter(newStartTime);
            addNewFileConfigurationModal.Save();

            var editFileConfigurationModal = exportFiltersPage.OpenByFileIdentifier(fileIdentifier);
            Assert.That(editFileConfigurationModal.StartDate, Is.EqualTo(newStartDate));
            Assert.That(editFileConfigurationModal.StartTime.Value(), Is.EqualTo(newStartTime));
        }

        [Priority(2)]
        [Category(TestCategory.BamlOnly)]
        [Test]
        public void MeridiemPopupShouldCloseOnClickOutsideTheBox_TC38077()
        {
            Db.AddBrokerConnector(CompanyId, "BAML Broker Company", "Boomi");

            var exportFiltersPage = EsppIntegrations.Load().Actions.ConfigureInterface();
            var addNewFileConfigurationModal = exportFiltersPage.Actions.AddNewFileConfiguration();
            addNewFileConfigurationModal.UseDateRangeLookback.Select();

            addNewFileConfigurationModal.LookBackTime.ClickMeridiemButton();
            Assert.That(addNewFileConfigurationModal.LookBackTime.IsMeridiemPopupDisplayed(), Is.True);

            new Actions(Driver).MoveToElement(Driver.FindElement(By.CssSelector(".modal-dialog .modal-header .modal-title"))).Click().Perform();
            new WebDriverWait(Driver, TimeSpan.FromSeconds(10)).Until(d => !addNewFileConfigurationModal.LookBackTime.IsMeridiemPopupDisplayed());
        }

        [Priority(2)]
        [Category(TestCategory.BamlOnly)]
        [Test]
        public void NoDuplicatesInEsppExportFilters_TC38578()
        {
            var fileIdentifier = GetNextName();

            Db.AddBrokerConnector(CompanyId, "BAML Broker Company", "Boomi");

            var exportFiltersPage = EsppIntegrations.Load().Actions.ConfigureInterface();
            var addNewFileConfigurationModal = exportFiltersPage.Actions.AddNewFileConfiguration();
            addNewFileConfigurationModal.EnterFileIdentifier(fileIdentifier);
            addNewFileConfigurationModal.SelectType("Standard");
            addNewFileConfigurationModal.EnterFileName(GetNextName());
            addNewFileConfigurationModal.SelectFileFormat("TXT");
            addNewFileConfigurationModal.SelectSchedule("Daily");
            addNewFileConfigurationModal.SelectScheduleDay("Everyday");
            addNewFileConfigurationModal.Filter.Load().SelectByText("Active Enrollments");
            addNewFileConfigurationModal.Save();

            exportFiltersPage.Grid.FilterReset();
            Assert.That(exportFiltersPage.Grid.GetColumn(EsppExportFilter.Column.FileIdentifier).Count(x => x == fileIdentifier), Is.EqualTo(1));
            exportFiltersPage.Grid.SortBy(EsppExportFilter.Column.FileIdentifier, SortMode.Ascending);
            Assert.That(exportFiltersPage.Grid.GetColumn(EsppExportFilter.Column.FileIdentifier).Count(x => x == fileIdentifier), Is.EqualTo(1));
            exportFiltersPage.Grid.SortBy(EsppExportFilter.Column.FileIdentifier, SortMode.Descending);
            Assert.That(exportFiltersPage.Grid.GetColumn(EsppExportFilter.Column.FileIdentifier).Count(x => x == fileIdentifier), Is.EqualTo(1));
            exportFiltersPage.Reload();
            Assert.That(exportFiltersPage.Grid.GetColumn(EsppExportFilter.Column.FileIdentifier).Count(x => x == fileIdentifier), Is.EqualTo(1));
        }
    }
}
