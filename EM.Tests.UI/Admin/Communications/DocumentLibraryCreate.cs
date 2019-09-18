using EM.Entities.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Communications
{
    public class DocumentLibraryCreate : BaseDiabloTest
    {
        private string documentName;
        private string documentDescription;
        private string documentFileName;
        private string documentCategory;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            documentCategory = "Participant";
            documentFileName = EnvironmentManager.Instance.GetInputFile("document.docx");
        }

        [SetUp]
        public void SetUp()
        {
            documentName = GetNextName();
            documentDescription = GetNextName();

            DashboardPage.Load();
        }

        [TearDown]
        public void TearDown()
        {
            var documents = ApiClient.GetAllDocuments().Where(d => d.DocumentName == documentName);
            Assert.That(documents.Count, Is.LessThanOrEqualTo(1));
            if (documents.Any())
            {
                ApiClient.DeleteDocument(documents.First().Id).CheckSuccess();
            }
        }

        [Priority(2)]
        [Category(TestCategory.BamlAndNonBaml)]
        [TestCase(16196, "document.doc", true)]
        [TestCase(16196, "document.docx", true)]
        [TestCase(16198, "document.pdf", true)]
        [TestCase(16200, "document.htm", true)]
        [TestCase(16200, "document.html", true)]
        [TestCase(16200, "document.txt", false)]
        [TestCase(16200, "document.mht", false)]
        [TestCase(32985, "logo.exe", false)]
        public void DocumentLibraryUploadDocumentOfType(int TC, string fileName, bool successResult)
        {
            var documentFileName = EnvironmentManager.Instance.GetInputFile(fileName);

            NewDocument.Load();
            NewDocument.ChooseFile(documentFileName);
            NewDocument.EnterName(documentName);
            NewDocument.SelectDocumentCategory(documentCategory);
            NewDocument.MergeTypeDocument.Select();

            if (successResult)
            {
                NewDocument.Actions.Save();
            }
            else
            {
                var alert = NewDocument.Actions.SaveExpectingError();
                Assert.That(alert.MessageText, Is.EqualTo("No file selected, please select a file through the File Upload button."));
            }
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.BamlAndNonBaml)]
        public void DocumentLibraryDeleteDocumentFromGrantPackage_TC16223()
        {
            var fileName = EnvironmentManager.Instance.GetInputFile("document.docx");
            var grantPackageCode = GetNextName();

            TestTemporaryEntities.CreateLookup(LookupCategory.GrantPackageCode, grantPackageCode, "DeleteDocumentFromGrantPackage_TC16223");

            NewDocument.Load();
            NewDocument.ChooseFile(fileName);
            NewDocument.EnterName(documentName);
            NewDocument.SelectDocumentCategory(documentCategory);
            NewDocument.SelectGrantPackageCodeLinked(grantPackageCode);
            NewDocument.Actions.Save();

            OnlineGrantCommunications.Load();
            OnlineGrantCommunications.SelectGrantPackageCode(grantPackageCode);
            Assert.That(OnlineGrantCommunications.PackageCodeDocuments, Has.Exactly(1).Items);
            var document = OnlineGrantCommunications.PackageCodeDocuments.Single();
            document.DeleteAndConfirm();
            Assert.That(OnlineGrantCommunications.PackageCodeDocuments, Is.Empty);
        }


        [Test]
        [Priority(2)]
        [Category(TestCategory.BamlAndNonBaml)]
        public void DocumentLibraryAddNewDocument_TC16230()
        {
            NewDocument.Load();
            NewDocument.ChooseFile(documentFileName);
            NewDocument.EnterName(documentName);
            NewDocument.SelectDocumentCategory(documentCategory);
            NewDocument.Actions.Save();

            var grid = CommunicationsTabBar.OpenDocumentLibrary().Grid;
            grid.FilterBy(DocumentLibrary.Column.DocumentName, documentName);
            var row = grid.GetRow(0);

            Assert.That(row[DocumentLibrary.Column.Category], Is.EqualTo(documentCategory));
            Assert.That(row[DocumentLibrary.Column.DocumentName], Is.EqualTo(documentName));
            Assert.That(row[DocumentLibrary.Column.FileName], Is.EqualTo(Path.GetFileName(documentFileName)));
        }


        // Bug 29042:UX - Public Document added on Document Library is not visible in Portal to all participants
        [Test]
        [Priority(2)]
        [Category(TestCategory.NonTdaPortal)]
        public void DocumentLibraryAddNewPublicDocument_TC16231()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            NewDocument.Load();
            NewDocument.ChooseFile(documentFileName);
            NewDocument.EnterName(documentName);
            NewDocument.EnterDescription(documentDescription);
            NewDocument.SelectDocumentCategory(documentCategory);
            NewDocument.EnterEffectiveDate(DateTime.Today.AddDays(-1));
            NewDocument.PublicFlag.Select();
            NewDocument.Actions.Save();

            var PortalTest = new PortalTest(Driver2, account);
            var document = PortalTest.Documents.Load().GetAccountDocument(documentName);
            Assert.That(document, Is.Not.Null);
            Assert.That(document.Name, Is.EqualTo(documentName));
            Assert.That(document.Description, Is.EqualTo(documentDescription));
        }


        [Test]
        [Priority(2)]
        [Category(TestCategory.NonTdaPortal)]
        public void DocumentLibraryAddNewOgcDocument_TC16232()
        {
            var grantPackageCode = GetNextName();
            var description = "DocumentLibraryAddNewOgcDocument_TC16232";

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var lookup = LookupFactory.CreateLookup((int)LookupCategory.GrantPackageCode, grantPackageCode, description);
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            var award = AwardFactory.CreateISO(equityHolder.Id, FixtureEntityBin.Plan.BusinessObject.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id);
            award.GrantPackageCode = lookup.Value;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewDocument.Load();
            NewDocument.ChooseFile(documentFileName);
            NewDocument.EnterName(documentName);
            NewDocument.EnterDescription(documentDescription);
            NewDocument.SelectDocumentCategory(documentCategory);
            NewDocument.EnterEffectiveDate(DateTime.Today.AddDays(-1));
            NewDocument.PublicFlag.Deselect();
            NewDocument.SelectGrantPackageCodeLinked(lookup.Value);
            NewDocument.Actions.Save();

            var portal = new PortalTest(Driver, account);
            portal.Portfolio.Load();
            var grants = portal.Portfolio.Grants;
            Assert.That(grants, Has.Exactly(1).Items);
            Assert.That(grants.Single().GrantNumber, Is.EqualTo(award.AwardNumber));
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.NonTdaPortal)]
        public void DocumentLibraryAddNewExercisePackageCodeDocument_TC16233()
        {
            var exercisePackageCode = GetNextName();
            var description = "DocumentLibraryAddNewExercisePackageCodeDocument_TC16233";

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var lookup = LookupFactory.CreateLookup((int)LookupCategory.ExercisePackageCode, exercisePackageCode, description);
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            var award = AwardFactory.CreateISO(equityHolder.Id, FixtureEntityBin.Plan.BusinessObject.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id);
            award.GrantPackageCode = lookup.Value;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewDocument.Load();
            NewDocument.ChooseFile(documentFileName);
            NewDocument.EnterName(documentName);
            NewDocument.EnterDescription(documentDescription);
            NewDocument.SelectDocumentCategory(documentCategory);
            NewDocument.EnterEffectiveDate(DateTime.Today.AddDays(-1));
            NewDocument.PublicFlag.Deselect();
            NewDocument.SelectExercisePackageCodeLinked(lookup.Value);
            NewDocument.Actions.Save();

            var portal = new PortalTest(Driver, account);
            portal.Portfolio.Load();
            var grants = portal.Portfolio.Grants;
            Assert.That(grants, Has.Exactly(1).Items);
            Assert.That(grants.Single().GrantNumber, Is.EqualTo(award.AwardNumber));
        }


        [Test]
        [Priority(2)]
        [Category(TestCategory.NonTdaPortal)]
        public void DocumentLibraryAddNewPlanLinkedDocument_TC16234()
        {
            var exercisePackageCode = GetNextName();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, FixtureEntityBin.Security.BusinessObject.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateISO(equityHolder.Id, plan.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewDocument.Load();
            NewDocument.ChooseFile(documentFileName);
            NewDocument.EnterName(documentName);
            NewDocument.EnterDescription(documentDescription);
            NewDocument.SelectDocumentCategory(documentCategory);
            NewDocument.EnterEffectiveDate(DateTime.Today.AddDays(-1));
            NewDocument.PublicFlag.Deselect();
            NewDocument.OpenPlansLinkedSupressingWarning().UncheckAll().SelectByText(plan.PlanName);
            NewDocument.Actions.Save();

            var portal = new PortalTest(Driver, account);
            portal.Portfolio.Load();
            var grants = portal.Portfolio.Grants;
            Assert.That(grants, Has.Exactly(1).Items);
            Assert.That(grants.Single().GrantNumber, Is.EqualTo(award.AwardNumber));
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.NonTdaPortal)]
        public void DocumentLibraryAddNewLinkedDocument_TC16235()
        {
            var exercisePackageCode = GetNextName();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, FixtureEntityBin.Security.BusinessObject.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var lookup = LookupFactory.CreateLookup((int)LookupCategory.ExercisePackageCode, exercisePackageCode, GetNextName());
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup);

            var award = AwardFactory.CreateSSAR(equityHolder.Id, plan.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id);
            award.GrantPackageCode = lookup.Value;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewDocument.Load();
            NewDocument.ChooseFile(documentFileName);
            NewDocument.EnterName(documentName);
            NewDocument.EnterDescription(documentDescription);
            NewDocument.SelectDocumentCategory(documentCategory);
            NewDocument.EnterEffectiveDate(DateTime.Today.AddDays(-1));
            NewDocument.PublicFlag.Deselect();
            NewDocument.SelectExercisePackageCodeLinked(lookup.Value);
            NewDocument.OpenPlansLinkedSupressingWarning().UncheckAll().SelectByText(plan.PlanName);
            NewDocument.Actions.Save();

            var portal = new PortalTest(Driver, account);
            portal.Portfolio.Load();
            var grants = portal.Portfolio.Grants;
            Assert.That(grants, Has.Exactly(1).Items);
            Assert.That(grants.Single().GrantNumber, Is.EqualTo(award.AwardNumber));
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.BamlAndNonBaml)]
        public void DocumentLibraryDeleteDocument_TC16236()
        {
            NewDocument.Load().Save(documentFileName, documentName, documentCategory);
            var list = CommunicationsTabBar.OpenDocumentLibrary();
            list.Grid.FilterReset();
            list.Load().DeleteAllByName(documentName);
            Driver.Navigate().Refresh();
            var grid = DocumentLibrary.Load().Grid;
            grid.FilterBy(DocumentLibrary.Column.DocumentName, documentName);
            Assert.That(grid.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.BamlAndNonBaml)]
        public void DocumentLibraryLinkToPlan_TC28358()
        {
            var category = DocumentCategory.VestExerciseRelease;
            var effectiveDate = new DateTime(2017, 7, 15);
            var planName = FixtureEntityBin.Plan.BusinessObject.PlanName;

            NewDocument.Load();
            NewDocument.ChooseFile(documentFileName);
            NewDocument.EnterName(documentName);
            NewDocument.SelectDocumentCategory(category);
            NewDocument.EnterEffectiveDate(effectiveDate);
            NewDocument.OpenPlansLinkedSupressingWarning().UncheckAll().SelectByText(planName);
            NewDocument.Actions.Save();

            DashboardPage.Load();
            DocumentLibrary.Load();
            DocumentLibrary.Grid.FilterReset(DocumentLibrary.Column.DocumentName, documentName);
            Assert.That(DocumentLibrary.Grid.Count, Is.EqualTo(1));

            var popover = DocumentLibrary.HoverLinkedToColumn(0);
            string popoverText = popover.PopoverText;
            Assert.That(popoverText, Does.Contain(planName));

            var details = DocumentLibrary.Open(DocumentLibrary.Column.DocumentName, documentName);
            Assert.That(details.Plans.SelectedOptions, Has.Exactly(1).Items.And.One.Contain(planName));
        }

        [Test]
        [Priority(1)]
        [Category(TestCategory.BamlAndNonBaml)]
        // Bug 33265:UX - Document Library new document does not appear on list page until refresh
        public void DocumentLibraryLinkToParticipantAndPlan_TC30853()
        {
            var category = DocumentCategory.VestExerciseRelease;
            var effectiveDate = new DateTime(2017, 7, 15);
            var planName = FixtureEntityBin.Plan.BusinessObject.PlanName;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            NewDocument.Reload();
            NewDocument.ChooseFile(documentFileName);
            NewDocument.EnterName(documentName);
            NewDocument.SelectDocumentCategory(category);
            NewDocument.EnterEffectiveDate(effectiveDate);

            // add participant
            NewDocument.SelectSearchFor(DocumentDetails.SearchOptions.Participants);
            NewDocument.Grid.FilterReset("PARTICIPANT ID", equityHolder.EquityHolderCode);
            var selected = NewDocument.Grid.SelectAllWhereEquals("PARTICIPANT ID", equityHolder.EquityHolderCode);
            Assume.That(selected, Is.EqualTo(1), "Bug 33788: UX - Table filter on the New Security Transaction page doesn't work with more than 100 participants");
            NewDocument.GridActions.AddSelected();
            Assert.That(NewDocument.ParticipantsLinked, Has.Exactly(1).Items.And.One.Contain(equityHolder.FirstName).IgnoreCase.And.Contain(equityHolder.LastName).IgnoreCase);

            // add plan
            NewDocument.OpenPlansLinkedSupressingWarning().UncheckAll().SelectByText(planName);
            Assert.That(NewDocument.Plans.SelectedOptions, Has.Exactly(1).Items.And.One.Contain(planName));

            NewDocument.Actions.Save();
            Assert.That(NewDocument.Plans.SelectedOptions, Has.Exactly(1).Items.And.One.Contain(planName));
            Assert.That(NewDocument.ParticipantsLinked, Has.Exactly(1).Items.And.One.Contain(equityHolder.FirstName).IgnoreCase.And.Contain(equityHolder.LastName).IgnoreCase);

            DashboardPage.Load();
            DocumentLibrary.Load();
            DocumentLibrary.Grid.FilterReset(DocumentLibrary.Column.DocumentName, documentName);
            Assert.That(DocumentLibrary.Grid.Count, Is.EqualTo(1));

            var popover = DocumentLibrary.HoverLinkedToColumn(0);
            string popoverText = popover.PopoverText;
            Assert.That(popoverText, Does.Contain(planName));
            Assert.That(popoverText, Does.Contain(equityHolder.FirstName));
            Assert.That(popoverText, Does.Contain(equityHolder.LastName));
        }

        [Test]
        [Priority(2)]
        [Category(TestCategory.BamlAndNonBaml)]
        public void DocumentLibrarySaveAndExitDocumentShouldTakeBackToListPage_TC29260()
        {
            NewDocument.Load();
            NewDocument.ChooseFile(documentFileName);
            NewDocument.EnterName(documentName);
            NewDocument.SelectDocumentCategory(documentCategory);
            NewDocument.Actions.SaveAndExit();
        }

        [Test]
        [Priority(1)]
        [Category(TestCategory.BamlAndNonBaml)]
        public void DocumentLibrarySaveDocumentShouldRemainOnDetailsPage_TC31517()
        {
            NewDocument.Load();
            NewDocument.ChooseFile(documentFileName);
            NewDocument.EnterName(documentName);
            NewDocument.SelectDocumentCategory(documentCategory);
            NewDocument.Actions.Save();
        }

        [Test]
        [Priority(1)]
        [Category(TestCategory.NonTdaPortal)]
        public void DocumentLibraryLinkToParticipantAsOfToday_TC41757()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var account = TestTemporaryEntities.CreatePortalUser(equityHolder);

            NewDocument.Reload();
            NewDocument.ChooseFile(documentFileName);
            NewDocument.EnterName(documentName);
            NewDocument.SelectDocumentCategory(DocumentCategory.VestExerciseRelease);
            NewDocument.EnterEffectiveDate(DateTime.Today);

            NewDocument.SelectSearchFor(DocumentDetails.SearchOptions.Participants);
            NewDocument.Grid.FilterReset("PARTICIPANT ID", equityHolder.EquityHolderCode);
            var selected = NewDocument.Grid.SelectAllWhereEquals("PARTICIPANT ID", equityHolder.EquityHolderCode);
            Assume.That(selected, Is.EqualTo(1), "Bug 33788: UX - Table filter on the New Security Transaction page doesn't work with more than 100 participants");
            NewDocument.GridActions.AddSelected();
            Assert.That(NewDocument.ParticipantsLinked, Has.Exactly(1).Items.And.One.Contain(equityHolder.FirstName).IgnoreCase.And.Contain(equityHolder.LastName).IgnoreCase);

            NewDocument.Actions.Save();

            var PortalTest = new PortalTest(Driver2, account);
            var document = PortalTest.Documents.Load().GetAccountDocument(documentName);
            Assert.That(document, Is.Not.Null);
            Assert.That(document.Name, Is.EqualTo(documentName));
        }
    }
}
