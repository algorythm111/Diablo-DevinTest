using EM.BusinessLogic.Enums;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using OpenQA.Selenium;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppEligibility : BaseDiabloTest
    {
        private Security security;
        private ESPPPlan plan;

        public EsppEligibility()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            // Create ESPP Plan
            plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppFixtureTemporaryEntities.CreateEsppPlan(plan);
        }

        [Test]
        [Priority(2)]
        public void EsppEligibilityListPage_TC29084()
        {
            // Create Offering Period
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            // Open the Offering Period detail page
            var offeringPeriodDetails = new OfferingPeriodsDetailsProfile(Driver, offeringPeriod.Id, SecuredPage).Load();

            // Unheck "Require eligibility record prior to enrollment" and make sure the Eligibility tab is not visible
            offeringPeriodDetails.UseCertentForEligibility.SetSelect(false);
            Assert.That(OfferingPeriodDetailsTabBar.EligibilityDisplayed, Is.False);
            // Check "Require eligibility record prior to enrollment" and make sure the Eligibility tab is visible
            offeringPeriodDetails.UseCertentForEligibility.SetSelect(true);
            Assert.That(OfferingPeriodDetailsTabBar.EligibilityDisplayed, Is.True);

            // Open the Eligibility tab
            OfferingPeriodDetailsTabBar.OpenEligibility();
        }

        [Test]
        [Priority(2)]
        public void EsppEligibilityAddRecord_TC29083_TC29085()
        {
            var enrollmentPeriodNumber = StaticRandom.GetInt(10000000, 100000000);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = TestData.Country.UnitedStates;
            equityHolder.ResidentialAddress.State = TestData.State.California;
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an Offering Period
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            // Open the Offering Period detail page and check "Require eligibility record prior to enrollment"
            var offeringPeriodDetails = new OfferingPeriodsDetailsProfile(Driver, offeringPeriod.Id, SecuredPage).Load();
            offeringPeriodDetails.UseCertentForEligibility.SetSelect(true);
            Assert.That(OfferingPeriodDetailsTabBar.EligibilityDisplayed, Is.True);

            // Open the Enrollment Periods tab and create a new enrollment period
            var enrollmentPeriodPage = OfferingPeriodDetailsTabBar.OpenEnrollmentPeriod();
            var newEnrollmentPeriodModal = enrollmentPeriodPage.Actions.NewEnrollmentPeriod();
            newEnrollmentPeriodModal.EnterEnrollmentPeriodNumber(enrollmentPeriodNumber);
            newEnrollmentPeriodModal.EnterOpenDate(new DateTime(2016, 1, 1));
            newEnrollmentPeriodModal.EnterCloseDate(new DateTime(2016, 12, 31));
            newEnrollmentPeriodModal.EnterDescription(StaticRandom.GetString());
            newEnrollmentPeriodModal.Save();

            // Open the Eligibility tab and create a new eligibility record
            OfferingPeriodDetailsTabBar.OpenEligibility();
            var newEligibilityModal = new OfferingPeriodsDetailsEligibilityActions(Driver).Load().NewEligibility();
            newEligibilityModal.SelectEnrollmentPeriodNumber(enrollmentPeriodNumber);
            try
            {
                newEligibilityModal.EnterParticipant(equityHolder.EquityHolderCode);
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Inconclusive("Bug 41637: New Eligibility dialog freezes for a long time when looking for a participant");
            }
            newEligibilityModal.EnterBirthDate(new DateTime(1990, 1, 1));
            newEligibilityModal.Save();

            // Check that the eligibility record is in the list
            var eligibilityPage = OfferingPeriodDetailsTabBar.OpenEligibility();
            eligibilityPage.Grid.FilterReset();
            Assert.That(eligibilityPage.Grid.Count, Is.EqualTo(1));
            var row = eligibilityPage.Grid.GetRow(0);
            Assert.That(row[OfferingPeriodsDetailEligibility.Column.ParticipantName], Does.Contain(equityHolder.FirstName).And.Contain(equityHolder.LastName));
            Assert.That(row[OfferingPeriodsDetailEligibility.Column.EnrollmentPeriodNumber], Is.EqualTo(enrollmentPeriodNumber.ToString()));
        }

        [Test]
        [Priority(2)]
        public void EsppEligibilityDeleteRecord_TC29087()
        {
            var name = GetNextName();

            // Create EquityHolder (SOA)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, name);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);

            // Create OfferingPeriod (ESPP Plan Admin)
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, name);
            offeringPeriod.UseCertentForEligibility = true;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);
            var offeringPeriodsDetailEligibility = new OfferingPeriodsDetailEligibility(Driver, offeringPeriod.Id, SecuredPage);

            // Create EnrollmentPeriod (ESPP Plan Admin)
            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, name);
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            // Create Eligibility (ESPP Plan Admin)
            var eligibility = EsppFactory.CreateEligibility(equityHolder, offeringPeriod.Id, enrollmentPeriod.Id, enrollmentPeriod.EnrollmentNumber);
            eligibility.Id = EsppApiClient.CreateEligibility(eligibility).CheckSuccess().CreatedIds.Single();

            // Run test
            offeringPeriodsDetailEligibility.Load();
            Assert.That(offeringPeriodsDetailEligibility.Grid, Has.Count.EqualTo(1));
            offeringPeriodsDetailEligibility.Grid.SelectAll();
            offeringPeriodsDetailEligibility.Actions.DeleteSelectedAndConfirm();
            Assert.That(offeringPeriodsDetailEligibility.Grid, Has.Count.Zero);

            participantDetailsProfile.Load();
            Assert.That(participantDetailsProfile.FirstName, Is.EqualTo(equityHolder.FirstName));
            Assert.That(participantDetailsProfile.LastName, Is.EqualTo(equityHolder.LastName));
            //Assert.That(participantDetailsProfile.ParticipantId, Is.EqualTo(equityHolder.EquityHolderCode)); //Participant ID may be hidden
        }

        [Test]
        [Priority(1)]
        public void EsppAdminEligibilityTabShow_TC33911()
        {
            // Create Offering Period
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);
            var OfferingPeriodsDetailsProfile = new OfferingPeriodsDetailsProfile(Driver, offeringPeriod.Id, SecuredPage);

            OfferingPeriodsDetailsProfile.Load();
            OfferingPeriodsDetailsProfile.UseCertentForEligibility.Deselect();
            Assert.That(OfferingPeriodDetailsTabBar.EligibilityDisplayed, Is.False);

            OfferingPeriodsDetailsProfile.UseCertentForEligibility.Select();
            Assert.That(OfferingPeriodDetailsTabBar.EligibilityDisplayed, Is.True);
        }

        [Test]
        [Priority(2)]
        public void EsppEligibilityAddWhenWorkAddressUpdatedMoreRecentlyThenResidence_TC37269()
        {
            var effectiveDateHomeAddress = DateTime.Today.AddYears(-1);
            var effectiveDateWorkAddress = DateTime.Today;

            // Create EQ
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.DateOfBirth = new DateTime(1970, 1, 1);
            equityHolder.WithAddress(AddressType.Residential, TestData.Country.UnitedStates, TestData.State.California, "", effectiveDateHomeAddress);
            equityHolder.WithAddress(AddressType.Work, TestData.Country.UnitedStates, TestData.State.Maine, "", effectiveDateWorkAddress);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create Offering Period
            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.UseCertentForEligibility = true;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);
            var eligibility = new OfferingPeriodsDetailEligibility(Driver, offeringPeriod.Id, SecuredPage);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            eligibility.Load();
            var modal = eligibility.Actions.NewEligibility();
            modal.SelectEnrollmentPeriodNumber(enrollmentPeriod.EnrollmentNumber);
            try
            {
                modal.EnterParticipant(equityHolder.EquityHolderCode);
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Inconclusive("Bug 41637: New Eligibility dialog freezes for a long time when looking for a participant");
            }
            var list = modal.Save();

            var filter = new Dictionary<string, string[]>()
            {
                {  OfferingPeriodsDetailEligibility.Column.ParticipantId, new [] { equityHolder.EquityHolderCode} },
                {  OfferingPeriodsDetailEligibility.Column.EnrollmentPeriodNumber, new [] { enrollmentPeriod.EnrollmentNumber.ToString()} },
            };
            list.Grid.FilterReset(filter);
            Assert.That(list.Grid.Count, Is.EqualTo(1));
        }

        [Test]
        public void EsppEligibilityForMultipleOfferingPeriods()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var plan1 = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan1.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan1);

            var offeringPeriod1 = EsppFactory.CreateOfferingPeriod(plan1, GetNextName());
            offeringPeriod1.UseCertentForEligibility = true;
            offeringPeriod1.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod1);

            var enrollmentPeriod1 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod1, GetNextName());
            enrollmentPeriod1.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod1.Id, enrollmentPeriod1);

            var plan2 = EsppFactory.CreateEsppPlan(security.Id, GetNextName());
            plan2.Id = EsppTestTemporaryEntities.CreateEsppPlan(plan2);

            var offeringPeriod2 = EsppFactory.CreateOfferingPeriod(plan2, GetNextName());
            offeringPeriod2.UseCertentForEligibility = true;
            offeringPeriod2.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod2);

            var enrollmentPeriod2 = EsppFactory.CreateEnrollmentPeriod(offeringPeriod2, GetNextName());
            enrollmentPeriod2.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod2.Id, enrollmentPeriod2);

            var eligibilityPage = new OfferingPeriodsDetailEligibility(Driver, offeringPeriod1.Id, SecuredPage);
            eligibilityPage.Load();
            var newEligibilityModal = eligibilityPage.Actions.NewEligibility();
            newEligibilityModal.SelectEnrollmentPeriodNumber(enrollmentPeriod1.EnrollmentNumber);
            try
            {
                newEligibilityModal.EnterParticipant(equityHolder.EquityHolderCode);
            }
            catch (WebDriverTimeoutException)
            {
                Assert.Inconclusive("Bug 41637: New Eligibility dialog freezes for a long time when looking for a participant");
            }
            newEligibilityModal.EnterBirthDate(DateTime.Today.AddYears(-50));
            newEligibilityModal.Save();

            eligibilityPage = new OfferingPeriodsDetailEligibility(Driver, offeringPeriod2.Id, SecuredPage);
            eligibilityPage.Load();
            newEligibilityModal = eligibilityPage.Actions.NewEligibility();
            //try
            //{
            newEligibilityModal.SelectEnrollmentPeriodNumber(enrollmentPeriod2.EnrollmentNumber);
            newEligibilityModal.EnterParticipant(equityHolder.EquityHolderCode);
            //}
            //catch (EquityHolderNotFoundException)
            //{
            //    Assert.Inconclusive("Bug 37294: If one eligibility record exists unable to manually add another eligibility record in a subsequent OP");
            //}
            newEligibilityModal.EnterBirthDate(DateTime.Today.AddYears(-50));
            newEligibilityModal.Save();
        }
    }
}
