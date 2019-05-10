using EM.BusinessLogic.Connectors.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Status.BrokerIntegration;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Data;
using System.IO;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using static EM.Tests.UI.Model.Diablo.SharedPages.UiGrid;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Status
{
    public class BrokerIntegration : BaseDiabloTest
    {
        // Must set: SA > Company Information > Broker / Interface = UBS / BDBI

        [Test]
        [Priority(2)]
        public void ExportNowDialogCancel_TC16250()
        {
            BrokerIntegrationList.Reload().Actions.ExportNow().Cancel();
        }

        [Test]
        [Priority(2)]
        public void OpeningImportNowDialog_TC16251()
        {
            BrokerIntegrationList.Reload().Actions.ImportNow();
        }

        [Test]
        [Priority(2)]
        public void ImportNowChooseButton_TC16252()
        {
            var listPage = BrokerIntegrationList.Reload();
            var importModal = listPage.Reload().Actions.ImportNow();

            Assert.That(importModal.ChooseFileButtonEnabled);
        }

        [Test]
        [Priority(2)]
        public void ChoosingFileToImport_TC16253()
        {
            var fileName = "newtxns.txt";

            var listPage = BrokerIntegrationList.Reload();
            var importModal = listPage.Actions.ImportNow();
            importModal.ChooseFile(EnvironmentManager.Instance.GetInputFile(fileName));

            Assert.That(importModal.FileName, Is.EqualTo(fileName));
        }

        [Test]
        [Priority(2)]
        public void ImportNowCancel_TC16255()
        {
            var listPage = BrokerIntegrationList.Reload();
            var importModal = listPage.Reload().Actions.ImportNow();
            importModal.Cancel();
        }

        [Test]
        [Priority(2)]
        public void ImportNow_TC16254()
        {
            var fileName = "newtxns.txt";

            var listPage = BrokerIntegrationList.Reload();
            var importModal = listPage.Reload().Actions.ImportNow();
            importModal.ChooseFile(EnvironmentManager.Instance.GetInputFile(fileName));
            listPage = importModal.Import();

            listPage.Grid.SortBy(BrokerIntegrationList.Column.ScheduledTime, SortMode.Descending);

            var row = listPage.Grid.GetRow(0);
            Assert.That(row, Has.Exactly(7).Items);
            Assert.That(row[BrokerIntegrationList.Column.FileType], Is.EqualTo("Transaction"));
            Assert.That(row[BrokerIntegrationList.Column.TransferType], Is.EqualTo("Import (Manual)"));
        }

        [Test]
        [Priority(2)]
        public void ConfigureInterface_TC16256()
        {
            var listPage = BrokerIntegrationList.Reload();
            var interfaceConfigurationModal = listPage.Actions.ConfigureInterface();
            interfaceConfigurationModal.Load().Cancel();
        }

        [Test]
        [Priority(2)]
        public void ConfigureInterfaceAutomaticApproval_TC16257()
        {
            var listPage = BrokerIntegrationList.Reload();
            var interfaceConfigurationModal = listPage.Actions.ConfigureInterface().Load();

            interfaceConfigurationModal.AutomaticApproval.Select();
            interfaceConfigurationModal.Save();
            interfaceConfigurationModal = listPage.Actions.ConfigureInterface().Load();
            Assert.That(interfaceConfigurationModal.AutomaticApproval.Selected, Is.True);

            interfaceConfigurationModal.AutomaticApproval.Deselect();
            interfaceConfigurationModal.Save();
            interfaceConfigurationModal = listPage.Actions.ConfigureInterface().Load();
            Assert.That(interfaceConfigurationModal.AutomaticApproval.Selected, Is.False);
        }
    }
}
