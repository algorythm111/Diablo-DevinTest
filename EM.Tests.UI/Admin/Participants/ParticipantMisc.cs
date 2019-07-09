using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Participants.ParticipantsList;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Participants
{
    public class ParticipantMisc : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void ParticipantEditExerciseTaxTreatment_TC15736()
        {
            var country = TestData.Country.UnitedStates;
            var state = TestData.State.California;
            var exerciseTaxTreatment = TestData.ExerciseTaxTreatment.Form1099;
            var awardDate = DateTime.Today.AddYears(-1);
            var exerciseDate = DateTime.Today;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.WithAddress(AddressType.Residential, country, state);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);

            participantDetailsProfile.Load();
            participantDetailsProfile.SelectExerciseTaxTreatment(exerciseTaxTreatment).EnterExerciseTaxTreatmentAsOf(equityHolder.AsOfDate);
            ParticipantDetailsActions.Save();

            var award = AwardFactory.CreateNQSO(equityHolder.Id, awardDate: awardDate);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetailsProfile.Load();
            var exercisePage = GrantDetailsActions.NewOptionExercise();
            var transaction = exercisePage.SaveExercise(exerciseDate, award.SharesGranted, ExerciseStatus.Transacted, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);

            Assert.That(transaction.TaxItems, Is.Empty);
        }

        [TestCase(TermReason.DueToDeath)]
        [TestCase(TermReason.DueToDisability)]
        [TestCase(TermReason.DueToRetirement)]
        [TestCase(TermReason.ForCause)]
        [TestCase(TermReason.Involuntary)]
        [TestCase(TermReason.Voluntary)]
        [Priority(2)]
        public void RehireParticipant_TC15742_TC21850_TC21849(TermReason reason)
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var profile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);

            var page = profile.Load().Terminate(DateTime.Now.AddMonths(-1), reason);
            Assert.That(page.TerminationTypeAsEnum, Is.EqualTo(reason));

            var m = page.OpenStatusHistory();
            Assert.That(m.Items.Count, Is.EqualTo(2));
            Assert.That(m.Items[0].Status, Is.EqualTo("Active"));
            Assert.That(m.Items[1].Status, Is.EqualTo("Terminated"));
            m.Cancel();

            // rehire
            page.Activate();

            profile.Load();
            Assert.That(profile.Status, Is.EqualTo("Active"));
            var modal = profile.OpenStatusHistory();
            Assert.That(modal.Items.Count, Is.EqualTo(3));
            Assert.That(m.Items[0].Status, Is.EqualTo("Active"));
            Assert.That(m.Items[1].Status, Is.EqualTo("Terminated"));
            Assert.That(m.Items[2].Status, Is.EqualTo("Active"));
        }

        [Test]
        [Priority(4)]
        public void ChangeParticipantStatusNonEmployeeUseAsOfDateThenTestListPage_TC15744()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var profile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            profile.Load();
            profile.SelectRelationship(EquityHolderRelationship.NonEmployee).EnterRelationshipAsOf(DateTime.Today);
            var list = ParticipantDetailsActions.SaveAndExit();

            var filter = new Dictionary<string, string[]>()
            {
                { Column.Relationship, new [] { EquityHolderRelationship.NonEmployee.GetDescription() } },
                { Column.ParticipantId, new [] { equityHolder.EquityHolderCode } },
            };

            list.Grid.FilterReset(filter);
            Assert.That(list.Grid.Count, Is.GreaterThan(0));

            list.Grid.EnterCurrentSelectedDate(DateTime.Today.AddDays(-1));
            Assert.That(list.Grid.Count, Is.Zero);
        }

        [Test]
        [Priority(2)]
        public void ParticipantUpdateWithholdingTaxItemsForIndividual_TC15748()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var taxWithholding = new ParticipantDetailsTax(Driver, equityHolder.Id.ToString(), SecuredPage);

            taxWithholding.Load();
            var taxItemsCount = 3;
            var taxItems = taxWithholding.TaxItems.Take(taxItemsCount);
            var year = equityHolder.AsOfDate.AddYears(1).Year;
            var amount = 1;
            foreach (var taxItem in taxItems)
            {
                taxWithholding.Add(year, taxItem, amount);
            }

            var taxWithholdings = taxWithholding.TaxWithholdings;
            Assert.That(taxWithholdings, Has.Exactly(taxItemsCount).Items);
            Assert.That(taxWithholdings.Select(x => x.TaxYearAsInt), Is.All.EqualTo(year));
            Assert.That(taxWithholdings.Select(x => x.YtdAmountAsDecimal), Is.All.EqualTo(amount));
            Assert.That(taxWithholdings.Select(x => x.TaxItem), Is.EquivalentTo(taxItems));
        }

        [Test]
        [Priority(2)]
        public void ParticipantTaxWithholdingTaxItem_TC15823()
        {
            var taxItemName = GetNextName();
            var country = TestData.Country.UnitedStates;
            var state = TestData.State.NorthDakota;
            var awardDate = new DateTime(2018, 3, 15);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.WithAddress(AddressType.Residential, country, state);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var taxItem = TaxItemFactory.CreateTaxItem(country, state, taxItemName);
            taxItem.ApplyTo = TaxAddressApplication.Residence;
            taxItem.AddRate(equityHolder.AsOfDate, 10);
            taxItem.Id = TestTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, vestingTemplateId: TestData.VestingTemplateId.Cliff, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award.GrantPrice = 1;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exercise = TransactionFactory.CreateExerciseSubmission(award);
            exercise.ExerciseStatus = ExerciseStatus.Settled;
            exercise.Id = TestTemporaryEntities.CreateExercise(exercise);

            var participantDetailsTax = new ParticipantDetailsTax(Driver, equityHolder.Id.ToString(), SecuredPage).Reload();
            var withheldTax = participantDetailsTax.TaxWithholdings.Where(x => x.TaxItem == taxItem.Name);
            Assert.That(withheldTax, Has.Exactly(1).Items);
            Assert.That(withheldTax.Single().YtdAmountAsDecimal, Is.GreaterThan(0));

            var participantDetailsCompensation = new ParticipantDetailsCompensation(Driver, equityHolder.Id.ToString(), SecuredPage).Load();
            Assert.That(participantDetailsCompensation.Items, Has.Exactly(1).Items);
            Assert.That(participantDetailsCompensation.Items.Single().YtdAmountAsDecimal, Is.GreaterThan(0));
        }

        [Test]
        [Priority(1)]
        public void ParticipantEmploymentEditDepartmentAsOf_TC27540()
        {
            var value = GetNextName();

            var department = LookupFactory.CreateLookup(LookupCategory.Department, value, value);
            department.Id = TestTemporaryEntities.CreateLookup(department);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var beforeHireDate = equityHolder.EquityHolderCompanyInfo.HireDate.Value.AddDays(-1);
            var afterHireDate = equityHolder.EquityHolderCompanyInfo.HireDate.Value.AddDays(1);
            var participantDetailsEmpl = new ParticipantDetailsEmpl(Driver, equityHolder.Id.ToString(), SecuredPage);

            // Employment tab, Enter the As Of Date for the Department of before the hire date
            participantDetailsEmpl.Load();
            participantDetailsEmpl.SelectDepartment(value);
            participantDetailsEmpl.EnterDepartmentAsOfDate(beforeHireDate);
            var alert = ParticipantDetailsActions.SaveExpectingError();
            Assert.That(alert.MessageText, Does.Contain("The as of date of Department cannot be earlier than the effective date "));
            alert.Close();

            // After error change date to hire date
            participantDetailsEmpl.EnterDepartmentAsOfDate(afterHireDate);

            // Profile tab, make any change (add 'test' to Reference Field)
            var participantDetailsProfile = ParticipantDetailsTabBar.OpenProfile();
            participantDetailsProfile.EnterReferenceField(value);
            participantDetailsProfile.Actions.Save();

            participantDetailsProfile.Reload();
            Assert.That(participantDetailsProfile.Reference, Is.EqualTo(value));

            participantDetailsEmpl.Reload();
            Assert.That(participantDetailsEmpl.Department, Is.EqualTo(value));
            Assert.That(participantDetailsEmpl.DepartmentAsOfAsDateTime, Is.EqualTo(afterHireDate));
        }

        [Test]
        [Priority(2)]
        public void CanRehireParticipantWithExperienceGroupDateBeforeHireDate_TC27917()
        {
            var asOf = "05/01/2016";
            var newAsOf = "04/30/2016";
            var termDate = "04/01/2016";
            var rehireDate = "5/30/2017";
            var group = TestData.ExperienceGroup.Good;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            var participantDetailsEmpl = new ParticipantDetailsEmpl(Driver, equityHolder.Id.ToString(), SecuredPage);

            participantDetailsEmpl.Load();
            participantDetailsEmpl.SelectExperienceGroup(group);
            participantDetailsEmpl.EnterExperienceGroupAsOf(asOf);
            ParticipantDetailsActions.Save();

            participantDetailsProfile.Load();
            participantDetailsProfile.Terminate(termDate);
            participantDetailsProfile.Activate(rehireDate);

            participantDetailsEmpl.Load();
            participantDetailsEmpl.EnterExperienceGroupAsOf(newAsOf);
            var alert = ParticipantDetailsActions.Save();

            Assert.That(alert.MessageText, Does.Contain("success"));
        }

        [Priority(2)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.PSU)]
        [TestCase(AwardType.PSS)]
        public void RetirementEligibilityDateOnGrants_TC27961(AwardType grantType)
        {
            var date = DiabloHelper.Tomorrow();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var profile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);

            // Create equity grant, do not enter a Retirement Eligibility date in the field. 
            var creator = new GrantManager(Driver, SecuredPage) { EquityHolderCode = equityHolder.EquityHolderCode }.Create(grantType);

            // Activate Grant. 
            var grant = creator.ActivateAndOpen();
            Assert.That(grant.RetirementEligibilityDate, Is.Empty);

            // Open Participant. enter retirement eligibility Field 
            profile.Load().EnterRetirementDate(date);
            ParticipantDetailsActions.Save();

            // open Grant
            grant = creator.Open();

            // Retirement Eligibility Field populates. 
            Assert.That(grant.RetirementEligibilityDate, Is.EqualTo(date));

            // return to Participant and delete retirement eligibility Date 
            profile.Load().EnterRetirementDate("");
            ParticipantDetailsActions.Save();

            // Return to Grant, Action Save 
            grant = creator.Open();
            grant.EnterGrantNumber(GetNextName());
            GrantDetailsActions.Save();
            grant.Load();

            // Retirement Eligibility Date removes. 
            Assert.That(grant.RetirementEligibilityDate, Is.Empty);
        }

        [Test]
        [Priority(1)]
        public void ParticipantRecordUnableToUpdateTermDateWithoutDeletingAndReEntering_TC28327()
        {
            var terminationDate = DateTime.Today;
            var newTerminationDate = DateTime.Today.AddDays(-1);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var profile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);

            profile.Load().Terminate(terminationDate, TermReason.Voluntary);

            /*
            ParticipantsList.Load().FilterById(equityHolder.EquityHolderCode);
            Assert.That(ParticipantsList.Grid.Count, Is.EqualTo(1));
            var status = ParticipantsList.Grid.GetRow(0)[Column.Status];
            Assert.AreEqual("Terminated", status);
            */

            profile.Load();
            Assert.That(profile.EquityHolderStatus, Is.EqualTo(EquityHolderStatus.Terminated));

            var modal = profile.OpenStatusHistory();
            var items = modal.Items;
            Assert.That(items, Has.Exactly(2).Items);
            Assert.That(items[0].Status, Is.EqualTo("Active"));
            Assert.That(items[1].Status, Is.EqualTo("Terminated"));
            Assert.That(items[1].AsOfAsDateTime, Is.EqualTo(terminationDate));
            Assert.False(items[1].StatusEnabled);
            Assert.False(items[1].AsOfEnabled);
            modal.Cancel();

            profile.Load();
            profile.EnterStatusAsOf(newTerminationDate);
            ParticipantDetailsActions.Save();

            profile.Reload();
            Assert.That(profile.EquityHolderStatus, Is.EqualTo(EquityHolderStatus.Terminated));
            Assert.That(profile.HireDateAsDateTime, Is.EqualTo(newTerminationDate));
        }

        [TestCase(AwardType.PSSM, TermReason.DueToDeath)]
        [TestCase(AwardType.PSUM, TermReason.DueToDisability)]
        [TestCase(AwardType.CPSUM, TermReason.DueToRetirement)]
        [TestCase(AwardType.PSSB, TermReason.ForCause)]
        [TestCase(AwardType.PSUB, TermReason.Involuntary)]
        [TestCase(AwardType.CPSUB, TermReason.Voluntary)]
        [Priority(1)]
        public void TerminateParticipantWithGrantAtTerminationDate_TC31131(AwardType awardType, TermReason termReason)
        {
            var date = DateTime.Today;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var profile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, awardDate: date);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            profile.Load();
            profile.Terminate(date, termReason);

            Assert.That(profile.EquityHolderStatus, Is.EqualTo(EquityHolderStatus.Terminated));
            Assert.That(profile.TerminationTypeAsEnum, Is.EqualTo(termReason));
        }

        [Test]
        [Priority(1)]
        public void NamedExecutiveAbleToBeNonEmployee_TC31566()
        {
            var namedExecutiveAsOfDate = new DateTime(2018, 3, 1);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var profile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            var empl = new ParticipantDetailsEmpl(Driver, equityHolder.Id.ToString(), SecuredPage);

            profile.Load().SelectRelationship(EquityHolderRelationship.NonEmployee).EnterRelationshipAsOf("01/01/2018");
            var employment = ParticipantDetailsTabBar.OpenEmployment();
            employment.NamedExecutive.Select();
            employment.EnterNamedExecutiveAsOfDate(namedExecutiveAsOfDate);
            ParticipantDetailsActions.SaveAndExit();

            var modal = empl.Load().OpenNamedExecutiveHistory();
            Assert.That(modal.Items.Last().AsOfAsDateTime, Is.EqualTo(namedExecutiveAsOfDate));
        }

        [Test]
        [Priority(2)]
        public void TerminateParticipantAndSave_TC22954()
        {
            var date = new DateTime(2017, 2, 2);
            var termReason = TermReason.ForCause;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var profile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Reload();
            profile.Terminate(date, termReason);
            profile.Actions.Save();

            profile.Reload();
            Assert.That(profile.EquityHolderStatus, Is.EqualTo(EquityHolderStatus.Terminated));
            Assert.That(profile.TerminationTypeAsEnum, Is.EqualTo(termReason));
            Assert.That(profile.HireDateAsDateTime, Is.EqualTo(date));
        }

        [Test]
        [Priority(1)]
        public void EmployeeToNonEmployeeISONotification_TC31080()
        {
            var grantDate = DateTime.Today.AddYears(1);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.EquityHolderCompanyInfo.Relationship = EquityHolderRelationship.Employee;
            equityHolder.EquityHolderCompanyInfo.RelationshipAsOf = equityHolder.AsOfDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);

            var award = AwardFactory.CreateISO(equityHolder.Id, awardDate: grantDate);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            participantDetailsProfile.Load();
            participantDetailsProfile.SelectRelationship(EquityHolderRelationship.NonEmployee);
            participantDetailsProfile.EnterRelationshipAsOf(DateTime.Today);
            var modal = ParticipantDetailsActions.SaveExpectingConfirm();
            Assert.That(modal.ModalTitle, Is.EqualTo("Active ISO's Warning"));
            modal.CtrlOk();
            new Alert(Driver).ExpectingSuccess().Load();

            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.AwardType, Is.EqualTo(AwardType.NQSO));
        }

        [Test]
        [Priority(2)]
        public void ParticipantSalaryAdjustments_TC35537()
        {
            var firstName = "bot";
            var lastName = GetNextName();
            var code = firstName + lastName;
            var hireDate = new DateTime(2015, 1, 1);
            var today = DateTime.Today;
            var salary1 = 100000;
            var salary2 = 50000;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.EquityHolderCompanyInfo.HireDate = hireDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            var participantDetailsProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);

            participantDetailsProfile.Load();
            participantDetailsProfile.EnterAnnualSalary(salary1);
            participantDetailsProfile.EnterAnnualSalaryAsOf(today);
            participantDetailsProfile.Actions.SaveAndExit();

            participantDetailsProfile.Load();
            participantDetailsProfile.EnterAnnualSalary(salary2);
            participantDetailsProfile.EnterAnnualSalaryAsOf(hireDate);
            participantDetailsProfile.Actions.SaveAndExit();

            participantDetailsProfile.Load();
            var modal = participantDetailsProfile.OpenAnnualSalaryHistory();
            var items = modal.Items;
            Assert.That(items, Has.Exactly(2).Items);
            Assert.That(items[0].ItemValueAsDecimal, Is.EqualTo(salary2));
            Assert.That(items[0].AsOfAsDateTime, Is.EqualTo(hireDate));
            Assert.That(items[1].ItemValueAsDecimal, Is.EqualTo(salary1));
            Assert.That(items[1].AsOfAsDateTime, Is.EqualTo(today));
            modal.Dispose();
        }

        [Test]
        public void ChangeHireDateToEarlierDate_TC44336()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var newHireDate = equityHolder.AsOfDate.AddYears(-1);

            var profilePage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage).Load();

            var statusHistoryModal = profilePage.OpenStatusHistory();
            Assert.That(statusHistoryModal.Items.Count, Is.EqualTo(1));
            Assert.That(statusHistoryModal.Items[0].Status, Is.EqualTo("Active"));
            statusHistoryModal.Items[0].EnterAsOf(newHireDate);
            statusHistoryModal.Save();

            profilePage.Actions.Save();
            Assert.That(profilePage.HireDateAsDateTime, Is.EqualTo(newHireDate));
        }
    }
}