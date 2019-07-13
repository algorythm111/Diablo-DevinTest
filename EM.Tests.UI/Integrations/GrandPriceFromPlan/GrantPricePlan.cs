using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Utilities.Extensions;
using System;
using System.Linq;

namespace EM.Tests.UI.Integrations
{
    public static class GrantPricePlan
    {
        public static int BasisExpectation(FMVBasis value)
        {
            switch (value)
            {
                case FMVBasis.Average:
                    return 20;
                case FMVBasis.Close:
                    return 25;
                case FMVBasis.Special:
                    return 50;
            }
            throw new NotSupportedException("Value should be already returned");
        }

        public static void ChangeDefinitionsForPlan(StockIncentivePlan plan, PlanDetailsFmv.Record.RecordsRows value, FairMarketValueCategory cat, FMVBasis basis, PriceDay priceDay, ExchangeClosedRule ex, bool first = true)
        {
            FairMarketValueDefinition remFmv;
            if (first)
                remFmv = plan.FairMarketValueDefinitions.Where(x => x.FairMarketValueType.ValueType == value.GetDescription()).First();
            else
                remFmv = plan.FairMarketValueDefinitions.Where(x => x.FairMarketValueType.ValueType == value.GetDescription()).Last();
            plan.FairMarketValueDefinitions.Remove(remFmv);
            var fmv = new FairMarketValueDefinition();
            fmv.Basis = basis;
            fmv.PriceDay = priceDay;
            fmv.ExchangeClosedRule = ex;
            fmv.FairMarketValueType.FairMarketValueCategory = cat;
            fmv.FairMarketValueType.ValueType = value.GetDescription();
            plan.FairMarketValueDefinitions.Add(fmv);
        }



        public static void AddPaymentMethodsToPlan(StockIncentivePlan planInWork)
        {
            var election1 = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = AwardType.ISO
            };
            election1.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.PayrollWithholding);
            election1.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.WithholdToCover);
            election1.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.StockSwap);
            election1.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.PayrollWithholding);
            election1.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.WithholdToCover);
            election1.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.StockSwap);
            election1.AllowedShareElectionMethods.Add(ShareElectionMethod.SellAll);
            election1.AllowedShareElectionMethods.Add(ShareElectionMethod.SellRemaining);
            planInWork.ExercisePaymentShareElections.Add(election1);

            var election2 = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = AwardType.SSAR
            };
            election2.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.PayrollWithholding);
            election2.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.WithholdToCover);
            planInWork.ExercisePaymentShareElections.Add(election2);
        }

        public static void SetAllIsoElections(StockIncentivePlan planInWork, AwardType type)
        {
            var elect = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = type
            };
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.CashCheck);
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.FromAccount);
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.PayrollWithholding);
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.Loan);
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.SellToCover);
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.WithholdToCover);
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.StockSwap);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.FromAccount);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.PayrollWithholding);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.Loan);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.SellToCover);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.WithholdToCover);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.StockSwap);
            elect.AllowedShareElectionMethods.Add(ShareElectionMethod.SellRemaining);
            planInWork.ExercisePaymentShareElections.Add(elect);
        }

        public static void WithholdToCover(StockIncentivePlan planInWork, AwardType type)
        {
            var elect = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = type
            };
            if (type != AwardType.SSAR)
                elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.WithholdToCover);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.WithholdToCover);
            elect.AllowedShareElectionMethods.Add(ShareElectionMethod.SellRemaining);
            planInWork.ExercisePaymentShareElections.Add(elect);
        }

        public static void SetAllOnlyIso(StockIncentivePlan planInWork, AwardType type)
        {
            var elect = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = type
            };
            elect.AllowedShareElectionMethods.Add(ShareElectionMethod.SellAll);
            planInWork.ExercisePaymentShareElections.Add(elect);
        }

        public static void SetAllSsarElections(StockIncentivePlan planInWork)
        {
            var elect = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = AwardType.SSAR
            };
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.FromAccount);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.PayrollWithholding);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.Loan);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.SellToCover);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.WithholdToCover);
            elect.AllowedShareElectionMethods.Add(ShareElectionMethod.SellRemaining);
            planInWork.ExercisePaymentShareElections.Add(elect);
        }

        public static void SetAllCsarElections(StockIncentivePlan planInWork)
        {
            var elect = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = AwardType.CSAR
            };
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.CashCheck);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.FromAccount);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.PayrollWithholding);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.Loan);
            planInWork.ExercisePaymentShareElections.Add(elect);
        }
    }
}
