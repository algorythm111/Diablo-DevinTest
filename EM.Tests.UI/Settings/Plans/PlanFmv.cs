using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;
using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace EM.Tests.UI.Settings.Plans
{
    [Category(TestCategory.TakesLongTime)]
    public class PlanFmv : BaseDiabloTest
    {
        private static readonly DateTime Friday = new DateTime(2017, 5, 5, 0, 0, 0, DateTimeKind.Unspecified);
        private static readonly DateTime Saturday = new DateTime(2017, 5, 6, 0, 0, 0, DateTimeKind.Unspecified);
        private static readonly DateTime Sunday = new DateTime(2017, 5, 7, 0, 0, 0, DateTimeKind.Unspecified);
        private static readonly DateTime Monday = new DateTime(2017, 5, 8, 0, 0, 0, DateTimeKind.Unspecified);

        private static MarketPrice[] marketPrices = {
            new MarketPrice {
                PriceDate = Friday,
                LowPrice = 10,
                HighPrice = 80,
                ClosePrice = 70,
                SpecialPrice = 20
            },
            new MarketPrice {
                PriceDate = Saturday,
                LowPrice = 11,
                HighPrice = 81,
                ClosePrice = 71,
                SpecialPrice = 21
            },
            new MarketPrice {
                PriceDate = Sunday,
                LowPrice = 12,
                HighPrice = 82,
                ClosePrice = 72,
                SpecialPrice = 22
            },
            new MarketPrice {
                PriceDate = Monday,
                LowPrice = 13,
                HighPrice = 83,
                ClosePrice = 73,
                SpecialPrice = 23
            },
        };

        private Security security;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(marketPrices.First().PriceDate.AddDays(50), 100, 200);
            security.AddMarketPrices(marketPrices);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(1)]
        [TestCase(19715, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19716, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19717, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19718, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19719, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19720, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19721, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19722, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19723, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19724, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        //[TestCase(19725, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)] // dup 19723
        [TestCase(19726, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19727, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.GrantPrice, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]

        [TestCase(19767, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19768, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19769, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19770, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19771, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19772, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19773, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19774, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19775, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19776, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19777, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19778, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        //[TestCase(19779, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.GrantDateFMV, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)] // dup 19775
        public void PlanSettingsFmvGrantPrice(int TC, AwardType awardType, FairMarketValueCategory fairMarketValueCategory, PlanFmvDefinition planFmvDefinition, PriceDay priceDay, ExchangeClosedRule exchangeClosedRule, FMVBasis fmvBasis)
        {
            var plan = CreatePlanAndChangeFmvDefinition(fairMarketValueCategory, planFmvDefinition, priceDay, exchangeClosedRule, fmvBasis);

            NewGrantParticipant.Load();
            NewGrantParticipant.Select(equityHolder.EquityHolderCode);
            var newGrantBasicInfo = NewGrantParticipant.Next();
            newGrantBasicInfo.SelectGrantType(awardType);
            newGrantBasicInfo.SelectPlan(plan.PlanName);
            newGrantBasicInfo.EnterGrantDate(Monday);
            newGrantBasicInfo.SelectVestingTemplate(TestData.VestingTemplateName.Cliff);

            newGrantBasicInfo.EnterSharesGranted(100);
            var marketPrice = newGrantBasicInfo.LoadMarketPrice();
            Assert.That(marketPrice, Is.EqualTo(GetExpectedPriceForMondayTransaction(priceDay, exchangeClosedRule, fmvBasis)));
        }

        [Priority(2)]
        [TestCase(19728, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19729, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19730, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19731, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19732, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19733, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19734, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19735, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19736, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19737, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        //[TestCase(19738, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)] // dup 19736
        [TestCase(19739, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19740, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.PaymentSharesWhtcStockSwap, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        public void PlanSettingsFmvPaymentSharesWhtcStockSwap(int TC, AwardType awardType, FairMarketValueCategory fairMarketValueCategory, PlanFmvDefinition planFmvDefinition, PriceDay priceDay, ExchangeClosedRule exchangeClosedRule, FMVBasis fmvBasis)
        {
            var plan = CreatePlanAndChangeFmvDefinition(fairMarketValueCategory, planFmvDefinition, priceDay, exchangeClosedRule, fmvBasis);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, null, Friday.AddDays(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            var grant = NewOptionExercisePage.GetGrant(award.AwardNumber);
            grant.Select();
            NewOptionExercisePage.EnterExerciseDate(Monday);
            NewOptionExercisePage.EnterSharesToExercise(grant.SharesExercisableAsDecimal);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.WithholdToCover);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.WithholdToCover);
            var tr = NewOptionExercisePage.SaveExercise();
            Assert.That(tr.WitholdToCoverFmvAsDecimal, Is.EqualTo(GetExpectedPriceForMondayTransaction(priceDay, exchangeClosedRule, fmvBasis)));
        }

        [Priority(2)]
        [TestCase(19741, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19742, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19743, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19744, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19745, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19746, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19747, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19748, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19749, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19750, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        //[TestCase(19751, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)] // dup 19749
        [TestCase(19752, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19753, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.SarAppreciation, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        public void PlanSettingsFmvSarAppreciation(int TC, AwardType awardType, FairMarketValueCategory fairMarketValueCategory, PlanFmvDefinition planFmvDefinition, PriceDay priceDay, ExchangeClosedRule exchangeClosedRule, FMVBasis fmvBasis)
        {
            var plan = CreatePlanAndChangeFmvDefinition(fairMarketValueCategory, planFmvDefinition, priceDay, exchangeClosedRule, fmvBasis);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, null, Friday.AddDays(-1));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            var grant = NewOptionExercisePage.GetGrant(award.AwardNumber);
            grant.Select();
            NewOptionExercisePage.EnterExerciseDate(Monday);
            NewOptionExercisePage.EnterSharesToExercise(grant.SharesExercisableAsDecimal);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(SoePayments.Other);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.WithholdToCover);
            var tr = NewOptionExercisePage.SaveExercise();
            // TODO ask if this is correct
            Assume.That(tr.SarAppreciationFMVAsDecimal, Is.EqualTo(GetExpectedPriceForMondayTransaction(priceDay, exchangeClosedRule, fmvBasis)),
                "Bug 26954 : UX - FMV for SAR exercises doesn't takes Plan settings into calculation (normal)");
        }

        [Priority(2)]
        [TestCase(19754, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19755, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19756, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19757, AwardType.ISO, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19754, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19755, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19756, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19757, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19758, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19759, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19760, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19761, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19762, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19763, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        //[TestCase(19764, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)] // dup 19762
        [TestCase(19765, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19766, AwardType.SSAR, FairMarketValueCategory.Options, PlanFmvDefinition.TaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        public void PlanSettingsFmvTaxableCompensation(int TC, AwardType awardType, FairMarketValueCategory fairMarketValueCategory, PlanFmvDefinition planFmvDefinition, PriceDay priceDay, ExchangeClosedRule exchangeClosedRule, FMVBasis fmvBasis)
        {
            var plan = CreatePlanAndChangeFmvDefinition(fairMarketValueCategory, planFmvDefinition, priceDay, exchangeClosedRule, fmvBasis);

            var award = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, null, Friday.AddDays(-1));
            award.GrantPrice = 5;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            var grant = NewOptionExercisePage.GetGrant(award.AwardNumber);
            grant.Select();
            NewOptionExercisePage.EnterExerciseDate(Monday);
            NewOptionExercisePage.EnterSharesToExercise(grant.SharesExercisableAsDecimal);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            if (awardType == AwardType.SSAR)
            {
                NewOptionExercisePage.SelectGrantPricePaymentMethod(SoePayments.Other);
                NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.WithholdToCover);
            }
            else
            {
                NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
                NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            }
            var tr = NewOptionExercisePage.SaveExercise();

            if (awardType == AwardType.SSAR)
            {
                Assume.That(tr.FmvOnExerciseDateAsDecimal, Is.EqualTo(GetExpectedPriceForMondayTransaction(priceDay, exchangeClosedRule, fmvBasis)),
                    "Bug 26954 : UX - FMV for SAR exercises doesn't takes Plan settings into calculation (normal)");
            }
            else
            {
                Assert.That(tr.FmvOnExerciseDateAsDecimal, Is.EqualTo(GetExpectedPriceForMondayTransaction(priceDay, exchangeClosedRule, fmvBasis)));
            }

            // TODO ask exercise settings
            // TODO ask what is "Taxable Compensation FMV FMV 25"
            // TODO ask - use ISO instead of SSAR? blocked by bug 26954
            //-- this is bug 19754
            //Assume.That(false, "Unclear Test Case step: 6. Taxable Compensation FMV FMV 25");
        }

        [Priority(2)]
        [TestCase(19780, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19781, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19782, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19783, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19784, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19785, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19786, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19787, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19788, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19789, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        //[TestCase(19790, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)] // dup 19788
        [TestCase(19791, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19792, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.TaxPaymentShares, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        public void PlanSettingsFmvTaxPaymentShares(int TC, AwardType awardType, FairMarketValueCategory fairMarketValueCategory, PlanFmvDefinition planFmvDefinition, PriceDay priceDay, ExchangeClosedRule exchangeClosedRule, FMVBasis fmvBasis)
        {
            var plan = CreatePlanAndChangeFmvDefinition(fairMarketValueCategory, planFmvDefinition, priceDay, exchangeClosedRule, fmvBasis);

            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, awardDate: Monday.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            ProcessRsEventsPage.Reload();
            var list = ProcessRsEventsPage.Process(award.AwardNumber, RsEventTypes.VestWithRelease);
            var transaction = list.OpenTransaction(award.AwardNumber);
            Assert.That(transaction.SharesWithheldFmvOverrideAsDecimal, Is.EqualTo(GetExpectedPriceForMondayTransaction(priceDay, exchangeClosedRule, fmvBasis)));
        }

        [Priority(2)]
        [TestCase(19793, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19794, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19795, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19796, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19797, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19798, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19799, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19800, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19801, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19802, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        //[TestCase(19803, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)] // dup 19801
        [TestCase(19804, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19805, AwardType.CRSU, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CRSUGrossCashValue, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        public void PlanSettingsFmvCRSUGrossCashValue(int TC, AwardType awardType, FairMarketValueCategory fairMarketValueCategory, PlanFmvDefinition planFmvDefinition, PriceDay priceDay, ExchangeClosedRule exchangeClosedRule, FMVBasis fmvBasis)
        {
            var plan = CreatePlanAndChangeFmvDefinition(fairMarketValueCategory, planFmvDefinition, priceDay, exchangeClosedRule, fmvBasis);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, null, Monday.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessRsEventsPage.Load();
            var list = ProcessRsEventsPage.Process(award.AwardNumber, RsEventTypes.CrsuPayoutWithRelease);
            var transaction = list.OpenTransaction(award.AwardNumber);
            Assert.That(transaction.FmvOnEventDateAsDecimal, Is.EqualTo(GetExpectedPriceForMondayTransaction(priceDay, exchangeClosedRule, fmvBasis)));
        }

        [Priority(2)]
        [TestCase(19806, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19807, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19808, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19809, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19810, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19811, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19812, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19813, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19814, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19815, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        //[TestCase(19816, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)] // dup 19814
        [TestCase(19817, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19818, AwardType.RSA, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.RsTaxableCompensation, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        public void PlanSettingsFmvRsTaxableCompensation(int TC, AwardType awardType, FairMarketValueCategory fairMarketValueCategory, PlanFmvDefinition planFmvDefinition, PriceDay priceDay, ExchangeClosedRule exchangeClosedRule, FMVBasis fmvBasis)
        {
            var plan = CreatePlanAndChangeFmvDefinition(fairMarketValueCategory, planFmvDefinition, priceDay, exchangeClosedRule, fmvBasis);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, null, Monday.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessRsEventsPage.Load();
            var list = ProcessRsEventsPage.Process(award.AwardNumber, RsEventTypes.VestWithRelease);
            var transaction = list.OpenTransaction(award.AwardNumber);
            Assert.That(transaction.FmvOnEventDateAsDecimal, Is.EqualTo(GetExpectedPriceForMondayTransaction(priceDay, exchangeClosedRule, fmvBasis)));
        }

        [Priority(2)]
        [TestCase(19819, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19820, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Close)]
        [TestCase(19821, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19822, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Close)]
        [TestCase(19823, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19824, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19825, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Average)]
        [TestCase(19826, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Average)]
        [TestCase(19827, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        [TestCase(19828, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.TransactionDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        //[TestCase(19829, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)] // dup 19827
        [TestCase(19830, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.PriorDay, ExchangeClosedRule.NextBusinessDayAfter, FMVBasis.Special)]
        [TestCase(19831, AwardType.CPSUM, FairMarketValueCategory.RestrictedStock, PlanFmvDefinition.CPSUGrossCashValue, PriceDay.TransactionDay, ExchangeClosedRule.FirstBusinessDayPrior, FMVBasis.Special)]
        public void PlanSettingsFmvCPSUGrossCashValue(int TC, AwardType awardType, FairMarketValueCategory fairMarketValueCategory, PlanFmvDefinition planFmvDefinition, PriceDay priceDay, ExchangeClosedRule exchangeClosedRule, FMVBasis fmvBasis)
        {
            var plan = CreatePlanAndChangeFmvDefinition(fairMarketValueCategory, planFmvDefinition, priceDay, exchangeClosedRule, fmvBasis);

            var cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = TestTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, cycle.Id, Monday.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessPerformanceEvents.Load();
            var list = ProcessPerformanceEvents.CpsuPayoutWithReleaseMultiplier(award.AwardNumber, 100);
            var transaction = list.OpenTransaction(award.AwardNumber);
            Assert.That(transaction.FmvOnEventDateAsDecimal, Is.EqualTo(GetExpectedPriceForMondayTransaction(priceDay, exchangeClosedRule, fmvBasis)));
        }

        private StockIncentivePlan CreatePlanAndChangeFmvDefinition(FairMarketValueCategory fairMarketValueCategory, PlanFmvDefinition planFmvDefinition, PriceDay priceDay, ExchangeClosedRule exchangeClosedRule, FMVBasis fmvBasis)
        {
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            plan.AddAllTaxPaymentMethods();
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);
            var planDetailsFmv = new PlanDetailsFmv(Driver, plan.Id, SecuredPage);

            planDetailsFmv.Load();
            var definition = planDetailsFmv.Items.Single(x => x.FairMarketValueCategory == fairMarketValueCategory && x.Label == planFmvDefinition.GetDescription());
            definition.Select(fmvBasis, priceDay, exchangeClosedRule);
            planDetailsFmv.Actions.Save();

            return plan;
        }

        private decimal GetExpectedPriceForMondayTransaction(PriceDay priceDay, ExchangeClosedRule exchangeClosedRule, FMVBasis fmvBasis)
        {
            var priceDate = priceDay == PriceDay.PriorDay && exchangeClosedRule == ExchangeClosedRule.FirstBusinessDayPrior ? Friday : Monday;
            var marketPrice = marketPrices.Single(mp => mp.PriceDate == priceDate);

            switch (fmvBasis)
            {
                case FMVBasis.Average: return marketPrice.AveragePrice;
                case FMVBasis.Close: return marketPrice.ClosePrice;
                case FMVBasis.Special: return marketPrice.SpecialPrice;
                default: throw new ArgumentException();
            }
        }

        public enum PlanFmvDefinition
        {
            [Description("Grant Price")]
            GrantPrice,

            [Description("Payment Shares for Withhold to Cover and Stock Swap")]
            PaymentSharesWhtcStockSwap,

            [Description("SAR Appreciation")]
            SarAppreciation,

            [Description("Taxable Compensation")]
            TaxableCompensation,


            [Description("Grant Date FMV")]
            GrantDateFMV,

            [Description("Tax Payment Shares")]
            TaxPaymentShares,

            [Description("Taxable Compensation")]
            RsTaxableCompensation,

            [Description("CRSU Gross Cash Value")]
            CRSUGrossCashValue,

            [Description("CPSU Gross Cash Value")]
            CPSUGrossCashValue,
        }
    }
}