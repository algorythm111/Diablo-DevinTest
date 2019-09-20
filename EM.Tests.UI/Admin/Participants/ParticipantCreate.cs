using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo.Administration.Participants.NewParticipant;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.BusinessLogic.Equityholders.Enums;
using EM.Entities.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Participants
{
    /// <summary>
    /// Participant is created inside the test.
    /// Dispose deletes the created participant.
    /// </summary>
    [Category(TestCategory.BamlAndNonBaml)]
    public class ParticipantCreate : BaseDiabloTest
    {
        ParticipantManager participantManager;

        [SetUp]
        public void SetUp()
        {
            participantManager = new ParticipantManager(Driver, SecuredPage);
        }

        [TearDown]
        public void TearDown()
        {
            if (participantManager != null && !string.IsNullOrEmpty(participantManager.EquityHolderCode))
            {
                var equityHolder = ApiClient.GetEquityHolders().FirstOrDefault(x => x.EquityHolderCode == participantManager.EquityHolderCode);
                if (equityHolder != null)
                {
                    ApiClient.DeleteEquityHolder(equityHolder.Id);
                }
            }
        }

        // Bug 32670:UX - Saving a new participant doesn't redirect to participant details page -- fixed

        [Test]
        [Priority(2)]
        [Category(TestCategory.Bvt)]
        public void CreateParticipants_TC15758_TC24532_TC25363()
        {
            participantManager.Create();
            var page = participantManager.Open();

            Assert.That(page.FirstName, Is.EqualTo(participantManager.FirstName));
            Assert.That(page.LastName, Is.EqualTo(participantManager.LastName));
            Assert.That(page.ParticipantId, Is.EqualTo(participantManager.EquityHolderCode));
            Assert.That(page.StatusAsOf, Is.EqualTo(participantManager.HireDate));
        }

        /// <summary>
        /// Required Fields Test
        /// 
        /// Enter only required fields	
        /// Save 
        /// 
        /// Saved
        /// </summary>
        [Test]
        [Priority(2)]
        public void RequiredFieldsTest_TC15765()
        {
            var page = NewParticipantProfile.Load();
            var alert = NewParticipantActions.SaveExpectingError();

            Assert.True(alert.IsError, "alert.IsError");
            Assert.True(page.FirstNameFlagged, "FirstNameFlagged");
            Assert.True(page.LastNameFlagged, "LastNameFlagged");
            Assert.True(page.OwnerNameFlagged, "OwnerNameFlagged");
            Assume.That(page.ParticipantIdFlagged, "Bug 35237:UX - Empty Participant Id field not highlighted upon saving");
            Assert.True(page.HireDateFlagged, "HireDateFlagged");
            alert.Close();

            page.EnterFirstName(participantManager.FirstName);
            alert = NewParticipantActions.SaveExpectingError();
            Assert.True(alert.IsError, "alert.IsError");
            Assert.False(page.FirstNameFlagged, "FirstNameFlagged");
            Assert.True(page.LastNameFlagged, "LastNameFlagged");
            Assert.True(page.OwnerNameFlagged, "OwnerNameFlagged");
            Assert.True(page.ParticipantIdFlagged, "ParticipantIdFlagged");
            Assert.True(page.HireDateFlagged, "HireDateFlagged");
            alert.Close();

            page.EnterLastName(participantManager.LastName);
            alert = NewParticipantActions.SaveExpectingError();
            Assert.True(alert.IsError, "alert.IsError");
            Assert.False(page.FirstNameFlagged, "FirstNameFlagged");
            Assert.False(page.LastNameFlagged, "LastNameFlagged");
            Assert.False(page.OwnerNameFlagged, "OwnerNameFlagged");
            Assert.True(page.ParticipantIdFlagged, "ParticipantIdFlagged");
            Assert.True(page.HireDateFlagged, "HireDateFlagged");
            alert.Close();

            page.EnterFirstName("");
            page.EnterLastName("");
            page.EnterOwnerName(StaticRandom.GetString());
            alert = NewParticipantActions.SaveExpectingError();
            Assert.True(alert.IsError, "alert.IsError");
            Assert.False(page.FirstNameFlagged, "FirstNameFlagged");
            Assert.False(page.LastNameFlagged, "LastNameFlagged");
            Assert.False(page.OwnerNameFlagged, "OwnerNameFlagged");
            Assert.True(page.ParticipantIdFlagged, "ParticipantIdFlagged");
            Assert.True(page.HireDateFlagged, "HireDateFlagged");
            alert.Close();

            page.EnterParticipantId(participantManager.EquityHolderCode);
            alert = NewParticipantActions.SaveExpectingError();
            Assert.True(alert.IsError, "alert.IsError");
            Assert.False(page.FirstNameFlagged, "FirstNameFlagged");
            Assert.False(page.LastNameFlagged, "LastNameFlagged");
            Assert.False(page.OwnerNameFlagged, "OwnerNameFlagged");
            Assert.False(page.ParticipantIdFlagged, "ParticipantIdFlagged");
            Assert.True(page.HireDateFlagged, "HireDateFlagged");
            alert.Close();

            page.EnterHiredOn(participantManager.HireDate);
            NewParticipantActions.Save();
            Assert.False(page.FirstNameFlagged, "FirstNameFlagged");
            Assert.False(page.LastNameFlagged, "LastNameFlagged");
            Assert.False(page.OwnerNameFlagged, "OwnerNameFlagged");
            Assert.False(page.ParticipantIdFlagged, "ParticipantIdFlagged");
            Assert.False(page.HireDateFlagged, "HireDateFlagged");

            var list = ParticipantsList.Load().FilterById(participantManager.EquityHolderCode);
            Assert.That(list.Count, Is.EqualTo(1));
        }

        /// <summary>
        /// 1. Create new participant
        /// 2. Add information to the Contact page
        /// 3. Click "Save"
        /// 4. Add more information to the Contact page
        /// 5. Reopen the Contact page
        /// 6. Check if the information has been saved
        /// </summary>        
        [Test] // Bug 30253:UX - IS4327 Unable to save participant address information
        [Priority(1)]
        public void ParticipantContactSavingAddressInformation_TC30886()
        {
            NewParticipantProfile newParticipantPage = NewParticipantProfile.Load();
            newParticipantPage.EnterFirstName(participantManager.FirstName);
            newParticipantPage.EnterLastName(participantManager.LastName);
            newParticipantPage.EnterParticipantId(participantManager.EquityHolderCode);
            newParticipantPage.EnterHiredOn(participantManager.HireDate);

            String newParticipantHomeAddress = StaticRandom.GetString();
            NewParticipantContact newParticipantContactPage = NewParticipantTabBar.OpenContact();
            newParticipantContactPage.EnterHomeAddress1(newParticipantHomeAddress);
            NewParticipantActions.Save();

            ParticipantDetailsContact participantContactPage = ParticipantDetailsTabBar.OpenContact();
            string email = StaticRandom.GetString() + "@example.com";
            string homePhone = StaticRandom.GetInt(111111, 1000000).ToString();
            string workPhone = StaticRandom.GetInt(111111, 1000000).ToString();
            string homeAddress1 = StaticRandom.GetString();
            string workAddress1 = StaticRandom.GetString();
            participantContactPage.EnterEmail(email).EnterHomePhone(homePhone).EnterWorkPhone(workPhone);
            participantContactPage.EnterHomeAddress1(homeAddress1).EnterResidentialAddressAsOf("1/1/2001");
            participantContactPage.EnterWorkAddress1(workAddress1).EnterWorkAddressAsOf("1/1/2001");
            ParticipantDetailsActions.Save();

            participantManager.Open();
            var reopenendParticipantContactPage = ParticipantDetailsTabBar.OpenContact();
            Assert.That(reopenendParticipantContactPage.Email, Is.EqualTo(email));
            Assume.That(reopenendParticipantContactPage.HomePhone, Is.EqualTo(homePhone), "Bug 31016:UX - Unable to save participant home phone number");
            Assert.That(reopenendParticipantContactPage.WorkPhone, Is.EqualTo(workPhone));
            Assert.That(reopenendParticipantContactPage.HomeAddress1, Is.EqualTo(homeAddress1));
            Assert.That(reopenendParticipantContactPage.WorkAddress1, Is.EqualTo(workAddress1));
        }

        /// <summary>
        /// 1. Create a new participant
        /// 2. Add home address and home phone number to the Contact page
        /// 3. Click "Save"
        /// 4. Open the participant's Contact page
        /// 5. Change the home phone number
        /// 6. Click "Save"
        /// 7. Reopen the participant's Contact page
        /// 8. Check if the home phone number has been saved
        /// </summary>        
        [Test]
        public void ParticipantContactSavingHomePhone()
        {
            NewParticipantProfile newParticipantPage = NewParticipantProfile.Load();
            newParticipantPage.EnterFirstName(participantManager.FirstName);
            newParticipantPage.EnterLastName(participantManager.LastName);
            newParticipantPage.EnterParticipantId(participantManager.EquityHolderCode);
            newParticipantPage.EnterHiredOn(participantManager.HireDate);

            string newParticipantHomeAddress = StaticRandom.GetString();
            string newParticipantHomePhone = StaticRandom.GetInt(11111111, 100000000).ToString();
            NewParticipantContact newParticipantContactPage = NewParticipantTabBar.OpenContact();
            newParticipantContactPage.EnterHomeAddress1(newParticipantHomeAddress);
            newParticipantContactPage.EnterHomePhone(newParticipantHomePhone);
            NewParticipantActions.Save();

            ParticipantDetailsContact participantContactPage = ParticipantDetailsTabBar.OpenContact();
            Assert.That(participantContactPage.HomePhone, Is.EqualTo(newParticipantHomePhone));
            string homePhone = StaticRandom.GetInt(11111111, 100000000).ToString();
            participantContactPage.EnterHomePhone(homePhone);
            participantContactPage.EnterResidentialAddressAsOf("1/1/2001");
            ParticipantDetailsActions.Save();

            participantManager.Open();
            var reopenendParticipantContactPage = ParticipantDetailsTabBar.OpenContact();

            Assume.That(reopenendParticipantContactPage.HomePhone, Is.EqualTo(homePhone),
                "Bug 31016:UX - Unable to save participant home phone number");
        }

        [Test]
        [Priority(2)]
        public void SavingParticipantAddressWithBlankAsOfDate_TC22237()
        {
            NewParticipantProfile.Load();
            NewParticipantProfile.EnterFirstName(participantManager.FirstName);
            NewParticipantProfile.EnterLastName(participantManager.LastName);
            NewParticipantProfile.EnterParticipantId(participantManager.EquityHolderCode);
            NewParticipantProfile.EnterHiredOn(participantManager.HireDate);

            string address = StaticRandom.GetString();
            ParticipantDetailsContact participantContactPage = ParticipantDetailsTabBar.OpenContact();
            participantContactPage.EnterHomeAddress1(address);
            NewParticipantActions.Save();

            participantManager.Open();
            ParticipantDetailsContact reopenendParticipantContactPage = ParticipantDetailsTabBar.OpenContact();
            var historyModal = reopenendParticipantContactPage.OpenResidenceAddressHistory();
            Assert.That(historyModal.Addresses, Has.Count.EqualTo(1));

            Assume.That(historyModal.Addresses.First().AsOfAsDateTime, Is.EqualTo(DateTime.Today),
                "Bug 31395:UX - Wrong \"As Of\" date in Residence Address History");
        }

        [Test]
        public void SaveAndExitMustOpenListPage()
        {
            NewParticipantProfile.Load();
            NewParticipantProfile.EnterFirstName(participantManager.FirstName);
            NewParticipantProfile.EnterLastName(participantManager.LastName);
            NewParticipantProfile.EnterParticipantId(participantManager.EquityHolderCode);
            NewParticipantProfile.EnterHiredOn(participantManager.HireDate);

            Assume.That(NewParticipantActions.SaveAndExit, Throws.Nothing,
                "Bug 31210:UX - When creating a participant, \"Save & Exit\" doesn't return to the participant list");
        }

        [Test]
        [Priority(1)]
        // Bug 35463:UX - Tax ID field on Participant Profile Details page should be enabled by default when creating a new participant
        public void TaxIdMustBeHidden_TC31915()
        {
            participantManager.TaxId = GetNextName();
            participantManager.Create();

            var profile = participantManager.Open();
            Assert.False(profile.TaxIdVisible);

            profile.ViewTaxId();
            Assert.True(profile.TaxIdVisible);

            profile.HideTaxId();
            Assert.False(profile.TaxIdVisible);
        }

        [Test]
        [Priority(2)]
        public void ParticipantCreateNewContactAddressLine4_TC33644()
        {
            var addressLine1 = GetNextName();
            var addressLine2 = GetNextName();
            var addressLine3 = GetNextName();
            var addressLine4 = GetNextName();

            participantManager = new ParticipantManager(Driver, SecuredPage)
            {
                HomeAddress1 = addressLine1,
                HomeAddress2 = addressLine2,
                HomeAddress3 = addressLine3,
                HomeAddress4 = addressLine4,
            };

            participantManager.Create();
            var participantDetailsContact = ParticipantDetailsTabBar.OpenContact();
            Assert.Multiple(() =>
            {
                Assert.That(participantDetailsContact.HomeAddress1, Is.EqualTo(addressLine1));
                Assert.That(participantDetailsContact.HomeAddress2, Is.EqualTo(addressLine2));
                Assert.That(participantDetailsContact.HomeAddress3, Is.EqualTo(addressLine3));
                Assert.That(participantDetailsContact.HomeAddress4, Is.EqualTo(addressLine4));
            });
        }

        [Test]
        [Priority(1)]
        public void NoPasswordFieldsInNewParticipantProfile_TC32443()
        {
            NewParticipantProfile.Load();
            Assert.That(NewParticipantProfile.ParticipantId, Is.Empty);
            Assert.That(NewParticipantProfile.TaxId, Is.Empty);
            Assert.That(NewParticipantProfile.PasswordElements, Is.Empty);
            Assert.That(NewParticipantProfile.InputElements, Is.Not.Empty);
            Assert.That(NewParticipantProfile.ParticipantIdIsPasswordField, Is.False);
            Assert.That(NewParticipantProfile.TaxIdIsPasswordField, Is.False);
        }


        [Test]
        [Priority(1)]
        public void NoPasswordFieldsInParticipantProfile_TC32443()
        {
            var page = new ParticipantDetailsProfile(Driver, FixtureEntityBin.EquityHolder.Id, SecuredPage).Load();
            Assert.That(page.PasswordElements, Is.Empty);
            Assert.That(page.InputElements, Is.Not.Empty);
        }

        [TestCase(44914, EquityHolderRelationship.Employee)]
        [TestCase(44915, EquityHolderRelationship.NonEmployee)]
        [Priority(2)]
        public void CreateParticipantWithRelationship(int tc, EquityHolderRelationship relationship)
        {
            var hireDate = DateTime.Today;

            NewParticipantProfile.Load();
            NewParticipantProfile.EnterFirstName(participantManager.FirstName);
            NewParticipantProfile.EnterLastName(participantManager.LastName);
            NewParticipantProfile.EnterParticipantId(participantManager.EquityHolderCode);
            NewParticipantProfile.EnterHiredOn(hireDate);
            NewParticipantProfile.SelectRelationship(relationship);
            NewParticipantActions.Save();

            ParticipantsList.Load();
            ParticipantsList.FilterById(participantManager.EquityHolderCode);
            Assert.That(ParticipantsList.Grid.Count, Is.EqualTo(1));
            Assert.That(ParticipantsList.Grid.GetColumnOfEnums<EquityHolderRelationship>(ParticipantsList.Column.Relationship).Single(),
                Is.EqualTo(relationship));

            var participantProfile = ParticipantsList.Open(0);
            Assert.That(participantProfile.RelationshipAsEnum, Is.EqualTo(relationship));
        }

        [Test]
        public void CreateParticipantWithHireDateInFuture_TC44916()
        {
            var hireDate = DateTime.Today.AddMonths(1);
            var relationship = EquityHolderRelationship.Employee;

            NewParticipantProfile.Load();
            NewParticipantProfile.EnterFirstName(participantManager.FirstName);
            NewParticipantProfile.EnterLastName(participantManager.LastName);
            NewParticipantProfile.EnterParticipantId(participantManager.EquityHolderCode);
            NewParticipantProfile.EnterHiredOn(hireDate);
            NewParticipantProfile.SelectRelationship(relationship);
            NewParticipantActions.Save();

            ParticipantsList.Load();
            ParticipantsList.FilterById(participantManager.EquityHolderCode);
            Assert.That(ParticipantsList.Grid.Count, Is.Zero);

            ParticipantsList.Grid.EnterCurrentSelectedDate(hireDate);
            Assert.That(ParticipantsList.Grid.Count, Is.EqualTo(1));
            Assert.That(ParticipantsList.Grid.GetColumnOfEnums<EquityHolderRelationship>(ParticipantsList.Column.Relationship).Single(),
                Is.EqualTo(relationship));

            var participantProfile = ParticipantsList.Open(0);
            Assert.That(participantProfile.RelationshipAsEnum, Is.EqualTo(relationship));
        }

        [Test]
        public void NewParticipantEmploymentTab_TC45810()
        {
            var lookupSection = LookupFactory.CreateLookup(LookupCategory.Section, GetNextName(), GetNextName());
            lookupSection.Id = TestTemporaryEntities.CreateLookup(lookupSection);
            var lookupSubsidiary = LookupFactory.CreateLookup(LookupCategory.SubsidiaryCode, GetNextName(), GetNextName());
            lookupSubsidiary.Id = TestTemporaryEntities.CreateLookup(lookupSubsidiary);
            var lookupExperienceGroup = LookupFactory.CreateLookup(LookupCategory.ExperienceGroup, GetNextName(), GetNextName());
            lookupExperienceGroup.Id = TestTemporaryEntities.CreateLookup(lookupExperienceGroup);

            var taxEntity = AccountingFactory.CreateTaxEntity(StaticRandom.GetAlphanumericString(10), GetNextName());
            taxEntity.Id = TestTemporaryEntities.CreateTaxEntity(taxEntity);

            NewParticipantProfile.Load();
            NewParticipantProfile.EnterFirstName(participantManager.FirstName);
            NewParticipantProfile.EnterLastName(participantManager.LastName);
            NewParticipantProfile.EnterParticipantId(participantManager.EquityHolderCode);
            NewParticipantProfile.EnterHiredOn(DateTime.Today.AddYears(-10));
            var employmentTab = NewParticipantTabBar.OpenEmployment();
            employmentTab.SelectSection(lookupSection.Value);
            employmentTab.SelectSubsidiary(lookupSubsidiary.Value);
            employmentTab.SelectTaxEntity(taxEntity.TaxEntityDescription);
            employmentTab.SelectExperienceGroup(lookupExperienceGroup.Value);
            NewParticipantActions.Save();

            ParticipantsList.Load();
            ParticipantsList.FilterById(participantManager.EquityHolderCode);
            var participantProfile = ParticipantsList.Open(0);
            var participantEmployment = ParticipantDetailsTabBar.OpenEmployment();

            Assert.That(participantEmployment.Section, Is.EqualTo(lookupSection.Value));
            Assert.That(participantEmployment.Subsidiary, Is.EqualTo(lookupSubsidiary.Value));
            Assert.That(participantEmployment.TaxEntityCode, Is.EqualTo(taxEntity.TaxEntityDescription));
            Assert.That(participantEmployment.ExperienceGroup, Is.EqualTo(lookupExperienceGroup.Value));
        }
    }
}