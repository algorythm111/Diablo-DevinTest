using System;
using System.Collections.Generic;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.TestBase;

namespace EM.Tests.UI.Factory
{
    public static class TaxItemFactory
    {
        public static TaxItem CreateTaxItem()
        {
            return CreateTaxItem(TestData.Country.UnitedStates, TestData.State.Alabama);
        }

        public static TaxItem CreateTaxItem(string country, string state, string name = null)
        {
            name = name ?? "TaxItem" + StaticRandom.GetString();

            var taxItem = new TaxItem
            {
                Name = name,
                Code = "XX",
                DefaultTaxItem = false,
                IsFICAMedicare = false,
                Country = country,
                StateOrProvince = state,
                ApplyTo = TaxAddressApplication.Residence,
                RoundingRule = RoundingRule.Down,
                Precision = 0,
                TaxItemRates = new List<TaxItemRate>()
            };

            return taxItem;
        }

        public static TaxItemRate CreateTaxItemRate(DateTime date, decimal rate, decimal? annualSalaryLimit)
        {
            return new TaxItemRate()
            {
                EffectiveDate = date,
                Rate = rate,
                RateOrAmountCode = TaxItemType.Rate,
                AnnualSalaryLimit = annualSalaryLimit,
            };
        }

        public static TaxItem AddRate(this TaxItem taxItem, DateTime date, decimal rate, decimal? annualSalaryLimit = null)
        {
            var taxItemRate = CreateTaxItemRate(date, rate, annualSalaryLimit);
            taxItem.TaxItemRates.Add(taxItemRate);
            return taxItem;
        }

        public static TaxItem AddAmount(this TaxItem taxItem, DateTime date, decimal amount, decimal? annualSalaryLimit = null)
        {
            var taxItemRate = new TaxItemRate()
            {
                EffectiveDate = date,
                Rate = amount,
                RateOrAmountCode = TaxItemType.Amount,
                AnnualSalaryLimit = annualSalaryLimit,
            };
            taxItem.TaxItemRates.Add(taxItemRate);
            return taxItem;
        }
    }
}
