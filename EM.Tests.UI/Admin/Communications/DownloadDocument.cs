using EM.BusinessLogic.Plans.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.IO;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Communications
{
    [ExcludeBrowser(Browser.Firefox)]
    [ExcludeBrowser(Browser.IE)]
    [BrowserMode(Browser.Chrome, BrowserMode.Gui)]
    [Category(TestCategory.IE)]
    public class DownloadDocument : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void MarketPriceatAwardWordsMergeTagNeedsDecimals_TC31127_TC31253_TC33421()
        {
            var date = DateTime.Today;
            var grantPackageCode = GetNextName();
            var marketPrice = 51.25m;

            const string fileName = "Test Acceptance Document.htm";
            const string contentType = "text/html";
            // const string fileName = "Test Acceptance Document.docx";
            // const string contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            var filePath = EnvironmentManager.Instance.GetInputFile(fileName);

            // Create Security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.AddMarketPrices(date, 7, marketPrice);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create Plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            foreach (var fmv in plan.FairMarketValueDefinitions)
            {
                fmv.PriceDay = PriceDay.TransactionDay;
            }
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create GrantPackageCode
            var lookupId = TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, grantPackageCode);

            // Create Document
            var document = DocumentFactory.CreateGrantPackageDocument(GetNextName(), (int)DocumentCategory.Miscellaneous, lookupId);
            document.Id = TestTemporaryEntities.CreateDocument(document, filePath, contentType);

            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create Award
            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id, awardDate: date);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = grantPackageCode;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            // Release grants
            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunicationsActions.ReleaseGrantsInPackageForViewing();

            // Download document
            grantDetailsProfile.Load();
            var modal = GrantDetailsActions.ViewGrantPackage();
            Assert.That(modal.GrantPrice, Is.EqualTo(marketPrice.ToString()));
            var downloadedFileName = modal.ViewDownloadDocument();
            var fileLines = File.ReadLines(downloadedFileName);

            Assert.That(fileLines, Has.One.Contains(marketPrice.ToString()));
            Assert.That(fileLines, Has.One.Contains($"<span id='FIRSTNAME'>{equityHolder.FirstName}</span>").And.Contains($"<span id='LASTNAME'>{equityHolder.LastName}</span>"));
            Assert.That(fileLines, Has.One.Contains(equityHolder.EquityHolderCode));
            Assert.That(fileLines, Has.One.Contains(plan.PlanName));
            Assert.That(fileLines, Has.One.Contains(award.AwardNumber));
            Assert.That(fileLines, Has.One.Contains(DiabloHelper.Date(award.GrantDate)));
            Assert.That(fileLines, Has.One.Contains($"<span id='SHARESGRANTED'>{award.SharesGranted:0.#}</span>"));
        }

        [Test]
        [Priority(1)]
        [Category(TestCategory.NonTdaPortal)]
        [Category(TestCategory.IE)]
        public void SignatureInMergedDocument_TC31843()
        {
            var grantPackageCode = GetNextName();
            const string fileName = "Test Acceptance Document.htm";
            const string contentType = "text/html";
            var filePath = EnvironmentManager.Instance.GetInputFile(fileName);

            // Create GrantPackageCode
            var lookupId = TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, grantPackageCode);

            // Create Document
            var document = DocumentFactory.CreateGrantPackageDocument(GetNextName(), (int)DocumentCategory.Miscellaneous, lookupId);
            document.Id = TestTemporaryEntities.CreateDocument(document, filePath, contentType);

            // Create EquityHolder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            // Create Award
            var award = AwardFactory.CreateNQSO(equityHolder.Id, FixtureEntityBin.Plan.BusinessObject.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id, awardDate: DateTime.Today);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = grantPackageCode;
            award.GrantActionSetup = GrantActionSetup.Acknowledgement;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Release grants
            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunicationsActions.ReleaseGrantsInPackageForViewing();

            // Accept the grant
            var portal = new PortalTest(Driver2, account);
            portal.Portfolio.Load().GetGrant(award.AwardNumber).Accept().AcceptGrant(equityHolder.LastName);

            // Download document
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var modal = GrantDetailsActions.ViewGrantPackage();
            var downloadedFileName = modal.ViewDownloadDocument();
            var fileLines = File.ReadLines(downloadedFileName);

            // Find the signature in the downloaded document
            Assert.That(fileLines, Has.One.Contains($"<span id='SIGNATURE'><img src='data:image/"));
            Assert.That(fileLines, Has.One.Contains($"<span id='SIGNATURE_DATE'>{DateTime.Today:M'/'d'/'yyyy}</span>"));
        }
    }
}
