using EM.Tests.UI.Model.Components;
using EM.Tests.UI.TestBase;
using log4net;
using NUnit.Framework;
using System;
using System.Net.Http;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.WebApi;

namespace EM.Tests.UI.Api
{
    [Category(TestCategory.Smoke)]
    [Category(TestCategory.BamlAndNonBaml)]
    [Parallelizable(ParallelScope.Children)]
    //[TestFixture(null)]
    //[TestFixture("identity")]
    [TestFixture("gzip")]
    public class StaticFiles : IDisposable
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(StaticFiles));
        private readonly HttpClient client;

        public StaticFiles(string acceptEncoding)
        {
            var HttpClientHandler = new HttpClientHandler()
            {
                AutomaticDecompression = System.Net.DecompressionMethods.GZip,
            };

            client = new HttpClient(new WebApiClient.LoggingHandler(HttpClientHandler))
            {
                BaseAddress = new Uri(EnvironmentManager.Instance.BaseUrl),
            };

            if (acceptEncoding != null)
            {
                client.DefaultRequestHeaders.Add("Accept-Encoding", acceptEncoding);
            }
        }

        public void Dispose()
        {
            client?.Dispose();
        }

        [TestCase("/EM/Areas/Dashboard/Angular/dashboard.tmpl.alerts.html")]
        [TestCase("/EM/Areas/Dashboard/Angular/dashboard.tmpl.milestones.html")]
        [TestCase("/EM/Areas/Dashboard/Angular/dashboard.tmpl.news.html")]
        [TestCase("/EM/Areas/Dashboard/Angular/dashboard.tmpl.widget.announcement.html")]
        [TestCase("/EM/Areas/Dashboard/Angular/dashboard.tmpl.widget.batchReports.html")]
        [TestCase("/EM/Areas/Dashboard/Angular/dashboard.tmpl.widget.esppMilestones.html")]
        [TestCase("/EM/Areas/Dashboard/Angular/dashboard.tmpl.widget.esppUploadStatus.html")]
        [TestCase("/EM/Areas/Dashboard/Angular/dashboard.tmpl.widget.pricechart.html")]
        [TestCase("/EM/Areas/Dashboard/Angular/dashboard.tmpl.widget.shareBalance.html")]
        [TestCase("/EM/Areas/Dashboard/Angular/dashboard.tmpl.widget.text.html")]
        [TestCase("/EM/Areas/Dashboard/Angular/dashboard.tmpl.widget.upcoming.html")]

        [TestCase("/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.profile.html")]
        [TestCase("/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.employment.html")]
        [TestCase("/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.contact.html")]
        [TestCase("/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.compensation.html")]
        [TestCase("/EM/Areas/Administration/Angular/Participants/admin.part.tmpl.tax.html")]

        [TestCase("/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.cancellations.html")]
        [TestCase("/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.createGrantCancellation.html")]
        [TestCase("/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.details.html")]
        [TestCase("/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.grantees.html")]
        [TestCase("/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.newGrantConfirm.html")]
        [TestCase("/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.overrides.html")]
        [TestCase("/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.performance.html")]
        [TestCase("/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.processPerformanceEvents.html")]
        [TestCase("/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.processRSEvents.html")]
        [TestCase("/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.profile.html")]
        [TestCase("/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.transactions.html")]
        [TestCase("/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.vestingschedules.html")]

        [TestCase("/EM/Areas/Administration/Angular/Status/admin.status.tmpl.brokerinterface.html")]
        [TestCase("/EM/Areas/Administration/Angular/Status/admin.status.tmpl.esppexportfilter.html")]
        [TestCase("/EM/Areas/Administration/Angular/Status/admin.status.tmpl.esppintegrations.html")]
        [TestCase("/EM/Areas/Administration/Angular/Status/admin.status.tmpl.exerapprovals.html")]
        [TestCase("/EM/Areas/Administration/Angular/Status/admin.status.tmpl.hrpcintegrations.html")]
        [TestCase("/EM/Areas/Administration/Angular/Status/admin.status.tmpl.integrations.html")]
        [TestCase("/EM/Areas/Administration/Angular/Status/admin.status.tmpl.orders.html")]
        [TestCase("/EM/Areas/Administration/Angular/Status/admin.status.tmpl.s16eventlog.html")]
        [TestCase("/EM/Areas/Administration/Angular/Status/admin.status.tmpl.uploadstatus.html")]

        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.details.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.equitytransactions.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.equitytransactionsdetailbase.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.newSecurityTransactionBase.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.newtransaction.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.newTransactionDetails.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.newTransactionSelectUser.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.order.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.repurchaseShares.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.rsEventDetails.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.securityTransactionDetails.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.securitytransactions.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.transactionsbase.html")]
        [TestCase("/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.transferShares.html")]

        [TestCase("/EM/Areas/Reports/Angular/reports.tmpl.searchAndAdd.html")]

        [TestCase("/EM/Areas/SessionProfile/Angular/sessionProfile.tmpl.companySelection.html")]
        [TestCase("/EM/Areas/SessionProfile/Angular/sessionProfile.tmpl.proxyCompanySelection.html")]
        [TestCase("/EM/Areas/SessionProfile/Angular/sessionProfile.tmpl.proxyEquityholderSelection.html")]
        [TestCase("/EM/Areas/SessionProfile/Angular/sessionProfile.tmpl.roleSelection.html")]
        [TestCase("/EM/Areas/SessionProfile/Angular/sessionProfile.tmpl.startProfileSetup.html")]

        [TestCase("/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.chooseticker.html")]
        [TestCase("/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.fiscalperiodsetup.html")]
        [TestCase("/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.forfeitrates.html")]
        [TestCase("/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.modal.peergroupvolatility.html")]
        [TestCase("/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.modeling.html")]
        [TestCase("/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.performancesettings.html")]
        [TestCase("/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.setup.html")]
        [TestCase("/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.statisticalVolatilityCalculation.html")]
        [TestCase("/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.taxentityrates.html")]
        [TestCase("/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.taxentitysetup.html")]
        [TestCase("/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.valuationassumptions.html")]

        [TestCase("/EM/Areas/Settings/Angular/Company/settings.company.tmpl.brokerlist.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/broker.partials/settings.company.tmpl.brokerListSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/configpptportal.partials/settings.company.tmpl.companyLogoAndMessagingSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/general.partials/settings.company.tmpl.companyProfileSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/broker.partials/settings.company.tmpl.companyTransactionDetailsSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/settings.company.tmpl.configpptportal.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/configpptportal.partials/settings.company.tmpl.dashboardPieChartSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/configpptportal.partials/settings.company.tmpl.dashboardSettingsSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/general.partials/settings.company.tmpl.executiveCompSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/broker.partials/settings.company.tmpl.fixExerciseSettingsSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/broker.partials/settings.company.tmpl.fixSettingsSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/general.partials/settings.company.tmpl.ftpSettingsSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/settings.company.tmpl.general.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/general.partials/settings.company.tmpl.generalSettingsSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/configpptportal.partials/settings.company.tmpl.otherSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/configpptportal.partials/settings.company.tmpl.portfolioColumnsSection.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/configpptportal.partials/settings.company.tmpl.portfolioDetailPages.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/configpptportal.partials/settings.company.tmpl.portfolioPageSettings.html")]
        [TestCase("/EM/Areas/Settings/Angular/Company/general.partials/settings.company.tmpl.primaryContactSection.html")]

        [TestCase("/EM/Areas/Settings/Angular/ESPP Plans/settings.esppplans.tmpl.accounting.html")]
        [TestCase("/EM/Areas/Settings/Angular/ESPP Plans/settings.esppplans.tmpl.electionsettings.html")]
        [TestCase("/EM/Areas/Settings/Angular/ESPP Plans/settings.esppplans.tmpl.fmv.html")]
        [TestCase("/EM/Areas/Settings/Angular/ESPP Plans/settings.esppplans.tmpl.list.html")]
        [TestCase("/EM/Areas/Settings/Angular/ESPP Plans/settings.esppplans.tmpl.profile.html")]
        [TestCase("/EM/Areas/Settings/Angular/ESPP Plans/settings.esppplans.tmpl.reserveshares.html")]

        [TestCase("/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.accounting.html")]
        [TestCase("/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.dividendEquivalents.html")]
        [TestCase("/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.fmv.html")]
        [TestCase("/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.profile.html")]
        [TestCase("/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.rounding.html")]
        [TestCase("/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.termination.html")]
        [TestCase("/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.transactions.html")]

        [TestCase("/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.authshares.html")]
        [TestCase("/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.blackoutperiodgroups.html")]
        [TestCase("/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.blackoutperiods.html")]
        [TestCase("/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.deu.html")]
        [TestCase("/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.general.html")]
        [TestCase("/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.prices.html")]
        [TestCase("/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.requestsplit.html")]
        [TestCase("/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.splits.html")]

        [TestCase("/EM/Areas/Settings/Angular/Utilities/ImporterTemplates/settings.util.importertemplates.tmpl.list.html")]
        [TestCase("/EM/Areas/Settings/Angular/Utilities/TaxItems/settings.util.taxitems.tmpl.taxitems.html")]
        [TestCase("/EM/Areas/Settings/Angular/Utilities/TaxItems/settings.util.taxitems.tmpl.taxitemsdetail.html")]
        [TestCase("/EM/Areas/Settings/Angular/Utilities/TaxItems/settings.util.taxitems.tmpl.taxitemtransactions.html")]
        [TestCase("/EM/Areas/Settings/Angular/Utilities/Lookups/settings.util.tmpl.lookkupdetails.html")]
        [TestCase("/EM/Areas/Settings/Angular/Utilities/Lookups/settings.util.tmpl.lookup.exchange.rates.html")]
        [TestCase("/EM/Areas/Settings/Angular/Utilities/Lookups/settings.util.tmpl.lookup.exchange.ratesdetails.html")]
        [TestCase("/EM/Areas/Settings/Angular/Utilities/Lookups/settings.util.tmpl.lookuptables.html")]
        [TestCase("/EM/Areas/Settings/Angular/Utilities/PerformanceCycles/settings.util.tmpl.newPerfcycle.html")]
        [TestCase("/EM/Areas/Settings/Angular/Utilities/PerformanceCycles/settings.util.tmpl.perfcycleDetail.html")]
        [TestCase("/EM/Areas/Settings/Angular/Utilities/PerformanceCycles/settings.util.tmpl.perfcycles.html")]
        [TestCase("/EM/Areas/Settings/Angular/Utilities/settings.util.tmpl.useraccounts.html")]

        [TestCase("/EM/Areas/Settings/Angular/Utilities/VestingTemplates/settings.util.tmpl.vestingtemplatedetails.html")]
        [TestCase("/EM/Areas/Settings/Angular/Utilities/VestingTemplates/settings.util.tmpl.vestingtemplates.html")]

        public void DownloadTemplate(string path)
        {
            for (int i = 0; i < 3; i++)
            {
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, path);
                HttpResponseMessage response = client.SendAsync(request).Result;
                response.EnsureSuccessStatusCode();
                var responseString = response.Content.ReadAsStringAsync().Result;
                // log.Debug(responseString);
                Assert.That(responseString, Has.Length.GreaterThan(64).And.Not.StartsWith("\u001f"));
            }
        }
    }
}
