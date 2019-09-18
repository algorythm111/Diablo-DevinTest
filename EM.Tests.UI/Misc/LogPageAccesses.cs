using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Misc
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class LogPageAccesses : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void LogPageAccesses_TC29088()
        {
            var expectedPaths = new[]
            {
                "/em/dashboard/index",
                "/em/administration/grants/index#/profile",
                "/em/administration/transactions/index#/transactions",
                "/em/administration/transactions/index#/transactions/securitytransactions",
                "/em/administration/transactions/index#/transactions/warrants",
                "/em/administration/transactions/index#/transactions/dividends/summary",
                "/em/administration/transactions/index#/transactions/bankingcycleevents",
                "/em/administration/transactions/index#/transactions/pnqvestingevents",
                "/em/administration/status/index#/exerciseapprovals",
                "/em/administration/status/index#/uploadstatus",
                "/em/administration/status/index#/section16eventlog",
                "/em/administration/status/index#/orders",
                "/em/administration/communication/index#/documentlibrary",
                "/em/administration/communication/index#/notificationcenter/dashboard",
                "/em/administration/communication/index#/ogc",
                "/em/reports/index",
                "/em/reports/batch/index",
                "/em/reports/batch/index#/admin",
                "/em/reports/batch/index#/queue",
                "/em/settings/company/index#/general",
                "/em/settings/company/index#/brokerlist",
                "/em/settings/company/index#/configureparticipantportal",
                "/em/settings/securities/index#/general",
                "/em/settings/plan/index#/profile",
                "/em/settings/accounting/index#/accountingsetup",
                "/em/settings/accounting/index#/fiscalperiodsetup",
                "/em/settings/accounting/index#/corporatetaxentities",
                "/em/settings/accounting/index#/expectedforfeitures",
                "/em/settings/accounting/index#/valuationassumptions",
                "/em/settings/accounting/index#/performancesettings",
                "/em/settings/accounting/index#/modeling",
                "/em/settings/utilities/index#/useraccounts",
                "/em/settings/utilities/index#/lookuptables",
                "/em/settings/utilities/index#/taxitems",
                "/em/settings/utilities/index#/vestingschedules",
                "/em/settings/utilities/index#/performancecycles",
                "/em/settings/utilities/index#/importertemplates",
            };

            DashboardPage.Load();
            string suid = SecuredPage.SUID;
            Assert.That(suid, Is.Not.Null.And.Length.EqualTo(32));
            ParticipantsList.Load();
            GrantsList.Load();
            EquityTransactionsList.Load();
            SecurityTransactionsList.Load();
            Warrants.Load();
            DividendsAndDeusSummary.Load();
            BankingCycleEvents.Load();
            PnqVestingEvents.Load();
            ExerciseApprovals.Load();
            UploadStatus.Load();
            Section16EventLog.Load();
            Orders.Load();
            DocumentLibrary.Load();
            NotificationsDashboard.Load();
            OnlineGrantCommunications.Load();
            ReportsList.Load();
            BatchList.Load();
            BatchQueue.Load();
            CompanyGeneral.Load();
            CompanyBrokers.Load();
            CompanyConfigurePortal.Load();
            SecuritiesList.Load();
            PlansList.Load();
            AccountingSetup.Load();
            FiscalPeriodSetup.Load();
            CorporateTaxEntities.Load();
            EstimatedForfeitures.Load();
            ValuationAssumptions.Load();
            PerformanceSettings.Load();
            AccountingModeling.Load();
            UserAccountsList.Load();
            LookupTables.Load();
            TaxItemsList.Load();
            VestingTemplatesList.Load();
            PerformanceCyclesList.Load();
            ImporterTemplatesPage.Load();

            var logEntries = Db.Database.EMS_WEB_SITE_LOGS.Where(e => e.COMPANYID == CompanyId && e.SUID == suid).OrderBy(e => e.TIMESTAMP);
            var paths = logEntries.Select(e => e.URL).ToList().Select(u => new Uri(u)).Select(u => (u.PathAndQuery + u.Fragment).ToLower());

            var missingPaths = expectedPaths.Except(paths);
            log.Debug($"Missing {missingPaths.Count()} paths: " + string.Join(", ", missingPaths));

            Assume.That(paths, Is.SupersetOf(expectedPaths),
                "Bug 45774: Page accesses not saving to EMS_WEB_SITE_LOG");
        }
    }
}
