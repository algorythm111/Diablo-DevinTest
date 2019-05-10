using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Status.EsppIntegration;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlOnly)]
    public class EsppStatus : BaseDiabloTest
    {
        public EsppStatus()
            : base(LoginRole.ESPPPlanAdmin, true, "Rush Enterprises", 664651)
        {
            Assume.That(EnvironmentManager.Instance.TestingEnvironment.TestingDataSource, Is.EqualTo("baml"));
        }

        [Test]
        public void EsppStatusExportFiltersCreateBiWeeklyDelete_TC36580()
        {
            var fileIdentifier = GetNextName();
            var fileName = GetNextName();

            EsppIntegrations.Load();
            var esppExportFilter = EsppIntegrations.Actions.ConfigureInterface();
            var modal = esppExportFilter.Actions.AddNewFileConfiguration();
            modal.EnterFileIdentifier(fileIdentifier);
            modal.SelectType("Standard");
            modal.EnterFileName(fileName);
            modal.Filter.Load().SelectByText("Active Enrollments");
            //modal.SiteId.Load().SelectByText("Payroll Site 01");
            modal.SelectSchedule("Bi-weekly");
            modal.SelectScheduleDay(DayOfWeek.Sunday);
            //modal.SelectHolidayProcessing("Deliver on Previous Business Day");
            esppExportFilter = modal.Save();

            var filter = new Dictionary<string, string[]>()
            {
                { EsppExportFilter.Column.FileIdentifier, new [] { fileIdentifier } },
                { EsppExportFilter.Column.FileName, new [] { fileName } },
            };

            esppExportFilter.Grid.FilterReset(filter);
            Assert.That(esppExportFilter.Grid, Has.Count.EqualTo(1));
            esppExportFilter.Grid.SelectAll();
            esppExportFilter.Actions.DeleteSelected();
            esppExportFilter.Grid.FilterReset(filter);
            Assert.That(esppExportFilter.Grid, Has.Count.Zero);
        }
    }
}
