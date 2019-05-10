using EM.BusinessLogic.Reports;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System.Collections.Generic;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppLookups : BaseDiabloTest
    {
        public EsppLookups()
            : base(LoginRole.ESPPPlanAdmin, true)
        { }

        [Priority(100)]
        [TestCase(EsppLookupCategory.EsppSubscriptionAgreementCode)]
        //[TestCase(EsppLookupCategory.ReportAudiences)]
        public void EsppLookupCreate(EsppLookupCategory esppLookupCategory)
        {
            var value = GetNextName();
            var description = GetNextName();

            EsppLookups.Load();
            var details = EsppLookups.Actions.NewLookup();
            details.Save(esppLookupCategory, value, description);
            var id = details.Id;
            EsppTestTemporaryEntities.QueueDisposal(c => c.DeleteLookup(id));

            EsppLookups.Load();
        }

        [Priority(100)]
        [TestCase(EsppLookupCategory.EsppSubscriptionAgreementCode)]
        [TestCase(EsppLookupCategory.ReportAudiences)]
        [Test]
        public void EsppLookupDelete(EsppLookupCategory esppLookupCategory)
        {
            var lookup = LookupFactory.CreateLookup((int)esppLookupCategory);
            lookup.Id = EsppApiClient.SaveLookup(lookup).CreatedId();

            var filter = new Dictionary<string, string[]>()
            {
                {Model.Diablo.Settings.EsppLookups.EsppLookups.Column.LookupValue, new [] { lookup.Value} },
                {Model.Diablo.Settings.EsppLookups.EsppLookups.Column.LookupDescription, new [] { lookup.Description} },
            };

            EsppLookups.Reload();
            EsppLookups.SelectCategory(esppLookupCategory);
            EsppLookups.Grid.FilterReset(filter);
            Assert.That(EsppLookups.Grid.Count, Is.EqualTo(1));
            EsppLookups.Grid.SelectAll();
            EsppLookups.Actions.DeleteAndConfirm();
            EsppLookups.Grid.FilterReset(filter);
            Assert.That(EsppLookups.Grid.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void EsppLookupAddReportAudience_TC37114()
        {
            var rerpotsEnum = ReportsEnum._25KLimitDetail;
            var value = GetNextName();
            var description = GetNextName();

            EsppLookups.Load();
            var details = EsppLookups.Actions.NewLookup();
            details.Save(EsppLookupCategory.ReportAudiences, value, description);
            var id = details.Id;
            EsppTestTemporaryEntities.QueueDisposal(c => c.DeleteLookup(id));

            var reportLaunch = new ReportLaunchPage(Driver, SecuredPage, rerpotsEnum.Code());
            reportLaunch.Load();
            reportLaunch.Audiences.Load().UncheckAll().SelectByText(value);
            reportLaunch.SaveCategorization();
            EsppTestTemporaryEntities.QueueDisposal(c => c.UpdateCategorizationOptions(rerpotsEnum.Code(), new ReportOptions()));

            var filter = new Dictionary<string, string[]>()
            {
                {ReportsList.Column.ReportTitle.GetDescription(), new [] { rerpotsEnum.Title()} },
                {ReportsList.Column.Audience.GetDescription(), new [] { value } },
            };

            ReportsList.Load();
            ReportsList.Grid.FilterReset(filter);
            Assert.That(ReportsList.Grid, Has.Count.AtLeast(1));
        }
    }
}
