using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Settings.Securities
{
    public class SecuritySplit : BaseDiabloTempCompanyTest
    {
        [Test]
        public void ProcessSecuritySplit()
        {
            const int conversionFactorPostSplit = 5;
            const int conversionFactorPreSplit = 2;
            const RoundingRule fractionalSharesRounding = RoundingRule.Up;
            const RoundingRule stockPriceRounding = RoundingRule.Standard54;
            const int priceRoundingPrecision = 2;
            var recordSplitDate = DateTime.Today.AddMonths(-6);
            var declarationDate = DateTime.Today.AddYears(-1);
            var payableDate = DateTime.Today.AddMonths(-2);
            var exDate = DateTime.Today;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = ApiClient.CreateSecurity(security).CheckSuccess().CreatedId();
            var securitySplitsPage = new SecurityDetailSplits(Driver, security.Id, SecuredPage).Load();

            var splitEditModal = securitySplitsPage.RequestNew();
            splitEditModal.SetRecordSplitDate(recordSplitDate);
            splitEditModal.SetConversionFactorPostSplit(conversionFactorPostSplit);
            splitEditModal.SetConversionFactorPreSplit(conversionFactorPreSplit);
            splitEditModal.SelectFractionalSharesRoundingRule(fractionalSharesRounding);
            splitEditModal.SelectStockPriceRoundingRule(stockPriceRounding);
            splitEditModal.SetPriceRoundingPrecision(priceRoundingPrecision);
            splitEditModal.SetDeclarationDate(declarationDate);
            splitEditModal.SetPayableDate(payableDate);
            splitEditModal.SetExDate(exDate);
            splitEditModal.SelectApprovedForProcessing();
            splitEditModal.SaveAndClose();

            CompleteRequestedSecuritySplit(security.Id);

            securitySplitsPage.Load();
            Assert.That(securitySplitsPage.Items.Single().ProcessingStartValue, Is.Not.Empty);
            Assert.That(securitySplitsPage.Items.Single().ProcessingEndValue, Is.Not.Empty);

            splitEditModal = securitySplitsPage.Items.Single().Edit();
            Assert.That(splitEditModal.RecordSplitDateAsDateTime, Is.EqualTo(recordSplitDate));
            Assert.That(splitEditModal.ConversionFactorPostSplitAsDecimal, Is.EqualTo(conversionFactorPostSplit));
            Assert.That(splitEditModal.ConversionFactorPreSplitAsDecimal, Is.EqualTo(conversionFactorPreSplit));
            Assert.That(splitEditModal.FractionalSharesRoundingRule, Is.EqualTo(fractionalSharesRounding));
            Assert.That(splitEditModal.StockPriceRoundingRule, Is.EqualTo(stockPriceRounding));
            Assert.That(splitEditModal.PriceRoundingPrecisionAsInt, Is.EqualTo(priceRoundingPrecision));
            Assert.That(splitEditModal.DeclarationDateAsDateTime, Is.EqualTo(declarationDate));
            Assert.That(splitEditModal.PayableDateAsDateTime, Is.EqualTo(payableDate));
            Assert.That(splitEditModal.ExDateAsDateTime, Is.EqualTo(exDate));
            Assert.That(splitEditModal.ApprovedForProcessing, Is.True);
            Assert.That(splitEditModal.ProcessingBeginDate, Is.Not.Empty);
            Assert.That(splitEditModal.ProcessingEndDate, Is.Not.Empty);
        }

        [Test]
        [Priority(1)]
        public void MultipleSecuritySplits_TC32386()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.AddStockSplit();
            security.StockSplits.Single().ApprovedForProcessing = true;
            security.Id = ApiClient.CreateSecurity(security).CheckSuccess().CreatedId();

            CompleteRequestedSecuritySplit(security.Id);

            var securitySplitsPage = new SecurityDetailSplits(Driver, security.Id, SecuredPage).Load();

            var splitEditModal = securitySplitsPage.RequestNew();
            splitEditModal.SetRecordSplitDate(DateTime.Today);
            splitEditModal.SetConversionFactorPostSplit(2);
            splitEditModal.SetConversionFactorPreSplit(1);
            splitEditModal.SelectFractionalSharesRoundingRule(RoundingRule.Down);
            splitEditModal.SelectStockPriceRoundingRule(RoundingRule.Down);
            splitEditModal.SetPriceRoundingPrecision(2);
            splitEditModal.SetDeclarationDate(DateTime.Today);
            splitEditModal.SetPayableDate(DateTime.Today);
            splitEditModal.SetExDate(DateTime.Today);
            splitEditModal.SaveAndClose();

            Assert.That(securitySplitsPage.Items[0].IsApprovedForProcessingSelected, Is.True);
            Assert.That(securitySplitsPage.Items[0].ProcessingStartValue, Is.Not.Empty);
            Assert.That(securitySplitsPage.Items[0].ProcessingEndValue, Is.Not.Empty);
            Assert.That(securitySplitsPage.Items[1].IsApprovedForProcessingSelected, Is.False);
            Assert.That(securitySplitsPage.Items[1].ProcessingStartValue, Is.Empty);
            Assert.That(securitySplitsPage.Items[1].ProcessingEndValue, Is.Empty);
        }

        private void CompleteRequestedSecuritySplit(decimal securityId)
        {
            var securitySplitId = Db.Database.BS__EMS_SECURITIES.Single(s => s.SECURITYID == securityId).BS__EMS_SECURITY_SPLIT.Single().SECURITYSPLITID;

            var submitSplitJob = "begin pkg_ems_process_request.stocksplits(inrequestid => :inrequestid, inpriority => 1); end;";
            Db.Database.Database.ExecuteSqlCommand(submitSplitJob, new OracleParameter("inrequestid", securitySplitId));

            Db.Database.Database.ExecuteSqlCommand("begin pkg_ems_deq_job_typ2.main(); end;");
            Db.Database.SaveChanges();

            // Before processing a stock split, the system terminates all user sessions, so we need to relogin.
            ApiClient.Relogin(EnvironmentManager.Instance.MultipleRolesRW.Name, EnvironmentManager.Instance.MultipleRolesRW.Password, (int)LoginRole.StockOptionAdmin, CompanyId);
            LoginPage.Load();
        }
    }
}
