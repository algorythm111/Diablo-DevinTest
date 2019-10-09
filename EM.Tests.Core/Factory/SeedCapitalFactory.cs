using System;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Services;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.Entities.Repositories.Infrastructure;
using EM.Utilities.Extensions;

namespace EM.Tests.Core.Factory
{
    public static class SeedCapitalFactory
    {
        public static SeedCapital CreateConvertibleDebt(int companyId, int conversionSecurityId, string name = null)
        {
            name = name ?? StaticRandom.GetString();

            return new SeedCapital
            {
                AccrualDays = AccrualDaysType.ThreeSixty,
                AdditionalConversionCost = 1.5m,
                BoardApprovalDate = DateTime.SpecifyKind(DateTime.Today.AddYears(-1), DateTimeKind.Unspecified),
                CompanyId = companyId,
                ConversionPrice = 3m,
                ConversionSecurityId = conversionSecurityId,
                DebtMaturityDate = DateTime.SpecifyKind(DateTime.Today.AddYears(2), DateTimeKind.Unspecified),
                DiscountPercentage = 5m,
                FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                InterestCalculationFrequency = InterestCalculationFrequencyType.Quarterly,
                InterestPaymentMethod = InterestPaymentMethodType.Accrued,
                InterestRate = 5.2m,
                MaxAuthorizedPrincipal = 10000000m,
                PreMoneyValuation = 1000000m,
                PostMoneyValuation = 2000000m,
                SeedCapitalStartingNumber = StaticRandom.GetInt(1, 1000000000),
                SecurityName = name,
                SecurityType = SecurityType.ConvertibleDebt,
                SecurityTypeId = (int)SecurityType.ConvertibleDebt,
                ValuationCap = 20000000m
            };
        }

        public static SeedCapital CreateSafeSecurity(int companyId, int conversionSecurityId, string name = null)
        {
            name = name ?? StaticRandom.GetString();

            return new SeedCapital
            {
                AdditionalConversionCost = 1.5m,
                BoardApprovalDate = DateTime.Today.AddYears(-1),
                CompanyId = companyId,
                ConversionPrice = 3m,
                ConversionSecurityId = conversionSecurityId,
                DiscountPercentage = 5m,
                FractionalSharePayoutMethod = FractionalPayoutMethodType.CashPayout,
                MaxAuthorizedPrincipal = 10000000m,
                PreMoneyValuation = 1000000m,
                PostMoneyValuation = 2000000m,
                SeedCapitalStartingNumber = StaticRandom.GetInt(1, 1000000000),
                SecurityName = name,
                SecurityType = SecurityType.Safe,
                SecurityTypeId = (int)SecurityType.Safe,
                ValuationCap = 20000000m
            };
        }

        public static SeedCapital CreateSeedCapitalSecurity(int companyId, SecurityType securityType, int conversionSecurityId, string name = null)
        {
            if (securityType == SecurityType.ConvertibleDebt)
                return CreateConvertibleDebt(companyId, conversionSecurityId, name);
            else if (securityType == SecurityType.Safe)
                return CreateSafeSecurity(companyId, conversionSecurityId, name);
            else
                throw new InvalidOperationException("Invalid security type");
        }

        public static SeedCapitalIssuance CreateSeedCapitalIssuance(SeedCapital seedCapital, int equityHolderId, string name = null)
        {
            name = name ?? StaticRandom.GetString();

            var issuance = new SeedCapitalIssuance
            {
                SeedCapitalId = seedCapital.Id,
                ConversionSecurityId = seedCapital.ConversionSecurityId,
                PrincipalIssued = seedCapital.MaxAuthorizedPrincipal,
                DateIssued = seedCapital.BoardApprovalDate,
                BoardApprovalDate = seedCapital.BoardApprovalDate,
                DiscountPercentage = seedCapital.DiscountPercentage,
                ValuationCap = seedCapital.ValuationCap,
                AdditionalConversionCost = seedCapital.AdditionalConversionCost,
                ConversionPrice = seedCapital.ConversionPrice,
                DebtMaturityDate = seedCapital.DebtMaturityDate,
                EquityHolderId = equityHolderId,
                GrantActionSetupCode = 0,
                SpecialInstructionsCode = 0,
                Status = SeedCapitalSecurityIssueStatus.Pending,
                SeedCapitalIdNumber = name
            };

            if (seedCapital.SecurityType == SecurityType.ConvertibleDebt)
            {
                issuance.IssuanceType = IssueType.ConvertibleDebtIssuance;
                issuance.InterestRate = seedCapital.InterestRate;
                issuance.InterestStartDate = seedCapital.BoardApprovalDate;
                issuance.InterestPaymentMethod = seedCapital.InterestPaymentMethod;
            }
            else
            {
                issuance.IssuanceType = IssueType.SafeIssuance;
            }

            return issuance;
        }

        public static SeedCapitalConversion CreateSeedCapitalConversion(SeedCapitalIssuance issuance, SeedCapital seedCapital)
        {
            if (issuance.SeedCapitalSecurity == null)
                issuance.SeedCapitalSecurity = seedCapital;

            var interestAccrued = seedCapital.SecurityType == SecurityType.ConvertibleDebt ? new SeedCapitalCalculatorService().CalculateInterestAccruedToDate(issuance, DateTime.Today) : 0;
            var price = issuance.ConversionPrice.Value * (1 - issuance.DiscountPercentage.Value / 100m);
            var conversionAmount = issuance.PrincipalIssued + Math.Max(0, interestAccrued - (issuance.AdditionalConversionCost ?? 0));
            var shares = (int)Math.Floor(conversionAmount / price);

            return new SeedCapitalConversion
            {
                AdditionalConversionCost = issuance.AdditionalConversionCost ?? 0,
                ApprovalDate = DateTime.Today,
                CalculatedConversionShares = shares,
                CompanyId = seedCapital.CompanyId,
                ConversionDate = DateTime.Today,
                ConversionInterest = interestAccrued,
                ConversionResidual = conversionAmount - shares * price,
                ConversionShares = shares,
                ConversionSecurityId = issuance.ConversionSecurityId,
                DebtIdNumber = issuance.SeedCapitalIdNumber,
                DiscountPercentage = issuance.DiscountPercentage.Value / 100,
                DiscountPurchasePrice = price,
                EquityHolderId = issuance.EquityHolderId,
                PricePerShare = issuance.ConversionPrice.Value,
                Principal = issuance.PrincipalIssued,
                SeedCapitalId = issuance.SeedCapitalId,
                SeedCapitalIssuanceId = issuance.Id,
                TotalConversionAmount = conversionAmount,
                TotalConversionInterest = interestAccrued,
                TotalConversionShares = shares
            };
        }

        public static NewSeedCapitalPayments CreateNewSeedCapitalPaymentsForInterestAccrued(int companyId, DateTime paymentDate, params int[] issuanceIds)
        {
            return new NewSeedCapitalPayments()
            {
                CompanyId = companyId,
                PaymentDate = paymentDate,
                PayCurrentInterestAccrued = true,
                IssuanceIds = issuanceIds
            };
        }

        public static NewSeedCapitalPayments CreateNewSeedCapitalPaymentsForPercentage(int companyId, DateTime paymentDate, decimal percentage, params int[] issuanceIds)
        {
            return new NewSeedCapitalPayments()
            {
                CompanyId = companyId,
                PaymentDate = paymentDate,
                PayPartialInterestAccrued = true,
                PartialInterestPercentageAmount = percentage,
                IssuanceIds = issuanceIds
            };
        }

        public static NewSeedCapitalPayments CreateNewSeedCapitalPaymentsForFixedAmount(int companyId, DateTime paymentDate, decimal amount, params int[] issuanceIds)
        {
            return new NewSeedCapitalPayments()
            {
                CompanyId = companyId,
                PaymentDate = paymentDate,
                PayPartialInterestAccrued = true,
                PartialInterestFixedAmount = amount,
                IssuanceIds = issuanceIds
            };
        }
    }
}
