using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using System;
using System.Collections.Generic;

namespace EM.Tests.Core.Factory
{
    public static class TransactionFactory
    {
        public static ExerciseSubmission CreateExerciseSubmission(IStockOption stockOption)
        {
            return new ExerciseSubmission()
            {
                AwardId = stockOption.Id,
                ExerciseDate = stockOption.VestingStopDate,
                SharesToExercise = stockOption.ExercisableShares,
                ExerciseStatus = ExerciseStatus.Transacted, // Transacted (default for SOA) - saves the exercise and includes it in reports and share balances
                AwardPaymentMethod = AwardPaymentMethod.CashCheck,
                TaxPaymentMethod = TaxPaymentMethod.CashCheck,
                FMVforExerciseDate = 50m,
            };
        }

        public static ProcessPerfAwardFilters GetProcessPerfAwardFilters(IAward award, PerformanceEventType PerformanceEventType, decimal? PerformanceFactor = null)
        {
            return new ProcessPerfAwardFilters()
            {
                PerformanceFactor = PerformanceFactor,
                PerformanceModel = PerformanceAwardType.Banking,
                PerformanceEventType = PerformanceEventType,
                VestBeginDate = DateTime.Today.AddYears(-50),
                VestEndDate = DateTime.Today.AddYears(50),
                GrantTypes = new List<AwardType>() { award.AwardType },
                PerfGrantNumber = award.AwardNumber,
            };
        }

        public static SecurityTransaction CreateSecurityTransaction(EquityHolder equityHolder, Security security)
        {
            return new SecurityTransaction()
            {
                RegisteredOwner = equityHolder,
                EquityholderId = equityHolder.Id,
                Security = security,
                CertificateNumber = StaticRandom.GetInt(1, int.MaxValue),
                IssueDate = DateTime.Today,
                IssueType = IssueType.StockSale,
                IssueStatus = IssueStatus.Active,
                SharePrice = 10,
                SharesIssued = 100,
            };
        }

        public static Warrant CreateWarrant(EquityHolder equityHolder, int underlyingSecurityId, int warrantNumber)
        {
            var warrant = new Warrant()
            {
                EquityHolder = equityHolder,
                UnderlyingSecurityId = underlyingSecurityId,
                WarrantNumber = warrantNumber,
                SharePrice = 1,
                NumberOfShares = 1,
                IssueDate = DateTime.Today,
                ExpirationDate = DateTime.Today.AddDays(1),
                WarrantStatus = WarrantStatus.Active,
            };
            return warrant;
        }

        public static Repurchase CreateRepurchase(SecurityTransaction securityTransaction, DateTime? repurchaseDate = null)
        {
            return new Repurchase()
            {
                OriginalSecurityTransactionId = securityTransaction.Id,
                RepurchaseDate = repurchaseDate ?? DateTime.Today,
                RepurchasePrice = securityTransaction.SharePrice,
                SharesToRepurchase = securityTransaction.SharesIssued,
            };
        }

        public static Repurchase CreateRepurchase(int id, DateTime date, decimal shares, decimal price)
        {
            return new Repurchase
            {
                OriginalSecurityTransactionId = id,
                RepurchaseDate = date,
                SharesToRepurchase = shares,
                RepurchasePrice = price
            };
        }

        public static SecurityTransfer CreateSecurityTransfer(int securityTransactionId, DateTime date, int sharesToTransfer, int equityholderId)
        {
            return new SecurityTransfer
            {
                OriginalSecurityTransactionId = securityTransactionId,
                TransferDate = date,
                SharesTransferred = sharesToTransfer,
                TargetEquityholderId = equityholderId
            };
        }
    }
}
