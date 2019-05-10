using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class TransactionsMisc : BaseDiabloTest
    {
        [Test]
        [Priority(1)]
        public void ShouldNotEditTaxItemsInSettledStatus_TC28763()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, awardDate: DateTime.Now.AddDays(-7));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            exerciseSubmission.Id = TestTemporaryEntities.CreateExercise(exerciseSubmission);

            var page = new TransactionDetails(Driver, SecuredPage, exerciseSubmission.Id, TransactionDetails.TransactionDetailsType.Detail);
            page.Load();
            Assert.That(page.SharesExercisedAsDecimal, Is.Positive);
            var taxName = page.TaxItemNames.First(s => !string.IsNullOrEmpty(s));
            page.AddTaxItem(taxName, TaxItemType.Rate, 12.123m);
            Assert.True(page.ReloadTaxItemsButtonEnabled, "ReloadTaxItemsButtonEnabled");
            page.ReloadTaxItems();

            page.Actions.SaveAsSettled();
            Assert.False(page.ReloadTaxItemsButtonEnabled, "ReloadTaxItemsButtonEnabled");

            // var alert = page.ReloadTaxItemExpectingError();
            // Assert.Equal("Cannot reload tax items as the exercise status is settled.", alert.MessageText);
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [Priority(2)]
        public void SavingExerciseAsSettled_TC22243(AwardType awardType)
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, awardDate: DateTime.Now.AddDays(-7));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            exerciseSubmission.Id = TestTemporaryEntities.CreateExercise(exerciseSubmission);

            var page = new TransactionDetails(Driver, SecuredPage, exerciseSubmission.Id, TransactionDetails.TransactionDetailsType.Detail);
            page.Load();

            page.Actions.SaveAsSettled();

            page.Reload();
            Assert.That(page.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Settled));
        }

        [Test]
        public void AddTaxItemAndReload()
        {
            // Create a tax item in Maine
            var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.Maine);
            taxItem.Name = GetNextName();
            taxItem.ApplyTo = TaxAddressApplication.Residence;
            taxItem.AddRate(DateTime.Today.AddYears(-10), 5);
            taxItem.Id = TestTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem);

            // Create a participant the tax item applies to
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.AsOfDate = DateTime.Today.AddYears(-10);
            equityHolder.WithAddress(BusinessLogic.Enums.AddressType.Residential, TestData.Country.UnitedStates, TestData.State.Maine);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an NQSO grant
            var award = AwardFactory.CreateNQSO(equityHolder.Id, vestingTemplateId: TestData.VestingTemplateId.Cliff, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award.GrantPrice = 3;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Exercise all shares
            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            // Open Transaction Details and remember the taxes
            var transactionDetails = new TransactionDetails(Driver, SecuredPage, exerciseSubmission.Id, TransactionDetails.TransactionDetailsType.Detail);
            transactionDetails.Load();
            var taxesOriginal = transactionDetails.TaxItems.Select(t => t.Item).ToList();

            // Add a new tax item
            var taxItemName = TestData.TaxItem.Federal;
            transactionDetails.AddTaxItem(taxItemName, TaxItemType.Rate, 11);
            var taxesAfterAdd = transactionDetails.TaxItems.Select(t => t.Item).ToList();
            Assert.That(taxesAfterAdd, Is.Not.EquivalentTo(taxesOriginal));
            Assert.That(taxesAfterAdd, Does.Contain(taxItemName));

            // Reload tax items and check that the taxes have reverted to the original state
            transactionDetails.ReloadTaxItems();
            var taxesAfterRevert = transactionDetails.TaxItems.Select(t => t.Item).ToList();
            Assert.That(taxesAfterRevert, Is.EquivalentTo(taxesOriginal));
            transactionDetails.Reload();
            var taxesAfterRevertAndReload = transactionDetails.TaxItems.Select(t => t.Item).ToList();
            Assert.That(taxesAfterRevertAndReload, Is.EquivalentTo(taxesOriginal));
        }

        [Test]
        [Priority(1)]
        public void ReloadTaxItems_TC32989()
        {
            var hireDate = new DateTime(2010, 1, 1);

            // Create a tax item in Alabama
            var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.Alabama);
            taxItem.Name = GetNextName();
            taxItem.ApplyTo = TaxAddressApplication.Residence;
            taxItem.AddRate(hireDate, 5);
            taxItem.Id = TestTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem);

            // Create a participant the tax item applies to
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.ResidentialAddress.Country = TestData.Country.UnitedStates;
            equityHolder.ResidentialAddress.State = TestData.State.Alabama;
            equityHolder.ResidentialAddress.AsOfDate = hireDate;
            equityHolder.AsOfDate = hireDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an NQSO grant
            var award = AwardFactory.CreateNQSO(equityHolder.Id, vestingTemplateId: TestData.VestingTemplateId.Cliff, awardDate: DateTime.Now.AddDays(-7));
            award.AwardNumber = GetNextName();
            award.GrantPrice = 3;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Exercise all shares
            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            // Open the Tax Withholdings page and remember the YTD amount
            var participantTaxPage = new ParticipantDetailsTax(Driver, equityHolder.Id.ToString(), SecuredPage).Load();
            var ytdTaxes1 = participantTaxPage.TaxWithholdings.Select(t => new { t.TaxItem, t.YtdAmountAsDecimal }).ToList();

            // Open Transaction Details and remember the taxes
            var transactionDetails = new TransactionDetails(Driver, SecuredPage, exerciseSubmission.Id, TransactionDetails.TransactionDetailsType.Detail);
            transactionDetails.Load();
            var taxesOriginal = transactionDetails.TaxItems.Select(t => t.CostAsDecimal).ToList();

            // Reload tax items and check that nothing changed
            transactionDetails.ReloadTaxItems();
            var taxes2 = transactionDetails.TaxItems.Select(t => t.CostAsDecimal).ToList();
            Assert.That(taxes2, Is.EquivalentTo(taxesOriginal));

            // Add a new tax item
            var taxItemName = TestData.TaxItem.Federal;
            transactionDetails.AddTaxItem(taxItemName, TaxItemType.Rate, 11);
            var taxes3 = transactionDetails.TaxItems.Select(t => t.CostAsDecimal).ToList();
            Assert.That(taxes3, Is.Not.EquivalentTo(taxesOriginal));

            // Open the Tax Withholdings page and check that the YTD amount for the Alabama tax item has not changed
            participantTaxPage.Load();
            var ytdTaxes2 = participantTaxPage.TaxWithholdings.Select(t => new { t.TaxItem, t.YtdAmountAsDecimal }).ToList();
            Assert.That(ytdTaxes2.Single(t => t.TaxItem == taxItem.Name).YtdAmountAsDecimal, Is.EqualTo(ytdTaxes1.Single(t => t.TaxItem == taxItem.Name).YtdAmountAsDecimal));
            // TODO: Should the newly added tax item appear in the participant's withholdings?

            // Delete the previously added tax item
            transactionDetails.Load();
            transactionDetails.TaxItems.Single(t => t.Item == taxItemName).Delete();
            transactionDetails.Actions.SaveAsSettled();

            // Open the Tax Withholdings page and check that the YTD amounts have changed back
            participantTaxPage.Load();
            var ytdTaxes3 = participantTaxPage.TaxWithholdings.Select(t => new { t.TaxItem, t.YtdAmountAsDecimal }).ToList();
            Assert.That(ytdTaxes3, Is.EquivalentTo(ytdTaxes1));

            // Reload tax items and check that the taxes have reverted to the original state
            transactionDetails.Load();
            transactionDetails.Actions.SaveAsTransacted();
            transactionDetails.ReloadTaxItems();
            var taxes4 = transactionDetails.TaxItems.Select(t => t.CostAsDecimal).ToList();
            Assert.That(taxes4, Is.EquivalentTo(taxesOriginal));

            // Open the Tax Withholdings page and check that the YTD amounts are the same as the original ones
            participantTaxPage.Load();
            var ytdTaxes4 = participantTaxPage.TaxWithholdings.Select(t => new { t.TaxItem, t.YtdAmountAsDecimal }).ToList();
            Assert.That(ytdTaxes4, Is.EquivalentTo(ytdTaxes1));

            // Run the Payroll Tax Report and verify the taxes there
            var reportPage = ReportsManager.Load(ReportsEnum.PayrollTaxReport);
            reportPage.AddParticipantToFilter(equityHolder.LastName);
            reportPage.SelectPeriod(PeriodType.ExactDates);
            reportPage.SelectReportType(ReportResponseFormat.Csv);
            using (var reportData = DiabloHelper.CsvToDataTable(reportPage.Actions.RunStandardExpectingDownload()))
            {
                var taxes5 = reportData.AsEnumerable().Where(r => r.StringField("EQUITYHOLDERCODE") == equityHolder.EquityHolderCode || r.StringField("EQUITYHOLDERCODE") == "").Select(r => r.DecimalField("TAXES"));
                Assert.That(taxes5, Is.EquivalentTo(taxesOriginal));
            }

            // Run the Employee Wages Report and verify the taxes there
            reportPage = ReportsManager.Load(ReportsEnum.EmployeeWagesReport);
            reportPage.AddParticipantToFilter(equityHolder.LastName);
            reportPage.SelectPeriod(PeriodType.ExactDates);
            reportPage.SelectReportType(ReportResponseFormat.Csv);
            using (var reportData = DiabloHelper.CsvToDataTable(reportPage.Actions.RunStandardExpectingDownload()))
            {
                var taxes6 = reportData.AsEnumerable().Where(r => r.StringField("EQUITYHOLDERCODE") == equityHolder.EquityHolderCode || r.StringField("EQUITYHOLDERCODE") == "").Select(r => r.DecimalField("TAXES"));
                Assert.That(taxes6, Is.EquivalentTo(taxesOriginal));
            }
        }
    }
}
