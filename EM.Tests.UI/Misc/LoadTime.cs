using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Communication;
using EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary;
using EM.Tests.UI.Model.Diablo.Administration.Communication.OGC;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.Model.Diablo.Administration.Status;
using EM.Tests.UI.Model.Diablo.Administration.Status.Orders;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Reports;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.Model.Diablo.Settings.Accounting;
using EM.Tests.UI.Model.Diablo.Settings.Company;
using EM.Tests.UI.Model.Diablo.Settings.Plans;
using EM.Tests.UI.Model.Diablo.Settings.Securities;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.ImporterTemplates;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.LookupTables;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.PerformanceCycles;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.TaxItems;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.UserAccounts;
using EM.Tests.UI.Model.Diablo.Settings.Utilities.VestingTemplates;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Misc
{
    [Category(TestCategory.SelfTest)]
    public class LoadTime : BaseDiabloTest
    {
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            SecuredPage.Load();
        }

        [TestCase(typeof(DashboardPage))]
        [TestCase(typeof(ParticipantsList))]
        [TestCase(typeof(GrantsList))]
        [TestCase(typeof(EquityTransactionsList))]
        [TestCase(typeof(SecurityTransactionsList))]
        [TestCase(typeof(Warrants))]
        [TestCase(typeof(DividendsAndDeusSummary))]
        [TestCase(typeof(DividendsAndDeusDetail))]
        [TestCase(typeof(BankingCycleEvents))]
        [TestCase(typeof(PnqVestingEvents))]
        [TestCase(typeof(ExerciseApprovals))]
        [TestCase(typeof(UploadStatus))]
        [TestCase(typeof(Section16EventLog))]
        [TestCase(typeof(Orders))]
        [TestCase(typeof(DocumentLibrary))]
        [TestCase(typeof(NotificationsDashboard))]
        [TestCase(typeof(CustomNotifications))]
        [TestCase(typeof(OnlineGrantCommunications))]
        [TestCase(typeof(ReportsList))]
        [TestCase(typeof(BatchList))]
        [TestCase(typeof(BatchQueue))]
        [TestCase(typeof(CompanyGeneral))]
        [TestCase(typeof(CompanyBrokers))]
        [TestCase(typeof(CompanyConfigurePortal))]
        [TestCase(typeof(SecuritiesList))]
        [TestCase(typeof(PlansList))]
        [TestCase(typeof(AccountingSetup))]
        [TestCase(typeof(FiscalPeriodSetup))]
        [TestCase(typeof(CorporateTaxEntities))]
        [TestCase(typeof(EstimatedForfeitures))]
        [TestCase(typeof(ValuationAssumptions))]
        [TestCase(typeof(PerformanceSettings))]
        [TestCase(typeof(AccountingModeling))]
        [TestCase(typeof(UserAccountsList))]
        [TestCase(typeof(LookupTablesList))]
        [TestCase(typeof(TaxItemsList))]
        [TestCase(typeof(VestingTemplatesList))]
        [TestCase(typeof(PerformanceCyclesList))]
        [TestCase(typeof(ImporterTemplatesPage))]
        public void LoadTimeTest(Type pageType)
        {
            dynamic instance = Activator.CreateInstance(pageType, Driver, SecuredPage);
            TimeSpan dur;
            instance.Load(out dur);
            log.Debug($"{pageType} : {dur}");
            Assert.That(dur, Is.LessThan(TimeSpan.FromSeconds(20)));
        }
    }
}
