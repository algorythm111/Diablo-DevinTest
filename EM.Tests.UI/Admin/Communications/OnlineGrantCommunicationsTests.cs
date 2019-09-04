using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Workflow;
using EM.Entities.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Communication.OGC;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;
using System.IO;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Admin.Communications
{
    public class OnlineGrantCommunicationsTests : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        public void FilterByGrantPackageCode_TC30785()
        {
            var grantPackageCodeName = GetNextName();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.AsOfDate = DateTime.Today;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            try
            {
                NewLookup.Load().SelectLookupCategory(LookupCategories.GrantPackageCode);
                NewLookup.EnterLookupValue(grantPackageCodeName);
                NewLookup.EnterLookupDescription(grantPackageCodeName);
                LookupDetailsActions.SaveAndExit();

                var grantManager = new GrantManager(Driver, SecuredPage)
                {
                    EquityHolderCode = equityHolder.EquityHolderCode,
                    GrantDate = DiabloHelper.Today(),
                    GrantPackageCode = grantPackageCodeName,
                };
                grantManager.CreateNqso();

                OnlineGrantCommunications.Load();
                OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCodeName);
                OnlineGrantCommunications.Grid.FilterReset(OnlineGrantCommunications.Column.ParticipantId, equityHolder.EquityHolderCode);
                Assert.That(OnlineGrantCommunications.Grid.Count, Is.EqualTo(1));

                OnlineGrantCommunications.SelectGrantPackageCode(TestData.GrantPackageCode.Officers);
                OnlineGrantCommunications.Grid.FilterReset(OnlineGrantCommunications.Column.ParticipantId, equityHolder.EquityHolderCode);
                Assert.That(OnlineGrantCommunications.Grid.Count, Is.EqualTo(0));
            }
            finally
            {
                var lookupCategory = ApiClient.GetLookupCategories().Single(x => x.Category == LookupCategories.GrantPackageCode.GetDescription());
                var lookupValueIds = ApiClient.GetLookupCategory(lookupCategory.Id).LookupValues.Where(x => x.Value == grantPackageCodeName).Select(x => x.Id);
                foreach (int id in lookupValueIds)
                    ApiClient.DeleteLookup(id).CheckSuccess();
            }
        }

        [Test]
        [Priority(1)]
        public void OgcDisplayParticipantId_TC31075()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var lookup = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode, GetNextName(), GetNextName());
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            var award = AwardFactory.CreateRSU(equityHolder.Id);
            award.GrantPackageCode = lookup.Value;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequired;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetailsProfile.Load();
            var modal = GrantDetailsActions.ViewGrantPackage();
            modal.AcceptForParticipant();
            modal.Dispose();

            Assert.Multiple(() =>
            {
                Assert.That(grantDetailsProfile.GrantPackage, Is.EqualTo(lookup.Value));
                Assert.That(grantDetailsProfile.GrantActionSetupAsEnum, Is.EqualTo(award.GrantActionSetup));
                Assert.That(grantDetailsProfile.GrantActionStatusAsEnum, Is.EqualTo(GrantActionStatus.Accepted));
                Assert.That(grantDetailsProfile.SpecialInstructionsAsEnum, Is.EqualTo(award.SpecialInstructions));
                Assert.That(grantDetailsProfile.GrantActionStatusChangedById, Is.EqualTo(Username).IgnoreCase);
                Assert.That(grantDetailsProfile.GrantActionStatusChangedDateAsDateTime, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromMinutes(10)));
            });
        }

        [Test]
        [Priority(1)]
        public void OgcNewDocumentActionDisabledWhenGrantAccepted_TC31898()
        {
            var lookup = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode, GetNextName(), GetNextName());
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateISO(equityHolder.Id);
            award.GrantPackageCode = lookup.Value;
            award.GrantActionStatus = GrantActionStatus.Accepted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(lookup.Value);
            OnlineGrantCommunicationsActions.Load();
            Assert.That(OnlineGrantCommunicationsActions.NewDocumentEnabled, Is.False);
        }

        [Test]
        [Priority(1)]
        public void OgcAddNewDocumentWhenGrantPending_TC31898()
        {
            var fileName = EnvironmentManager.Instance.GetInputFile("document.doc");

            var lookup = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode, GetNextName(), GetNextName());
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateISO(equityHolder.Id);
            award.GrantPackageCode = lookup.Value;
            award = TestTemporaryEntities.CreateAndGetAward(award, false);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(lookup.Value);
            var modal = OnlineGrantCommunicationsActions.NewDocument();
            modal.Save(fileName, GetNextName());
        }

        [Test]
        [Priority(2)]
        public void OgcAddNewDocumentFileSizeLimit_TC44338()
        {
            var fileSize = 6 * 1024 * 1024;
            var fileName = "BigFile.pdf";
            var tempPath = Path.Combine(EnvironmentManager.Instance.CurrentDirectory, "TempFiles", StaticRandom.GetString());
            var filePath = Path.Combine(tempPath, fileName);

            Directory.CreateDirectory(tempPath);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                fileStream.Write(new byte[fileSize], 0, fileSize);
            }

            var lookup = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode, GetNextName(), GetNextName());
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(lookup.Value);
            var modal = OnlineGrantCommunicationsActions.NewDocument();
            modal.Save(filePath, GetNextName());

            var documentFileNames = OnlineGrantCommunications.PackageCodeDocuments.Select(x => x.FileName);
            Assert.That(documentFileNames, Does.Contain(fileName));
        }

        [Test]
        [Priority(2)]
        public void OgcAddGrantPackageCode_TC16199()
        {
            var fileName = EnvironmentManager.Instance.GetInputFile("document.doc");
            var docName = GetNextName();
            var value = GetNextName();
            var description = GetNextName();
            var lookup = LookupFactory.CreateLookup(LookupCategory.GrantPackageCode, value, description);
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(lookup.Value);
            var modal = OnlineGrantCommunicationsActions.NewDocument();
            modal.EnterFileName(fileName);
            modal.EnterDocumentName(docName);
            modal.Save();

            var award = AwardFactory.CreateISO(FixtureEntityBin.EquityHolder.BusinessObject.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = lookup.Value;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(lookup.Value);
            OnlineGrantCommunications.ReleaseGrantsInPackageForViewing(lookup.Value, award.AwardNumber);

            grantDetailsProfile.Load();
            var viewGrantPackageModal = GrantDetailsActions.ViewGrantPackage();
            Assert.That(viewGrantPackageModal.DocumentName, Is.EqualTo(docName));
        }

        [Category(TestCategory.NonTdaPortal)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PSUB)]
        [Priority(2)]
        public void ReleaseAndUnreleaseAward_TC16201_TC16220(AwardType awardType)
        {
            var grantPackageCode = GetNextName();
            var awardNumber = GetNextName();
            var portalPassword = "Password11";

            // Create a grant package code
            TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, "ReleaseAndUnreleaseAward_TC16201_TC16220");

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id);
            award.GrantPackageCode = grantPackageCode;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award.AwardNumber = awardNumber;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Release the award
            OnlineGrantCommunications.Reload().ReleaseGrantsInPackageForViewing(grantPackageCode, awardNumber);

            // Retrieve the award through API and make sure it has been released
            award = ApiClient.GetAward(award.AwardType, award.Id);
            Assert.True(award.VisibleToParticipant);

            // Open the portal
            var account = ApiClient.GetUserAccountDetails(equityHolder.EquityHolderCode);
            ApiClient.ChangeUserPassword(account.LoginId, account.Password, portalPassword).CheckSuccess();
            var portal = new PortalTest(Driver2, account.LoginId, portalPassword, account.EquityHolderCode);
            portal.LoginPage.Load();

            // Check that the award appears on the dashboard page
            var acceptanceItems = portal.Dashboard.Load().Actions.Where(a => a.ActionText == "Accept" && a.TaskText.Contains(awardNumber)).Select(a => a.TaskText);
            Assert.That(acceptanceItems, Is.Not.Empty);

            // Check that the award appears in the portfolio
            var awardItems = portal.Portfolio.Load().Grants;
            Assert.That(awardItems, Has.Exactly(1).Items);
            Assert.That(awardItems.Single().GrantNumber, Is.EqualTo(awardNumber));

            // Unrelease the award
            OnlineGrantCommunications.Load().UnreleaseAllGrantsInPackage(grantPackageCode);

            // Retrieve the award through API and make sure it has been unreleased
            award = ApiClient.GetAward(award.AwardType, award.Id);
            Assert.False(award.VisibleToParticipant);

            // Check that the award doesn't appear on the dashboard page
            acceptanceItems = portal.Dashboard.Reload().Actions.Where(a => a.ActionText == "Accept" && a.TaskText.Contains(awardNumber)).Select(a => a.TaskText);
            Assert.That(acceptanceItems, Is.Empty);

            // Check that the award doesn't appear in the portfolio
            awardItems = portal.Portfolio.Reload().Grants;
            Assume.That(awardItems, Is.Empty, "Bug 33432:After unreleasing grants in a package they are still listed in portfolio on the Participant Portal");
        }

        [Test]
        [Priority(2)]
        public void GrantPackageDocumentNewDocumentMenuDisabledWhenHasAcceptedGrants_TC16224()
        {
            var grantPackageCode = GetNextName();
            var description = "GrantPackageDocumentNewDocumentMenuDisabledWhenHasAcceptedGrants_TC16224";
            TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, description);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = grantPackageCode;
            award.GrantActionStatus = GrantActionStatus.Accepted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunications.Grid.FilterReset(OnlineGrantCommunications.Column.GrantActionStatus, GrantActionStatus.Accepted.GetDescription());
            Assert.That(OnlineGrantCommunications.Grid, Has.Count.GreaterThan(0));

            OnlineGrantCommunicationsActions.Load();
            Assert.That(OnlineGrantCommunicationsActions.NewDocumentDisplayed, Is.True);
            Assert.That(OnlineGrantCommunicationsActions.NewDocumentEnabled, Is.False);
        }

        [Test]
        [Priority(2)]
        public void GrantPackageDocumentAddNew_TC16224()
        {
            var grantPackageCode = GetNextName();
            var documentName = GetNextName();
            var description = "GrantPackageDocumentAddNew_TC16224";
            var fileName = "document.docx";
            var fileFullName = EnvironmentManager.Instance.GetInputFile(fileName);

            TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, description);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            var modal = OnlineGrantCommunicationsActions.NewDocument();
            modal.EnterFileName(fileFullName);
            modal.EnterDocumentName(documentName);
            var onlineGrantCommunications = modal.Save();

            var packageCodeDocuments = onlineGrantCommunications.PackageCodeDocuments;
            Assert.That(packageCodeDocuments, Has.Exactly(1).Items);
            var packageCodeDocument = packageCodeDocuments.Single();
            Assert.That(packageCodeDocument.DocumentName, Is.EqualTo(documentName));
            Assert.That(packageCodeDocument.FileName, Is.EqualTo(fileName));
            Assert.That(packageCodeDocument.MergeTypeDocument, Is.EqualTo("No"));
            Assert.That(packageCodeDocument.AcceptanceDocument, Is.EqualTo("No"));
        }

        [Test]
        [Priority(2)]
        public void SendNotificationToNotAccepted_TC16221_TC16222()
        {
            var grantPackageCode = GetNextName();
            var subject = GetNextName();

            Db.EnsureActiveSmtpServer();

            // Create a grant package
            TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, GetNextName());

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.EmailAddress = GetNextName() + "@example.com";
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant in the grant package
            var award = AwardFactory.CreateNQSO(equityHolder.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = grantPackageCode;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Release the package and send a notification
            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunicationsActions.ReleaseGrantsInPackageForViewing();
            var modal = OnlineGrantCommunicationsActions.SendNotificationToNotAccepted();
            modal.Send("easiadmin@certent.com", subject, GetNextName());

            // Check that the notification has appeared in the queue
            var emails = Db.GetWorkflowEmails(CompanyId, equityHolder.EmailAddress, subject);
            Assert.That(emails, Is.Not.Empty);
        }

        [Category(TestCategory.NonTdaPortal)]
        [TestCase(16226, GrantActionStatus.Accepted)]
        [TestCase(16228, GrantActionStatus.Declined)]
        [Priority(2)]
        public void GrantPackageDocumentShouldBeAvailableAfterUnrelease(int tc, GrantActionStatus grantActionStatus)
        {
            var grantPackageCode = GetNextName();

            TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, GetNextName());

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = grantPackageCode;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunicationsActions.ReleaseGrantsInPackageForViewing();
            var newDocumentModal = OnlineGrantCommunicationsActions.NewDocument();
            newDocumentModal.Save(EnvironmentManager.Instance.GetInputFile("document.doc"), GetNextName());

            var grantPage = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            grantPage.SelectGrantActionStatus(grantActionStatus);
            grantPage.Actions.Save();

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunications.Grid.FilterReset();
            Assert.That(OnlineGrantCommunications.Grid.Count, Is.EqualTo(1));
            Assert.That(OnlineGrantCommunications.Grid.GetData().Rows[0].EnumField<GrantActionStatus>(OnlineGrantCommunications.Column.GrantActionStatus), Is.EqualTo(grantActionStatus));

            var portal = new PortalTest(Driver2, account);
            portal.PortalSecured.Load();
            var portalGrantDetails = portal.Portfolio.Load().GetGrant(award.AwardNumber).OpenDetails();
            Assert.That(portalGrantDetails.DocumentLinkCount, Is.Positive);

            OnlineGrantCommunications.Grid.SelectAll();
            OnlineGrantCommunicationsActions.UnreleaseAllGrantsInPackage();

            portalGrantDetails = portal.Portfolio.Load().GetGrant(award.AwardNumber).OpenDetails();
            Assert.That(portalGrantDetails.DocumentLinkCount, Is.Positive);
        }

        [Category(TestCategory.NonTdaPortal)]
        [TestCase(GrantActionStatus.Accepted)]
        [TestCase(GrantActionStatus.Declined)]
        public void ResetGrantStatus(GrantActionStatus grantActionStatus)
        {
            var grantPackageCode = GetNextName();

            TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, GetNextName());

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = grantPackageCode;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunicationsActions.ReleaseGrantsInPackageForViewing();

            var grantPage = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            grantPage.SelectGrantActionStatus(grantActionStatus);
            grantPage.Actions.Save();

            var portal = new PortalTest(Driver2, account);
            portal.PortalSecured.Load();
            portal.Portfolio.Reload();
            Assert.That(portal.Portfolio.Grants.Select(x => x.GrantNumber), Does.Contain(award.AwardNumber));
            Assert.That(portal.Portfolio.GetGrant(award.AwardNumber).AcceptDisplayed, Is.False);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunications.Grid.FilterReset();
            Assert.That(OnlineGrantCommunications.Grid.Count, Is.EqualTo(1));
            Assert.That(OnlineGrantCommunications.Grid.GetData().Rows[0].EnumField<GrantActionStatus>(OnlineGrantCommunications.Column.GrantActionStatus), Is.EqualTo(grantActionStatus));
            OnlineGrantCommunications.Grid.SelectAll();
            OnlineGrantCommunications.ResetSelectedGrantStatus();

            grantPage.Load();
            Assert.That(grantPage.GrantActionStatusAsEnum, Is.EqualTo(GrantActionStatus.Pending));

            portal.Portfolio.Reload();
            Assert.That(portal.Portfolio.Grants.Select(x => x.GrantNumber), Does.Contain(award.AwardNumber));
            Assert.That(portal.Portfolio.GetGrant(award.AwardNumber).AcceptDisplayed, Is.True);
        }

        [TestCase(SecurityType.ConvertibleDebt, GrantActionStatus.Accepted)]
        [TestCase(SecurityType.Safe, GrantActionStatus.Declined)]
        public void ResetSeedCapitalStatus(SecurityType securityType, GrantActionStatus grantActionStatus)
        {
            var grantPackageCode = GetNextName();
            var grantPackageCodeId = TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, GetNextName());

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, securityType, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, FixtureEntityBin.EquityHolder.Id, GetNextName());
            issuance.GrantPackageCode = grantPackageCodeId;
            issuance.GrantActionSetupCode = (int)GrantActionSetup.AcceptanceRequested;
            issuance.Id = TestTemporaryEntities.CreateSeedCapitalIssuance(issuance);
            issuance = ApiClient.GetSeedCapitalTransaction(issuance.Id);

            var issuanceDetail = new SeedCapitalTransactionDetail(Driver, issuance.Id, SecuredPage).Load();
            issuanceDetail.SelectGrantActionStatus(grantActionStatus);
            issuanceDetail.Actions.Save();

            OnlineGrantCommunications.Load();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunications.OpenSeedCapital();
            Assert.That(OnlineGrantCommunications.Grid.GetColumnOfEnums<GrantActionStatus>(OnlineGrantCommunications.Column.GrantActionStatus).Single(), Is.EqualTo(grantActionStatus));

            OnlineGrantCommunications.Grid.SelectAll();
            try
            {
                OnlineGrantCommunications.ResetSelectedGrantStatus();
            }
            catch (LoadableComponentException)
            {
                Assert.Inconclusive("Bug 44951: Reset Grant Action Status not working with seed capital issuances");
            }
            Assert.That(OnlineGrantCommunications.Grid.GetColumnOfEnums<GrantActionStatus>(OnlineGrantCommunications.Column.GrantActionStatus).Single(), Is.EqualTo(GrantActionStatus.None));
        }

        [Test]
        [Category(TestCategory.NonTdaPortal)]
        public void GrantShouldNotBeAvailableForAcceptanceAfterUnrelease()
        {
            var grantPackageCode = GetNextName();

            TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, GetNextName());

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = grantPackageCode;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunicationsActions.ReleaseGrantsInPackageForViewing();
            OnlineGrantCommunicationsActions.UnreleaseAllGrantsInPackage();

            var portal = new PortalTest(Driver2, account);
            portal.PortalSecured.Load();
            portal.Portfolio.Load();
            Assume.That(portal.Portfolio.GetGrant(award.AwardNumber).AcceptDisplayed, Is.False,
                "Bug 38776: Grant is available for acceptance on the Portal after the package is unreleased");
        }

        [Test]
        [Category(TestCategory.NonTdaPortal)]
        public void PendingGrantInPortfolio()
        {
            var grantPackageCode = GetNextName();

            TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, GetNextName());

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id);
            award.AwardNumber = GetNextName();
            award.GrantPackageCode = grantPackageCode;
            award.GrantActionSetup = GrantActionSetup.AcceptanceRequested;
            award = TestTemporaryEntities.CreateAndGetAward(award);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunicationsActions.ReleaseGrantsInPackageForViewing();
            Assert.That(OnlineGrantCommunications.Grid.GetColumn(OnlineGrantCommunications.Column.GrantNumber), Is.EqualTo(new[] { award.AwardNumber }));
            Assert.That(OnlineGrantCommunications.Grid.GetColumn(OnlineGrantCommunications.Column.Released), Is.EqualTo(new[] { "Yes" }));

            var portfolio = new PortalTest(Driver2, account).Portfolio.Load();
            Assume.That(portfolio.Grants, Is.Empty, "TODO: Should a pending grant be visible to the participant?");

            ApiClient.ActivatePendingOption(award.Id);

            portfolio.Reload();
            Assert.That(portfolio.Grants.Select(x => x.GrantNumber), Does.Contain(award.AwardNumber));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void TabBarShouldOnlyBeVisibleForPackagesWithSeedCapitalIssuances(bool hasSeedCapital)
        {
            var grantPackageCode = GetNextName();
            var grantPackageCodeId = TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, GetNextName());

            if (hasSeedCapital)
            {
                var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, SecurityType.Safe, TestData.SecurityId.AwardShares, GetNextName());
                seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

                var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, FixtureEntityBin.EquityHolder.Id, GetNextName());
                issuance.GrantPackageCode = grantPackageCodeId;
                issuance.Id = TestTemporaryEntities.CreateSeedCapitalIssuance(issuance);
            }

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            Assert.That(OnlineGrantCommunications.DetailListTabBarDisplayed, Is.EqualTo(hasSeedCapital));
        }

        [TestCase(SecurityType.ConvertibleDebt)]
        [TestCase(SecurityType.Safe)]
        public void SeedCapitalIssuanceInOnlineGrantCommunications(SecurityType securityType)
        {
            var grantPackageCode = GetNextName();
            var grantPackageCodeId = TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, GetNextName());

            var seedCapital = SeedCapitalFactory.CreateSeedCapitalSecurity(CompanyId, securityType, TestData.SecurityId.AwardShares, GetNextName());
            seedCapital.Id = TestTemporaryEntities.CreateSeedCapital(seedCapital, id => Db.DeleteSeedCapitalSecurity(id));

            var issuance = SeedCapitalFactory.CreateSeedCapitalIssuance(seedCapital, FixtureEntityBin.EquityHolder.Id, GetNextName());
            issuance.GrantPackageCode = grantPackageCodeId;
            issuance.GrantActionSetupCode = (int)GrantActionSetup.AcceptanceRequested;
            issuance.Id = TestTemporaryEntities.CreateSeedCapitalIssuance(issuance);
            issuance = ApiClient.GetSeedCapitalTransaction(issuance.Id);

            OnlineGrantCommunications.Reload();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            OnlineGrantCommunications.OpenSeedCapital();

            Assert.That(OnlineGrantCommunications.Grid.Count, Is.EqualTo(1));
            Assert.That(OnlineGrantCommunications.Grid.GetColumn(OnlineGrantCommunications.Column.ParticipantId).Single(), Is.EqualTo(FixtureEntityBin.EquityHolder.EquityHolderCode));
            Assert.That(OnlineGrantCommunications.Grid.GetColumn(OnlineGrantCommunications.Column.Name).Single(), Is.EqualTo(FixtureEntityBin.EquityHolder.BusinessObject.DisplayName.Trim()));
            Assert.That(OnlineGrantCommunications.Grid.GetColumn(OnlineGrantCommunications.Column.SecurityName).Single(), Is.EqualTo(seedCapital.SecurityName));
            Assert.That(OnlineGrantCommunications.Grid.GetColumnOfDecimals(OnlineGrantCommunications.Column.PricipalIssued).Single(), Is.EqualTo(issuance.DebtIssued));
            Assert.That(OnlineGrantCommunications.Grid.GetColumnOfEnums<GrantActionSetup>(OnlineGrantCommunications.Column.GrantActionSetup).Single(), Is.EqualTo((GrantActionSetup)issuance.GrantActionSetupCode));
            Assert.That(OnlineGrantCommunications.Grid.GetColumnOfDates(OnlineGrantCommunications.Column.IssueDate).Single(), Is.EqualTo(issuance.IssueDate));
        }
    }
}
