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
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    public class RoleEsppPlanAdminAs : BaseDiabloTempCompanyTest
    {
        public RoleEsppPlanAdminAs() :
            base(LoginRole.ESPPPlanAdminAS, true)
        { }

        [Test]
        public void RoleESPPPlanAdminASDashboard()
        {
            DashboardPage.Load();
        }

        [Test]
        [Priority(2)]
        public void RoleESPPPlanAdminASReportAudience_TC37114()
        {
            var rerpotsEnum = ReportsEnum._25KLimitDetail;
            var value = GetNextName();
            var description = GetNextName();

            var lookup = LookupFactory.CreateLookup((int)EsppLookupCategory.ReportAudiences, value, description);
            lookup.Id = EsppTestTemporaryEntities.CreateLookup(lookup);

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
