using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions;
using EM.Entities.Repositories.Infrastructure;
using System;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class SeedCapitalSecurityTransactionExtensions
    {
        [Transaction]
        public static void CalculateInterestAccruedAndConversionAmount(this SeedCapitalSecurityTransaction issue,
            SeedCapital seedCap, SeedCapitalConversion seedCapConversion)
        {
            // safe will be debt issued, convertible debt will add interest
            issue.ConversionAmountToDate = issue.DebtIssued;

            if (seedCap.SecurityType != SecurityType.Safe)
            {
                decimal intRate = 0;
                if (issue.InterestRate != null)
                {
                    intRate = Convert.ToDecimal(issue.InterestRate) / 100;
                }

                // calculate TO DATE & TO MATURITY DATE
                if (seedCap.InterestCompounding)
                {
                    issue.InterestAccruedToDate = ConversionCalculator.CalculateCompoundingInterestAccruedToDate(
                        issue.DebtIssued, issue.InterestStartDate ?? DateTime.Now, seedCapConversion?.ConversionDate ?? DateTime.Now, intRate,
                        seedCap.AccrualDays, seedCap.InterestCalculationFrequency);

                    issue.InterestAccruedToMaturityDate = ConversionCalculator.CalculateCompoundingInterestAccruedToDate(
                        issue.DebtIssued, issue.InterestStartDate ?? DateTime.Now, issue.DebtMaturityDate ?? seedCap.DebtMaturityDate ?? DateTime.Now, intRate,
                        seedCap.AccrualDays, seedCap.InterestCalculationFrequency);
                }
                else
                {
                    issue.InterestAccruedToDate = ConversionCalculator.CalculateSimpleInterestAccruedToDate(issue.DebtIssued,
                        issue.InterestStartDate ?? DateTime.Now, seedCapConversion?.ConversionDate ?? DateTime.Now, intRate,
                        seedCap.AccrualDays, seedCap.InterestCalculationFrequency);

                    issue.InterestAccruedToMaturityDate = ConversionCalculator.CalculateSimpleInterestAccruedToDate(issue.DebtIssued,
                        issue.InterestStartDate ?? DateTime.Now, issue.DebtMaturityDate ?? seedCap.DebtMaturityDate ?? DateTime.Now, intRate,
                        seedCap.AccrualDays, seedCap.InterestCalculationFrequency);
                }

                if (seedCapConversion != null)
                {
                    issue.ConversionAmountToDate = 0;
                }
                else if (issue.InterestPaymentMethod.Equals("Accrued", StringComparison.OrdinalIgnoreCase))
                {
                    issue.ConversionAmountToDate += issue.InterestAccruedToDate;
                }

                issue.ConversionAmountToMaturityDate = issue.DebtIssued + issue.InterestAccruedToMaturityDate;
            }
        }

        [Transaction]
        public static void CalculateIssuanceConversionShares(this SeedCapitalSecurityTransaction issue,
            decimal conversionPrice, decimal discountPercentage)
        {
            // calculate discounted price to convert shares at
            decimal price = ConversionCalculator.CalculateDiscountedPricePerShare(conversionPrice, discountPercentage);

            // calculate TO DATE shares
            issue.EstimatedConversionSharesToDate =
                ConversionCalculator.CalculateConversionShares(price, issue.ConversionAmountToDate ?? 0, issue.AdditionalConversionCost ?? 0);

            // calculate TO MATURITY DATE shares
            issue.EstimatedConversionSharesToMaturityDate =
                ConversionCalculator.CalculateConversionShares(price, issue.ConversionAmountToMaturityDate ?? 0, issue.AdditionalConversionCost ?? 0);
        }
    }
}