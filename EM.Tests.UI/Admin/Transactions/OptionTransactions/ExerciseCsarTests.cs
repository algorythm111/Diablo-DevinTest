using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class ExerciseCsarTests : BaseDiabloTest
    {
        EquityHolder equityHolder;
        CSAR award;
        GrantDetailsProfile grantDetailsPage;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create new grant
            var date = DateTime.Now.AddMonths(-2);
            award = new CSAR
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = equityHolder,
                PlanId = TestData.PlanId.OptionPlan,
                SharesGranted = 200,
                GrantPrice = 100,
                VestingTemplateId = TestData.VestingTemplateId.Cliff,
                AwardNumber = "ExCsar_" + StaticRandom.GetString(),
                OptionExpirationDate = DateTime.Now.AddYears(5)
            };

            award = ApiClient.CreateAndGetAward(award, true);
        }

        [SetUp]
        public void SetUp()
        {
            var grantId = award.Id.ToString();
            var filters = new Dictionary<string, List<string>> { { "grantId", new List<string> { grantId } } };
            var exercises = ApiClient.GetExercises(filters);
            foreach (var item in exercises)
            {
                ApiClient.DeleteExercise(item.Id);
            }
            grantDetailsPage = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
        }

        [Priority(1)]
        [TestCase(ExerciseStatus.Modeled)]
        [TestCase(ExerciseStatus.Transacted)]
        [TestCase(ExerciseStatus.Settled)]
        public void CsarZeroDetails_TC17646(ExerciseStatus mode)
        {
            grantDetailsPage.Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();  // TODO replace with NewOptionExercisePage.Load(); ?
            newExPage.EnterExerciseDate(DiabloHelper.Today());
            newExPage.EnterSharesToExercise(5);
            newExPage.SelectExerciseMode(mode);
            newExPage.EnterFmvForExerciseDate(award.GrantPrice);

            var alert = newExPage.SaveExerciseExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("There are missing fields required for save. See the tabs and fields indicated below."));
            Assert.True(newExPage.TaxesDuePaymentMethodFlagged);
        }

        [Priority(1)]
        [TestCase(ExerciseStatus.Modeled)]
        [TestCase(ExerciseStatus.Transacted)]
        [TestCase(ExerciseStatus.Settled)]
        public void CsarZeroList_TC17645(ExerciseStatus mode)
        {
            grantDetailsPage.Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();
            newExPage.EnterExerciseDate(DiabloHelper.Today());
            newExPage.EnterSharesToExercise(5);
            newExPage.SelectExerciseMode(mode);
            newExPage.EnterFmvForExerciseDate(award.GrantPrice);

            var alert = newExPage.SaveExerciseExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("There are missing fields required for save. See the tabs and fields indicated below."));
            Assert.True(newExPage.TaxesDuePaymentMethodFlagged);
        }

        [Priority(1)]
        [TestCase(ExerciseStatus.Modeled)]
        [TestCase(ExerciseStatus.Transacted)]
        [TestCase(ExerciseStatus.Settled)]
        public void CsarNoGrantPaymentList_TC17628(ExerciseStatus mode)
        {
            grantDetailsPage.Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();
            newExPage.EnterExerciseDate(DiabloHelper.Today());
            newExPage.EnterSharesToExercise(5);
            newExPage.SelectExerciseMode(mode);
            newExPage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.PayrollWithholding);
            newExPage.EnterFmvForExerciseDate(award.GrantPrice);

            Assert.False(newExPage.GrantPricePaymentMethodDisplayed);
        }

        [Priority(1)]
        [TestCase(ExerciseStatus.Modeled)]
        [TestCase(ExerciseStatus.Transacted)]
        [TestCase(ExerciseStatus.Settled)]
        public void CsarNoGrantPaymentDetails_TC17629(ExerciseStatus mode)
        {
            grantDetailsPage.Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();
            newExPage.EnterExerciseDate(DiabloHelper.Today());
            newExPage.EnterSharesToExercise(5);
            newExPage.SelectExerciseMode(mode);
            newExPage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            newExPage.EnterFmvForExerciseDate(award.GrantPrice);

            Assert.False(newExPage.GrantPricePaymentMethodDisplayed);
        }

        [Test]
        [Priority(1)]
        public void CsarMethodsValidationsFromDetails_TC17644()
        {
            grantDetailsPage.Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();
            var list = newExPage.TaxesDuePaymentMethodsAsEnum;
            Assert.That(list.Count, Is.EqualTo(4));
            Assert.That(list, Does.Contain(TaxPaymentMethod.CashCheck));
            Assert.That(list, Does.Contain(TaxPaymentMethod.PayrollWithholding));
            Assert.That(list, Does.Contain(TaxPaymentMethod.Loan));
            Assert.That(list, Does.Contain(TaxPaymentMethod.FromAccount));
        }

        [Test]
        [Priority(1)]
        public void CsarMethodsValidationsFromList_TC17643()
        {
            grantDetailsPage.Load();
            var newExPage = GrantDetailsActions.NewOptionExercise();

            var list = newExPage.TaxesDuePaymentMethodsAsEnum;
            Assert.That(list.Count, Is.EqualTo(4));
            Assert.That(list, Does.Contain(TaxPaymentMethod.CashCheck));
            Assert.That(list, Does.Contain(TaxPaymentMethod.PayrollWithholding));
            Assert.That(list, Does.Contain(TaxPaymentMethod.Loan));
            Assert.That(list, Does.Contain(TaxPaymentMethod.FromAccount));
        }

        [Priority(1)]
        [TestCase(17624, ExerciseStatus.Modeled, TaxPaymentMethod.CashCheck, 0)]
        [TestCase(17623, ExerciseStatus.Modeled, TaxPaymentMethod.FromAccount, 0)]
        [TestCase(17627, ExerciseStatus.Modeled, TaxPaymentMethod.PayrollWithholding, 0)]
        [TestCase(17625, ExerciseStatus.Modeled, TaxPaymentMethod.Loan, 0)]
        [TestCase(17631, ExerciseStatus.Modeled, TaxPaymentMethod.CashCheck, 20)]
        [TestCase(17632, ExerciseStatus.Modeled, TaxPaymentMethod.FromAccount, 20)]
        [TestCase(17633, ExerciseStatus.Modeled, TaxPaymentMethod.PayrollWithholding, 20)]
        [TestCase(17634, ExerciseStatus.Modeled, TaxPaymentMethod.Loan, 20)]
        [TestCase(17639, ExerciseStatus.Modeled, TaxPaymentMethod.CashCheck, -20)]
        [TestCase(17640, ExerciseStatus.Modeled, TaxPaymentMethod.FromAccount, -20)]
        [TestCase(17641, ExerciseStatus.Modeled, TaxPaymentMethod.PayrollWithholding, -20)]
        [TestCase(17642, ExerciseStatus.Modeled, TaxPaymentMethod.Loan, -20)]
        [TestCase(17655, ExerciseStatus.Transacted, TaxPaymentMethod.CashCheck, 0)]
        [TestCase(17656, ExerciseStatus.Transacted, TaxPaymentMethod.FromAccount, 0)]
        [TestCase(17657, ExerciseStatus.Transacted, TaxPaymentMethod.PayrollWithholding, 0)]
        [TestCase(17658, ExerciseStatus.Transacted, TaxPaymentMethod.Loan, 0)]
        [TestCase(17664, ExerciseStatus.Transacted, TaxPaymentMethod.CashCheck, 20)]
        [TestCase(17665, ExerciseStatus.Transacted, TaxPaymentMethod.FromAccount, 20)]
        [TestCase(17666, ExerciseStatus.Transacted, TaxPaymentMethod.PayrollWithholding, 20)]
        [TestCase(17667, ExerciseStatus.Transacted, TaxPaymentMethod.Loan, 20)]
        [TestCase(17672, ExerciseStatus.Transacted, TaxPaymentMethod.CashCheck, -20)]
        [TestCase(17673, ExerciseStatus.Transacted, TaxPaymentMethod.FromAccount, -20)]
        [TestCase(17674, ExerciseStatus.Transacted, TaxPaymentMethod.PayrollWithholding, -20)]
        [TestCase(17675, ExerciseStatus.Transacted, TaxPaymentMethod.Loan, -20)]
        [TestCase(17692, ExerciseStatus.Settled, TaxPaymentMethod.CashCheck, 0)]
        [TestCase(17689, ExerciseStatus.Settled, TaxPaymentMethod.FromAccount, 0)]
        [TestCase(17690, ExerciseStatus.Settled, TaxPaymentMethod.PayrollWithholding, 0)]
        [TestCase(17691, ExerciseStatus.Settled, TaxPaymentMethod.Loan, 0)]
        [TestCase(17697, ExerciseStatus.Settled, TaxPaymentMethod.CashCheck, 20)]
        [TestCase(17698, ExerciseStatus.Settled, TaxPaymentMethod.FromAccount, 20)]
        [TestCase(17699, ExerciseStatus.Settled, TaxPaymentMethod.PayrollWithholding, 20)]
        [TestCase(17700, ExerciseStatus.Settled, TaxPaymentMethod.Loan, 20)]
        [TestCase(17705, ExerciseStatus.Settled, TaxPaymentMethod.CashCheck, -20)]
        [TestCase(17706, ExerciseStatus.Settled, TaxPaymentMethod.FromAccount, -20)]
        [TestCase(17707, ExerciseStatus.Settled, TaxPaymentMethod.PayrollWithholding, -20)]
        [TestCase(17708, ExerciseStatus.Settled, TaxPaymentMethod.Loan, -20)]
        public void ExerciseCsar(int TC, ExerciseStatus mode, TaxPaymentMethod tax, decimal fmvDelta)
        {
            DateTime exerciseDate = DateTime.Today;
            decimal fmv = award.GrantPrice + fmvDelta;
            decimal sharesToExercise = 2;

            grantDetailsPage.Load();
            var exercisePage = GrantDetailsActions.NewOptionExercise();
            exercisePage.EnterExerciseDate(exerciseDate);
            exercisePage.EnterSharesToExercise(sharesToExercise);
            exercisePage.SelectExerciseMode(mode);
            exercisePage.SelectTaxesDuePaymentMethod(tax);
            exercisePage.EnterFmvForExerciseDate(fmv);

            Assert.That(exercisePage.FmvForExerciseDateAsDecimal, Is.EqualTo(fmv));

            var transactionDetails = exercisePage.SaveExercise();

            Assert.That(transactionDetails.ExerciseStatusAsEnum, Is.EqualTo(mode));
            Assert.That(transactionDetails.TaxPaymentMethodAsEnum, Is.EqualTo(tax));
            Assert.That(transactionDetails.FmvOnExerciseDateAsDecimal, Is.EqualTo(fmv));
        }
    }
}
