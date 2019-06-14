using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Participants
{
    public class ParticipantEdit : BaseDiabloTest
    {
        private EquityHolder equityHolder;
        private ParticipantDetailsProfile participantProfile;
        private ParticipantDetailsEmpl participantEmployment;
        private ParticipantDetailsContact participantContact;
        private ParticipantDetailsTax participantTaxWithholding;
        private ParticipantDetailsCompensation participantCompensation;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            var id = equityHolder.Id.ToString();
            participantProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantEmployment = new ParticipantDetailsEmpl(Driver, id, SecuredPage);
            participantContact = new ParticipantDetailsContact(Driver, id, SecuredPage);
            participantTaxWithholding = new ParticipantDetailsTax(Driver, id, SecuredPage);
            participantCompensation = new ParticipantDetailsCompensation(Driver, id, SecuredPage);
        }

        [SetUp]
        public void SetUp()
        {
            DashboardPage.Load();
        }

        [IncludeBrowser(Browser.Chrome)]
        [Test]
        [Priority(2)]
        public void ParticipantEmploymentEditClientDefinedDateSensitiveParticipantFields_TC15725()
        {
            var today = DiabloHelper.Today();
            var department = "Empire";
            var section = "East";
            var subsidiary = "BOE";

            participantEmployment.Load();
            participantEmployment.SelectDepartment(department).EnterDepartmentAsOfDate(today);
            participantEmployment.SelectSection(section).EnterSectionAsOf(today);
            participantEmployment.SelectSubsidiary(subsidiary).EnterSubsidiaryAsOf(today);
            ParticipantDetailsActions.SaveAndExit();

            participantEmployment.Load();
            Assert.That(participantEmployment.Department, Is.EqualTo(department));
            Assert.That(participantEmployment.Section, Is.EqualTo(section));
            Assert.That(participantEmployment.Subsidiary, Is.EqualTo(subsidiary));

            var report = ReportsManager.RunCsv(ReportsEnum.NameAndAddress);
            var row = report.Select("EQUITYHOLDERCODE = '" + equityHolder.EquityHolderCode + "'").First();
            Assert.That(row["DEPARTMENT"], Is.EqualTo(department));
            Assert.That(row["SECTION"], Is.EqualTo(section));
            Assert.That(row["SUBSIDIARY"], Is.EqualTo(subsidiary));
        }

        [Test]
        [Priority(100)]
        public void ParticipantProfileEditOwnerName()
        {
            var value = GetNextName();

            participantProfile.Load();
            participantProfile.EnterOwnerName(value);
            participantProfile.Actions.Save();

            participantProfile.Reload();
            Assert.That(participantProfile.OwnerName, Is.EqualTo(value));
        }

        [Test]
        [Priority(100)]
        public void ParticipantProfileEditBirthDate()
        {
            var value = equityHolder.EquityHolderCompanyInfo.HireDate.Value.AddYears(25);

            participantProfile.Load();
            participantProfile.EnterBirthDate(value);
            participantProfile.Actions.Save();

            participantProfile.Reload();
            Assert.That(participantProfile.BirthDateAsDateTime, Is.EqualTo(value));
        }

        [Test]
        [Priority(100)]
        public void ParticipantProfileEditRetirementDate()
        {
            var value = equityHolder.EquityHolderCompanyInfo.HireDate.Value.AddYears(40);

            participantProfile.Load();
            participantProfile.EnterRetirementDate(value);
            participantProfile.Actions.Save();

            participantProfile.Reload();
            Assert.That(participantProfile.RetirementDateAsDateTime, Is.EqualTo(value));
        }

        [Test]
        [Priority(100)]
        public void ParticipantProfileEditNickname()
        {
            var value = GetNextName();

            participantProfile.Load();
            participantProfile.EnterNickName(value);
            participantProfile.Actions.Save();

            participantProfile.Reload();
            Assert.That(participantProfile.NickName, Is.EqualTo(value));
        }

        [Test]
        [Priority(2)]
        public void ParticipantProfileEditExerciseTaxTreatment_TC15736()
        {
            var exerciseTaxTreatment = "Form 1099";
            var date = DiabloHelper.Today();

            var page = participantProfile.Load();
            page.SelectExerciseTaxTreatment(exerciseTaxTreatment).EnterExerciseTaxTreatmentAsOf(date);
            ParticipantDetailsActions.SaveAndExit();

            page = participantProfile.Load();
            Assert.That(page.ExerciseTaxTreatment, Is.EqualTo(exerciseTaxTreatment));
            Assert.That(page.ExerciseTaxTreatmentAsOf, Is.EqualTo(date));

            //TODO check "any exercise after eff date will not withhold taxes"
        }

        [Test]
        [Priority(2)]
        public void ParticipantProfileEditTaxId_TC15737()
        {
            var value = StaticRandom.GetString();

            participantProfile.Load();
            participantProfile.ViewTaxId();
            participantProfile.EnterTaxId(value);
            ParticipantDetailsActions.SaveAndExit();

            participantProfile.Load();
            participantProfile.ViewTaxId();
            Assert.That(participantProfile.TaxId, Is.EqualTo(value));
        }

        [Test]
        [Priority(2)]
        public void ParticipantProfileEditTaxIdDuplicate_TC15738()
        {
            var value = StaticRandom.GetString();
            participantProfile.Load().ViewTaxId().EnterTaxId(value);
            ParticipantDetailsActions.SaveAndExit();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage)
                .Load().EnterTaxId(value);
            var alert = ParticipantDetailsActions.SaveExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("Tax ID's must be unique per participant"));
        }

        [Test]
        [Priority(100)]
        public void ParticipantProfileEditTransferAgentAccount()
        {
            var value = GetNextName();

            participantProfile.Load();
            participantProfile.EnterTransferAgentAccountNum(value);
            participantProfile.Actions.Save();

            participantProfile.Reload();
            Assert.That(participantProfile.TransferAgentAccountNum, Is.EqualTo(value));
        }

        [Test]
        [Priority(100)]
        public void ParticipantProfileEditSecurityOwnerCategory()
        {
            var value = GetNextName();

            var lookup = LookupFactory.CreateLookup(LookupCategory.SecurityHolderCategory, value, value);
            lookup.Id = TestTemporaryEntities.CreateLookup(lookup); // will delete the SecurityHolderCategory before deleting the EquityHolder

            participantProfile.Load();
            participantProfile.SelectSecurityHolderCategory(value);
            participantProfile.Actions.Save();

            participantProfile.Reload();
            Assert.That(participantProfile.SecurityHolderCategory, Is.EqualTo(value));
        }

        [Test]
        [Priority(100)]
        public void ParticipantProfileEditSecurityOwnerGroup()
        {
            var value = GetNextName();

            participantProfile.Load();
            participantProfile.EnterSecurityHolderGroup(value);
            participantProfile.Actions.Save();

            participantProfile.Reload();
            Assert.That(participantProfile.SecurityHolderGroup, Is.EqualTo(value));
        }

        [Test]
        [Priority(2)]
        public void ParticipantProfileEditCitizenship_TC15739()
        {
            var value = TestData.Country.Germany;
            participantProfile.Load().SelectCitizenship(value);
            participantProfile.EnterCitizenshipAsOf(DiabloHelper.Today());
            ParticipantDetailsActions.SaveAndExit();

            participantProfile.Load();
            Assert.That(participantProfile.Citizenship, Is.EqualTo(value));
        }

        [Test]
        [Priority(100)]
        public void ParticipantProfileEditHomeCountry()
        {
            var value = TestData.Country.Germany;
            var asOf = DateTime.Today;

            participantProfile.Load().SelectHomeCountry(value);
            participantProfile.EnterHomeCountryAsOf(asOf);
            ParticipantDetailsActions.Save();

            participantProfile.Reload();
            Assert.That(participantProfile.HomeCountry, Is.EqualTo(value));
        }

        [Test]
        [Priority(100)]
        public void ParticipantProfileEditHostCountry()
        {
            var value = TestData.Country.Germany;
            var asOf = DateTime.Today;

            participantProfile.Load().SelectHostCountry(value);
            participantProfile.EnterHostCountryAsOf(asOf);
            ParticipantDetailsActions.Save();

            participantProfile.Reload();
            Assert.That(participantProfile.HostCountry, Is.EqualTo(value));
        }

        [Test]
        [Priority(2)]
        public void ParticipantProfileEditTermDatePiorToHireDate_TC15740()
        {
            var hireDate = participantProfile.Load().HireDateAsDateTime;

            participantProfile.SelectStatus("Terminated");
            participantProfile.EnterStatusAsOf(hireDate.AddDays(-1));
            participantProfile.SelectAnyTerminationType();

            var alert = ParticipantDetailsActions.SaveAndContinueExpectingError();
            Assert.That(alert.MessageText, Does.Contain("The as of date of Status cannot be earlier than the effective date"));
        }

        /// <summary>
        /// Edit Participant Relationship Effective Date	
        /// click date sensitve drop down for Relationship - click Add
        /// enter effecitve date and choose new relationship from drop down
        /// save verify on screen - two records will appear
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantProfileEditRelationshipEffectiveDate_TC15741()
        {
            var value = "Non-Employee";
            var asOf = DiabloHelper.Today();

            participantProfile.Load().SelectRelationship(value);
            participantProfile.EnterRelationshipAsOf(asOf);
            ParticipantDetailsActions.SaveAndExit();

            participantProfile.Load();
            Assert.That(participantProfile.Relationship, Is.EqualTo(value));
            //Assert.AreEqual(asOf, profile.RelationshipAsOf); // Bug 30225:UX - Participant Relationship As Of Date is empty
            var modal = participantProfile.OpenRelationshipHistory();
            Assert.That(modal.Items.Count, Is.EqualTo(2));
        }

        [Test]
        [Priority(2)]
        public void ParticipantProfileEditSecurityHolderCategory_TC15745()
        {
            var value = "Dark Side";
            participantProfile.Load();
            participantProfile.SelectSecurityHolderCategory(value);
            ParticipantDetailsActions.SaveAndExit();

            participantProfile.Load();
            Assert.That(participantProfile.SecurityHolderCategory, Is.EqualTo(value));
        }

        [Test]
        [Priority(2)]
        // Bug 27231:UX - Participant contact - Country and State do not match (1 test)
        public void ParticipantContactEnsureCountryStateAlignment_TC15746()
        {
            participantContact.Load();

            var countriesLookupCategory = ApiClient.GetLookupCategory((int)LookupCategory.Country);
            var statesLookupCategory = ApiClient.GetLookupCategory((int)LookupCategory.State);
            var districtsLookupCategory = ApiClient.GetLookupCategory((int)LookupCategory.DistrictOrRegion);
            var countries = countriesLookupCategory.LookupValues.Select(x => x.Description);

            Assert.That(participantContact.HomeCountries, Is.EquivalentTo(countries));
            Assert.That(participantContact.WorkCountries, Is.EquivalentTo(countries));

            foreach (var country in countriesLookupCategory.LookupValues)
            {
                var countryName = country.Description;
                var states = statesLookupCategory.LookupValues
                    .Where(x => x.ParentLookupValue.Description == countryName)
                    .Select(x => x.Description);

                participantContact.SelectHomeCountry(countryName);
                Assert.That(participantContact.HomeStates, Is.EquivalentTo(states));

                participantContact.SelectWorkCountry(countryName);
                Assert.That(participantContact.WorkStates, Is.EquivalentTo(states));

                foreach (var state in states)
                {
                    var regions = districtsLookupCategory.LookupValues
                        .Where(x => x.ParentLookupValue.Description == state)
                        .Select(x => x.Value);

                    participantContact.SelectHomeState(state);
                    Assert.That(participantContact.HomeRegions, Is.EquivalentTo(regions));

                    participantContact.SelectWorkState(state);
                    Assert.That(participantContact.WorkRegions, Is.EquivalentTo(regions));
                }
            }
        }

        [Test]
        [Priority(2)]
        // Bug 27232:UX - Participant's contact information wont be saved unless address line is not empty (1 test)
        public void ParticipantContactEditDistrictRegion_TC15747()
        {
            var country = TestData.Country.UnitedStates;
            var state = TestData.State.California;
            var date = DiabloHelper.Today();

            participantContact.Load();
            participantContact.SelectHomeCountry(country);
            participantContact.SelectHomeState(state);
            participantContact.EnterResidentialAddressAsOf(date);
            ParticipantDetailsActions.SaveAndExit();

            participantContact.Load();
            Assert.That(participantContact.HomeCountry, Is.EqualTo(country));
            Assert.That(participantContact.HomeState, Is.EqualTo(state));
        }

        [Test]
        [Priority(2)]
        public void ParticipantProfileUpdateParticipants()
        {
            var value = StaticRandom.GetString();
            participantProfile.Load().EnterMiddleName(value);
            ParticipantDetailsActions.SaveAndExit();

            participantProfile.Load();
            Assert.That(participantProfile.MiddleName, Is.EqualTo(value));
        }

        [Test]
        [Priority(2)]
        public void ParticipantProfileEditSpecificFields_TC15760()
        {
            var reference = "Lorem ipsum";
            var comment = string.Join(" ", Enumerable.Repeat(reference, 5));
            var date = DiabloHelper.Today();
            var expatriateTaxStatus = "Foreign National";
            var exerciseTaxTreatment = "Form 1099";

            participantProfile.Load();
            participantProfile.EnterComments(comment);
            participantProfile.EnterReferenceField(reference);
            participantProfile.SelectExpatriateTaxStatus(expatriateTaxStatus).EnterExpatriateTaxStatusAsOf(date);
            participantProfile.SelectExerciseTaxTreatment(exerciseTaxTreatment).EnterExerciseTaxTreatmentAsOf(date);
            ParticipantDetailsActions.SaveAndExit();

            participantProfile.Load();
            Assert.That(participantProfile.Comments, Is.EqualTo(comment));
            Assert.That(participantProfile.Reference, Is.EqualTo(reference));
            Assert.That(participantProfile.ExpatriateTaxStatus, Is.EqualTo(expatriateTaxStatus));
            Assert.That(participantProfile.ExerciseTaxTreatment, Is.EqualTo(exerciseTaxTreatment));
            Assert.That(participantProfile.ExpatriateTaxStatusAsOf, Is.EqualTo(date));
            Assert.That(participantProfile.ExerciseTaxTreatmentAsOf, Is.EqualTo(date));

            //TODO check history
        }

        /// <summary>
        /// Annual Salary Mustbe 0 Or Greater Test
        /// 
        /// Access existing ppt	
        /// Salary field add neg Value
        /// Save    
        /// 
        /// Warning or error message
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantProfileAnnualSalaryMustbe0OrGreaterTest_TC15766()
        {
            participantProfile.Load().EnterAnnualSalary("-1");
            var alert = ParticipantDetailsActions.SaveExpectingError();
            Assert.True(alert.IsError);
        }

        /// <summary>
        /// Hire Date Later Than As Of Date Test
        /// 
        /// Access existing ppt	
        /// enter hire date later than as of
        /// save
        /// 
        /// Warning or error message
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantProfileHireDateLaterThanAsOfDateTest_TC15767()
        {
            // Hire Date is disabled, will update Annual Salary As Of instead 
            // expecting an error alert

            participantProfile.Load();
            var date = DiabloHelper.ParseDate(participantProfile.StatusAsOf);
            var before = date.AddMonths(-1);
            participantProfile.EnterAnnualSalary("1000");
            participantProfile.EnterAnnualSalaryAsOf(DiabloHelper.Date(before));
            var alert = ParticipantDetailsActions.SaveExpectingError();
            Assert.That(alert.MessageText, Does.Contain("Annual Salary"));
        }

        /// <summary>
        /// Test case discussed with JJ
        /// </summary>
        // Bug 26308:UX - Participants - There is no error message when saving a participant with Hire Date As Of in future (normal)
        [Priority(2)]
        [Test]
        public void ParticipantProfileAsOfDateLaterThanHireDateTest_TC15767()
        {
            participantProfile.Load();

            var date = DiabloHelper.ParseDate(participantProfile.StatusAsOf);
            var future = date.AddMonths(1);
            var futureDate = DiabloHelper.Date(future);

            Assert.False(participantProfile.StatusAsOfEnabled);

            var modal = participantProfile.Load().OpenStatusHistory();
            modal.Items[0].EnterAsOf(futureDate);
            var alert = modal.ClickSaveExpectingAlert();

            Assert.That(alert.IsError, Is.True);
            Assert.That(alert.MessageText, Does.StartWith("Hire date cannot be later than any other participant data as of date "));

            //ParticipantDetailsActions.Save();
            //Assert.That(participantProfile.HireDateAsDateTime, Is.EqualTo(future));
        }

        /// <summary>
        /// AS Of Date Must Be Present Test
        /// 
        /// Access existing ppt	
        /// Change Compensation Source
        /// save with no as of
        /// 
        /// Waring or error message
        /// </summary>
        [Test]
        [Priority(2)]
        public void ParticipantProfileAsOfDateMustBePresentTest_TC15768()
        {
            participantProfile.Load();
            participantProfile.SelectCompensationSource(TestData.Country.Germany);
            participantProfile.EnterCompensationSourceAsOf("");
            var alert = ParticipantDetailsActions.SaveExpectingError();

            Assert.True(alert.IsError);
            Assert.True(participantProfile.CompensationSourceAsOfFlagged);
        }


        /// <summary>
        /// Existing Participant Delete Required Fields
        /// 
        /// Open Existing Participant	
        /// Move to Hired On Field
        /// Delete Hired On Field
        /// 
        /// Save Should give error that required fields are required.
        /// 
        /// Repeat for First Name, Last Name, and Participant ID
        /// </summary>
        [Test]
        [Priority(1)]
        public void ParticipantProfileHireDateRequired_TC20958()
        {
            Assert.False(participantProfile.Load().StatusAsOfEnabled);
        }

        [Test]
        [Priority(1)]
        public void ParticipantProfileFirstNameRequired_TC20958()
        {
            participantProfile.Load();
            participantProfile.EnterOwnerName("");
            participantProfile.EnterFirstName("");
            var message = participantProfile.Actions.SaveExpectingError();
            Assert.That(message.IsError);
            Assert.That(participantProfile.FirstNameFlagged);
        }

        [Test]
        [Priority(1)]
        public void ParticipantProfileLastNameRequired_TC20958()
        {
            participantProfile.Load();
            participantProfile.EnterOwnerName("");
            participantProfile.EnterLastName("");
            var message = participantProfile.Actions.SaveExpectingError();
            Assert.That(message.IsError);
            Assert.That(participantProfile.LastNameFlagged);
        }

        [Test]
        [Priority(1)]
        public void ParticipantProfileIdRequired_TC20958()
        {
            participantProfile.Load().EnterParticipantId("");
            var message = ParticipantDetailsActions.SaveExpectingError();
            Assert.True(message.IsError);
            Assert.True(participantProfile.ParticipantIdFlagged);
        }

        [Test]
        [Priority(3)]
        // Bug 29104:UX - Participant Contact History As Of Date shifts one day behind" -- the bug only happens when user's time zone is not PST
        public void ParticipantContactUpdatingAddWithAsOfDate_TC21848()
        {
            var date = new DateTime(2016, 6, 1);
            var homeAddress = GetNextName();

            participantContact.Load();

            int addressCount;
            using (var m = participantContact.OpenResidenceAddressHistory())
            {
                addressCount = m.Addresses.Count;
            }

            participantContact.EnterHomeAddress1(homeAddress);
            participantContact.EnterResidentialAddressAsOf(date);
            ParticipantDetailsActions.SaveAndExit();

            participantContact.Load();
            var modal = participantContact.OpenResidenceAddressHistory();
            var address = modal.Addresses.Single(x => x.AddressLine1 == homeAddress);

            Assert.Multiple(() =>
            {
                Assert.That(modal.Addresses, Has.Exactly(addressCount + 1).Items);
                Assert.That(address.AsOfAsDateTime, Is.EqualTo(date));
            });
        }

        [Test]
        [Priority(2)]
        public void ParticipantTaxWithholdingUpdateYtd_TC22526()
        {
            var year = DateTime.Today.Year;
            var ytd1 = StaticRandom.GetInt(1000, 10000);
            var ytd2 = StaticRandom.GetInt(1000, 10000);

            var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.California, GetNextName());
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);

            participantTaxWithholding.Load();
            var originalCount = participantTaxWithholding.TaxWithholdings.Count;
            participantTaxWithholding.Add(year, taxItem.Name, ytd1);
            Assert.That(participantTaxWithholding.TaxWithholdings.Count, Is.EqualTo(originalCount + 1));
            var addTaxItem = participantTaxWithholding.TaxWithholdings.Single(x => x.TaxItem == taxItem.Name && x.TaxYearAsInt == year);
            Assert.That(addTaxItem.YtdAmountAsDecimal, Is.EqualTo(ytd1));

            participantTaxWithholding.Add(year, taxItem.Name, ytd2);
            Assert.That(participantTaxWithholding.TaxWithholdings.Count, Is.EqualTo(originalCount + 1));
            var updatedTaxItem = participantTaxWithholding.TaxWithholdings.Single(x => x.TaxItem == taxItem.Name && x.TaxYearAsInt == year);
            Assert.That(addTaxItem.YtdAmountAsDecimal, Is.EqualTo(ytd2));
        }


        [Test]
        [Priority(2)]
        // Bug 31134:UX - Save button not working on Participant field history modal -- fixed?
        public void ParticipantEmploymentDeleteDataFromBranchLocationField_TC28331()
        {
            participantEmployment.Load().SelectAnyBranchLocation().EnterBranchLocationAsOfDate(DiabloHelper.Today());
            ParticipantDetailsActions.Save();
            var modal = participantEmployment.Load().OpenBranchLocationHistory();
            modal.Items.Single().Delete();
            modal.Save();
            ParticipantDetailsActions.SaveAndExit();
            participantEmployment.Load();

            Assert.That(participantEmployment.BranchLocation, Is.Empty);
            Assert.That(participantEmployment.BranchLocationAsOf, Is.Empty);
        }

        [Test]
        [Priority(2)]
        public void ParticipantProfileCompensationSourceShouldRecognizeNoneEntry_TC29269()
        {
            var source1 = TestData.Country.UnitedStates;
            var asOf1 = "11/01/2017";
            var source2 = "--None--";
            var asOf2 = "12/01/2017";

            participantProfile.Load();
            participantProfile.SelectCompensationSource(source1);
            participantProfile.EnterCompensationSourceAsOf(asOf1);
            ParticipantDetailsActions.Save();

            participantProfile.Load();
            Assert.That(source1, Is.EqualTo(participantProfile.CompensationSource));
            Assert.That(asOf1, Is.EqualTo(participantProfile.CompensationSourceAsOf));

            participantProfile.SelectCompensationSource(source2);
            participantProfile.EnterCompensationSourceAsOf(asOf2);
            ParticipantDetailsActions.Save();

            participantProfile.Load();
            var modal = participantProfile.OpenCompensationSourceHistory();
            Assert.That(modal.Items.Count, Is.EqualTo(3));
            Assert.That(modal.Items[1].AsOf, Is.EqualTo(asOf1));
            Assert.That(modal.Items[2].AsOf, Is.EqualTo(asOf2));
        }

        [Test]
        [Priority(2)]
        public void ParticipantContactUpdateResidentialAddressSaveOfDate_TC24280()
        {
            var homeAddress1 = GetNextName();
            var homeAddress2 = GetNextName();
            var date1 = new DateTime(2010, 1, 1);
            var date2 = new DateTime(2017, 3, 10);

            participantContact.Reload();
            participantContact.EnterHomeAddress1(homeAddress1);
            participantContact.EnterResidentialAddressAsOf(date1);
            ParticipantDetailsActions.SaveAndExit();
            participantContact.Load();
            var modal1 = participantContact.OpenResidenceAddressHistory();
            var address1 = modal1.Addresses.Last();
            Assert.That(address1.AsOf, Is.Not.Empty);
            Assume.That(address1.AsOfAsDateTime, Is.EqualTo(date1),
                "Bug 31395:UX - Wrong \"As Of\" date in Residence Address History");

            participantContact.Reload();
            participantContact.EnterHomeAddress1(homeAddress2);
            participantContact.EnterResidentialAddressAsOf(date2);
            ParticipantDetailsActions.SaveAndExit();
            participantContact.Load();
            var modal2 = participantContact.OpenResidenceAddressHistory();
            var address2 = modal2.Addresses.Last();
            Assert.That(address2.AsOf, Is.Not.Empty);
            Assume.That(address2.AsOfAsDateTime, Is.EqualTo(date2),
                "Bug 31395:UX - Wrong \"As Of\" date in Residence Address History");
        }

        [Test]
        [Priority(1)]
        public void ParticipantCompensationAddRecord_TC31074()
        {
            var year = 2014;
            var ytd = 5000;
            var sup = 5000;
            var ytd1a = 4500;
            var sup1a = 4500;
            var year2 = 2015;
            var ytd2 = 6000;
            var sup2 = 6000;

            participantCompensation.Load();
            participantCompensation.Set(year, ytd, sup);
            Assert.That(participantCompensation.Items.Select(x => x.TaxYearAsInt), Is.Unique);
            var item1 = participantCompensation.Items.Single(x => x.TaxYearAsInt == year);
            Assert.That(item1.YtdAmountAsDecimal, Is.EqualTo(ytd));
            Assert.That(item1.YtdSupplementalAmountAsDecimal, Is.EqualTo(sup));

            participantCompensation.Set(year2, ytd2, sup2);
            Assert.That(participantCompensation.Items.Select(x => x.TaxYearAsInt), Is.Unique);
            var item2 = participantCompensation.Items.Single(x => x.TaxYearAsInt == year2);
            Assert.That(item2.YtdAmountAsDecimal, Is.EqualTo(ytd2));
            Assert.That(item2.YtdSupplementalAmountAsDecimal, Is.EqualTo(sup2));

            item1 = participantCompensation.Items.Single(x => x.TaxYearAsInt == year);
            item1.EnterYtdAmount(ytd1a);
            item1.EnterYtdSupplementalAmount(sup1a);
            ParticipantDetailsActions.Save();

            participantCompensation.Reload();
            item1 = participantCompensation.Items.Single(x => x.TaxYearAsInt == year);
            item2 = participantCompensation.Items.Single(x => x.TaxYearAsInt == year2);
            Assert.That(participantCompensation.Items.Select(x => x.TaxYearAsInt), Is.Unique);
            Assert.That(item1.YtdAmountAsDecimal, Is.EqualTo(ytd1a));
            Assert.That(item1.YtdSupplementalAmountAsDecimal, Is.EqualTo(sup1a));
            Assert.That(item2.YtdAmountAsDecimal, Is.EqualTo(ytd2));
            Assert.That(item2.YtdSupplementalAmountAsDecimal, Is.EqualTo(sup2));
        }

        [Test]
        [Priority(1)]
        public void ParticipantTaxWithholdingDecimalDisplay_TC31111()
        {
            var year = 2017;
            var amount = 18953.57913m;
            var roundedAmount = $"{amount:n}";

            participantTaxWithholding.Load();
            Assume.That(participantTaxWithholding.TaxItems, Has.Count.GreaterThan(0));
            var taxItem = participantTaxWithholding.TaxItems.First();
            participantTaxWithholding.Add(year, taxItem, amount);
            participantTaxWithholding.Reload();
            var record = participantTaxWithholding.TaxWithholdings.Single(x => x.TaxItem == taxItem && x.TaxYearAsInt == year);
            Assert.That(record.YtdAmount, Is.EqualTo(roundedAmount));
        }

        [Test]
        [Priority(2)]
        public void ParticipantContactAddressLine4_TC33644()
        {
            var addressLine1 = GetNextName();
            var addressLine2 = GetNextName();
            var addressLine3 = GetNextName();
            var addressLine4 = GetNextName();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var participantDetailsContact = new ParticipantDetailsContact(Driver, equityHolder.Id.ToString(), SecuredPage);
            participantDetailsContact.Load();
            participantDetailsContact.EnterHomeAddress1(addressLine1);
            participantDetailsContact.EnterHomeAddress2(addressLine2);
            participantDetailsContact.EnterHomeAddress3(addressLine3);
            participantDetailsContact.EnterHomeAddress4(addressLine4);
            participantDetailsContact.EnterResidentialAddressAsOf(equityHolder.AsOfDate);
            ParticipantDetailsActions.Save();

            participantDetailsContact.Reload();
            Assert.Multiple(() =>
            {
                Assert.That(participantDetailsContact.HomeAddress1, Is.EqualTo(addressLine1));
                Assert.That(participantDetailsContact.HomeAddress2, Is.EqualTo(addressLine2));
                Assert.That(participantDetailsContact.HomeAddress3, Is.EqualTo(addressLine3));
                Assert.That(participantDetailsContact.HomeAddress4, Is.EqualTo(addressLine4));
            });
        }

        [TestCase(null)]
        [TestCase("Form 1099")]
        [TestCase("Pay With Exercise")]
        [TestCase("Payroll Withholding")]
        [Priority(2)]
        public void ChangingExerciseTaxTreatment_TC23051(string taxTreatment)
        {
            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = TestData.Country.UnitedStates;
            equityHolder.ResidentialAddress.State = TestData.State.NorthDakota;
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a tax item
            var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.NorthDakota, GetNextName());
            taxItem.ApplyTo = TaxAddressApplication.Residence;
            taxItem.AddRate(equityHolder.AsOfDate, 5);
            taxItem.Id = TestTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem);

            // Create an NQSO grant with vested shares
            var award = AwardFactory.CreateNQSO(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award.GrantPrice = 5;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (taxTreatment != null)
            {
                // Set Exercise Tax Treatment in the participant profile
                var participantProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Reload();
                participantProfile.SelectExerciseTaxTreatment(taxTreatment);
                participantProfile.EnterExerciseTaxTreatmentAsOf(equityHolder.AsOfDate);
                participantProfile.Actions.Save();
            }

            // Process an exercise
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            var transactionPage = NewOptionExercisePage.SaveExercise(DateTime.Today, award.SharesGranted, ExerciseStatus.Settled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);

            // There shouldn't be taxes if Exercise Tax Treatment is "Form 1099"
            bool thereAreTaxes = transactionPage.TotalTaxesDueDisplayed && transactionPage.TotalTaxesDueAsDecimal > 0;
            bool thereShouldBeTaxes = taxTreatment != "Form 1099";
            Assert.That(thereAreTaxes, Is.EqualTo(thereShouldBeTaxes));
        }

        [Priority(2)]
        [Test]
        public void ParticipantIdShouldPopulate_TC35589()
        {
            for (int i = 0; i < 10; ++i)
            {
                var profilePage = ParticipantsList.Load().FilterReset().FilterById(equityHolder.EquityHolderCode).Open(0).Load();
                Assert.That(profilePage.ParticipantId, Is.Not.Empty, "ParticipantId");
            }

            for (int i = 0; i < 10; ++i)
            {
                participantProfile.Reload();
                Assert.That(participantProfile.ParticipantId, Is.Not.Empty, "ParticipantId");
            }
        }

        [Test]
        [Priority(2)]
        public void ParticipantLevelUserDefinedFields_TC37737()
        {
            var values = Enumerable.Range(0, 12).Select(x => GetNextName()).ToArray();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            participantDetailsPage.EnterUserDefinedFields(values);
            participantDetailsPage.Actions.Save();

            participantDetailsPage.Reload();
            Assert.Multiple(() =>
            {
                for (int index = 0; index < values.Length; index++)
                    Assert.That(participantDetailsPage.UserDefinedField(index), Is.EqualTo(values[index]));
            });
        }

        [Test]
        [Priority(2)]
        public void EditRelationshipHistory_TC36877()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.AsOfDate = new DateTime(2010, 9, 8);
            equityHolder.EquityHolderInfo.ExerciseTaxTreatment = "Payroll Withholding";
            equityHolder.EquityHolderInfo.ExerciseTaxTreatmentAsOf = equityHolder.AsOfDate;
            equityHolder.EquityHolderCompanyInfo.HireDate = new DateTime(2010, 9, 8);
            equityHolder.EquityHolderCompanyInfo.HireDateAsOf = new DateTime(2010, 9, 8);
            equityHolder.EquityHolderCompanyInfo.Status = EquityHolderStatus.Active;
            equityHolder.EquityHolderCompanyInfo.StatusAsOf = equityHolder.AsOfDate;
            equityHolder.EquityHolderCompanyInfo.IsDirector = false;
            equityHolder.EquityHolderCompanyInfo.IsDirectorAsOf = equityHolder.AsOfDate;
            equityHolder.EquityHolderCompanyInfo.Relationship = EquityHolderRelationship.Employee;
            equityHolder.EquityHolderCompanyInfo.RelationshipAsOf = equityHolder.AsOfDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();
            participantDetailsPage.SelectRelationship(EquityHolderRelationship.NonEmployee);
            participantDetailsPage.EnterRelationshipAsOf(new DateTime(2017, 11, 1));
            ParticipantDetailsActions.Save();

            participantDetailsPage.SelectExerciseTaxTreatment("Pay With Exercise");
            participantDetailsPage.EnterExerciseTaxTreatmentAsOf(new DateTime(2014, 1, 1));
            participantDetailsPage.Actions.Save();
            participantDetailsPage.SelectExerciseTaxTreatment("Form 1099");
            participantDetailsPage.EnterExerciseTaxTreatmentAsOf(new DateTime(2016, 12, 8));
            ParticipantDetailsActions.Save();

            var participantEmploymentPage = new ParticipantDetailsEmpl(Driver, equityHolder.Id.ToString(), SecuredPage).Load();
            participantEmploymentPage.Director.Select();
            participantEmploymentPage.EnterDirectorAsOfDate(new DateTime(2016, 1, 2));
            ParticipantDetailsActions.Save();
            participantEmploymentPage.Director.Deselect();
            participantEmploymentPage.EnterDirectorAsOfDate(new DateTime(2016, 11, 11));
            ParticipantDetailsActions.Save();

            participantDetailsPage.Reload();
            var relationshipHistory = participantDetailsPage.OpenRelationshipHistory();
            Assert.That(relationshipHistory.Items.Count, Is.EqualTo(2));
            Assert.That(relationshipHistory.Items[0].ItemValue, Is.EqualTo(EquityHolderRelationship.Employee.GetDescription()));
            Assert.That(relationshipHistory.Items[0].AsOfAsDateTime, Is.EqualTo(equityHolder.AsOfDate));
            Assert.That(relationshipHistory.Items[1].ItemValue, Is.EqualTo(EquityHolderRelationship.NonEmployee.GetDescription()));
            Assert.That(relationshipHistory.Items[1].AsOfAsDateTime, Is.EqualTo(new DateTime(2017, 11, 1)));
            relationshipHistory.Items[1].Delete();
            relationshipHistory.Items[0].SetItemValue(EquityHolderRelationship.NonEmployee.GetDescription());
            relationshipHistory.Save();

            Assert.That(participantDetailsPage.RelationshipAsEnum, Is.EqualTo(EquityHolderRelationship.NonEmployee));
            ParticipantDetailsActions.SaveAndExit();
            ParticipantsList.Load();
            ParticipantsList.FilterReset().FilterById(equityHolder.EquityHolderCode);
            Assert.That(ParticipantsList.Grid.GetColumnOfEnums<EquityHolderRelationship>(ParticipantsList.Column.Relationship).Single(), Is.EqualTo(EquityHolderRelationship.NonEmployee));

            participantDetailsPage.Reload();
            Assert.That(participantDetailsPage.RelationshipAsEnum, Is.EqualTo(EquityHolderRelationship.NonEmployee));
            relationshipHistory = participantDetailsPage.OpenRelationshipHistory();
            Assert.That(relationshipHistory.Items.Count, Is.EqualTo(1));
            Assert.That(relationshipHistory.Items[0].ItemValue, Is.EqualTo(EquityHolderRelationship.NonEmployee.GetDescription()));
            Assert.That(relationshipHistory.Items[0].AsOfAsDateTime, Is.EqualTo(equityHolder.AsOfDate));
            relationshipHistory.Cancel();

            var exerciseTaxTreatmentHistory = participantDetailsPage.OpenExerciseTaxTreatmentHistory();
            Assert.That(exerciseTaxTreatmentHistory.Items.Count, Is.EqualTo(3));
            Assert.That(relationshipHistory.Items[0].ItemValue, Is.EqualTo("Payroll Withholding"));
            Assert.That(relationshipHistory.Items[0].AsOfAsDateTime, Is.EqualTo(equityHolder.AsOfDate));
            Assert.That(relationshipHistory.Items[1].ItemValue, Is.EqualTo("Pay With Exercise"));
            Assert.That(relationshipHistory.Items[1].AsOfAsDateTime, Is.EqualTo(new DateTime(2014, 1, 1)));
            Assert.That(relationshipHistory.Items[2].ItemValue, Is.EqualTo("Form 1099"));
            Assert.That(relationshipHistory.Items[2].AsOfAsDateTime, Is.EqualTo(new DateTime(2016, 12, 8)));
            relationshipHistory.Cancel();

            participantEmploymentPage.Load();
            var directorHistory = participantEmploymentPage.OpenDirectorHistory();
            Assert.That(relationshipHistory.Items[0].ItemCheckbox.Selected, Is.False);
            Assert.That(relationshipHistory.Items[0].AsOfAsDateTime, Is.EqualTo(equityHolder.AsOfDate));
            Assert.That(relationshipHistory.Items[1].ItemCheckbox.Selected, Is.True);
            Assert.That(relationshipHistory.Items[1].AsOfAsDateTime, Is.EqualTo(new DateTime(2016, 1, 2)));
            Assert.That(relationshipHistory.Items[2].ItemCheckbox.Selected, Is.False);
            Assert.That(relationshipHistory.Items[2].AsOfAsDateTime, Is.EqualTo(new DateTime(2016, 11, 11)));
            directorHistory.Cancel();
        }
    }
}