using EM.BusinessLogic.Connectors.Enums;
using EM.Entities.Connectors;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Status.BrokerIntegration;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using static EM.Tests.UI.Model.Diablo.SharedPages.UiGrid;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Status
{
    public class BrokerExportUBS : BaseDiabloTempCompanyTest
    {
        private const string BrokerName = "UBS";
        private const string BrokerInterfaceCode = "BDBI";

        [Category(TestCategory.NonTda)]
        //[TestCase(16247, ExportType.ToBroker)]
        [TestCase(16248, ExportType.ToIssuer)]
        //[TestCase(16249, ExportType.ToBrokerAndIssuer)]
        [Priority(2)]
        public void BrokerExportNow(int tc, ExportType exportType)
        {
            var host = new Uri(EnvironmentManager.Instance.AppServerUrl).Host;
            var company = ApiClient.GetCompany(CompanyId);
            var exportFolder = $"//{host}/SecureFTP/{company.ClientCompanyId}";
            var exportPath = exportFolder + "/grant.txt";

            Db.AddBrokerConnector(CompanyId, BrokerName, BrokerInterfaceCode);

            Directory.CreateDirectory(exportFolder);
            File.Delete(exportPath);

            BrokerIntegrationList.Reload();
            var exportModal = BrokerIntegrationList.Actions.ExportNow();
            exportModal.SelectExportType(exportType);
            exportModal.Submit();

            var wait = new WebDriverWait(Driver, TimeSpan.FromMinutes(5));
            wait.Message = "Waiting until the export status changes to Successful";
            wait.Until(d =>
            {
                BrokerIntegrationList.Reload();
                BrokerIntegrationList.Grid.SortBy(BrokerIntegrationList.Column.ScheduledTime, SortMode.Descending);
                var row = BrokerIntegrationList.Grid.GetData().AsEnumerable().First(r => r.StringField(BrokerIntegrationList.Column.FileType) == "Grant");
                return row.EnumField<TransferStatus>(BrokerIntegrationList.Column.Status) == TransferStatus.Successful;
            });

            Assert.That(File.Exists(exportPath), "Export file wasn't found in the export folder");
        }
    }
}
