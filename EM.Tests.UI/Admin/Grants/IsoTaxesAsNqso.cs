using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class IsoTaxesAsNqso : BaseDiabloTest
    {
        private const int FMV_GAIN = 50;
        private GrantDetailsProfile grantDetails;
        private static readonly string addressLine = "5322 Imaginary Lane";
        private static readonly string country = TestData.Country.UnitedStates;
        private static readonly string state = TestData.State.California;
        private TaxItem TaxItem;
        private EquityHolder holder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            TaxItem = TaxItemFactory.CreateTaxItem(country, state);
            TaxItem.Id = FixtureTemporaryEntities.CreateTaxItem(TaxItem);

            var tax = ApiClient.GetTaxItem(TaxItem.Id);
            tax.TaxItemRates.Add(new TaxItemRate()
            {
                EffectiveDate = new DateTime(2001, 1, 1),
                RateOrAmountCode = TaxItemType.Rate,
                Rate = 25,
            });

            ApiClient.SaveTaxItem(tax).CheckSuccess();

            // Create participant
            holder = EquityHolderFactory.CreateEquityHolder(CompanyId);

            var address = new Address()
            {
                AddressLine1 = addressLine,
                Country = country,
                State = state,
                AsOfDate = holder.AsOfDate,
            };

            holder.ResidentialAddress = address;
            //holder.BusinessAddress = address;
            holder.EquityHolderInfo.Citizenship = country;
            holder.EquityHolderInfo.CitizenshipAsOf = holder.AsOfDate;
            holder.EquityHolderInfo.CompensationSource = country;
            holder.EquityHolderInfo.CompensationSourceAsOf = holder.AsOfDate;
            holder.EquityHolderInfo.ExerciseTaxTreatment = "Pay With Exercise";

            holder.Id = FixtureTemporaryEntities.CreateEquityHolder(holder);
        }

        [SetUp]
        public void SetUp()
        {
            var grantDate = DateTime.Now.AddYears(-2);
            var option = new ISO
            {
                GrantDate = grantDate,
                VestingStartDate = grantDate,
                AccountingCreateDate = grantDate,
                EquityHolder = holder,
                PlanId = TestData.PlanId.OptionPlan,
                VestingTemplateId = TestData.VestingTemplateId.FourYear25,
                SharesGranted = 1000,
                GrantPrice = 10,
                AwardNumber = GetNextName(),
            };
            option = TestTemporaryEntities.CreateAndGetAward(option, true);

            grantDetails = new GrantDetailsProfile(Driver, AwardType.NQSO, option.Id, SecuredPage);
        }

        /// <summary>
        /// Test to update an existing ISO and set the checkbox ISO Exercise - Taxes as NQSO
        /// </summary>
        [Test]
        [Priority(1)]
        public void CheckBoxISOExerciseTaxesAsNQSO_TC16457()
        {
            grantDetails.Load().IsoTaxAsNqso.Select();
            var exercisableShares = grantDetails.ExercisableShares;
            GrantDetailsActions.Save();
            var exerciseDetails = ExerciseAndOpenTransaction(grantDetails, exercisableShares);
            exerciseDetails.AddTaxItem(TestData.TaxItem.Federal, TaxItemType.Rate, 20);
            var totalTaxesDue = exerciseDetails.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Total Taxes Due").CashValueAsDecimal;
            Assert.That(totalTaxesDue, Is.GreaterThan(0));
        }

        /// <summary>
        /// Test to update an existing ISO and unset the checkbox ISO Exercise - Taxes as NQSO
        /// </summary>
        [Test]
        [Priority(1)]
        public void UncheckBoxISOExerciseTaxesAsNQSO_TC16458()
        {
            grantDetails.Load().IsoTaxAsNqso.Deselect();
            var exercisableShares = grantDetails.ExercisableShares;
            GrantDetailsActions.Save();
            var exerciseDetails = ExerciseAndOpenTransaction(grantDetails, exercisableShares);
            Assert.That(exerciseDetails.TaxItems, Is.Empty);
        }

        private TransactionDetails ExerciseAndOpenTransaction(GrantDetailsProfile grantProfile, string exercisableShares)
        {
            grantProfile.Load();
            var grantNumber = grantProfile.GrantNumber;
            var grantPrice = grantProfile.GrantPriceAsDecimal;
            var page = GrantDetailsActions.NewOptionExercise();

            page.EnterExerciseDate(DiabloHelper.Today());
            page.EnterSharesToExercise(exercisableShares);
            page.SelectExerciseMode(ExerciseStatus.Transacted);
            page.SelectGrantPricePaymentMethod(SoePayments.CashOrCheck);
            page.SelectTaxesDuePaymentMethod(SoePayments.CashOrCheck);

            var fmv = Math.Max(page.FmvForExerciseDateAsDecimal, grantPrice) + FMV_GAIN;
            page.EnterFmvForExerciseDate(fmv);

            return page.SaveExercise();
        }
    }
}
