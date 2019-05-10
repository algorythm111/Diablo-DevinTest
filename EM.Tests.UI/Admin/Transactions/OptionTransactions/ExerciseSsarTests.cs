using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.NewOptionExercisePage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class ExerciseSsarTests : BaseDiabloTest
    {
        GrantDetailsProfile grantDetailsProfile;
        EquityHolder equityHolder;
        SSAR award;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create new grant
            var date = DateTime.Now.AddMonths(-2);

            award = new SSAR
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = equityHolder,
                PlanId = TestData.PlanId.OptionPlan,
                SharesGranted = 200,
                GrantPrice = 100,
                VestingTemplateId = TestData.VestingTemplateId.Cliff,
                AwardNumber = "ExSsar_" + StaticRandom.GetString(),
                OptionExpirationDate = DateTime.Now.AddYears(5)
            };

            award = ApiClient.CreateAndGetAward(award, true);
        }

        [SetUp]
        public void SetUp()
        {
            grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            var filters = new Dictionary<string, List<string>> { { "grantId", new List<string> { award.Id.ToString() } } };
            var exercises = ApiClient.GetExercises(filters);
            foreach (var item in exercises)
            {
                ApiClient.DeleteExercise(item.Id);
            }
        }

        [Priority(1)]
        [TestCase(ExerciseStatus.Modeled)]
        [TestCase(ExerciseStatus.Transacted)]
        [TestCase(ExerciseStatus.Settled)]
        public void SsarZeroDetails_TC17763(ExerciseStatus mode)
        {
            grantDetailsProfile.Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();
            newExPage.CsarTransactionFormFill(DiabloHelper.Today(), 5, mode, null, award.GrantPrice);
            var alert = newExPage.SaveExerciseExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("There are missing fields required for save. See the tabs and fields indicated below."));
            Assert.True(newExPage.GrantPricePaymentMethodFlagged);
            alert.Close();
            newExPage.SelectGrantPricePaymentMethod(SoePayments.Other);
            alert = newExPage.SaveExerciseExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("There are missing fields required for save. See the tabs and fields indicated below."));
            Assert.True(newExPage.TaxesDuePaymentMethodFlagged);
        }

        [Priority(1)]
        [TestCase(ExerciseStatus.Modeled)]
        [TestCase(ExerciseStatus.Transacted)]
        [TestCase(ExerciseStatus.Settled)]
        public void SsarZeroList_TC17756(ExerciseStatus mode)
        {
            grantDetailsProfile.Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();
            newExPage.CsarTransactionFormFill(DiabloHelper.Today(), 5, mode, null, award.GrantPrice);
            var alert = newExPage.SaveExerciseExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("There are missing fields required for save. See the tabs and fields indicated below."));
            Assert.True(newExPage.GrantPricePaymentMethodFlagged);
            alert.Close();
            newExPage.SelectGrantPricePaymentMethod(SoePayments.Other);
            alert = newExPage.SaveExerciseExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("There are missing fields required for save. See the tabs and fields indicated below."));
            Assert.True(newExPage.TaxesDuePaymentMethodFlagged);
        }

        [Priority(1)]
        [TestCase(ExerciseStatus.Modeled)]
        [TestCase(ExerciseStatus.Transacted)]
        [TestCase(ExerciseStatus.Settled)]
        public void SsarNoTaxPaymentIfCashlessList_TC17723(ExerciseStatus mode)
        {
            grantDetailsProfile.Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();
            newExPage.MandatoryFieldsValuesInput(DiabloHelper.Today(), 5.ToString(), mode, SoePayments.Cashless, award.GrantPrice);
            Assert.False(newExPage.TaxPricePaymentMethodDisplayed);
        }

        [Priority(1)]
        [TestCase(ExerciseStatus.Modeled)]
        [TestCase(ExerciseStatus.Transacted)]
        [TestCase(ExerciseStatus.Settled)]
        public void SsarNoTaxPaymentIfCashlessDetails_TC17730(ExerciseStatus mode)
        {
            grantDetailsProfile.Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();
            newExPage.MandatoryFieldsValuesInput(DiabloHelper.Today(), 5.ToString(), mode, SoePayments.Cashless, award.GrantPrice);
            Assert.False(newExPage.TaxPricePaymentMethodDisplayed);
        }

        [Priority(1)]
        [Test]
        public void SsarMethodsValidationsFromDetails_TC17747()
        {
            grantDetailsProfile.Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();
            var list1 = newExPage.TaxesDuePaymentMethods;
            Assert.That(list1.Count, Is.EqualTo(6));
            Assert.That(list1, Does.Contain(SoePayments.CashOrCheck));
            Assert.That(list1, Does.Contain(SoePayments.PayrollWithholding));
            Assert.That(list1, Does.Contain(SoePayments.Loan));
            Assert.That(list1, Does.Contain(SoePayments.FromAccount));

            var list2 = newExPage.GrantPricePaymentMethods;
            Assert.That(list2.Count, Is.EqualTo(2));
            Assert.That(list2, Does.Contain(SoePayments.Other));
            Assert.That(list2, Does.Contain(SoePayments.Cashless));
        }

        [Test]
        [Priority(1)]
        public void SsarMethodsValidationsFromList_TC17739()
        {
            grantDetailsProfile.Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();

            var list1 = newExPage.TaxesDuePaymentMethods;
            Assert.That(list1.Count, Is.EqualTo(6));
            Assert.That(list1, Does.Contain(SoePayments.CashOrCheck));
            Assert.That(list1, Does.Contain(SoePayments.PayrollWithholding));
            Assert.That(list1, Does.Contain(SoePayments.Loan));
            Assert.That(list1, Does.Contain(SoePayments.FromAccount));

            var list2 = newExPage.GrantPricePaymentMethods;
            Assert.That(list2.Count, Is.EqualTo(2));
            Assert.That(list2, Does.Contain(SoePayments.Other));
            Assert.That(list2, Does.Contain(SoePayments.Cashless));
        }

        /// <summary>
        /// SSAR EX
        /// </summary>
        [Priority(1)]
        [TestCase(17722, ExerciseStatus.Modeled, SoePayments.Cashless, null, 0)]
        [TestCase(17721, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.CashOrCheck, 0)]
        [TestCase(17724, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.FromAccount, 0)]
        [TestCase(17725, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.PayrollWithholding, 0)]
        [TestCase(17727, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.Loan, 0)]
        [TestCase(17728, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.SellToCover, 0)]
        [TestCase(17729, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.WithholdToCover, 0)]
        [TestCase(17731, ExerciseStatus.Modeled, SoePayments.Cashless, null, 20)]
        [TestCase(17732, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.CashOrCheck, 20)]
        [TestCase(17733, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.FromAccount, 20)]
        [TestCase(17734, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.PayrollWithholding, 20)]
        [TestCase(17735, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.Loan, 20)]
        [TestCase(17737, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.SellToCover, 20)]
        [TestCase(17738, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.WithholdToCover, 20)]
        [TestCase(17736, ExerciseStatus.Modeled, SoePayments.Cashless, null, -2)]
        [TestCase(17740, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.CashOrCheck, -2)]
        [TestCase(17741, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.FromAccount, -2)]
        [TestCase(17744, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.PayrollWithholding, -2)]
        [TestCase(17742, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.Loan, -2)]
        [TestCase(17745, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.SellToCover, -2)]
        [TestCase(17746, ExerciseStatus.Modeled, SoePayments.Other, SoePayments.WithholdToCover, -2)]
        [TestCase(17748, ExerciseStatus.Transacted, SoePayments.Cashless, null, 0)]
        [TestCase(17750, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.CashOrCheck, 0)]
        [TestCase(17757, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.FromAccount, 0)]
        [TestCase(17758, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.PayrollWithholding, 0)]
        [TestCase(17759, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.Loan, 0)]
        [TestCase(17761, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.SellToCover, 0)]
        [TestCase(17762, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.WithholdToCover, 0)]
        [TestCase(17769, ExerciseStatus.Transacted, SoePayments.Cashless, null, 20)]
        [TestCase(17765, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.CashOrCheck, 20)]
        [TestCase(17766, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.FromAccount, 20)]
        [TestCase(17767, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.PayrollWithholding, 20)]
        [TestCase(17768, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.Loan, 20)]
        [TestCase(17770, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.SellToCover, 20)]
        [TestCase(17771, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.WithholdToCover, 20)]
        [TestCase(17777, ExerciseStatus.Transacted, SoePayments.Cashless, null, -2)]
        [TestCase(17773, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.CashOrCheck, -2)]
        [TestCase(17774, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.FromAccount, -2)]
        [TestCase(17775, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.PayrollWithholding, -2)]
        [TestCase(17776, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.Loan, -2)]
        [TestCase(17778, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.SellToCover, -2)]
        [TestCase(17779, ExerciseStatus.Transacted, SoePayments.Other, SoePayments.WithholdToCover, -2)]
        [TestCase(17788, ExerciseStatus.Settled, SoePayments.Cashless, null, 0)]
        [TestCase(17785, ExerciseStatus.Settled, SoePayments.Other, SoePayments.CashOrCheck, 0)]
        [TestCase(17790, ExerciseStatus.Settled, SoePayments.Other, SoePayments.FromAccount, 0)]
        [TestCase(17791, ExerciseStatus.Settled, SoePayments.Other, SoePayments.PayrollWithholding, 0)]
        [TestCase(17792, ExerciseStatus.Settled, SoePayments.Other, SoePayments.Loan, 0)]
        [TestCase(17794, ExerciseStatus.Settled, SoePayments.Other, SoePayments.SellToCover, 0)]
        [TestCase(17795, ExerciseStatus.Settled, SoePayments.Other, SoePayments.WithholdToCover, 0)]
        [TestCase(17802, ExerciseStatus.Settled, SoePayments.Cashless, null, 20)]
        [TestCase(17804, ExerciseStatus.Settled, SoePayments.Other, SoePayments.CashOrCheck, 20)]
        [TestCase(17799, ExerciseStatus.Settled, SoePayments.Other, SoePayments.FromAccount, 20)]
        [TestCase(17800, ExerciseStatus.Settled, SoePayments.Other, SoePayments.PayrollWithholding, 20)]
        [TestCase(17801, ExerciseStatus.Settled, SoePayments.Other, SoePayments.Loan, 20)]
        [TestCase(17803, ExerciseStatus.Settled, SoePayments.Other, SoePayments.SellToCover, 20)]
        [TestCase(17797, ExerciseStatus.Settled, SoePayments.Other, SoePayments.WithholdToCover, 20)]
        [TestCase(17810, ExerciseStatus.Settled, SoePayments.Cashless, null, -2)]
        [TestCase(17805, ExerciseStatus.Settled, SoePayments.Other, SoePayments.CashOrCheck, -2)]
        [TestCase(17806, ExerciseStatus.Settled, SoePayments.Other, SoePayments.FromAccount, -2)]
        [TestCase(17808, ExerciseStatus.Settled, SoePayments.Other, SoePayments.PayrollWithholding, -2)]
        [TestCase(17809, ExerciseStatus.Settled, SoePayments.Other, SoePayments.Loan, -2)]
        [TestCase(17813, ExerciseStatus.Settled, SoePayments.Other, SoePayments.SellToCover, -2)]
        [TestCase(17811, ExerciseStatus.Settled, SoePayments.Other, SoePayments.WithholdToCover, -2)]
        public void ExerciseSsar(int TC, ExerciseStatus exerciseStatus, string awardPaymentMethod, string taxPaymentMethod, decimal fmvDifference)
        {
            DateTime exerciseDate = DateTime.Today;
            decimal fmv = award.GrantPrice + fmvDifference;
            decimal sharesToExercise = 5;
            decimal salePrice = award.GrantPrice + 120;

            grantDetailsProfile.Load();
            var exercisePage = GrantDetailsActions.NewOptionExercise();
            exercisePage.EnterExerciseDate(exerciseDate);
            exercisePage.EnterSharesToExercise(sharesToExercise);
            exercisePage.SelectExerciseMode(exerciseStatus);
            exercisePage.SelectGrantPricePaymentMethod(awardPaymentMethod);
            exercisePage.EnterFmvForExerciseDate(fmv);

            if (taxPaymentMethod != null) exercisePage.SelectTaxesDuePaymentMethod(taxPaymentMethod);
            if (taxPaymentMethod == SoePayments.SellToCover || awardPaymentMethod == SoePayments.Cashless)
                exercisePage.EnterSalePrice(salePrice);

            Assert.That(exercisePage.FmvForExerciseDateAsDecimal, Is.EqualTo(fmv));

            var details = exercisePage.SaveExercise();
            Assert.That(details.ExerciseStatusAsEnum, Is.EqualTo(exerciseStatus));
            Assert.That(details.FmvOnExerciseDateAsDecimal, Is.EqualTo(fmv));
            // Assert.AreEqual(SoePayments.Cashless, details.GrantPriceMethod); // empty since 17.1
        }
    }
}
