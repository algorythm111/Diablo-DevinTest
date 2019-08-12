using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.NewOptionExercisePage;
using Assert = NUnit.Framework.Assert;


namespace EM.Tests.UI.Admin.Transactions
{
    public class RecalculateTaxes : BaseDiabloTest
    {
        private EquityHolder holder;

        [OneTimeSetUp]
        public void __TaxedGrandsSetup_OneTimeSetUp()
        {
            holder = ApiClient.GetEquityHolder(TestData.EquityHolderId.Cchewbaca);
        }

        private int WorkNqsoPreparation(string WorkItemNumber)
        {
            var award = new NQSO
            {
                GrantDate = DateTime.Now.AddDays(-15),
                VestingStartDate = DateTime.Now.AddDays(-10),
                AccountingCreateDate = DateTime.Now.AddDays(-15),
                EquityHolder = holder,
                PlanId = TestData.PlanId.OptionPlan,
                VestingTemplateId = TestData.VestingTemplateId.Cliff,
                SharesGranted = 1000,
                GrantPrice = 20,
                AwardNumber = WorkItemNumber,
                OptionExpirationDate = DateTime.Now.AddYears(5)
            };
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            return award.Id;
        }

        private int WorkPnqPreparation(string awardNumber)
        {
            var date = DateTime.Today.AddMonths(-1).AddDays(-7);

            var award = new PNQ()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = holder,
                PlanId = TestData.PlanId.OptionPlan,
                VestingTemplateId = TestData.VestingTemplateId.OneMonth,
                PerformanceTreatmentType = PerformanceTreatmentType.Performance,
                PerformanceScheduleId = TestData.PerformanceCycleId.OneMonthCycle,
                SharesGranted = 1000,
                GrantPrice = 50,
                AwardNumber = awardNumber,
                OptionExpirationDate = DateTime.Now.AddYears(5)
            };
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessPerformanceEvents.Load().PerformanceBanking(awardNumber, 100);
            ProcessPerformanceEvents.Load().PerformanceNqVesting(awardNumber);

            return award.Id;
        }

        private int WorkIsoPreparation(string WorkItemNumber)
        {
            var date = DateTime.Now.AddDays(-5);
            var award = new ISO()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = holder,
                PlanId = TestData.PlanId.OptionPlan,
                VestingTemplateId = TestData.VestingTemplateId.Cliff,
                TaxAsNQSO = true,
                SharesGranted = 100,
                GrantPrice = 10,
                AwardNumber = WorkItemNumber,
                OptionExpirationDate = DateTime.Now.AddYears(1)
            };
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            return award.Id;
        }

        [Priority(2)]
        [TestCase(15826, SoePayments.CashOrCheck)]
        [TestCase(15826, SoePayments.FromAccount)]
        [TestCase(15826, SoePayments.PayrollWithholding)]
        [TestCase(15826, SoePayments.Loan)]
        [TestCase(15826, SoePayments.Cashless)]
        [TestCase(15826, SoePayments.SellToCover)]
        [TestCase(15826, SoePayments.WithholdToCover)]
        [TestCase(15826, SoePayments.StockSwap)]
        public void PnqSettledToTransacted(int tc, string type)
        {
            var awardNumber = GetNextName();
            var optionId = WorkPnqPreparation(awardNumber);
            var detailsPage = new GrantDetailsProfile(Driver, AwardType.PNQ, optionId, SecuredPage).Load();
            //Making exercise and open it
            TransactionDetails details = CompleteExercise(ExerciseStatus.Settled, type, awardNumber);
            SaveAsTransacted(details);
            AddTaxToTransaction(details);
        }

        [Test]
        [Priority(2)]
        public void RecalculateTaxesRSU_TC15825()
        {
            var taxItemName1 = TestData.TaxItem.Federal;
            var taxItemName2 = TestData.TaxItem.Medicare;
            var taxRate1 = 2.345678m;
            var taxRate2 = 4.567891m;
            var awardDate = DateTime.Today.AddYears(-1);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSU(equityHolder.Id, awardDate: awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var list = ProcessRsEventsPage.Load().Process(award.AwardNumber, ProcessRsEventsPage.RsEventTypes.VestWithRelease);
            var details = list.OpenTransaction(award.AwardNumber);
            var transactionId = details.Id;
            details.AddTaxItem(taxItemName1, TaxItemType.Rate, taxRate1);
            details.AddTaxItem(taxItemName2, TaxItemType.Rate, taxRate2);
            details.Actions.SaveAndExit();

            details = new TransactionDetails(Driver, transactionId, TransactionDetails.TransactionDetailsType.RSEvent, SecuredPage);
            details.Load();
            Assert.That(details.TaxItems.Any(x => x.Item == taxItemName1 && x.RateAmountAsDecimal == taxRate1));
            Assert.That(details.TaxItems.Any(x => x.Item == taxItemName2 && x.RateAmountAsDecimal == taxRate2));
            details.ReloadTaxItems();
            Assert.That(details.TaxItems.Any(x => x.Item == taxItemName1 && x.RateAmountAsDecimal == taxRate1), Is.False);
            Assert.That(details.TaxItems.Any(x => x.Item == taxItemName2 && x.RateAmountAsDecimal == taxRate2), Is.False);

            details.AddTaxItem(taxItemName1, TaxItemType.Rate, taxRate1);
            details.Actions.Save();
        }

        [Priority(2)]
        [TestCase(15827, SoePayments.CashOrCheck, AwardType.NQSO)]
        [TestCase(15828, SoePayments.FromAccount, AwardType.PNQ)]
        [TestCase(15829, SoePayments.PayrollWithholding, AwardType.ISO)]
        [TestCase(15830, SoePayments.Loan, AwardType.NQSO)]
        [TestCase(15831, SoePayments.Cashless, AwardType.ISO)]
        [TestCase(15832, SoePayments.SellToCover, AwardType.PNQ)]
        public void NqExercises(int tc, string type, AwardType awardType)
        {
            var awardNumber = GetNextName();
            switch (awardType)
            {
                case AwardType.NQSO:
                    {
                        var awardId = WorkNqsoPreparation(awardNumber);
                        new GrantDetailsProfile(Driver, awardType, awardId, SecuredPage).Load();
                        break;
                    }
                case AwardType.ISO:
                    {
                        var optionId = WorkIsoPreparation(awardNumber);
                        new GrantDetailsProfile(Driver, awardType, optionId, SecuredPage).Load();
                        break;
                    }
                case AwardType.PNQ:
                    {
                        var optionId = WorkPnqPreparation(awardNumber);
                        new GrantDetailsProfile(Driver, awardType, optionId, SecuredPage).Load();
                        break;
                    }
                default:
                    break;
            }

            //Making exercise and open it
            TransactionDetails details = CompleteExercise(ExerciseStatus.Transacted, type, awardNumber);
            AddTaxToTransaction(details);
        }

        [Priority(3)]
        [TestCase(15833, SoePayments.WithholdToCover)]
        [TestCase(15834, SoePayments.StockSwap)]
        public void AddTax(int tc, string type)
        {
            var awardNumber = GetNextName();
            var optionId = WorkNqsoPreparation(awardNumber);
            new GrantDetailsProfile(Driver, AwardType.NQSO, optionId, SecuredPage).Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();
            newExPage.MandatoryFieldsValuesInput(DiabloHelper.Today(), "50", ExerciseStatus.Transacted, type, 20);
            newExPage.OptionalFieldsFill(type, null, null, type == SoePayments.StockSwap);

            TransactionDetails details = newExPage.SaveExercise();
            details.SelectTaxItemName(TestData.TaxItem.Federal).SelectTaxType(TaxItemType.Amount).EnterRateAmount("5").ClickAddTaxItem();
            details.Actions.RecalculateAndSave();
        }

        [Priority(3)]
        [TestCase(15835, SoePayments.CashOrCheck)]
        [TestCase(15836, SoePayments.FromAccount)]
        [TestCase(15837, SoePayments.PayrollWithholding)]
        [TestCase(15838, SoePayments.Loan)]
        [TestCase(15839, SoePayments.Cashless)]
        [TestCase(15840, SoePayments.SellToCover)]
        [TestCase(15841, SoePayments.WithholdToCover)]
        [TestCase(15842, SoePayments.StockSwap)]
        public void ChangeExerciseDate(int tc, string type)
        {
            var WorkItemNumber = GetNextName();
            var optionId = WorkNqsoPreparation(WorkItemNumber);
            var detailsPage = new GrantDetailsProfile(Driver, AwardType.NQSO, optionId, SecuredPage).Load();
            TransactionDetails details = CompleteExercise(ExerciseStatus.Transacted, type, WorkItemNumber);
            var verificationValue = AddTaxToTransaction(details);
            details.ExerciseDate = DiabloHelper.Today();
            details.Actions.RecalculateAndSave();
            Assert.That(details.TaxItems.Last().CostAsDecimal, Is.EqualTo(verificationValue));
        }

        [Priority(3)]
        [TestCase(15844, SoePayments.FromAccount)]
        [TestCase(15845, SoePayments.Loan)]
        [TestCase(15843, SoePayments.StockSwap)]
        [TestCase(15846, SoePayments.Cashless)]
        public void ChangeFmvDate(int tc, string type)
        {
            var awardNumber = GetNextName();
            var optionId = WorkNqsoPreparation(awardNumber);
            var detailsPage = new GrantDetailsProfile(Driver, AwardType.NQSO, optionId, SecuredPage).Load();
            //Making exercise and open it            
            TransactionDetails details = CompleteExercise(ExerciseStatus.Settled, type, awardNumber);
            SaveAsTransacted(details);
            var verificationValue = AddTaxToTransaction(details);
            // Change FMV
            details.EnterFmvOnExerciseDate("25");
            details.Actions.RecalculateAndSave();
            Assert.That(details.TaxItems.First(t => TestData.TaxItem.Federal == t.Item).CostAsDecimal, Is.EqualTo(verificationValue));
        }

        private TransactionDetails CompleteExercise(ExerciseStatus mode, string type, string WorkItemNumber)
        {
            var newExPage = GrantDetailsActions.NewOptionExercise();
            newExPage.MandatoryFieldsValuesInput(DiabloHelper.Today(), "50", mode, type, 20);
            decimal? salePrice;
            if (type == SoePayments.SellToCover || type == SoePayments.Cashless)
                salePrice = 10;
            else
                salePrice = null;
            string taxMethod;
            if (type == SoePayments.Cashless)
                taxMethod = null;
            else
                taxMethod = type;
            newExPage.OptionalFieldsFill(taxMethod, salePrice, null, type == SoePayments.StockSwap);

            return newExPage.SaveExercise();
        }

        private void SaveAsTransacted(TransactionDetails details)
        {
            // Change exercise status to trasacted because Settled exercises cannot be taxed
            details.Actions.SaveAsTransacted();
            Driver.WaitForDiabloSpinner();
            Driver.Navigate().Refresh();
            details.Load();
        }

        private decimal AddTaxToTransaction(TransactionDetails details)
        {
            // Add tax
            details.SelectTaxItemName(TestData.TaxItem.Federal).SelectTaxType(TaxItemType.Amount).EnterRateAmount("50").ClickAddTaxItem();
            Driver.WaitForDiabloSpinner();
            var verificationValue = details.TaxItems.Last().CostAsDecimal;
            details.Actions.RecalculateAndSave();
            return verificationValue;
        }
    }
}
