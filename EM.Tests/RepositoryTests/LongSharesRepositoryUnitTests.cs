using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Orders;
using EM.BusinessLogic.PartnerIntegration;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.LongShares;
using EM.DTO.Orders;
using EM.Entities;
using EM.Entities.Brokers;
using EM.Entities.ESPP;
using EM.Entities.Exercises;
using EM.Entities.Helpers;
using EM.Entities.LongShares;
using EM.Entities.Repositories;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using EM.Entities.Awards;
using EM.Entities.Equityholders;
using EM.Entities.Securities;
using LinqKit;
using Xunit;

using LotWithMeta = EM.Entities.Repositories.LongSharesRepository.LotWithMeta;
using Microsoft.Extensions.Logging;
using System.Data.Entity.Core.Metadata.Edm;
using System.Threading;
using System.Threading.Tasks;

#pragma warning disable CS0219  // Variable is assigned but its value is never used
#pragma warning disable IDE0059 // Unnecessary assignment of a value

namespace EM.Tests.RepositoryTests
{
    public class LongSharesRepositoryUnitTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void SameDaySaleLotsAreNotIncludedInGetLongShareLotsRawResults()
        {
            // Arrange
            const int companyId = 12345;
            const int equityHolderId = 1234;
            const int expectedFilteredResults = 2;

            var longSharesRepository = CreateLongSharesRepoMock();

            IList<string> lotStatusFilter = Enumerable.Empty<string>().ToList();
            Expression<Func<LotWithMeta, bool>> filterPredicate = null;
            IQueryable<LotWithMeta> filteredLots = null;
            IQueryable<LotWithMeta> unFilteredLots = GetLotDataForQueryFilterTesting(companyId, equityHolderId);

            // Act
            filterPredicate = longSharesRepository.GetLotDataWithMetaQueryFilterPredicate(companyId,
                equityHolderId, lotStatusFilter);
            filteredLots = unFilteredLots.Where(filterPredicate);

            // Assert
            Assert.NotNull(filteredLots);
            Assert.NotEqual(unFilteredLots.Count(), filteredLots.Count());
            Assert.Equal(expectedFilteredResults, filteredLots.Count());
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(1, 40, null, SaleOrderType.DAY, true, true)]
        [InlineData(1, 30, 1.5, SaleOrderType.DAY, true, true)]
        [InlineData(2, 60, null, SaleOrderType.MKT, true, true)]
        [InlineData(3, 1, null, SaleOrderType.MKT, false, false)]
        [InlineData(4, 5, null, SaleOrderType.MKT, false, false)]
        public void CanCreateStandardLongShareSaleLotRecord(int lotId, int numberOfSharesToSell,
           double? limitPriceAsDouble, SaleOrderType orderType, bool expectSuccess, bool expectCheckBalanceToBeCalled)
        {
            // Arrange
            const string accountNumber = "this_is_a_test";
            const decimal advisorId = 86420;
            const int companyId = 12345;
            const int brokerId = 67890;
            const int equityHolderId = 1234;
            const decimal orderId = 98765;
            const int userId = 12345;
            const string webserviceHost = "tcp://gopher.company.org:70";

            ILotSaleSubmittedResult result = null;

            var createOrderErrors = expectSuccess
                ? Enumerable.Empty<string>()
                : new[] { "this_is_a_create_order_error" };
            var limitPrice = limitPriceAsDouble.HasValue ? Convert.ToDecimal(limitPriceAsDouble.Value) : (decimal?)null;
            var orderActionType = new LongSharesEnumTranslator().TranslateSaleOrderTypeToOrderAction(orderType);
            var rawLots = GetRawLotsForLongSharesSaleTransactionTesting(new[] { LotStatus.Active });
            var targetLot = rawLots.First(l => l.lotid == lotId);
            var suid = Guid.NewGuid().ToString();
            var saleRequest = new LotSaleRequestDto
            {
                limitPrice = limitPrice,
                lotShareSales = new[] {
                    new LotSaleRequest { lotId = lotId, numOfShares = numberOfSharesToSell }
                },
                orderType = orderType
            };

            var brokerRepository = Substitute.For<IBrokerRepository>();
            var oracleDbContext = Substitute.For<IOracleContext>();
            var orderRepository = Substitute.For<IOrderRepository>();
            var transactionRepository = Substitute.For<ITransactionRepository>();
            var longSharesRepository = CreateLongSharesRepoMock(oracleDbContext, orderRepository,
                null, brokerRepository, transactionRepository: transactionRepository);

            brokerRepository.GetBrokerId(companyId).Returns(brokerId);
            brokerRepository.GetAccountNumberAndAdvisorId(brokerId, equityHolderId)
                .Returns(new EquityHolderAccountAndAdvisorId
                {
                    AccountNumber = accountNumber,
                    AdvisorId = advisorId
                });

            longSharesRepository.LongSharesFeatureEnabledForParticipant(companyId).Returns(true);
            longSharesRepository.GetLongSharesRaw(companyId, Arg.Any<int>(), equityHolderId,
                Arg.Any<LotStatus[]>(), true)
                .Returns(rawLots);
            longSharesRepository.CheckAccountSharesBalance(companyId, accountNumber, Arg.Any<string>(), numberOfSharesToSell, 0)
               .Returns(true);

            oracleDbContext.WithMockData(context => context.EMS_COMPANY_BROKERS,
                Enumerable.Empty<EMS_COMPANY_BROKER>().ToList());

            orderRepository.CreateOrder(webserviceHost, Arg.Any<decimal>(), Convert.ToDecimal(numberOfSharesToSell),
                limitPrice, orderActionType, Arg.Any<DateTime>(), suid, brokerId, Arg.Any<decimal>(),
                advisorId, Arg.Any<string>(), accountNumber, Convert.ToDecimal(companyId),
                Convert.ToDecimal(equityHolderId), Convert.ToDecimal(userId), Arg.Any<double?>(), Arg.Any<string>())
                .Returns((orderId, createOrderErrors));

            transactionRepository.GetOrdersForStcOrSdsByExerciseDate(companyId, equityHolderId, Arg.Any<DateTime>()).Returns(new List<BusinessLogic.Transactions.Order>());
            // Act
            result = longSharesRepository.SubmitLotSale(saleRequest, suid, companyId, equityHolderId,
                userId, webserviceHost, false);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectSuccess, result.Successful);
            if (expectSuccess)
            {
                orderRepository.Received()
                    .CreateOrder(webserviceHost, Arg.Any<decimal>(), Convert.ToDecimal(numberOfSharesToSell),
                        limitPrice, orderActionType, Arg.Any<DateTime>(), suid, brokerId, Arg.Any<decimal>(),
                        advisorId, Arg.Any<string>(), accountNumber, Convert.ToDecimal(companyId),
                        Convert.ToDecimal(equityHolderId), Convert.ToDecimal(userId), Arg.Any<double?>(), Arg.Any<string>());
            }
            else
            {
                orderRepository.DidNotReceive()
                    .CreateOrder(webserviceHost, Arg.Any<decimal>(), Convert.ToDecimal(numberOfSharesToSell),
                        limitPrice, orderActionType, Arg.Any<DateTime>(), suid, brokerId, Arg.Any<decimal>(),
                        advisorId, Arg.Any<string>(), accountNumber, Convert.ToDecimal(companyId),
                        Convert.ToDecimal(equityHolderId), Convert.ToDecimal(userId), Arg.Any<double?>(), Arg.Any<string>());
            }
            if (expectCheckBalanceToBeCalled)
            {
                longSharesRepository.Received().CheckAccountSharesBalance(companyId, accountNumber,
                    Arg.Any<string>(), numberOfSharesToSell, 0);
            }
            else
            {
                longSharesRepository.DidNotReceive().CheckAccountSharesBalance(companyId, accountNumber,
                    Arg.Any<string>(), numberOfSharesToSell, 0);
            }
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(1, 40, 12.56, true)]
        [InlineData(2, 50, 123.45, true)]
        [InlineData(3, 10, 0.23, false)]
        [InlineData(4, 1, 99.99, false)]
        [InlineData(1, 110, 12.56, false)]
        public void CanCreateHistoricalLongShareSaleLotRecord(int lotId, int numberOfSharesToSell,
            decimal salePriceOverride, bool expectSuccess)
        {
            // Arrange
            const string accountNumber = "this_is_a_test";
            const int companyId = 12345;
            const int brokerId = 67890;
            const int equityHolderId = 1234;
            const int userId = 12345;
            DateTime saleDateOverride = new DateTime(2020, 1, 1);

            var rawLots = GetRawLotsForLongSharesSaleTransactionTesting(new[] { LotStatus.Active });
            var targetLot = rawLots.First(l => l.lotid == lotId);

            ILotSaleSubmittedResult result = null;

            var brokerRepository = Substitute.For<IBrokerRepository>();
            var oracleDbContext = Substitute.For<IOracleContext>();
            var orderRepository = Substitute.For<IOrderRepository>();
            var uut = CreateLongSharesRepoPartialMock(oracleDbContext, orderRepository,
                null, brokerRepository);

            brokerRepository.GetBrokerId(companyId).Returns(brokerId);
            brokerRepository.GetAccountNumberAndAdvisorId(brokerId, equityHolderId)
                .Returns(new EquityHolderAccountAndAdvisorId
                {
                    AccountNumber = accountNumber
                });

            uut.WhenForAnyArgs(u => u.LongSharesFeatureEnabledForParticipant(Arg.Any<decimal>())).DoNotCallBase();
            uut.LongSharesFeatureEnabledForParticipant(companyId).Returns(true);
            uut.WhenForAnyArgs(u =>
                u.GetLongSharesRaw(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int?>(), Arg.Any<LotStatus[]>(), Arg.Any<bool>(), Arg.Any<DateTime?>()))
                .DoNotCallBase();
            uut.GetLongSharesRaw(companyId, Arg.Any<int>(), equityHolderId,
                Arg.Any<LotStatus[]>(), true, saleDateOverride)
                .Returns(rawLots);
            uut.WhenForAnyArgs(u => u.HandleCompletedAndSoldLsTransactions(Arg.Any<IEnumerable<decimal>>())).DoNotCallBase();

            uut.WhenForAnyArgs(u => u.GetCurrentMarketPriceTdaQuote(default, default, default)).DoNotCallBase();
            uut.GetCurrentMarketPriceTdaQuote(companyId, equityHolderId, brokerId).Returns((123, "TestTicker"));

            uut.WhenForAnyArgs(u => u.GetLotsDisqualifyingBeforeDatesLookup(default)).DoNotCallBase();
            uut.GetLotsDisqualifyingBeforeDatesLookup(lotId).Returns(new Dictionary<decimal, DateTime>()
            {
                { lotId, DateTime.Now }
            });

            uut.WhenForAnyArgs(u => u.CreateLongShareTransaction(default, default)).DoNotCallBase();

            oracleDbContext.WithMockData(context => context.EMS_COMPANY_BROKERS,
                Enumerable.Empty<EMS_COMPANY_BROKER>().ToList());

            var saleRequest = new LotSaleRequestDto
            {
                equityHolderId = equityHolderId,
                lotShareSales = new[]
                {
                    new LotSaleRequest { lotId = lotId, numOfShares = numberOfSharesToSell }
                },
                orderType = SaleOrderType.NA,
                saleDateOverride = saleDateOverride,
                salePriceOverride = salePriceOverride
            };

            // Act
            result = uut.SubmitLotSale(saleRequest, null, companyId,
                saleRequest.equityHolderId.Value, userId, null, true);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectSuccess, result.Successful);
            uut.Received().LongSharesFeatureEnabledForParticipant(companyId);
            uut.DidNotReceive().CheckAccountSharesBalance(Arg.Any<int>(), Arg.Any<string>(),
                Arg.Any<string>(), Arg.Any<decimal>(), Arg.Any<decimal>());
            orderRepository.DidNotReceive()
                .CreateOrder(Arg.Any<string>(), Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<decimal?>(),
                    Arg.Any<OrderActionType>(), Arg.Any<DateTime>(), Arg.Any<string>(), Arg.Any<decimal>(),
                    Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<string>(), Arg.Any<string>(),
                    Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<double?>(), Arg.Any<string>());

            if (expectSuccess)
            {
                Assert.Collection(result.LotsToReview, l => { Assert.Equal(lotId, l.lotid); });
                uut.Received(1).HandleCompletedAndSoldLsTransactions(Arg.Is<IEnumerable<decimal>>(i => i.Single() == 0));
                oracleDbContext.Received().SaveChanges();
            }
            else
            {
                oracleDbContext.DidNotReceive().SaveChanges();
            }
        }

        public static readonly object[][] SubmitLotSaleHistoricRecordDateValidation_TestData =
        {
            // sale date after issue date and before today
            new object[] { DateTime.Now.AddYears(-3), DateTime.Now.AddDays(-2), null },
            // sale date before lot date
            new object[] { DateTime.Now.AddYears(-1), DateTime.Now.AddYears(-2), "Sale date must be equal or greater than Lot Issue Date." },
            // sale date in the future
            new object[] { DateTime.Now.AddYears(-1), DateTime.Now.AddYears(1), "Sale date may not be greater than current date." },
        };

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [MemberData(nameof(SubmitLotSaleHistoricRecordDateValidation_TestData))]
        public void SubmitLotSaleHistoricRecordDateValidation(DateTime lotDate, DateTime saleDateOverride, string expectedError)
        {
            // Arrange
            const string accountNumber = "this_is_a_test";
            const int companyId = 12345;
            const int brokerId = 67890;
            const int equityHolderId = 1234;
            const int userId = 12345;
            const int lotId = 1;

            var targetLot = new LongSharesLot
            {
                availableshares = 100,
                lotdate = lotDate,
                lotid = lotId,
                numberofshares = 200,
                sharesPending = 0,
                sourceevent = "OptionExercise",
                status = "Active"
            };
            ILotSaleSubmittedResult result = null;

            var brokerRepository = Substitute.For<IBrokerRepository>();
            var oracleDbContext = Substitute.For<IOracleContext>();
            var orderRepository = Substitute.For<IOrderRepository>();
            var uut = CreateLongSharesRepoPartialMock(oracleDbContext, orderRepository,
                null, brokerRepository);

            brokerRepository.GetBrokerId(companyId).Returns(brokerId);
            brokerRepository.GetAccountNumberAndAdvisorId(brokerId, equityHolderId)
                .Returns(new EquityHolderAccountAndAdvisorId
                {
                    AccountNumber = accountNumber
                });

            uut.WhenForAnyArgs(u => u.LongSharesFeatureEnabledForParticipant(Arg.Any<decimal>())).DoNotCallBase();
            uut.LongSharesFeatureEnabledForParticipant(companyId).Returns(true);
            uut.WhenForAnyArgs(u =>
                u.GetLongSharesRaw(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int?>(), Arg.Any<LotStatus[]>(), Arg.Any<bool>(), Arg.Any<DateTime?>()))
                .DoNotCallBase();
            uut.GetLongSharesRaw(companyId, Arg.Any<int>(), equityHolderId,
                Arg.Any<LotStatus[]>(), true, saleDateOverride)
                .Returns(new List<LongSharesLot> { targetLot });
            uut.WhenForAnyArgs(u => u.HandleCompletedAndSoldLsTransactions(Arg.Any<IEnumerable<decimal>>())).DoNotCallBase();

            uut.WhenForAnyArgs(u => u.GetCurrentMarketPriceTdaQuote(default, default, default)).DoNotCallBase();
            uut.GetCurrentMarketPriceTdaQuote(companyId, equityHolderId, brokerId).Returns((123, "TestTicker"));

            uut.WhenForAnyArgs(u => u.GetLotsDisqualifyingBeforeDatesLookup(default)).DoNotCallBase();
            uut.GetLotsDisqualifyingBeforeDatesLookup(lotId).Returns(new Dictionary<decimal, DateTime>()
            {
                { lotId, DateTime.Now }
            });

            uut.WhenForAnyArgs(u => u.CreateLongShareTransaction(default, default)).DoNotCallBase();

            oracleDbContext.WithMockData(context => context.EMS_COMPANY_BROKERS,
                Enumerable.Empty<EMS_COMPANY_BROKER>().ToList());

            var saleRequest = new LotSaleRequestDto
            {
                equityHolderId = equityHolderId,
                lotShareSales = new[]
                {
                    new LotSaleRequest { lotId = lotId, numOfShares = 10 }
                },
                orderType = SaleOrderType.NA,
                saleDateOverride = saleDateOverride,
                salePriceOverride = 20
            };

            // Act
            result = uut.SubmitLotSale(saleRequest, null, companyId,
                saleRequest.equityHolderId.Value, userId, null, true);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(string.IsNullOrEmpty(expectedError), result.Successful);
            uut.Received().LongSharesFeatureEnabledForParticipant(companyId);
            uut.DidNotReceive().CheckAccountSharesBalance(Arg.Any<int>(), Arg.Any<string>(),
                Arg.Any<string>(), Arg.Any<decimal>(), Arg.Any<decimal>());
            orderRepository.DidNotReceive()
                .CreateOrder(Arg.Any<string>(), Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<decimal?>(),
                    Arg.Any<OrderActionType>(), Arg.Any<DateTime>(), Arg.Any<string>(), Arg.Any<decimal>(),
                    Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<string>(), Arg.Any<string>(),
                    Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<double?>(), Arg.Any<string>());

            if (string.IsNullOrEmpty(expectedError))
            {
                Assert.Collection(result.LotsToReview, l => { Assert.Equal(lotId, l.lotid); });
                uut.Received(1).HandleCompletedAndSoldLsTransactions(Arg.Is<IEnumerable<decimal>>(i => i.Single() == 0));
                oracleDbContext.Received().SaveChanges();
            }
            else
            {
                Assert.Single(result.Errors, expectedError);
                oracleDbContext.DidNotReceive().SaveChanges();
            }
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(300, 0, 0)]               // market closes in 5 minutes, use today's date as mkt expiration
        [InlineData(0, 259200, 3)]            // market opens in 3 days, use today + 3 days as mkt expiration
        public void SubmitLotSale_MarketHours(int untilClose, int untilOpen, int dayDifference)
        {
            // Arrange
            const string accountNumber = "this_is_a_test";
            const decimal advisorId = 86420;
            const int companyId = 12345;
            const int brokerId = 67890;
            const int equityHolderId = 1234;
            const decimal orderId = 98765;
            const int userId = 12345;
            const string webserviceHost = "tcp://gopher.company.org:70";

            ILotSaleSubmittedResult result = null;

            var orderActionType = new LongSharesEnumTranslator().TranslateSaleOrderTypeToOrderAction(SaleOrderType.MKT);
            var rawLots = GetRawLotsForLongSharesSaleTransactionTesting(new[] { LotStatus.Active });
            var targetLot = rawLots.First(l => l.lotid == 1);
            var suid = Guid.NewGuid().ToString();
            var saleRequest = new LotSaleRequestDto
            {
                limitPrice = null,
                lotShareSales = new[] {
                    new LotSaleRequest { lotId = 1, numOfShares = 10 }
                },
                orderType = SaleOrderType.MKT
            };

            var brokerRepository = Substitute.For<IBrokerRepository>();
            var oracleDbContext = Substitute.For<IOracleContext>();
            var orderRepository = Substitute.For<IOrderRepository>();
            var transactionRepository = Substitute.For<ITransactionRepository>();
            var longSharesRepository = CreateLongSharesRepoMock(oracleDbContext, orderRepository,
                null, brokerRepository, transactionRepository: transactionRepository);

            brokerRepository.GetBrokerId(companyId).Returns(brokerId);
            brokerRepository.GetAccountNumberAndAdvisorId(brokerId, equityHolderId)
                .Returns(new EquityHolderAccountAndAdvisorId
                {
                    AccountNumber = accountNumber,
                    AdvisorId = advisorId
                });

            longSharesRepository.LongSharesFeatureEnabledForParticipant(companyId).Returns(true);
            longSharesRepository.GetLongSharesRaw(companyId, Arg.Any<int>(), equityHolderId,
                Arg.Any<LotStatus[]>(), true)
                .Returns(rawLots);
            longSharesRepository.CheckAccountSharesBalance(companyId, accountNumber, Arg.Any<string>(), 10, 0)
               .Returns(true);

            oracleDbContext.WithMockData(context => context.EMS_COMPANY_BROKERS,
                Enumerable.Empty<EMS_COMPANY_BROKER>().ToList());

            longSharesRepository.GetExchangeOpenCloseRange()
                .Returns(new ExchangeOpenCloseRange() { UntilCloseSec = untilClose, UntilOpenSec = untilOpen });

            DateTime calculatedExpDate = new DateTime(2000, 1, 1);
            orderRepository.CreateOrder(webserviceHost, Arg.Any<decimal>(), 10m, null, orderActionType,
                Arg.Do<DateTime>(d => calculatedExpDate = d),
                suid, brokerId, Arg.Any<decimal>(), advisorId, Arg.Any<string>(), accountNumber, Convert.ToDecimal(companyId),
                Convert.ToDecimal(equityHolderId), Convert.ToDecimal(userId), Arg.Any<double?>(), Arg.Any<string>())
                .Returns((orderId, Enumerable.Empty<string>()));


            transactionRepository.GetOrdersForStcOrSdsByExerciseDate(companyId, equityHolderId, Arg.Any<DateTime>()).Returns(new List<BusinessLogic.Transactions.Order>());

            // Act
            result = longSharesRepository.SubmitLotSale(saleRequest, suid, companyId, equityHolderId,
                userId, webserviceHost, false);

            // Assert
            Assert.NotNull(result);
            orderRepository.Received(1).CreateOrder(webserviceHost, Arg.Any<decimal>(), 10m, null, orderActionType,
                Arg.Any<DateTime>(), suid, brokerId, Arg.Any<decimal>(), advisorId, Arg.Any<string>(), accountNumber,
                Convert.ToDecimal(companyId), Convert.ToDecimal(equityHolderId), Convert.ToDecimal(userId), Arg.Any<double?>(), Arg.Any<string>());
            Assert.Equal(dayDifference, Math.Truncate((calculatedExpDate - DateTime.Today).TotalDays));
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(10, 0, 0, 0, 0, 10)]
        [InlineData(10, 10, 0, 0, 0, 20)]
        [InlineData(10, 10, 0, 0, 10, 10)]
        [InlineData(10, 0, 10, 0, 0, 0)]
        [InlineData(10, 10, 10, 10, 0, 0)]
        [InlineData(20, 10, 10, 10, 10, 0)]
        public void CalculateSharesAvailableForSaleTestValidValues(decimal lotShares, decimal sharesTransferedInto, decimal sharesSold, decimal sharesPending, decimal sharesTransferedOut, decimal expected)
        {
            // Arrange
            // Act
            var uut = CreateLongSharesRepoMock();
            decimal actual = uut.CalculateSharesAvailableForSale(lotShares, sharesTransferedInto, sharesSold, sharesPending, sharesTransferedOut);
            // Assert
            Assert.Equal(expected, actual);
        }


        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(10, 0, 10)]
        [InlineData(10, 10, 20)]
        [InlineData(0, 10, 10)]
        public void CalculateSharesSoldOrTransferedValidValues(decimal sharesSold, decimal transferedOut, decimal expected)
        {
            // Arrange
            // Act
            var uut = CreateLongSharesRepoMock();
            decimal actual = uut.CalculateSharesSoldOrTransfered(sharesSold, transferedOut);
            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory(Skip = "Invalid data handling will be handled in the follow up stories")]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(10, 0, 20, 0, 0, 0)]
        [InlineData(0, -10, 0, 0, 0, 0)]
        [InlineData(10, 0, 10, -10, 0, 0)]
        [InlineData(10, 0, -10, 0, 0, 10)]
        public void CalculateSharesAvailableForSaleTestInvalidValues(decimal lotShares, decimal sharesTransferedInto, decimal sharesSold, decimal sharesPending, decimal sharesTransferedOut, decimal expected)
        {
            // Arrange
            // Act
            var uut = CreateLongSharesRepoMock();
            decimal actual = uut.CalculateSharesAvailableForSale(lotShares, sharesTransferedInto, sharesSold, sharesPending, sharesTransferedOut);
            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory(Skip = "Invalid data handling will be handled in the follow up stories")]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(-10, 0, 0)]
        [InlineData(0, -10, 0)]
        [InlineData(-10, -10, 0)]
        public void CalculateSharesSoldOrTransferedInvalidValues(decimal sharesSold, decimal transferedOut, decimal expected)
        {
            // Arrange
            // Act
            var uut = CreateLongSharesRepoMock();
            decimal actual = uut.CalculateSharesSoldOrTransfered(sharesSold, transferedOut);
            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData("ESPP", 10.0, "10", null, null, "OP10PP10")]
        [InlineData("OptionExercise", null, null, "oe", null, "oe")]
        [InlineData("RSRelease", null, null, null, "rs", "rs")]
        public void CalculateLotSourceIdValidInput(string source, double? pp, string op, string grantNum, string awardNum, string expected)
        {
            // Arrange
            // Act
            var uut = CreateLongSharesRepoMock();
            string actual = uut.GetLotSourceId(source, (decimal?)pp, op, grantNum, awardNum);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(null, 10.0, "10", "invalid", "invalid", null)]
        [InlineData("ESPP", null, "10", null, null, null)]
        [InlineData("ESPP", 10.0, null, null, null, null)]
        [InlineData("OptionExercise", null, null, null, null, null)]
        [InlineData("RSRelease", null, null, null, null, null)]
        public void CalculateLotSourceIdInvalidInput(string source, double? pp, string op, string grantNum, string awardNum, string expected)
        {
            // Arrange
            // Act
            var uut = CreateLongSharesRepoMock();
            string actual = uut.GetLotSourceId(source, (decimal?)pp, op, grantNum, awardNum);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(0, 1000, true, 10, 0, 0, 100)]          // Tier 1 per shares (10 shares * $10 = $100)
        [InlineData(0, 1000, false, 0, 500, 0, 500)]        // Tier 2 per sale ($500 * 1 = $500)
        [InlineData(0, 1000, true, 1000, 0, 0, 100)]        // Tier 3 per shares (1000 shares * $0.1 = $100)
        [InlineData(0, 100, true, 500, 0, 0, 100)]          // Max fees reached (500 shares * $1 = $500 but max is $100)
        [InlineData(100, 100000, true, 1, 0, 0, 100)]       // Min fees (1 share * 10 = $10 but min is $100)
        [InlineData(0, 10000, false, 0, 1000, 1000, 1100)]  // Per trans fees ($1000 * 0.1 + $1000 = $1100)
        public void CalculateFeesAndCommissionsWithThreeTiers(
            decimal min, decimal max,
            bool commissionsPerNumOfShares,
            decimal totalShares,
            decimal grossSaleAmount,
            decimal totalFeesPerTransaction,
            decimal expected)
        {
            // Arrange
            var tiers = new List<BrokerFeeTier>()
            {
                new BrokerFeeTier{ tierlbound = 1, cost = 10},
                new BrokerFeeTier{ tierlbound = 100, cost = 1},
                new BrokerFeeTier{ tierlbound = 1000, cost = .1m}
            };

            // Act
            var uut = CreateLongSharesRepoMock();
            decimal actual = uut.CalculateFeesAndCommissions(
                min, max, tiers, commissionsPerNumOfShares, totalShares, grossSaleAmount, totalFeesPerTransaction);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CategorizeLSTransactionShares()
        {
            // Arrange
            var lsEnumTranslator = new LongSharesEnumTranslator();
            var saleType = lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.Sale);
            var transInType = lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.TransferIntoPartnerAccount);
            var transOutType = lsEnumTranslator.TranslateLSTransactionType(LSTransactionType.TransferOutOfPartnerAccount);
            var completedStatus = lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Completed);
            var cancelledStatus = lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Cancelled);
            var pendingStatus = lsEnumTranslator.TranslateLSTransactionStatus(LSTransactionStatus.Pending);

            var completedSaleTrx = new LotTransaction
            {
                type = saleType,
                status = completedStatus,
                sharesRequested = 100,
                sharesFilled = 50
            };

            var cancelledSaleTrx = new LotTransaction
            {
                type = saleType,
                status = cancelledStatus,
                sharesRequested = 100,
                sharesFilled = 10
            };

            var pendingSaleTrx = new LotTransaction
            {
                type = saleType,
                status = pendingStatus,
                sharesRequested = 100,
                sharesFilled = 0
            };

            var transInTrx = new LotTransaction
            {
                type = transInType,
                status = completedStatus,
                sharesRequested = 200,
                sharesFilled = 200
            };

            var transOutTrx = new LotTransaction
            {
                type = transOutType,
                status = completedStatus,
                sharesRequested = 10,
                sharesFilled = 10
            };

            var lotTrx = new List<LotTransaction>
            {
                completedSaleTrx,
                cancelledSaleTrx,
                pendingSaleTrx,
                transInTrx,
                transOutTrx
            };

            // Act
            var uut = CreateLongSharesRepoMock();
            var actual = uut.CategorizeLSTransactionShares(lotTrx);

            // Assert
            Assert.Equal(50, actual.Sold);
            Assert.Equal(100, actual.PendingSale);
            Assert.Equal(200, actual.TransferedIntoPartner);
            Assert.Equal(10, actual.TransferedOutPartner);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CancelLongShareSaleOrder()
        {
            // arrange
            decimal orderId = 123;
            decimal companyId = 0;
            decimal equityHolderId = 0;
            string pendingSale = new LongSharesEnumTranslator().TranslateLSTransactionStatus(LSTransactionStatus.Pending);
            BusinessLogic.Enums.RoleEnum role = BusinessLogic.Enums.RoleEnum.Employee;
            var lotSaleInfo = new Entities.Repositories.LongSharesRepository.LotSaleInfo
            {
                SaleRecords = new List<Entities.LongShares.EMS_LONG_SHARES_TRANSACTION>()
                {
                    new Entities.LongShares.EMS_LONG_SHARES_TRANSACTION()
                    {
                        LOTID = 1,
                        EMS_LONG_SHARES_LOT = new Entities.LongShares.EMS_LONG_SHARES_LOT()
                        {
                            LOTID = 1,
                            COMPANYID = companyId,
                            EQUITYHOLDERID = equityHolderId,
                        },
                        STATUS = pendingSale
                    },
                    new Entities.LongShares.EMS_LONG_SHARES_TRANSACTION()
                    {
                        LOTID = 2,
                        EMS_LONG_SHARES_LOT = new Entities.LongShares.EMS_LONG_SHARES_LOT()
                        {
                            LOTID = 2,
                            COMPANYID = companyId,
                            EQUITYHOLDERID = equityHolderId,
                        },
                        STATUS = pendingSale
                    }
                }
            };
            List<CompanyLotToUpdate> companyLotToUpdate = new List<CompanyLotToUpdate>
            {
                new CompanyLotToUpdate()
                {
                    CompanyId = 1,
                    LotId = 1,
                },
                new CompanyLotToUpdate()
                {
                    CompanyId = 1,
                    LotId = 2,
                }
            };

            // mocks
            var orderRepoSub = Substitute.For<IOrderRepository>();
            var lotUpdMgrSub = Substitute.For<ILongSharesLotUpdateManager>();
            var lotUpdMgrFacSub = Substitute.For<ILongSharesLotUpdateManagerFactory>();
            lotUpdMgrFacSub.CreateLotUpdateManager().ReturnsForAnyArgs(lotUpdMgrSub);
            var dbCtx = Substitute.For<IOracleContext>();
            var uut = CreateLongSharesRepoMock(dbCtx, orderRepoSub, lotUpdMgrFacSub);
            uut.LongSharesFeatureEnabledForParticipant(companyId).Returns(true);
            uut.GetLotSaleInfo(orderId).Returns(lotSaleInfo);
            uut.CancelLotSaleOrder(
                lotSaleInfo, role, BusinessLogic.Transactions.Enums.ExerciseCancellationReason.UserCancelledOrder)
                .Returns(companyLotToUpdate);

            // act
            var result = uut.CancelLongShareSaleOrderByParticipant(orderId, equityHolderId, companyId, role);

            // assert
            Assert.NotNull(result);
            Assert.True(result.Successful);
            dbCtx.Received().SaveChanges();
            lotUpdMgrSub.Received(companyLotToUpdate.Count).Add(Arg.Any<decimal>(), Arg.Any<decimal>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void UpdateLongSharesOrder()
        {
            // arrange
            decimal orderId = 123;
            int companyId = 2;
            int equityHolderId = 1;
            var host = "host";
            var suid = "suid";
            var updateDto = new UpdateLongSharesOrderDto
            {
                NewLimitPrice = 20,
                OrderId = orderId
            };
            double fmv = 20;
            string pendingSale = new LongSharesEnumTranslator().TranslateLSTransactionStatus(LSTransactionStatus.Pending);
            BusinessLogic.Enums.RoleEnum role = BusinessLogic.Enums.RoleEnum.Employee;
            string tickerSymbol = "test ticker";
            var lotOrder = new Entities.Exercises.EMS_ORDER
            {
                EMS_FIX_ORDER = new Entities.Exercises.EMS_FIX_ORDER
                {
                    TICKERSYMBOL = tickerSymbol
                }
            };
            var lotSaleInfo = new LongSharesRepository.LotSaleInfo
            {
                SaleRecords = new List<Entities.LongShares.EMS_LONG_SHARES_TRANSACTION>()
                {
                    new Entities.LongShares.EMS_LONG_SHARES_TRANSACTION()
                    {
                        LOTID = 1,
                        EMS_LONG_SHARES_LOT = new Entities.LongShares.EMS_LONG_SHARES_LOT()
                        {
                            LOTID = 1,
                            COMPANYID = companyId,
                            EQUITYHOLDERID = equityHolderId,
                        },
                        STATUS = pendingSale,
                        EMS_ORDER = lotOrder
                    },
                    new Entities.LongShares.EMS_LONG_SHARES_TRANSACTION()
                    {
                        LOTID = 2,
                        EMS_LONG_SHARES_LOT = new Entities.LongShares.EMS_LONG_SHARES_LOT()
                        {
                            LOTID = 2,
                            COMPANYID = companyId,
                            EQUITYHOLDERID = equityHolderId,
                        },
                        STATUS = pendingSale,
                        EMS_ORDER = lotOrder
                    }
                }
            };
            var changeLimitResult = ChangeLimitOrderResult.CreateSuccessResult();

            // mocks
            var orderRepoSub = Substitute.For<IOrderRepository>();
            orderRepoSub.ChangeLimitOrder(host, suid, updateDto.OrderId, companyId, equityHolderId, role, updateDto.NewLimitPrice)
                .Returns(changeLimitResult);
            var dbCtx = Substitute.For<IOracleContext>();
            var uut = CreateLongSharesRepoMock(dbCtx: dbCtx, orderRepository: orderRepoSub);
            uut.LongSharesFeatureEnabledForParticipant(companyId).Returns(true);
            uut.GetLotSaleInfo(orderId).Returns(lotSaleInfo);
            uut.GetCurrentMarketPriceTdaQuote(companyId, equityHolderId, Arg.Any<int?>()).Returns((fmv, tickerSymbol));

            // act
            var result = uut.UpdateLongSharesOrder(updateDto, equityHolderId, companyId, role, host, suid);

            // assert
            Assert.NotNull(result);
            Assert.True(result.Successful);
            dbCtx.Received().SaveChanges();
        }

        [Fact(Skip = "TODO placeholder")]
        [Trait("TestCategory", "UnitTest")]
        public void GetLotSaleInfo()
        {
            throw new NotImplementedException();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetLongSharesForSale()
        {
            // arrange
            int companyId = 1;
            int roleId = 2;
            int equityHolderId = 3;
            int brokerId = 4;
            string tickerSymbol = "test";
            double marketPrice = 123.45;
            List<LongSharesLot> rawLots = new List<LongSharesLot>()
            {
                new LongSharesLot
                {
                    lotid = 1,
                    status = "Pending",
                    availableshares = 100,
                    sharesPending = 0

                },
                new LongSharesLot
                {
                    lotid = 2,
                    status = "Active",
                    availableshares = 100,
                    sharesPending = 0
                },
                new LongSharesLot
                {
                    lotid = 3,
                    status = "Active",
                    availableshares = 0,
                    sharesPending = 100
                },
                new LongSharesLot
                {
                    lotid = 4,
                    status = "Active",
                    availableshares = 0,
                    sharesPending = 0
                }
            };
            CompanyBroker companyBroker = new CompanyBroker();

            // sub
            var orderRepoSub = Substitute.For<IOrderRepository>();
            var brokerRepoSub = Substitute.For<IBrokerRepository>();
            brokerRepoSub.GetBrokerId(companyId).Returns(brokerId);
            var compRepoSub = Substitute.For<ICompanyRepository>();
            compRepoSub.GetTickerSymbol(companyId).Returns(tickerSymbol);
            var uut = CreateLongSharesRepoMock(orderRepository: orderRepoSub, brokerRepository: brokerRepoSub, companyRepository: compRepoSub);
            uut.GetLongSharesRaw(companyId, roleId, equityHolderId, Arg.Any<LotStatus[]>(), true).Returns(rawLots);
            uut.LongSharesFeatureEnabledForParticipant(companyId).Returns(true);
            uut.GetCurrentMarketPriceTdaQuote(companyId, equityHolderId, Arg.Any<int?>()).Returns((marketPrice, tickerSymbol));
            orderRepoSub.GetBrokerSetupForOrders(companyId, brokerId).Returns(companyBroker);

            // act
            var result = uut.GetLongSharesForSale(companyId, roleId, equityHolderId);

            // assert
            Assert.NotNull(result);
            Assert.NotNull(result.LongShares);
            Assert.NotNull(result.OrderSettings);
            Assert.Equal(3, result.LongShares.Count());
            Assert.Equal(tickerSymbol, result.CompanyTicker);
            Assert.Equal(marketPrice, result.CurrentMarketPrice);
        }

        [Fact(Skip = "Requires Refactoring of PartnerApiClient")]
        [Trait("TestCategory", "UnitTest")]
        public void GetCurrentMarketPrice()
        {
            //// arrange
            //const string tickerSymbol = "test";
            //var creds = new XIgnieCredentials()
            //{
            //    USERNAME = "username",
            //    PASSWORD = "password"
            //};

            //var quote = new BusinessLogic.xiBATSRealTime.RealQuote
            //{
            //    Last = 10
            //};

            //// subs
            //var xigniteSub = Substitute.For<IXignite>();
            //xigniteSub.GetRealQuote(creds.USERNAME, creds.PASSWORD, tickerSymbol)
            //    .Returns(quote);
            //var uut = CreateLongSharesRepoPartialMock(xignite: xigniteSub);
            //uut.WhenForAnyArgs(s => s.GetXIgniteCredentials()).DoNotCallBase();
            //uut.GetXIgniteCredentials().Returns(creds);

            //// act
            //var result = uut.GetCurrentMarketPrice(tickerSymbol);

            //// assert
            //Assert.Equal(10, result);
            //xigniteSub.Received(1).GetRealQuote(creds.USERNAME, creds.PASSWORD, tickerSymbol);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CustomDateTimeConverterDateOnlyTest()
        {
            string actual = null;
            var expected = DateTime.Today.ToString("yyyy'-'MM'-'dd");
            var depostRequest = new DepositRequest()
            {
                AcquisitionDate = DateTime.Now
            };
            var json = JsonConvert.SerializeObject(depostRequest);
            if (!string.IsNullOrWhiteSpace(json))
            {
                var index = json.IndexOf("AcquisitionDate");
                if (index >= 0)
                {
                    var split = json.Substring(index).Split(new char[] { '"', ':', ',' }, StringSplitOptions.RemoveEmptyEntries);
                    if (split != null && split.Count() > 0)
                    {
                        actual = split[1];
                    }
                }
            }
            Assert.NotNull(actual);
            Assert.Equal(expected, actual);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void RSSalesConfirmationTest()
        {
            var expectedResult = new RSSalesConfirmationResponse()
            {
                confirmationResult = new List<RSSalesConfirmationResult>()
                {
                    new RSSalesConfirmationResult()
                    {
                        LotId = 1000063,
                        Result = 200,
                        ResultDetail = new List<int>()
                    }
                }
            };

            var rsSaleConfRequest = new RSSalesConfirmationRequests();
            rsSaleConfRequest.confirmations = new List<RSSalesConfirmation>()
            {
                new RSSalesConfirmation()
                {
                    LotId = 1000063,
                    SharesSold = 222,
                    SalePrice = 25,
                    SaleComplete = true
                }
            };

            var lsLot = new Entities.LongShares.EMS_LONG_SHARES_LOT()
            {
                LOTID = 1000063,
                LOTDATE = DateTime.Today,
                COMPANYID = 108791,
                EQUITYHOLDERID = 4176059,
                SECURITYID = 12173,
                RSTAXABLEEVENTID = 6149598,
                NUMBEROFSHARES = 700,
                COSTBASIS = (decimal)24.26,
                ACQUISITIONSOURCE = "RSRelease",
                STATUS = "Pending",
                LASTMODUSERID = 5240484,
                LASTMODDATETIME = DateTime.Today,

                EMS_RS_TAXABLE_EVENT = new Entities.Taxes.EMS_RS_TAXABLE_EVENT
                {

                }
            };

            var lsEventLog = new Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG()
            {
                EVENTTYPE = new LongSharesEnumTranslator().TranslateLotEventType(LotEventType.RSSale),
                EVENTSTATUS = new LongSharesEnumTranslator().TranslateLotEventStatus(LotEventStatus.Completed),
                SHARESSOLD = 222,
                SALEPRICE = 25,
                TRANSFERDATETIME = null,
                LASTMODUSERID = 5240484
            };

            var rsSaleTrx = new Entities.LongShares.EMS_LONG_SHARES_TRANSACTION()
            {
                STATUS = new LongSharesEnumTranslator().TranslateLSTransactionStatus(LSTransactionStatus.Completed),
                SHARESFILLED = 222,
                LOTID = 1000063,
                SALEPRICE = 25,
                DATETIMECREATED = DateTime.Today,
                LASTMODUSERID = 5240484,
                LASTMODDATETIME = DateTime.Today
            };

            var eventLogs = new List<Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG>()
            {
                new Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG()
                {
                    EVENTTYPE = new LongSharesEnumTranslator().TranslateLotEventType(LotEventType.RSSale),
                    EVENTSTATUS = new LongSharesEnumTranslator().TranslateLotEventStatus(LotEventStatus.Completed),
                    SHARESSOLD = 222,
                    SALEPRICE = 25,
                    TRANSFERDATETIME = null,
                    LASTMODUSERID = 5240484
                }
            };

            decimal lotId = 1000063;
            var dbCtx = Substitute.For<IOracleContext>();
            var uut = CreateLongSharesRepoMock(dbCtx: dbCtx);
            uut.GetLots(Arg.Is<decimal[]>(v => v.Single() == lotId))
                .Returns(new Dictionary<decimal, EMS_LONG_SHARES_LOT>()
                {
                    { lotId, lsLot }
                });
            uut.LongSharesFeatureEnabledForParticipant(lsLot.COMPANYID.GetValueOrDefault()).Returns(true);
            uut.IsLongSharesEventFound(default, default, default).ReturnsForAnyArgs(true, false);
            uut.CreateLongSharesEventLog(lsLot, lsEventLog).Returns(999);
            uut.GetRSSaleConfirmationEventLogs(lotId).Returns(eventLogs);
            uut.CreateLongShareTransaction(rsSaleTrx, LSTransactionType.Sale).Returns(888);
            var actualResult = uut.RSSalesConfirmation(0, rsSaleConfRequest);

            // assert
            Assert.NotNull(actualResult);
            Assert.NotNull(actualResult.confirmationResult);
            Assert.Equal(expectedResult.confirmationResult.Count, actualResult.confirmationResult.Count);
            Assert.Equal(expectedResult.confirmationResult[0].LotId, actualResult.confirmationResult[0].LotId);
            Assert.Equal(expectedResult.confirmationResult[0].Result, actualResult.confirmationResult[0].Result);
            Assert.Equal(expectedResult.confirmationResult[0].ResultDetail.Count, actualResult.confirmationResult[0].ResultDetail.Count);
            Assert.Equal(rsSaleTrx.SHARESFILLED, lsLot.EMS_RS_TAXABLE_EVENT.SHARESSOLD);
            Assert.Equal(rsSaleTrx.SALEPRICE, lsLot.EMS_RS_TAXABLE_EVENT.TRADEPRICE);
            uut.Received(1).CreateLongSharesEventLog(
                Arg.Is<EMS_LONG_SHARES_LOT>(l =>
                    l.LOTID == lsLot.LOTID &&
                    l.ACQUISITIONSOURCE == lsLot.ACQUISITIONSOURCE &&
                    l.STATUS == lsLot.STATUS),
                Arg.Is<EMS_LONG_SHARES_EVENT_LOG>(el =>
                    el.EVENTTYPE == lsEventLog.EVENTTYPE &&
                    el.EVENTSTATUS == lsEventLog.EVENTSTATUS &&
                    el.SHARESSOLD == lsEventLog.SHARESSOLD));
            dbCtx.Received(2).SaveChanges();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetRSSaleConfirmationInfoTest()
        {
            var expectedTotalSharesSold = Convert.ToDecimal(404);
            var expectedWeightedAverageSalePrice = Convert.ToDecimal(35.37);
            var eventLogs = new List<Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG>()
            {
                new Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG()
                {
                    LOTID = 1000064,
                    EVENTTYPE = new LongSharesEnumTranslator().TranslateLotEventType(LotEventType.RSSale),
                    EVENTSTATUS = new LongSharesEnumTranslator().TranslateLotEventStatus(LotEventStatus.Confirmed),
                    SHARESSOLD = 150,
                    SALEPRICE = 34,
                    TRANSFERDATETIME = null,
                    LASTMODUSERID = 5240484
                },
                new Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG()
                {
                    LOTID = 1000064,
                    EVENTTYPE = new LongSharesEnumTranslator().TranslateLotEventType(LotEventType.RSSale),
                    EVENTSTATUS = new LongSharesEnumTranslator().TranslateLotEventStatus(LotEventStatus.Confirmed),
                    SHARESSOLD = 150,
                    SALEPRICE = 37,
                    TRANSFERDATETIME = null,
                    LASTMODUSERID = 5240484
                },
                new Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG()
                {
                    LOTID = 1000064,
                    EVENTTYPE = new LongSharesEnumTranslator().TranslateLotEventType(LotEventType.RSSale),
                    EVENTSTATUS = new LongSharesEnumTranslator().TranslateLotEventStatus(LotEventStatus.Confirmed),
                    SHARESSOLD = 104,
                    SALEPRICE = 35,
                    TRANSFERDATETIME = null,
                    LASTMODUSERID = 5240484
                }
            };

            var lotId = 1000064;
            var dbCtx = Substitute.For<IOracleContext>();
            var uut = CreateLongSharesRepoMock(dbCtx: dbCtx);
            uut.GetRSSaleConfirmationEventLogs(lotId).Returns(eventLogs);
            uut.LongSharesFeatureEnabledForParticipant(default).Returns(true);
            (decimal? totalSharesSold, decimal? weightedAverageSalePrice) = uut.GetRSSaleConfirmationInfo(lotId);

            // assert
            Assert.Equal(expectedTotalSharesSold, totalSharesSold);
            Assert.Equal(expectedWeightedAverageSalePrice, weightedAverageSalePrice);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ProcessQueuedImportLotsTest()
        {
            var queuedImportLots = new List<Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG>()
            {
                new Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG()
                {
                    LOTID = 1000064,
                    EVENTTYPE = new LongSharesEnumTranslator().TranslateLotEventType(LotEventType.AddLot),
                    EVENTSTATUS = new LongSharesEnumTranslator().TranslateLotEventStatus(LotEventStatus.Queued),
                    NUMBEROFSHARES = 150,
                    COSTBASIS = 34,
                    EMS_LONG_SHARES_LOT = new Entities.LongShares.EMS_LONG_SHARES_LOT()
                    {
                        COMPANYID = 9997,
                        ACQUISITIONSOURCE = new LongSharesEnumTranslator().TranslateLotSource(LotSource.ESPP)
                    }
                },
                new Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG()
                {
                    LOTID = 1000065,
                    EVENTTYPE = new LongSharesEnumTranslator().TranslateLotEventType(LotEventType.AddLot),
                    EVENTSTATUS = new LongSharesEnumTranslator().TranslateLotEventStatus(LotEventStatus.Queued),
                    NUMBEROFSHARES = 250,
                    COSTBASIS = 35,
                    EMS_LONG_SHARES_LOT = new Entities.LongShares.EMS_LONG_SHARES_LOT()
                    {
                        COMPANYID = 9998,
                        ACQUISITIONSOURCE = new LongSharesEnumTranslator().TranslateLotSource(LotSource.OptionExercise)
                    }
                },
                new Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG()
                {
                    LOTID = 1000066,
                    EVENTTYPE = new LongSharesEnumTranslator().TranslateLotEventType(LotEventType.AddLot),
                    EVENTSTATUS = new LongSharesEnumTranslator().TranslateLotEventStatus(LotEventStatus.Queued),
                    NUMBEROFSHARES = 350,
                    COSTBASIS = 36,
                    EMS_LONG_SHARES_LOT = new Entities.LongShares.EMS_LONG_SHARES_LOT()
                    {
                        COMPANYID = 9999,
                        ACQUISITIONSOURCE = new LongSharesEnumTranslator().TranslateLotSource(LotSource.RSRelease)
                    }
                }
            };

            decimal[] companyIds = new decimal[] { 9997, 9998, 9999 };

            var partnerIssuers = new Dictionary<decimal, List<decimal>>
            {
                { 10, new List<decimal>() { 9997, 9998, 9999 } }
            };

            var partnerId = 10;
            var partnerDictionary = new Dictionary<string, string>
            {
                { "LS_BaseURL", "https://apiext-ste0.tdameritrade.com"},
                { "LS_RequestTokenURL", "/v1/oauth2/token"},
                { "LS_RequestTokenUserName", "CERTENT@AMER.OAUTHAP"},
                { "LS_RequestTokenPassword", "23232323"},
                { "LS_RequestTokenGrantType", "client_credentials"},
                { "LS_RequestTokenContentType", "application/x-www-form-urlencoded"},
                { "LS_RequestTokenKeyName", "access_token"},
                { "LS_UpdateLotsUrl", "/sps/v2/lots"}
            };

            var addLotRequests = new AddLotRequests
            {
                lots = new List<AddLotDto>
                {
                    new AddLotDto
                    {
                        LotId = 1000064,
                        AccountNumber = "123456789",
                        TickerSymbol = "AMTD",
                        NumberOfShares = 150,
                        CostBasis = 34,
                        AcquisitionDate = DateTime.Today,
                        ShareSource = new LongSharesEnumTranslator().TranslateLotSource(LotSource.ESPP)
                    },
                    new AddLotDto
                    {
                        LotId = 1000065,
                        AccountNumber = "123456789",
                        TickerSymbol = "AMTD",
                        NumberOfShares = 250,
                        CostBasis = 35,
                        AcquisitionDate = DateTime.Today,
                        ShareSource = new LongSharesEnumTranslator().TranslateLotSource(LotSource.OptionExercise),
                    },
                    new AddLotDto
                    {
                        LotId = 1000066,
                        AccountNumber = "123456789",
                        TickerSymbol = "AMTD",
                        NumberOfShares = 350,
                        CostBasis = 36,
                        AcquisitionDate = DateTime.Today,
                        ShareSource = new LongSharesEnumTranslator().TranslateLotSource(LotSource.OptionExercise),
                    }
                }
            };

            var _ = partnerIssuers.TryGetValue(partnerId, out List<decimal> partnerCompanyIds);
            var dbCtx = Substitute.For<IOracleContext>();
            var apiClient = Substitute.For<IPartnerAPIClient>();
            var apiFac = Substitute.For<IPartnerAPIClientFactory>();
            apiClient.GetMaxApiRetries().Returns(3);
            apiClient.SendAddLotsRequestAsync(addLotRequests).Returns(true);
            apiFac.GetPartnerAPIClient(Arg.Any<Dictionary<string, string>>()).Returns(apiClient);

            var uut = CreateLongSharesRepoMock(dbCtx: dbCtx, partnerAPIClientFactory: apiFac);
            uut.GetQueuedImportedLots().Returns(queuedImportLots);
            uut.GetPartnerIssuer(queuedImportLots).Returns(partnerIssuers);
            uut.GetPartnerDictionary(partnerId).Returns(partnerDictionary);
            uut.GetPartnerAddLotRequests(partnerCompanyIds, queuedImportLots).Returns(addLotRequests);
            uut.GetProcessedEventsByLotIs(Arg.Any<decimal[]>());
            uut.UpdateImportLotStatus(Arg.Any<bool>(), Arg.Any<AddLotRequests>(), Arg.Any<int>());
            uut.LongSharesFeatureEnabledForParticipant(Arg.Any<decimal>()).Returns(true);
            uut.ProcessQueuedImportLots();

            // assert
            uut.Received().UpdateImportLotStatus(Arg.Is(true), Arg.Is(addLotRequests), Arg.Is(3));
            uut.Received(1).UpdateImportLotStatus(Arg.Any<bool>(), Arg.Any<AddLotRequests>(), Arg.Any<int>());
            apiClient.Received(1).GetMaxApiRetries();
            apiClient.Received(1).SendAddLotsRequestAsync(addLotRequests);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void UpdateImportLotStatusTest()
        {
            var addLotRequests = new AddLotRequests
            {
                lots = new List<AddLotDto>
                {
                    new AddLotDto
                    {
                        LotId = 1000064,
                        AccountNumber = "123456789",
                        TickerSymbol = "AMTD",
                        NumberOfShares = 150,
                        CostBasis = 34,
                        AcquisitionDate = DateTime.Today,
                        ShareSource = new LongSharesEnumTranslator().TranslateLotSource(LotSource.ESPP)
                    },
                    new AddLotDto
                    {
                        LotId = 1000065,
                        AccountNumber = "123456789",
                        TickerSymbol = "AMTD",
                        NumberOfShares = 250,
                        CostBasis = 35,
                        AcquisitionDate = DateTime.Today,
                        ShareSource = new LongSharesEnumTranslator().TranslateLotSource(LotSource.OptionExercise),
                    },
                    new AddLotDto
                    {
                        LotId = 1000066,
                        AccountNumber = "123456789",
                        TickerSymbol = "AMTD",
                        NumberOfShares = 350,
                        CostBasis = 36,
                        AcquisitionDate = DateTime.Today,
                        ShareSource = new LongSharesEnumTranslator().TranslateLotSource(LotSource.OptionExercise),
                    }
                }
            };

            var eventLogs = new List<Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG>()
            {
                new Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG()
                {
                    LOTID = 1000064,
                    EVENTTYPE = new LongSharesEnumTranslator().TranslateLotEventType(LotEventType.AddLot),
                    EVENTSTATUS = new LongSharesEnumTranslator().TranslateLotEventStatus(LotEventStatus.Queued),
                    NUMBEROFSHARES = 150,
                    COSTBASIS = 34,
                    RETRYCOUNT = 2,
                    EMS_LONG_SHARES_LOT = new Entities.LongShares.EMS_LONG_SHARES_LOT()
                    {
                        COMPANYID = 9997,
                        ACQUISITIONSOURCE = new LongSharesEnumTranslator().TranslateLotSource(LotSource.ESPP)
                    }
                },
                new Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG()
                {
                    LOTID = 1000065,
                    EVENTTYPE = new LongSharesEnumTranslator().TranslateLotEventType(LotEventType.AddLot),
                    EVENTSTATUS = new LongSharesEnumTranslator().TranslateLotEventStatus(LotEventStatus.Queued),
                    NUMBEROFSHARES = 250,
                    COSTBASIS = 35,
                    RETRYCOUNT = 2,
                    EMS_LONG_SHARES_LOT = new Entities.LongShares.EMS_LONG_SHARES_LOT()
                    {
                        COMPANYID = 9998,
                        ACQUISITIONSOURCE = new LongSharesEnumTranslator().TranslateLotSource(LotSource.OptionExercise)
                    }
                },
                new Entities.LongShares.EMS_LONG_SHARES_EVENT_LOG()
                {
                    LOTID = 1000066,
                    EVENTTYPE = new LongSharesEnumTranslator().TranslateLotEventType(LotEventType.AddLot),
                    EVENTSTATUS = new LongSharesEnumTranslator().TranslateLotEventStatus(LotEventStatus.Queued),
                    NUMBEROFSHARES = 350,
                    COSTBASIS = 36,
                    RETRYCOUNT = 2,
                    EMS_LONG_SHARES_LOT = new Entities.LongShares.EMS_LONG_SHARES_LOT()
                    {
                        COMPANYID = 9999,
                        ACQUISITIONSOURCE = new LongSharesEnumTranslator().TranslateLotSource(LotSource.RSRelease)
                    }
                }
            };

            var dbCtx = Substitute.For<IOracleContext>();
            var uut = CreateLongSharesRepoPartialMock(dbCtx: dbCtx);
            uut.WhenForAnyArgs(s => s.GetProcessedEventsByLotIs(Arg.Any<decimal[]>())).DoNotCallBase();
            uut.GetProcessedEventsByLotIs(Arg.Any<decimal[]>()).Returns(eventLogs);

            // act
            uut.UpdateImportLotStatus(true, addLotRequests, 3);

            // assert
            dbCtx.Received().SaveChanges();

            // act
            uut.UpdateImportLotStatus(false, addLotRequests, 3);

            // assert
            dbCtx.Received().SaveChanges();

        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ProcessLongShareSaleDispositions_DD_ISO()
        {
            // arrange
            decimal fmvExercise = 100;
            decimal grantPrice = 50;
            decimal sharesSold = 1000;
            decimal salePrice = 150;
            var lsSaleInfo = new Entities.Repositories.LongSharesRepository.LSTransactionDDInfo
            {
                Transaction = new EMS_LONG_SHARES_TRANSACTION
                {
                    STATUS = "Completed",
                    TRANSACTIONTYPE = "Sale",
                    EMS_LONG_SHARES_LOT = new EMS_LONG_SHARES_LOT
                    {
                        LOTDATE = new DateTime(2019, 12, 31),
                        ACQUISITIONSOURCE = "OptionExercise",
                        COMPANYID = 2
                    },
                    FULFILLDATETIME = new DateTime(2020, 1, 1),
                    LASTMODUSERID = 1,
                    SALEPRICE = 150,
                    SHARESFILLED = sharesSold,
                    SHARESREQUESTED = 2000
                },
                GrantId = 1,
                GrantType = AwardType.ISO,
                GrantDate = new DateTime(2019, 12, 1),
                GrantPrice = grantPrice,
                FmvExercise = fmvExercise
            };
            // (fmvExercise - grantPrice) * sharesSold
            decimal expectedIncome = 50000;

            // sub
            var awardSub = Substitute.For<IAwardRepository>();
            var esppDispSub = Substitute.For<IESPPDispositionsRepository>();
            var uut = CreateLongSharesRepoPartialMock(awardRepository: awardSub, esppDispRepsitory: esppDispSub);

            // act
            uut.ProcessLongShareSaleDispositions(lsSaleInfo);

            // assert
            uut.Received().CalculateIsoDDOrdinaryIncome(fmvExercise, grantPrice, sharesSold, salePrice);
            awardSub.Received().CreateISODisqualifyingDisposition(
                lsSaleInfo.Transaction.EMS_LONG_SHARES_LOT.COMPANYID.GetValueOrDefault().ToInt(),
                lsSaleInfo.GrantId.GetValueOrDefault().ToInt(),
                lsSaleInfo.Transaction.LASTMODUSERID.GetValueOrDefault().ToInt(),
                Arg.Is<ISODisqualifyingDisposition>(dd =>
                    dd.DispositionDate == lsSaleInfo.Transaction.FULFILLDATETIME.GetValueOrDefault() &&
                    dd.MarketPriceOnDispositionDate == lsSaleInfo.Transaction.SALEPRICE.GetValueOrDefault() &&
                    dd.SharesDisposed == lsSaleInfo.Transaction.SHARESFILLED.GetValueOrDefault() &&
                    dd.Source == DispositionSource.Sale &&
                    dd.OrdinaryIncome == expectedIncome
                ));
            esppDispSub.DidNotReceive().SaveEsppDisposition(Arg.Any<int>(), Arg.Any<ESPPDisposition>());
        }

        [Theory]
        [InlineData(2015, 1, 1, 30000, true)]
        [InlineData(2018, 12, 1, 20000, false)]
        [Trait("TestCategory", "UnitTest")]
        public void ProcessLongShareSaleDispositions_DD_QD_ESPP(int ppYear, int ppMonth, int ppDay, int expectedIncome, bool isQD)
        {
            // arrange
            decimal purDateFmv = 270;
            decimal sharesSold = 1000;
            decimal salePrice = 400;
            decimal fmvAtGrant = 300;
            decimal discountRate = 10;
            decimal eqHolderId = 1;
            decimal purchasePrice = 250;
            int userId = 1;
            var sale = new Entities.Repositories.LongSharesRepository.LSTransactionDDInfo
            {
                Transaction = new EMS_LONG_SHARES_TRANSACTION
                {
                    STATUS = "Completed",
                    TRANSACTIONTYPE = "Sale",
                    EMS_LONG_SHARES_LOT = new EMS_LONG_SHARES_LOT
                    {
                        LOTDATE = new DateTime(2018, 12, 31),
                        ACQUISITIONSOURCE = "ESPP",
                        COMPANYID = 2,
                        EQUITYHOLDERID = eqHolderId,
                    },
                    FULFILLDATETIME = new DateTime(2020, 1, 1),
                    LASTMODUSERID = userId,
                    SALEPRICE = salePrice,
                    SHARESFILLED = sharesSold,
                    SHARESREQUESTED = 2000
                },

                Qualified423Plan = "Y",

                PurchaseDate = new DateTime(ppYear, ppMonth, ppDay),
                PurchaseDateFmv = purDateFmv,
                PurchasePrice = purchasePrice,

                EsppGrantDateFmv = fmvAtGrant,
                EsppEffectiveGrantDate = new DateTime(ppYear, ppMonth, ppDay),

                EnrollmentDate = new DateTime(ppYear, ppMonth, ppDay),
                DiscountRate = discountRate,
            };

            // sub
            var awardSub = Substitute.For<IAwardRepository>();
            var esppDispSub = Substitute.For<IESPPDispositionsRepository>();
            ESPPDisposition newDdRecord = null;
            esppDispSub.SaveEsppDispositionNoTransaction(userId, Arg.Do<ESPPDisposition>(x => newDdRecord = x));
            var uut = CreateLongSharesRepoPartialMock(awardRepository: awardSub, esppDispRepsitory: esppDispSub);

            // act
            uut.ProcessLongShareSaleDispositions(sale);

            // assert
            uut.Received().CalculateEsppDispositionOrdinaryIncome(
                purchasePrice, sharesSold, fmvAtGrant, purDateFmv, salePrice, discountRate / 100, isQD);
            uut.DidNotReceive().GetEsppPurchasePrice(Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<ESPPPurchasePriceBasis>());

            // check if save dd record was called. we'll assert actual record later.
            esppDispSub.Received().SaveEsppDispositionNoTransaction(userId, Arg.Any<ESPPDisposition>());
            Assert.NotNull(newDdRecord);

            Assert.Equal(0, newDdRecord.Id);
            Assert.Equal(sale.Transaction.TRANSACTIONID.ToString(), newDdRecord.DispositionNumber);
            Assert.Equal(sale.Transaction.FULFILLDATETIME.GetValueOrDefault(), newDdRecord.DispositionDate);
            Assert.Equal(sale.Transaction.SALEPRICE, newDdRecord.DispositionPrice);
            Assert.Equal(sale.Transaction.SHARESFILLED.GetValueOrDefault(), newDdRecord.Shares);
            Assert.Equal(ESPPDispositionType.Sale, newDdRecord.DispositionType);
            Assert.NotNull(newDdRecord.EquityHolder);
            Assert.Equal(sale.Transaction.EMS_LONG_SHARES_LOT.EQUITYHOLDERID.GetValueOrDefault().ToInt(), newDdRecord.EquityHolder.EquityHolderId);
            Assert.Equal(sale.Transaction.EMS_LONG_SHARES_LOT.EQUITYHOLDERID.GetValueOrDefault().ToInt(), newDdRecord.EquityHolder.Id);
            Assert.NotNull(newDdRecord.DispositionPurchaseLots);
            Assert.Single(newDdRecord.DispositionPurchaseLots);
            Assert.Equal(sale.Transaction.EMS_LONG_SHARES_LOT.EMPLOYEETRANSACTIONID, newDdRecord.DispositionPurchaseLots[0].EmployeeTransactionid);
            Assert.Equal(expectedIncome, newDdRecord.DispositionPurchaseLots[0].OrdinaryIncome);
            Assert.Equal(sale.Transaction.SHARESFILLED, newDdRecord.DispositionPurchaseLots[0].LotShares);
            Assert.Equal(sale.Qualified423Plan, newDdRecord.DispositionPurchaseLots[0].Qualified423Plan);
            Assert.Equal(purchasePrice, newDdRecord.DispositionPurchaseLots[0].PurchasePrice);
            Assert.Equal(sale.PurchaseDateFmv, newDdRecord.DispositionPurchaseLots[0].PurchaseDateFMV);
            Assert.Equal(sale.EsppGrantDateFmv, newDdRecord.DispositionPurchaseLots[0].GrantDateFMV);
            Assert.Equal(sale.EnrollmentDate, newDdRecord.DispositionPurchaseLots[0].EnrollmentGrantDate);
            Assert.Equal(sale.PurchaseDate.Value, newDdRecord.DispositionPurchaseLots[0].PurchaseDate);
            Assert.Equal(sale.DiscountRate, newDdRecord.DispositionPurchaseLots[0].DiscountRate);
            Assert.Equal(sale.Transaction.SHARESFILLED.GetValueOrDefault(), newDdRecord.TotalLotShares);
            Assert.Equal(expectedIncome, newDdRecord.TotalOrdinaryIncome);

            awardSub.DidNotReceive().CreateISODisqualifyingDisposition(
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<ISODisqualifyingDisposition>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ProcessLongShareSaleDispositions_PurchasePriceOverride()
        {
            // arrange
            decimal purDateFmv = 270;
            decimal sharesSold = 1000;
            decimal salePrice = 400;
            decimal fmvAtGrant = 300;
            decimal discountRate = 10;
            decimal eqHolderId = 1;
            int userId = 1;
            var sale = new Entities.Repositories.LongSharesRepository.LSTransactionDDInfo
            {
                Transaction = new EMS_LONG_SHARES_TRANSACTION
                {
                    STATUS = "Completed",
                    TRANSACTIONTYPE = "Sale",
                    EMS_LONG_SHARES_LOT = new EMS_LONG_SHARES_LOT
                    {
                        LOTDATE = new DateTime(2018, 12, 31),
                        ACQUISITIONSOURCE = "ESPP",
                        COMPANYID = 2,
                        EQUITYHOLDERID = eqHolderId,
                    },
                    FULFILLDATETIME = new DateTime(2020, 1, 1),
                    LASTMODUSERID = userId,
                    SALEPRICE = salePrice,
                    SHARESFILLED = sharesSold,
                    SHARESREQUESTED = 2000
                },

                Qualified423Plan = "Y",

                PurchaseDate = new DateTime(2015, 1, 1),
                PurchaseDateFmv = purDateFmv,
                PurchasePrice = null,
                PriceBasis = ESPPPurchasePriceBasis.LowerOfGrantDateFMVorPurchaseDateFMV,

                EsppGrantDateFmv = fmvAtGrant,
                EsppEffectiveGrantDate = new DateTime(2015, 1, 1),

                EnrollmentDate = new DateTime(2015, 1, 1),
                DiscountRate = discountRate,
            };

            // sub
            var awardSub = Substitute.For<IAwardRepository>();
            var esppDispSub = Substitute.For<IESPPDispositionsRepository>();
            ESPPDisposition newDdRecord = null;
            esppDispSub.SaveEsppDispositionNoTransaction(userId, Arg.Do<ESPPDisposition>(x => newDdRecord = x));
            var uut = CreateLongSharesRepoPartialMock(awardRepository: awardSub, esppDispRepsitory: esppDispSub);

            // act
            uut.ProcessLongShareSaleDispositions(sale);

            // assert
            decimal expectedPurchasePrice = 243;
            decimal expectedOrdinaryIncome = 30000;

            uut.Received().GetEsppPurchasePrice(Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<decimal>(), Arg.Any<ESPPPurchasePriceBasis>());
            uut.Received().CalculateEsppDispositionOrdinaryIncome(
                expectedPurchasePrice, sharesSold, fmvAtGrant, purDateFmv, salePrice, discountRate / 100, true);

            Assert.Equal(expectedOrdinaryIncome, newDdRecord.TotalOrdinaryIncome);
            Assert.Equal(expectedOrdinaryIncome, newDdRecord.DispositionPurchaseLots[0].OrdinaryIncome);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(AwardType.ISO, 2015, 1, 1)]
        [InlineData(AwardType.NQSO, 2019, 12, 1)]
        public void ProcessLongShareSaleDispositions_QDISO_or_NonISO(AwardType grantTypeCode, int grantYear, int grantMonth, int grantDay)
        {
            // arrange
            var lsSaleInfo = new Entities.Repositories.LongSharesRepository.LSTransactionDDInfo
            {
                Transaction = new EMS_LONG_SHARES_TRANSACTION
                {
                    STATUS = "Completed",
                    TRANSACTIONTYPE = "Sale",
                    EMS_LONG_SHARES_LOT = new EMS_LONG_SHARES_LOT
                    {
                        LOTDATE = new DateTime(2018, 12, 31),
                        ACQUISITIONSOURCE = "OptionExercise",
                        COMPANYID = 2
                    },
                    FULFILLDATETIME = new DateTime(2020, 1, 1),
                    LASTMODUSERID = 1,
                    SALEPRICE = 100,
                    SHARESFILLED = 1000,
                    SHARESREQUESTED = 2000
                },
                GrantId = 1,
                GrantType = grantTypeCode,
                GrantDate = new DateTime(grantYear, grantMonth, grantDay)
            };

            // sub
            var awardSub = Substitute.For<IAwardRepository>();
            var esppDispSub = Substitute.For<IESPPDispositionsRepository>();
            var uut = CreateLongSharesRepoPartialMock(awardRepository: awardSub, esppDispRepsitory: esppDispSub);

            // act
            uut.ProcessLongShareSaleDispositions(lsSaleInfo);

            // assert
            awardSub.DidNotReceive().CreateISODisqualifyingDisposition(
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<ISODisqualifyingDisposition>());
            esppDispSub.DidNotReceive().SaveEsppDisposition(Arg.Any<int>(), Arg.Any<ESPPDisposition>());
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData("Yes", true)]
        [InlineData("Both", true)]
        [InlineData("No", false)]
        [InlineData(null, false)]
        public void ParseIsQualified423Plan(string value, bool expected)
        {
            var uut = new Entities.Repositories.LongSharesRepository.LSTransactionDDInfo
            {
                Qualified423Plan = value,
            };
            var actual = uut.IsQualified423Plan();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(10, 5, 1, 10, 5, 10, 5)]
        [InlineData(10, 0, 10, 10, 5, 10, 100)]
        [InlineData(0, 10, 10, 10, 5, 10, 0)]
        public void CalculateEsppDDOrdinaryIncome(
            decimal purchaseDateFmv, decimal purchPrice, decimal sharesSold, decimal salePrice, decimal fmvAtGrant, decimal dRate, decimal expected)
        {
            decimal discountRate = dRate / 100;
            var uut = CreateLongSharesRepoPartialMock();
            var actual = uut.CalculateEsppDispositionOrdinaryIncome(purchPrice, sharesSold, fmvAtGrant, purchaseDateFmv, salePrice, discountRate, false);
            Assert.Equal(expected, actual);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(10, 5, 1, 15, 5)]
        [InlineData(10, 0, 10, 15, 100)]
        [InlineData(0, 10, 10, 15, 0)]
        public void CalculateIsoDDOrdinaryIncome(decimal fmvExercise, decimal grantPrice, decimal sharesSold, decimal salePrice, decimal expected)
        {
            var uut = CreateLongSharesRepoPartialMock();
            var actual = uut.CalculateIsoDDOrdinaryIncome(fmvExercise, grantPrice, sharesSold, salePrice);
            Assert.Equal(expected, actual);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(OrderStatus.Filled, 0, "FILLED")]
        [InlineData(OrderStatus.Cancelled, 0, "CANCELLED")]
        [InlineData(OrderStatus.Filled, 10, "FILLED")]
        [InlineData(OrderStatus.Cancelled, 10, "PARTIALLYCANCELLED")]
        public void GetOrderStatusForDisplay(OrderStatus status, int sharesFilled, string expected)
        {
            var lsOrder = new LongShareOrder()
            {
                OrderStatus = status,
                SharesFilled = sharesFilled
            };
            var actual = lsOrder.GetOrderStatusForDisplay();
            Assert.Equal(expected, actual);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        // basic cases
        [InlineData(AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck, "1", "1", 1, null)]
        [InlineData(AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount, "1", "1", 1, "2")]
        // multi-exercise cases
        [InlineData(AwardPaymentMethod.CashCheck, TaxPaymentMethod.FromAccount, "1", "1", 2, "2")]
        // multi-exercise null cases
        [InlineData(AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount, null, "1", 2, "2")]
        [InlineData(AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount, "1", null, 2, "2")]
        [InlineData(AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount, null, null, 2, null)]
        [InlineData(AwardPaymentMethod.PayrollWithholding, TaxPaymentMethod.PayrollWithholding, "1", "1", 1, null)]
        // partially accepted payment method cases
        [InlineData(AwardPaymentMethod.FromAccount, TaxPaymentMethod.PayrollWithholding, "1", "1", 1, "1")]
        [InlineData(AwardPaymentMethod.CashCheck, TaxPaymentMethod.PayrollWithholding, "1", "1", 1, null)]
        [InlineData(AwardPaymentMethod.PayrollWithholding, TaxPaymentMethod.FromAccount, "1", "1", 1, "1")]
        [InlineData(AwardPaymentMethod.PayrollWithholding, TaxPaymentMethod.CashCheck, "1", "1", 1, null)]
        public void GetExerciseCostData(AwardPaymentMethod gpm, TaxPaymentMethod tpm, string grantCostStr, string taxDueStr, int numOfExercises, string expectedStr)
        {
            var gpmStr = new AwardEnumTranslator().TranslateAwardPaymentMethod(gpm);
            var tpmStr = new TaxEnumTranslator().TranslateTaxPaymentMethod(tpm);
            decimal? grantCost = string.IsNullOrEmpty(grantCostStr) ? (decimal?)null : Convert.ToDecimal(grantCostStr);
            decimal? taxDue = string.IsNullOrEmpty(taxDueStr) ? (decimal?)null : Convert.ToDecimal(taxDueStr);
            var exerciseIds = Enumerable.Range(1, numOfExercises).Select(id => (decimal)id).ToArray();
            var exercises = exerciseIds
                .Select(_ => new ExerciseCostData
                {
                    GrantPaymentMethod = gpmStr,
                    TaxPaymentMethod = tpmStr,
                    TotalGrantPrice = grantCost,
                    TotalTaxesDue = taxDue
                })
                .ToArray();

            var uut = CreateLongSharesRepoPartialMock();
            uut.WhenForAnyArgs(ls => ls.GetExerciseCostData(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<decimal[]>())).DoNotCallBase();
            uut.GetExerciseCostData(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<decimal[]>()).Returns(exercises);

            var actual = uut.GetTotalFeesForExercise(0, 0, exerciseIds);
            decimal? expected = string.IsNullOrEmpty(expectedStr) ? (decimal?)null : Convert.ToDecimal(expectedStr);
            Assert.Equal(expected, actual);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(10, 100, ".5", ESPPPurchasePriceBasis.LowerOfGrantDateFMVorPurchaseDateFMV, "5")]
        [InlineData(10, 100, ".5", ESPPPurchasePriceBasis.PurchaseDateFMV, "50")]
        [InlineData(10, 100, ".5", ESPPPurchasePriceBasis.BeginningOfOfferingPeriodFMV, "5")]
        public void GetEsppPurchasePrice(int fmvAtGrant, int purchaseDateFmv, string discountRate, ESPPPurchasePriceBasis priceBasis, string expected)
        {
            decimal rate = Convert.ToDecimal(discountRate);
            decimal expectedPurchasePrice = Convert.ToDecimal(expected);
            var uut = CreateLongSharesRepoPartialMock();
            decimal actual = uut.GetEsppPurchasePrice(fmvAtGrant, purchaseDateFmv, rate, priceBasis);
            Assert.Equal(expectedPurchasePrice, actual);
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(true, "test", "T", "STC", "STC", "I", false, false)]
        [InlineData(true, "test", "T", "STC", "LOAN", "I", false, false)]
        [InlineData(true, "test", "T", "PAYROLL", "LOAN", "I", false, false)]
        [InlineData(true, "test", "T", "PAYROLL", null, "I", false, false)]
        public void CreateLotFromPptExercise_Success(
            bool featureEnabled, string accNum, string status, string gpm, string tpm, string optCode, bool hasLot, bool prohibitLs)
        {
            decimal companyId = 1;
            int? brokerId = 2;
            int savedRecords = 1;
            decimal newLotId = 1000;
            int equityHolderId = 123;
            string prohibitLongShares = prohibitLs ? "Y" : "N";
            decimal exerciseId = 10;

            EMS_LONG_SHARES_LOT lot = hasLot ? new EMS_LONG_SHARES_LOT { LOTID = 555 } : null;
            var exerData = new[] {
                new ExerciseDataForLotCreation
                {
                    Lot = lot,
                    EquityHolderId = equityHolderId,
                    ExerciseId = exerciseId,
                    ExerciseDate = DateTime.Now,
                    ShareElection = "HA",
                    CompanyId = companyId,
                    GrantPaymentMethod = gpm,
                    TaxPaymentMethod = tpm,
                    ProhibitLotCreation = prohibitLongShares,
                    OptionTypeCode = optCode,
                    LastModUserId = 1,
                    MarketPrice = 100,
                    SecurityId = 1,
                    SharesExercised = 50,
                    SharesSwapTotal = 0,
                    SharesWhTotal = 0,
                    Status = status,
                    TradePrice = 100
                }
            };

            var brokerRepoSub = Substitute.For<IBrokerRepository>();
            brokerRepoSub.GetBrokerId(decimal.ToInt32(companyId)).Returns(brokerId.GetValueOrDefault());
            brokerRepoSub.GetAccountNumberAndAdvisorId(brokerId.GetValueOrDefault(), equityHolderId)
                .Returns(new EquityHolderAccountAndAdvisorId
                {
                    AccountNumber = accNum
                });
            var dbCtx = Substitute.For<IOracleContext>();
            dbCtx.SaveChanges().Returns(savedRecords);

            var featureRepoSub = Substitute.For<IFeatureRepository>();
            featureRepoSub.IsFeatureEnabled(BusinessLogic.Features.Enums.FeatureCode.LongShares, companyId.ToInt())
                .Returns(new BusinessLogic.Features.IsFeatureEnabledResult(null, featureEnabled, true, new List<int>()));

            var uut = CreateLongSharesRepoPartialMock(brokerRepository: brokerRepoSub, dbCtx: dbCtx, featureRepo: featureRepoSub);
            uut.WhenForAnyArgs(ls => ls.AddLot(Arg.Any<EMS_LONG_SHARES_LOT>())).DoNotCallBase();
            uut.AddLot(Arg.Any<EMS_LONG_SHARES_LOT>()).Returns(newLotId);

            uut.WhenForAnyArgs(ls => ls.GetExerciseDataForLotCreation(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<decimal[]>())).DoNotCallBase();
            uut.GetExerciseDataForLotCreation(decimal.ToInt32(companyId), equityHolderId, Arg.Any<decimal[]>()).Returns(exerData);

            var actual = uut.CreateLotFromPptExercise(
                new CreateLongShareLotDto { exerciseIds = new decimal[1] { exerciseId } }, companyId.ToInt(), equityHolderId);

            Assert.NotNull(actual);
            Assert.True(actual.Successful);
            Assert.True(actual.RecordsChanged > 0);
            Assert.Single(actual.CreatedIds);
            Assert.Equal(newLotId, actual.CreatedIds[0]);
            Assert.Empty(actual.Errors);
            Assert.Empty(actual.Messages);
            Assert.Empty(actual.Warnings);
            dbCtx.Received(1).SaveChanges();
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(true, true)]
        [InlineData(false, false)]
        public void CreateLotFromPptExercise_NonFIX_UTX(bool utxEnabled, bool expectedSuccess)
        {
            decimal companyId = 1;
            int? brokerId = 2;
            decimal newLotId = 1000;
            int equityHolderId = 123;
            string prohibitLongShares = "N";

            EMS_LONG_SHARES_LOT lot = null;
            var exerciseIds = new decimal[2] { 10, 20 };
            var exerData = exerciseIds
                .Select(exerciseId =>
                {
                    return new ExerciseDataForLotCreation
                    {
                        Lot = lot,
                        EquityHolderId = equityHolderId,
                        ExerciseId = exerciseId,
                        ExerciseDate = DateTime.Now,
                        ShareElection = "HR",
                        CompanyId = companyId,
                        GrantPaymentMethod = "STC",
                        TaxPaymentMethod = "STC",
                        ProhibitLotCreation = prohibitLongShares,
                        OptionTypeCode = "I",
                        LastModUserId = 1,
                        MarketPrice = 100,
                        SecurityId = 1,
                        SharesExercised = 50,
                        SharesSwapTotal = 0,
                        SharesWhTotal = 0,
                        Status = "T",
                        TradePrice = 100
                    };
                })
                .ToArray();

            var brokerRepoSub = Substitute.For<IBrokerRepository>();
            brokerRepoSub.GetAccountNumberAndAdvisorId(brokerId.GetValueOrDefault(), equityHolderId)
                .Returns(new EquityHolderAccountAndAdvisorId
                {
                    AccountNumber = "test 123"
                });
            brokerRepoSub.GetBrokerId(decimal.ToInt32(companyId)).Returns(brokerId.GetValueOrDefault());
            var dbCtx = Substitute.For<IOracleContext>();
            dbCtx.SaveChanges().Returns(exerciseIds.Length);

            var featureRepoSub = Substitute.For<IFeatureRepository>();
            featureRepoSub.IsFeatureEnabled(BusinessLogic.Features.Enums.FeatureCode.LongShares, companyId.ToInt())
                .Returns(new BusinessLogic.Features.IsFeatureEnabledResult(null, true, true, new List<int>()));

            featureRepoSub.IsFeatureEnabled(BusinessLogic.Features.Enums.FeatureCode.UniversalTransactionInterface, companyId.ToInt())
                .Returns(new BusinessLogic.Features.IsFeatureEnabledResult(null, utxEnabled, true, new List<int>()));

            var uut = CreateLongSharesRepoPartialMock(brokerRepository: brokerRepoSub, dbCtx: dbCtx, featureRepo: featureRepoSub);
            uut.WhenForAnyArgs(ls => ls.AddLot(Arg.Any<EMS_LONG_SHARES_LOT>())).DoNotCallBase();
            uut.AddLot(Arg.Any<EMS_LONG_SHARES_LOT>()).Returns(newLotId);

            uut.WhenForAnyArgs(ls => ls.GetExerciseDataForLotCreation(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<decimal[]>())).DoNotCallBase();
            uut.GetExerciseDataForLotCreation(decimal.ToInt32(companyId), equityHolderId, Arg.Any<decimal[]>()).Returns(exerData);

            var actual = uut.CreateLotFromPptExercise(
                new CreateLongShareLotDto { exerciseIds = exerciseIds }, companyId.ToInt(), equityHolderId);

            Assert.NotNull(actual);
            Assert.Equal(expectedSuccess, actual.Successful);

            if (expectedSuccess)
            {
                Assert.Equal(exerciseIds.Length, actual.CreatedIds.Count());
                Assert.Equal(exerciseIds.Length, actual.RecordsChanged);
                Assert.Empty(actual.Errors);
                Assert.Empty(actual.Messages);
                Assert.Empty(actual.Warnings);
                dbCtx.Received(1).SaveChanges();
            }
            else
            {
                Assert.Empty(actual.CreatedIds);
                Assert.Equal(0, actual.RecordsChanged);
                Assert.NotEmpty(actual.Errors);
                Assert.Empty(actual.Messages);
                Assert.Empty(actual.Warnings);
                dbCtx.DidNotReceive().SaveChanges();
            }
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData("T", "WHTC", "WHTC", "I", false)]
        [InlineData("T", "CASH", "WHTC", "I", false)]
        [InlineData("T", "WHTC", "CASH", "I", false)]
        [InlineData("T", "PROCEEDS", "PROCEEDS", "I", false)]
        [InlineData("E", "CASH", "CASH", "I", false)]
        [InlineData("T", "CASH", "CASH", "I", true)]
        public void CreateLotFromPptExercise_PartialSuccess(
           string status, string gpm, string tpm, string optCode, bool hasLot)
        {
            decimal companyId = 1;
            int? brokerId = 2;
            int savedRecords = 1;
            decimal newLotId = 1000;
            int equityHolderId = 123;
            string prohibitLongShares = "N";
            decimal exerciseId = 10;

            EMS_LONG_SHARES_LOT lot = hasLot ? new EMS_LONG_SHARES_LOT { LOTID = 555 } : null;
            var exerData = new[] {
                new ExerciseDataForLotCreation
                {
                    Lot = lot,
                    EquityHolderId = equityHolderId,
                    ExerciseId = exerciseId,
                    ExerciseDate = DateTime.Now,
                    ShareElection = "HA",
                    CompanyId = companyId,
                    GrantPaymentMethod = gpm,
                    TaxPaymentMethod = tpm,
                    ProhibitLotCreation = prohibitLongShares,
                    OptionTypeCode = optCode,
                    LastModUserId = 1,
                    MarketPrice = 100,
                    SecurityId = 1,
                    SharesExercised = 50,
                    SharesSwapTotal = 0,
                    SharesWhTotal = 0,
                    Status = status,
                    TradePrice = 100
                }
            };

            var brokerRepoSub = Substitute.For<IBrokerRepository>();
            brokerRepoSub.GetBrokerId(decimal.ToInt32(companyId)).Returns(brokerId.GetValueOrDefault());
            brokerRepoSub.GetAccountNumberAndAdvisorId(brokerId.GetValueOrDefault(), equityHolderId)
                .Returns(new EquityHolderAccountAndAdvisorId
                {
                    AccountNumber = "test123"
                });
            var dbCtx = Substitute.For<IOracleContext>();
            dbCtx.SaveChanges().Returns(savedRecords);

            var featureRepoSub = Substitute.For<IFeatureRepository>();
            featureRepoSub.IsFeatureEnabled(BusinessLogic.Features.Enums.FeatureCode.LongShares, companyId.ToInt())
                .Returns(new BusinessLogic.Features.IsFeatureEnabledResult(null, true, true, new List<int>()));

            var uut = CreateLongSharesRepoPartialMock(brokerRepository: brokerRepoSub, dbCtx: dbCtx, featureRepo: featureRepoSub);
            uut.WhenForAnyArgs(ls => ls.AddLot(Arg.Any<EMS_LONG_SHARES_LOT>())).DoNotCallBase();
            uut.AddLot(Arg.Any<EMS_LONG_SHARES_LOT>()).Returns(newLotId);

            uut.WhenForAnyArgs(ls => ls.GetExerciseDataForLotCreation(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<decimal[]>())).DoNotCallBase();
            uut.GetExerciseDataForLotCreation(decimal.ToInt32(companyId), equityHolderId, Arg.Any<decimal[]>()).Returns(exerData);

            var actual = uut.CreateLotFromPptExercise(
                new CreateLongShareLotDto { exerciseIds = new decimal[1] { exerciseId } }, companyId.ToInt(), equityHolderId);

            Assert.NotNull(actual);
            Assert.True(actual.Successful);
            Assert.Equal(0, actual.RecordsChanged);
            Assert.Empty(actual.CreatedIds);
            Assert.Empty(actual.Errors);
            Assert.Empty(actual.Messages);
            Assert.NotEmpty(actual.Warnings);
            dbCtx.Received(0).SaveChanges();
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(false, "test", "T", "LOAN", "LOAN", "I", false, false)]
        [InlineData(true, null, "T", "LOAN", "LOAN", "I", false, false)]
        [InlineData(true, "test", "T", "LOAN", "LOAN", "I", false, true)]
        public void CreateLotFromPptExercise_Failure(
            bool featureEnabled, string accNum, string status, string gpm, string tpm, string optCode, bool hasLot, bool prohibitLs)
        {
            decimal companyId = 1;
            int? brokerId = 2;
            int savedRecords = 1;
            decimal newLotId = 1000;
            int equityHolderId = 123;
            string prohibitLongShares = prohibitLs ? "Y" : "N";
            decimal exerciseId = 10;

            EMS_LONG_SHARES_LOT lot = hasLot ? new EMS_LONG_SHARES_LOT { LOTID = 555 } : null;
            var exerData = new[] {
                new ExerciseDataForLotCreation
                {
                    Lot = lot,
                    EquityHolderId = equityHolderId,
                    ExerciseId = exerciseId,
                    ExerciseDate = DateTime.Now,
                    ShareElection = "HA",
                    CompanyId = companyId,
                    GrantPaymentMethod = gpm,
                    TaxPaymentMethod = tpm,
                    ProhibitLotCreation = prohibitLongShares,
                    OptionTypeCode = optCode,
                    LastModUserId = 1,
                    MarketPrice = 100,
                    SecurityId = 1,
                    SharesExercised = 50,
                    SharesSwapTotal = 0,
                    SharesWhTotal = 0,
                    Status = status,
                    TradePrice = 100
                }
            };

            var brokerRepoSub = Substitute.For<IBrokerRepository>();
            brokerRepoSub.GetBrokerId(decimal.ToInt32(companyId)).Returns(brokerId.GetValueOrDefault());
            brokerRepoSub.GetAccountNumberAndAdvisorId(brokerId.GetValueOrDefault(), equityHolderId)
                .Returns(new EquityHolderAccountAndAdvisorId
                {
                    AccountNumber = accNum
                });
            var dbCtx = Substitute.For<IOracleContext>();
            dbCtx.SaveChanges().Returns(savedRecords);

            var featureRepoSub = Substitute.For<IFeatureRepository>();
            featureRepoSub.IsFeatureEnabled(BusinessLogic.Features.Enums.FeatureCode.LongShares, companyId.ToInt())
                .Returns(new BusinessLogic.Features.IsFeatureEnabledResult(null, featureEnabled, true, new List<int>()));

            var uut = CreateLongSharesRepoPartialMock(brokerRepository: brokerRepoSub, dbCtx: dbCtx, featureRepo: featureRepoSub);
            uut.WhenForAnyArgs(ls => ls.AddLot(Arg.Any<EMS_LONG_SHARES_LOT>())).DoNotCallBase();
            uut.AddLot(Arg.Any<EMS_LONG_SHARES_LOT>()).Returns(newLotId);

            uut.WhenForAnyArgs(ls => ls.GetExerciseDataForLotCreation(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<decimal[]>())).DoNotCallBase();
            uut.GetExerciseDataForLotCreation(decimal.ToInt32(companyId), equityHolderId, Arg.Any<decimal[]>()).Returns(exerData);

            var actual = uut.CreateLotFromPptExercise(
                new CreateLongShareLotDto { exerciseIds = new decimal[1] { exerciseId } }, companyId.ToInt(), equityHolderId);

            Assert.NotNull(actual);
            Assert.False(actual.Successful);
            Assert.Equal(0, actual.RecordsChanged);
            Assert.Empty(actual.CreatedIds);
            Assert.NotEmpty(actual.Errors);
            Assert.Empty(actual.Messages);
            Assert.Empty(actual.Warnings);
            dbCtx.Received(0).SaveChanges();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetUtxLongShareTransactionsForEquityHolder()
        {
            RoleEnum role = RoleEnum.Employee;
            int companyId = 1;
            int eqholderid = 100;

            var lotsRaw = new List<LongSharesLot>()
            {
                // LS Sale, LS Transfer Out, LS Transfer In Existing
                new LongSharesLot
                {
                    lotid = 10,
                    status = "Active",
                    availableshares = 100,
                    numberofshares = 200,
                    costbasis = 12.34m,
                    lotdate = new DateTime(2019, 10, 31),
                    sourceevent = "OptionExercise"
                },

                // LS Transfer In New
                new LongSharesLot
                {
                    lotid = 20,
                    status = "Active",
                    availableshares = 500,
                    numberofshares = 500,
                    costbasis = 123.45m,
                    lotdate = new DateTime(2020, 1, 1),
                    sourceevent = "TransferIntoPartnerAccount"
                },
            };

            var lotTransactionsRaw = new UtxLotTransactionRaw[]
            {
                // lot 10 Sale
                new UtxLotTransactionRaw
                {
                    LOTID = 10,
                    TRANSACTIONID = 333,
                    STATUS = "Completed",
                    TRANSACTIONTYPE = "Sale",
                    ORDERID = 222,
                    SALEPRICE = 30,
                    SHARESFILLED = 100,
                    SHARESREQUESTED = 100,
                    TransactionDate = new DateTime(2020, 2, 1)
                },
                // lot 10 Transfer Out
                new UtxLotTransactionRaw
                {
                    LOTID = 10,
                    TRANSACTIONID = 334,
                    STATUS = "Completed",
                    TRANSACTIONTYPE = "TransferOutOfPartnerAccount",
                    ORDERID = null,
                    SALEPRICE = null,
                    SHARESFILLED = 100,
                    SHARESREQUESTED = 0,
                    TransactionDate = new DateTime(2020, 2, 2)
                },
                // lot 10 Transfer In Existing
                new UtxLotTransactionRaw
                {
                    LOTID = 10,
                    TRANSACTIONID = 335,
                    STATUS = "Completed",
                    TRANSACTIONTYPE = "TransferIntoPartnerAccount",
                    ORDERID = null,
                    SALEPRICE = null,
                    SHARESFILLED = 100,
                    SHARESREQUESTED = 0,
                    TransactionDate = new DateTime(2020, 2, 3)
                }
            };

            var lsOrderResultSub = Substitute.For<IGetLongShareOrderResult>();
            lsOrderResultSub.BrokerOrderSettings.Returns(new CompanyBroker()); // we don't care about broker settigns
            lsOrderResultSub.LongShareOrders.Returns(new List<LongShareOrder>()
                {
                    // Lot 10 Sale
                    new LongShareOrder()
                    {
                        OrderId = 222,
                        OrderExpirationDate = new DateTime(2021, 1, 1),
                        OrderStatus = OrderStatus.Pending,
                        OrderType = OrderActionType.GoodTillCancelled,
                        CanCancelOrder = true,
                        CanChangeLimitPrice = true,
                        LimitPrice = 100,
                        FixOrderStatus = "R"
                    }
                });

            var featureRepoSub = Substitute.For<IFeatureRepository>();
            featureRepoSub.IsFeatureEnabled(BusinessLogic.Features.Enums.FeatureCode.LongShares, companyId)
                .Returns(new BusinessLogic.Features.IsFeatureEnabledResult(null, true, true, new List<int>()));
            featureRepoSub.IsFeatureEnabled(BusinessLogic.Features.Enums.FeatureCode.UniversalTransactionInterface, companyId)
                .Returns(new BusinessLogic.Features.IsFeatureEnabledResult(null, true, true, new List<int>()));

            var uut = CreateLongSharesRepoPartialMock(featureRepo: featureRepoSub);
            uut.WhenForAnyArgs(x => x.GetLongSharesRaw(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<int?>(), Arg.Any<IEnumerable<LotStatus>>(), Arg.Any<bool>())).DoNotCallBase();
            uut.GetLongSharesRaw(companyId, (int)role, eqholderid, Arg.Any<IEnumerable<LotStatus>>(), false).Returns(lotsRaw);
            uut.WhenForAnyArgs(x => x.GetEquityHolderLsTransactions(Arg.Any<int>(), Arg.Any<int>())).DoNotCallBase();
            uut.GetEquityHolderLsTransactions(companyId, eqholderid).Returns(lotTransactionsRaw);
            uut.WhenForAnyArgs(x => x.GetLongShareOrdersAndBrokerSettings(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<RoleEnum>())).DoNotCallBase();
            uut.GetLongShareOrdersAndBrokerSettings(companyId, eqholderid, role).Returns(lsOrderResultSub);

            var actual = uut.GetUtxLongShareTransactionsForEquityHolder(companyId, role, eqholderid);

            Assert.Equal(4, actual.Count());

            // Method provides no explicit sorting. order is implied by GetEquityHolderLsTransactions + GetLongSharesRaw:transferin
            // Sale Record
            var saleTrx = actual.First();
            Assert.Equal(10, saleTrx.LotId);
            Assert.Equal(333, saleTrx.TransactionId);
            Assert.Equal(LSTransactionType.Sale, saleTrx.TransactionType);
            Assert.Equal(OrderStatus.Pending, saleTrx.OrderStatus);
            Assert.Equal(OrderActionType.GoodTillCancelled, saleTrx.OrderType);
            Assert.Equal(100, saleTrx.LimitPrice);
            Assert.Equal("R", saleTrx.FixOrderStatus);
            Assert.Equal(100, saleTrx.SharesRequested);
            Assert.Equal(100, saleTrx.SharesFilled);
            Assert.Equal(LSTransactionStatus.Completed, saleTrx.TransactionStatus);
            Assert.Equal(100, saleTrx.AvailableShares);
            Assert.Equal(200, saleTrx.LotShares);
            Assert.Equal(12.34m, saleTrx.CostBasis);
            Assert.True(saleTrx.CanCancel);
            Assert.True(saleTrx.CanChangeLimitPrice);

            // Transfer Out
            var transferOut = actual.Skip(1).First();
            Assert.Equal(10, transferOut.LotId);
            Assert.Equal(334, transferOut.TransactionId);
            Assert.Equal(LSTransactionType.TransferOutOfPartnerAccount, transferOut.TransactionType);
            Assert.Null(transferOut.OrderStatus);
            Assert.Null(transferOut.OrderType);
            Assert.Null(transferOut.LimitPrice);
            Assert.Null(transferOut.FixOrderStatus);
            Assert.Equal(100, transferOut.SharesRequested);
            Assert.Equal(100, transferOut.SharesFilled);
            Assert.Equal(LSTransactionStatus.Completed, transferOut.TransactionStatus);
            Assert.Equal(100, transferOut.AvailableShares);
            Assert.Equal(200, transferOut.LotShares);
            Assert.Equal(12.34m, transferOut.CostBasis);
            Assert.False(transferOut.CanCancel);
            Assert.False(transferOut.CanChangeLimitPrice);

            // Transfer Into New Existing
            var transferIn = actual.Skip(2).First();
            Assert.Equal(10, transferIn.LotId);
            Assert.Equal(335, transferIn.TransactionId);
            Assert.Equal(LSTransactionType.TransferIntoPartnerAccount, transferIn.TransactionType);
            Assert.Null(transferIn.OrderStatus);
            Assert.Null(transferIn.OrderType);
            Assert.Null(transferIn.LimitPrice);
            Assert.Null(transferIn.FixOrderStatus);
            Assert.Equal(100, transferIn.SharesRequested);
            Assert.Equal(100, transferIn.SharesFilled);
            Assert.Equal(LSTransactionStatus.Completed, transferIn.TransactionStatus);
            Assert.Equal(100, transferIn.AvailableShares);
            Assert.Equal(200, transferIn.LotShares);
            Assert.Equal(12.34m, transferIn.CostBasis);
            Assert.False(transferIn.CanCancel);
            Assert.False(transferIn.CanChangeLimitPrice);

            // Transfer Into New Record
            var newLotTrx = actual.Last();
            Assert.Equal(20, newLotTrx.LotId);
            Assert.Equal(20, newLotTrx.TransactionId);
            Assert.Equal(LSTransactionType.TransferIntoNewLot, newLotTrx.TransactionType);
            Assert.Null(newLotTrx.OrderStatus);
            Assert.Null(newLotTrx.OrderType);
            Assert.Null(newLotTrx.LimitPrice);
            Assert.Null(newLotTrx.FixOrderStatus);
            Assert.Equal(500, newLotTrx.SharesRequested);
            Assert.Equal(500, newLotTrx.SharesFilled);
            Assert.Equal(LSTransactionStatus.Completed, newLotTrx.TransactionStatus);
            Assert.Equal(500, newLotTrx.AvailableShares);
            Assert.Equal(500, newLotTrx.LotShares);
            Assert.Equal(123.45m, newLotTrx.CostBasis);
            Assert.False(newLotTrx.CanCancel);
            Assert.False(newLotTrx.CanChangeLimitPrice);

            featureRepoSub.Received(1).IsFeatureEnabled(BusinessLogic.Features.Enums.FeatureCode.LongShares, companyId);
            featureRepoSub.Received(1).IsFeatureEnabled(BusinessLogic.Features.Enums.FeatureCode.UniversalTransactionInterface, companyId);
            uut.Received(1).GetLongSharesRaw(companyId, (int)role, eqholderid, Arg.Any<IEnumerable<LotStatus>>(), false);
            uut.Received(1).GetEquityHolderLsTransactions(companyId, eqholderid);
            uut.Received(1).GetLongShareOrdersAndBrokerSettings(companyId, eqholderid, role);
        }

        [Theory]
        // qualified espp
        [InlineData(LotSource.ESPP, "Aug 2, 2020", 11, ESPPPlanGrantDateDefinition.EnrollmentDate, true, "Jan 1, 2015", "Jan 1, 2016", "Jan 1, 2017", null, null, null, "Aug 2, 2021")]
        [InlineData(LotSource.ESPP, "Aug 2, 2016", 22, ESPPPlanGrantDateDefinition.EnrollmentDate, true, "Jan 1, 2015", "Jan 1, 2016", "Jan 1, 2017", null, null, null, "Jan 1, 2018")]
        [InlineData(LotSource.ESPP, "Aug 2, 2016", 44, ESPPPlanGrantDateDefinition.BeginningofPurchasePeriod, true, "Jan 1, 2015", "Jan 1, 2016", "Jan 1, 2017", null, null, null, "Jan 1, 2019")]
        [InlineData(LotSource.ESPP, "Aug 2, 2015", 55, ESPPPlanGrantDateDefinition.BeginningofOfferingPeriod, true, "Jan 1, 2015", "Jan 1, 2016", "Jan 1, 2017", null, null, null, "Jan 1, 2017")]
        // non-qualified espp
        [InlineData(LotSource.ESPP, "Aug 2, 2016", 66, ESPPPlanGrantDateDefinition.EnrollmentDate, false, "Jan 1, 2015", "Jan 1, 2016", "Jan 1, 2017", 7, "May 31, 2020", "ISO", null)]
        // qualified exercise
        [InlineData(LotSource.OptionExercise, "Aug 2, 2020", null, null, null, null, null, null, 111, "Jan 1, 2017", "ISO", "Aug 2, 2021")]
        [InlineData(LotSource.OptionExercise, "Aug 2, 2020", null, null, null, null, null, null, 222, "Jan 1, 2017", "I", "Aug 2, 2021")]
        [InlineData(LotSource.OptionExercise, "Aug 2, 2017", null, null, null, null, null, null, 444, "Jan 1, 2017", "ISO", "Jan 1, 2019")]
        [InlineData(LotSource.OptionExercise, "Aug 2, 2017", null, null, null, null, null, null, 555, "Jan 1, 2017", "I", "Jan 1, 2019")]
        // non-qualified exercises
        [InlineData(LotSource.OptionExercise, "Aug 2, 2020", null, null, null, null, null, null, 333, "Jan 1, 2017", "NQSO", null)]
        [InlineData(LotSource.OptionExercise, "Aug 2, 2017", null, null, null, null, null, null, 666, "Jan 1, 2017", "NQSO", null)]
        [InlineData(LotSource.OptionExercise, "Aug 2, 2017", null, null, null, null, null, null, 777, "Jan 1, 2017", "SSAR", null)]
        [InlineData(LotSource.OptionExercise, "Aug 2, 2017", null, null, null, null, null, null, 888, "Jan 1, 2017", "CSAR", null)]
        [InlineData(LotSource.OptionExercise, "Aug 2, 2017", null, null, null, null, null, null, 999, "Jan 1, 2017", "PNQ", null)]
        [InlineData(LotSource.OptionExercise, "Aug 2, 2017", 123, ESPPPlanGrantDateDefinition.EnrollmentDate, false, "Jan 1, 2015", "Jan 1, 2016", "Jan 1, 2017", 5, "Jan 1, 2017", "PNQ", null)]
        // other sources, no dd dates
        [InlineData(LotSource.RSRelease, "Aug 2, 2020", null, null, null, null, null, null, null, null, null, null)]
        [InlineData(LotSource.Dividend, "Aug 2, 2020", null, null, null, null, null, null, null, null, null, null)]
        [InlineData(LotSource.TransferIntoPartnerAccount, "Aug 2, 2020", null, null, null, null, null, null, null, null, null, null)]
        [InlineData(LotSource.Other, "Aug 2, 2020", null, null, null, null, null, null, null, null, null, null)]
        [InlineData(LotSource.RSRelease, "Aug 2, 2020", 111, ESPPPlanGrantDateDefinition.EnrollmentDate, true, "Jan 1, 2020", "Jan 1, 2020", "Jan 1, 2020", 123, "Jan 1, 2020", "I", null)]
        [Trait("TestCategory", "UnitTest")]
        public void GetDisqualifyingDateForLotLkp(
            LotSource lotSource, string lotDateStr, int? emplTrxId, ESPPPlanGrantDateDefinition? esppGrandDateDef, bool? qualified423,
            string opDateStr, string enrollDateStr, string ppDateStr, int? exerciseId, string grantDateStr, string grantType, string expectedDdQdDateStr)
        {
            DateTime? opDate = string.IsNullOrEmpty(opDateStr) ? (DateTime?)null : DateTime.Parse(opDateStr);
            DateTime? enrollDate = string.IsNullOrEmpty(enrollDateStr) ? (DateTime?)null : DateTime.Parse(enrollDateStr);
            DateTime? ppDate = string.IsNullOrEmpty(ppDateStr) ? (DateTime?)null : DateTime.Parse(ppDateStr);
            DateTime? grantDate = string.IsNullOrEmpty(grantDateStr) ? (DateTime?)null : DateTime.Parse(grantDateStr);
            DateTime? lotDate = string.IsNullOrEmpty(lotDateStr) ? (DateTime?)null : DateTime.Parse(lotDateStr);
            decimal lotId = 11;
            decimal eqHolderId = 100;

            IOracleContext oracleContextMock = Substitute.For<IOracleContext>();
            var empTrxData = new List<ESPP_EMPLOYEE_TRANSACTION>()
            {
                new ESPP_EMPLOYEE_TRANSACTION()
                {
                    ESPP_PURCHASE_PERIOD = new ESPP_PURCHASE_PERIOD
                    {
                        ESPP_OFFERING_PERIOD = new ESPP_OFFERING_PERIOD
                        {
                            ESPP_PLAN = new ESPP_PLAN(),
                            ESPP_EMPLOYEE_ENROLLMENT = new List<ESPP_EMPLOYEE_ENROLLMENT>()
                        }
                    }
                },

                new ESPP_EMPLOYEE_TRANSACTION
                {
                    EMPLOYEETRANSACTIONID = emplTrxId,
                    EQUITYHOLDERID = eqHolderId,
                    ESPP_PURCHASE_PERIOD = new ESPP_PURCHASE_PERIOD
                    {
                        PERIODBEGINDATE = ppDate,
                        ESPP_OFFERING_PERIOD = new ESPP_OFFERING_PERIOD
                        {
                            OFFERINGBEGINDATE = opDate,
                            ESPP_PLAN = new ESPP_PLAN
                            {
                                GRANTDATEDEF = esppGrandDateDef.HasValue ?
                                    decimal.Parse(new ESPPEnumTranslator().TranslatePlanGrantDateDefinition(esppGrandDateDef.Value)): (decimal?)null,
                                QUALIFIED423PLAN = qualified423.GetValueOrDefault() ? "Y" : "N"
                            },
                            ESPP_EMPLOYEE_ENROLLMENT = new List<ESPP_EMPLOYEE_ENROLLMENT>
                            {
                                new ESPP_EMPLOYEE_ENROLLMENT
                                {
                                    EQUITYHOLDERID = eqHolderId,
                                    ENROLLMENTSTATUS = "Y",
                                    GRANTDATE = enrollDate
                                },
                                new ESPP_EMPLOYEE_ENROLLMENT
                                {
                                    EQUITYHOLDERID = eqHolderId,
                                    ENROLLMENTSTATUS = "N",
                                    GRANTDATE = new DateTime(2000, 1, 1)
                                }
                            }
                        }
                    }
                }
            };
            oracleContextMock.WithMockData(x => x.ESPP_EMPLOYEE_TRANSACTIONS, empTrxData);

            var exercises = new List<BS__EMS_STOCK_OPTION_EXERCISE>()
            {
                new BS__EMS_STOCK_OPTION_EXERCISE()
                {
                    BS__EMS_OPTION_GRANT = new Entities.Awards.BS__EMS_OPTION_GRANT()
                },
                new BS__EMS_STOCK_OPTION_EXERCISE()
                {
                    EXERCISEID = exerciseId.HasValue ? (decimal)exerciseId : -1,
                    BS__EMS_OPTION_GRANT = new Entities.Awards.BS__EMS_OPTION_GRANT()
                    {
                        GRANTDATE = grantDate,
                        OPTIONTYPECODE = grantType
                    }
                },
            };
            oracleContextMock.WithMockData(x => x.BS__EMS_STOCK_OPTION_EXERCISES, exercises);

            var lots = new List<EMS_LONG_SHARES_LOT>()
            {
                new EMS_LONG_SHARES_LOT(),
                new EMS_LONG_SHARES_LOT()
                {
                    LOTID = lotId,
                    LOTDATE = lotDate,
                    ACQUISITIONSOURCE = new LongSharesEnumTranslator().TranslateLotSource(lotSource),
                    EXERCISEID = exerciseId,
                    EMPLOYEETRANSACTIONID = emplTrxId
                }
            };
            oracleContextMock.WithMockData(x => x.EMS_LONG_SHARES_LOTS, lots);

            var uut = CreateLongSharesRepoPartialMock(dbCtx: oracleContextMock);
            var actual = uut.GetLotsDisqualifyingBeforeDatesLookup(lotId);

            if (string.IsNullOrEmpty(expectedDdQdDateStr))
            {
                Assert.Empty(actual);
            }
            else
            {
                Assert.Single(actual);
                DateTime expectedDate = DateTime.Parse(expectedDdQdDateStr);
                Assert.Equal(expectedDate, actual[lotId]);
            }

            oracleContextMock.ESPP_EMPLOYEE_TRANSACTIONS.Received(1).AsNoTracking();
            oracleContextMock.BS__EMS_STOCK_OPTION_EXERCISES.Received(1).AsNoTracking();
            oracleContextMock.EMS_LONG_SHARES_LOTS.Received(1).AsNoTracking();
        }

        [Theory]
        [InlineData(2020, 2021, false)]
        [InlineData(2021, 2020, true)]
        [Trait("TestCategory", "UnitTest")]
        public void SetDDBeforeDate(int ddBeforeYear, int todayYear, bool expectedDdFlag)
        {
            var trx = new[]
            {
                new UtxLotTransaction()
                {
                    LotId = 1
                },
                new UtxLotTransaction()
                {
                    LotId = 2
                },
            };
            var ddBeforeDate = new DateTime(ddBeforeYear, 1, 1);
            var ddLkp = new Dictionary<decimal, DateTime>()
            {
                {1, ddBeforeDate },
                {2, ddBeforeDate },
            };

            var uut = CreateLongSharesRepoPartialMock();
            uut.WhenForAnyArgs(x => x.GetLotsDisqualifyingBeforeDatesLookup(Arg.Any<decimal[]>())).DoNotCallBase();
            uut.WhenForAnyArgs(x => x.GetToday()).DoNotCallBase();

            uut.GetLotsDisqualifyingBeforeDatesLookup(1, 2).Returns(ddLkp);
            uut.GetToday().Returns(new DateTime(todayYear, 2, 2));

            uut.SetDDBeforeDate(trx);

            Assert.Equal(2, trx.Length);
            Assert.True(trx.All(t => t.DisqualifyingDispositionBeforeDate == ddBeforeDate));
            Assert.True(trx.All(t => t.IsDisqualifyingDisposition == expectedDdFlag));
            uut.Received(1).GetLotsDisqualifyingBeforeDatesLookup(1, 2);
            uut.Received(1).GetToday();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetUtxLotSaleTransactions_NonHistoric()
        {
            int companyId = 1;
            int eqHolderId = 10;
            int orderId = 100;

            var trx = new List<EMS_LONG_SHARES_TRANSACTION>()
            {
                // non-matching
                new EMS_LONG_SHARES_TRANSACTION()
                {
                    EMS_LONG_SHARES_LOT = new EMS_LONG_SHARES_LOT(),
                    TRANSACTIONTYPE = "Sale"
                },
                new EMS_LONG_SHARES_TRANSACTION()
                {
                    ORDERID = orderId,
                    LOTID = -1,
                    TRANSACTIONID = -1,
                    EMS_LONG_SHARES_LOT = new EMS_LONG_SHARES_LOT()
                    {
                        LOTID = -1,
                        EQUITYHOLDERID = -1,
                        COMPANYID = -1
                    },
                    EMS_ORDER = new EMS_ORDER()
                    {
                        ORDERID = orderId,
                        STATUS = "Completed"
                    },
                    TRANSACTIONTYPE = "Sale"
                },
                // matching
                new EMS_LONG_SHARES_TRANSACTION()
                {
                    ORDERID = orderId,
                    LOTID = 1000,
                    TRANSACTIONID = 999,
                    EMS_LONG_SHARES_LOT = new EMS_LONG_SHARES_LOT()
                    {
                        LOTID = 1000,
                        EQUITYHOLDERID = eqHolderId,
                        COMPANYID = companyId
                    },
                    EMS_ORDER = new EMS_ORDER()
                    {
                        ORDERID = orderId,
                        STATUS = "Completed"
                    },
                    TRANSACTIONTYPE = "Sale"
                },
            };

            var ctxSub = Substitute.For<IOracleContext>();
            ctxSub.WithMockData(x => x.EMS_LONG_SHARES_TRANSACTIONS, trx);

            var uut = CreateLongSharesRepoPartialMock(dbCtx: ctxSub);
            uut.WhenForAnyArgs(x => x.LongSharesAndUtxEnabledForParticipant(Arg.Any<int>())).DoNotCallBase();
            uut.WhenForAnyArgs(x => x.GetLotsDisqualifyingBeforeDatesLookup(Arg.Any<decimal[]>())).DoNotCallBase();
            uut.WhenForAnyArgs(x => x.GetToday()).DoNotCallBase();

            uut.LongSharesAndUtxEnabledForParticipant(companyId).Returns(true);
            uut.GetToday().Returns(new DateTime(2020, 1, 1));
            uut.GetLotsDisqualifyingBeforeDatesLookup(new[] { 1000m }).Returns(new Dictionary<decimal, DateTime>());

            var actual = uut.GetUtxLotSaleTransactions(eqHolderId, companyId, orderId, false);

            Assert.NotNull(actual);
            Assert.Single(actual);
            Assert.Equal(1000, actual[0].LotId);
            Assert.Equal(999, actual[0].TransactionId);
            uut.Received(1).LongSharesAndUtxEnabledForParticipant(companyId);
            uut.Received(1).GetLotsDisqualifyingBeforeDatesLookup(new[] { 1000m });
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetUtxLotSaleTransactions_Historic()
        {
            int companyId = 1;
            int eqHolderId = 10;
            int orderId = 100;
            int trxId = 100;

            var trx = new List<EMS_LONG_SHARES_TRANSACTION>()
            {
                // non-matching
                new EMS_LONG_SHARES_TRANSACTION()
                {
                    ORDERID = orderId,
                    LOTID = 1,
                    TRANSACTIONID = 123,
                    EMS_LONG_SHARES_LOT = new EMS_LONG_SHARES_LOT()
                    {
                        LOTID = 1,
                        EQUITYHOLDERID = eqHolderId,
                        COMPANYID = companyId
                    },
                    EMS_ORDER = new EMS_ORDER()
                    {
                        ORDERID = orderId,
                        STATUS = "Completed"
                    },
                    TRANSACTIONTYPE = "Sale"
                },
                new EMS_LONG_SHARES_TRANSACTION()
                {
                    ORDERID = null,
                    LOTID = -1,
                    TRANSACTIONID = -1,
                    EMS_LONG_SHARES_LOT = new EMS_LONG_SHARES_LOT()
                    {
                        LOTID = -1,
                        EQUITYHOLDERID = eqHolderId,
                        COMPANYID = companyId
                    },
                    EMS_ORDER = null,
                    TRANSACTIONTYPE = "Sale"
                },
                // matching
                new EMS_LONG_SHARES_TRANSACTION()
                {
                    ORDERID = null,
                    LOTID = 1000,
                    TRANSACTIONID = trxId,
                    EMS_LONG_SHARES_LOT = new EMS_LONG_SHARES_LOT()
                    {
                        LOTID = 1000,
                        EQUITYHOLDERID = eqHolderId,
                        COMPANYID = companyId
                    },
                    EMS_ORDER = null,
                    TRANSACTIONTYPE = "Sale"
                },
            };

            var ctxSub = Substitute.For<IOracleContext>();
            ctxSub.WithMockData(x => x.EMS_LONG_SHARES_TRANSACTIONS, trx);

            var uut = CreateLongSharesRepoPartialMock(dbCtx: ctxSub);
            uut.WhenForAnyArgs(x => x.LongSharesAndUtxEnabledForParticipant(Arg.Any<int>())).DoNotCallBase();
            uut.WhenForAnyArgs(x => x.GetLotsDisqualifyingBeforeDatesLookup(Arg.Any<decimal[]>())).DoNotCallBase();
            uut.WhenForAnyArgs(x => x.GetToday()).DoNotCallBase();

            uut.LongSharesAndUtxEnabledForParticipant(companyId).Returns(true);
            uut.GetToday().Returns(new DateTime(2020, 1, 1));
            uut.GetLotsDisqualifyingBeforeDatesLookup(new[] { 1000m }).Returns(new Dictionary<decimal, DateTime>());

            var actual = uut.GetUtxLotSaleTransactions(eqHolderId, companyId, trxId, true);

            Assert.NotNull(actual);
            Assert.Single(actual);
            Assert.Equal(1000, actual[0].LotId);
            Assert.Equal(trxId, actual[0].TransactionId);
            uut.Received(1).LongSharesAndUtxEnabledForParticipant(companyId);
            uut.Received(1).GetLotsDisqualifyingBeforeDatesLookup(new[] { 1000m });
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetUtxLotTransferInOutTransactions()
        {
            int companyId = 1;
            int eqHolderId = 10;
            int trxId = 100;

            var trx = new List<EMS_LONG_SHARES_TRANSACTION>()
            {
                // non-matching
                new EMS_LONG_SHARES_TRANSACTION()
                {
                    EMS_LONG_SHARES_LOT = new EMS_LONG_SHARES_LOT()
                },
                // matching
                new EMS_LONG_SHARES_TRANSACTION()
                {
                    LOTID = 1000,
                    TRANSACTIONID = trxId,
                    EMS_LONG_SHARES_LOT = new EMS_LONG_SHARES_LOT()
                    {
                        LOTID = 1000,
                        EQUITYHOLDERID = eqHolderId,
                        COMPANYID = companyId
                    }
                },
            };

            var ctxSub = Substitute.For<IOracleContext>();
            ctxSub.WithMockData(x => x.EMS_LONG_SHARES_TRANSACTIONS, trx);

            var uut = CreateLongSharesRepoPartialMock(dbCtx: ctxSub);
            uut.WhenForAnyArgs(x => x.LongSharesAndUtxEnabledForParticipant(Arg.Any<int>())).DoNotCallBase();
            uut.WhenForAnyArgs(x => x.GetLotsDisqualifyingBeforeDatesLookup(Arg.Any<decimal[]>())).DoNotCallBase();
            uut.WhenForAnyArgs(x => x.GetToday()).DoNotCallBase();

            uut.LongSharesAndUtxEnabledForParticipant(companyId).Returns(true);

            var actual = uut.GetUtxLotTransferInOutTransactions(eqHolderId, companyId, trxId);

            Assert.NotNull(actual);
            Assert.Single(actual);
            Assert.Equal(1000, actual[0].LotId);
            Assert.Equal(trxId, actual[0].TransactionId);
            uut.Received(1).LongSharesAndUtxEnabledForParticipant(companyId);
            uut.Received(0).GetLotsDisqualifyingBeforeDatesLookup(Arg.Any<decimal[]>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void GetUtxLotTransferInNewLotTransactions()
        {
            int companyId = 1;
            int eqHolderId = 10;
            int trxId = 100;

            var trx = new List<EMS_LONG_SHARES_LOT>()
            {
                // non-matching
                new EMS_LONG_SHARES_LOT(),
                // matching
                new EMS_LONG_SHARES_LOT()
                {
                    LOTID = trxId,
                    EQUITYHOLDERID = eqHolderId,
                    COMPANYID = companyId
                },
            };

            var ctxSub = Substitute.For<IOracleContext>();
            ctxSub.WithMockData(x => x.EMS_LONG_SHARES_LOTS, trx);

            var uut = CreateLongSharesRepoPartialMock(dbCtx: ctxSub);
            uut.WhenForAnyArgs(x => x.LongSharesAndUtxEnabledForParticipant(Arg.Any<int>())).DoNotCallBase();
            uut.WhenForAnyArgs(x => x.GetLotsDisqualifyingBeforeDatesLookup(Arg.Any<decimal[]>())).DoNotCallBase();
            uut.WhenForAnyArgs(x => x.GetToday()).DoNotCallBase();

            uut.LongSharesAndUtxEnabledForParticipant(companyId).Returns(true);

            var actual = uut.GetUtxLotTransferInNewLotTransactions(eqHolderId, companyId, trxId);

            Assert.NotNull(actual);
            Assert.Single(actual);
            Assert.Equal(trxId, actual[0].LotId);
            Assert.Equal(trxId, actual[0].TransactionId);
            uut.Received(1).LongSharesAndUtxEnabledForParticipant(companyId);
            uut.Received(0).GetLotsDisqualifyingBeforeDatesLookup(Arg.Any<decimal[]>());
        }

        /// <summary>
        /// Cases that should create Lot from the completed exercises after daily job has executed
        /// </summary>
        /// <param name="pm"></param>
        /// <param name="sharesExercised"></param>
        /// <param name="filled"></param>
        /// <param name="expectedLotShares"></param>
        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData("PROCEEDS", 10, 10, 10)]
        [InlineData("STC", 100, 10, 100)]
        public void GenerateLotsFromFilledOptionExerciseOrders(string pm, decimal sharesExercised, decimal filledQty, decimal expectedLotShares)
        {
            int companyId = 1;
            int partnerId = 3;
            decimal eqHolderId = 5;
            int brokerId = 7;
            decimal securityId = 9;
            decimal newLotId = 10;
            decimal orderId = 15;
            decimal exerciseId = 20;
            decimal filledPrice = 123.45m;
            decimal grantPrice = 50.45m;

            var prtnIntRepoSub = Substitute.For<IPartnerIntegrationRepository>();
            prtnIntRepoSub.GetAllPartners().Returns(new List<Partner>()
            {
                new Partner()
                {
                    CompanyId = brokerId,
                    Id = partnerId,
                }
            });

            var featureRepoSub = Substitute.For<IFeatureRepository>();
            featureRepoSub.IsFeatureEnabled(BusinessLogic.Features.Enums.FeatureCode.LongShares, companyId)
                .Returns(new BusinessLogic.Features.IsFeatureEnabledResult(new BusinessLogic.Features.Feature(), true, true, new List<int>() { partnerId }));

            var ctxSub = Substitute.For<IOracleContext>();
            ctxSub.WithMockData(ctx => ctx.EMS_ORDERS, new List<EMS_ORDER>()
            {
                new EMS_ORDER()
                {
                    EMS_FIX_ORDER = new EMS_FIX_ORDER()
                    { }
                },
                new EMS_ORDER()
                {
                    ORDERID = orderId,
                    EXERCISEID = exerciseId,
                    STATUS = "F",
                    STATUSLASTUPDATED = DateTime.Now,
                    FILLEDQUANTITY = filledQty,
                    FILLEDPRICE = filledPrice,
                    BROKERID = brokerId,
                    EMS_FIX_ORDER = new EMS_FIX_ORDER()
                    {
                        TRANSACTIONDATETIME = DateTime.Now
                    }
                },
            });
            ctxSub.WithMockData(ctx => ctx.EMS_LONG_SHARES_LOTS, new List<EMS_LONG_SHARES_LOT>()
            {
                new EMS_LONG_SHARES_LOT()
                { },
            });
            ctxSub.WithMockData(ctx => ctx.BS__EMS_STOCK_OPTION_EXERCISES, new List<BS__EMS_STOCK_OPTION_EXERCISE>()
            {
                new BS__EMS_STOCK_OPTION_EXERCISE()
                {
                    BS__EMS_OPTION_GRANT = new Entities.Awards.BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = new Entities.Equityholders.EMS_EQUITYHOLDER(),
                        BS__EMS_STOCK_OPTION_PLAN = new Entities.Plans.BS__EMS_STOCK_OPTION_PLAN()
                        { }
                    },
                },

                new BS__EMS_STOCK_OPTION_EXERCISE()
                {
                    EXERCISEID = exerciseId,
                    STATUS = "T",
                    SHARESEXERCISED = sharesExercised,
                    GRANTPRICEPAYMENTMETHOD = pm,
                    TAXPAYMENTMETHOD = pm,
                    BS__EMS_OPTION_GRANT = new Entities.Awards.BS__EMS_OPTION_GRANT()
                    {
                        COMPANYID = companyId,
                        GRANTPRICE = grantPrice,
                        EQUITYHOLDERID = eqHolderId,
                        EMS_EQUITYHOLDER = new Entities.Equityholders.EMS_EQUITYHOLDER()
                        {
                            PROHIBITOPTIONLONGSHARES = "N"
                        },
                        BS__EMS_STOCK_OPTION_PLAN = new Entities.Plans.BS__EMS_STOCK_OPTION_PLAN()
                        {
                            SECURITYID = securityId
                        }
                    }
                }
            });

            var uut = CreateLongSharesRepoPartialMock(dbCtx: ctxSub, partnerIntegrationRepository: prtnIntRepoSub, featureRepo: featureRepoSub);
            uut.WhenForAnyArgs(x => x.AddLot(Arg.Any<EMS_LONG_SHARES_LOT>())).DoNotCallBase();
            uut.WhenForAnyArgs(x => x.CreateLongShareTransaction(Arg.Any<EMS_LONG_SHARES_TRANSACTION>(), Arg.Any<LSTransactionType>())).DoNotCallBase();
            uut.AddLot(Arg.Any<EMS_LONG_SHARES_LOT>()).Returns(newLotId);

            uut.GenerateLotsFromFilledOptionExerciseOrders();

            ctxSub.Received(1).SaveChanges();
            featureRepoSub.Received(1).IsFeatureEnabled(BusinessLogic.Features.Enums.FeatureCode.LongShares, companyId);

            uut.Received(1).AddLot(Arg.Is<EMS_LONG_SHARES_LOT>(l =>
                l.ACQUISITIONSOURCE == "OptionExercise" &&
                l.COMPANYID == companyId &&
                l.COSTBASIS == grantPrice &&
                l.EQUITYHOLDERID == eqHolderId &&
                l.EXERCISEID == exerciseId &&
                l.NUMBEROFSHARES == expectedLotShares &&
                l.SECURITYID == securityId &&
                l.STATUS == "Created"));

            uut.Received(1).CreateLongShareTransaction(Arg.Is<EMS_LONG_SHARES_TRANSACTION>(t =>
                t.LOTID == newLotId &&
                t.ORDERID == orderId &&
                t.SALEPRICE == filledPrice &&
                t.SHARESFILLED == filledQty &&
                t.SHARESREQUESTED == filledQty &&
                t.STATUS == "Sold"),
                LSTransactionType.Sale);
        }

        /// <summary>
        /// Cases that should NOT create Lot from the completed exercises after daily job has executed
        /// </summary>
        /// <param name="brokerAndFeatureEnabled"></param>
        /// <param name="filled"></param>
        /// <param name="exerciseStatus"></param>
        /// <param name="isTrxDateWindowValid"></param>
        /// <param name="prohibitLs"></param>
        /// <param name="hasLot"></param>
        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(true, 100, "E", true, false, false, "F")]        // exercise not T or S
        [InlineData(true, 0, "T", true, false, false, "F")]          // no filled shares
        [InlineData(true, 100, "T", false, false, false, "F")]       // outside of job's window
        [InlineData(false, 100, "T", true, false, false, "F")]       // ls disabled
        [InlineData(true, 100, "T", true, true, false, "F")]         // ls prohibited for eq holder
        [InlineData(true, 100, "T", true, false, true, "F")]         // exercise lot already exists
        [InlineData(true, 100, "T", true, false, true, "I")]         // order status not filled
        public void GenerateLotsFromFilledOptionExerciseOrders_NoLot(
            bool lsFeatureEnabled, decimal filledQty, string exerciseStatus, bool isTrxDateWindowValid, bool prohibitLs, bool hasLot, string orderStatus)
        {
            int companyId = 1;
            int partnerId = 3;
            decimal eqHolderId = 5;
            int brokerId = 7;
            decimal securityId = 9;
            decimal newLotId = 10;
            decimal orderId = 15;
            decimal exerciseId = 20;
            decimal filledPrice = 123.45m;
            decimal grantPrice = 50.45m;

            var prtnIntRepoSub = Substitute.For<IPartnerIntegrationRepository>();
            prtnIntRepoSub.GetAllPartners().Returns(new List<Partner>()
            {
                new Partner()
                {
                    CompanyId = brokerId,
                    Id = partnerId,
                }
            });

            var featureRepoSub = Substitute.For<IFeatureRepository>();
            featureRepoSub.IsFeatureEnabled(BusinessLogic.Features.Enums.FeatureCode.LongShares, companyId)
                .Returns(new BusinessLogic.Features.IsFeatureEnabledResult(new BusinessLogic.Features.Feature(), lsFeatureEnabled, true, new List<int>() { partnerId }));

            var ctxSub = Substitute.For<IOracleContext>();
            ctxSub.WithMockData(ctx => ctx.EMS_ORDERS, new List<EMS_ORDER>()
            {
                new EMS_ORDER()
                {
                    EMS_FIX_ORDER = new EMS_FIX_ORDER()
                    { }
                },
                new EMS_ORDER()
                {
                    ORDERID = orderId,
                    EXERCISEID = exerciseId,
                    STATUS = orderStatus,
                    STATUSLASTUPDATED = isTrxDateWindowValid ? DateTime.Now : DateTime.Now.AddDays(-7),
                    FILLEDQUANTITY = filledQty,
                    FILLEDPRICE = filledPrice,
                    BROKERID = brokerId,
                    EMS_FIX_ORDER = new EMS_FIX_ORDER()
                    {
                        TRANSACTIONDATETIME = isTrxDateWindowValid ? DateTime.Now : DateTime.Now.AddDays(-7)
                    }
                },
            });
            ctxSub.WithMockData(ctx => ctx.EMS_LONG_SHARES_LOTS, new List<EMS_LONG_SHARES_LOT>()
            {
                new EMS_LONG_SHARES_LOT()
                {
                    LOTID = newLotId,
                    EXERCISEID = hasLot ? exerciseId : (decimal?)null
                },
            });
            ctxSub.WithMockData(ctx => ctx.BS__EMS_STOCK_OPTION_EXERCISES, new List<BS__EMS_STOCK_OPTION_EXERCISE>()
            {
                new BS__EMS_STOCK_OPTION_EXERCISE()
                {
                    BS__EMS_OPTION_GRANT = new Entities.Awards.BS__EMS_OPTION_GRANT()
                    {
                        EMS_EQUITYHOLDER = new Entities.Equityholders.EMS_EQUITYHOLDER(),
                        BS__EMS_STOCK_OPTION_PLAN = new Entities.Plans.BS__EMS_STOCK_OPTION_PLAN()
                        { }
                    },
                },

                new BS__EMS_STOCK_OPTION_EXERCISE()
                {
                    EXERCISEID = exerciseId,
                    STATUS = exerciseStatus,
                    SHARESEXERCISED = 100,
                    GRANTPRICEPAYMENTMETHOD = "PROCEEDS",
                    TAXPAYMENTMETHOD = "PROCEEDS",
                    BS__EMS_OPTION_GRANT = new Entities.Awards.BS__EMS_OPTION_GRANT()
                    {
                        COMPANYID = companyId,
                        GRANTPRICE = grantPrice,
                        EQUITYHOLDERID = eqHolderId,
                        EMS_EQUITYHOLDER = new Entities.Equityholders.EMS_EQUITYHOLDER()
                        {
                            PROHIBITOPTIONLONGSHARES = prohibitLs ? "Y" : "N"
                        },
                        BS__EMS_STOCK_OPTION_PLAN = new Entities.Plans.BS__EMS_STOCK_OPTION_PLAN()
                        {
                            SECURITYID = securityId
                        }
                    }
                }
            });

            var uut = CreateLongSharesRepoPartialMock(dbCtx: ctxSub, partnerIntegrationRepository: prtnIntRepoSub, featureRepo: featureRepoSub);
            uut.WhenForAnyArgs(x => x.AddLot(Arg.Any<EMS_LONG_SHARES_LOT>())).DoNotCallBase();
            uut.WhenForAnyArgs(x => x.CreateLongShareTransaction(Arg.Any<EMS_LONG_SHARES_TRANSACTION>(), Arg.Any<LSTransactionType>())).DoNotCallBase();
            uut.AddLot(Arg.Any<EMS_LONG_SHARES_LOT>()).Returns(newLotId);

            uut.GenerateLotsFromFilledOptionExerciseOrders();

            uut.Received(0).AddLot(Arg.Any<EMS_LONG_SHARES_LOT>());
            uut.Received(0).CreateLongShareTransaction(Arg.Any<EMS_LONG_SHARES_TRANSACTION>(), Arg.Any<LSTransactionType>());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void RecalculateAvailableShares_LotStatus()
        {
            var activeLot = Substitute.For<ILongSharesLot>();
            activeLot.numberofshares = 100;
            activeLot.availableshares = 40;
            activeLot.sharesPending = 30;
            activeLot.sharessold = 30;
            activeLot.sharesSoldOrTransfered = 30;
            activeLot.status = "Active";
            activeLot.transactions = new List<LotTransaction>();

            var inActiveLot = Substitute.For<ILongSharesLot>();
            inActiveLot.numberofshares = 100;
            inActiveLot.availableshares = 40;
            inActiveLot.sharesPending = 30;
            inActiveLot.sharessold = 30;
            inActiveLot.sharesSoldOrTransfered = 30;
            inActiveLot.status = "Pending";
            inActiveLot.transactions = new List<LotTransaction>();

            var lots = new List<ILongSharesLot>(new[] { activeLot, inActiveLot });

            var uut = this.CreateLongSharesRepoPartialMock();
            uut.RecalculateAvailableShares(lots);

            Assert.Equal(100, activeLot.numberofshares);
            Assert.Equal(40, activeLot.availableshares);
            Assert.Equal(30, activeLot.sharesPending);
            Assert.Equal(30, activeLot.sharessold);
            Assert.Equal(30, activeLot.sharesSoldOrTransfered);

            Assert.Equal(100, inActiveLot.numberofshares);
            Assert.Equal(0, inActiveLot.availableshares);
            Assert.Equal(40, inActiveLot.sharesPending);
            Assert.Equal(30, inActiveLot.sharessold);
            Assert.Equal(30, inActiveLot.sharesSoldOrTransfered);
        }

        [Theory]
        [InlineData("Sold")]
        [InlineData("Completed")]
        [Trait("TestCategory", "UnitTest")]
        public void RecalculateAvailableShares_HandleSystemTransactionsActiveLots(string trxStatus)
        {
            var activeLot = Substitute.For<ILongSharesLot>();
            activeLot.numberofshares = 100;
            activeLot.availableshares = 40;
            activeLot.sharesPending = 30;
            activeLot.sharessold = 30;
            activeLot.sharesSoldOrTransfered = 30;
            activeLot.status = "Active";
            activeLot.transactions = new List<LotTransaction>(new[] {
                new LotTransaction
                {
                    status = trxStatus,
                    type = "Sale",
                    orderId = 123,
                    orderType = "OptionExerciseSDS",
                    sharesFilled = 30
                }});
            var lots = new List<ILongSharesLot>(new[] { activeLot });

            var uut = this.CreateLongSharesRepoPartialMock();
            uut.RecalculateAvailableShares(lots);

            Assert.Equal(70, activeLot.numberofshares);
            Assert.Equal(40, activeLot.availableshares);
            Assert.Equal(30, activeLot.sharesPending);
            Assert.Equal(0, activeLot.sharessold);
            Assert.Equal(0, activeLot.sharesSoldOrTransfered);
        }

        [Theory]
        [InlineData("Sold")]
        [InlineData("Completed")]
        [Trait("TestCategory", "UnitTest")]
        public void RecalculateAvailableShares_HandleSystemTransactionsPendingLots(string trxStatus)
        {
            var pendingLot = Substitute.For<ILongSharesLot>();
            pendingLot.numberofshares = 100;
            pendingLot.availableshares = 40;
            pendingLot.sharesPending = 30;
            pendingLot.sharessold = 30;
            pendingLot.sharesSoldOrTransfered = 30;
            pendingLot.status = "Pending";
            pendingLot.transactions = new List<LotTransaction>(new[] {
                new LotTransaction
                {
                    status = trxStatus,
                    type = "Sale",
                    orderId = 123,
                    orderType = "OptionExerciseSDS",
                    sharesFilled = 30
                }});
            var lots = new List<ILongSharesLot>(new[] { pendingLot });

            var uut = this.CreateLongSharesRepoPartialMock();
            uut.RecalculateAvailableShares(lots);

            Assert.Equal(70, pendingLot.numberofshares);
            Assert.Equal(0, pendingLot.availableshares);
            Assert.Equal(40, pendingLot.sharesPending);
            Assert.Equal(0, pendingLot.sharessold);
            Assert.Equal(0, pendingLot.sharesSoldOrTransfered);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void RecalculateAvailableShares_HandleNonSystemTransactions()
        {
            var activeLot = Substitute.For<ILongSharesLot>();
            activeLot.numberofshares = 100;
            activeLot.availableshares = 10;
            activeLot.sharesPending = 0;
            activeLot.sharessold = 60;
            activeLot.sharesSoldOrTransfered = 90;
            activeLot.status = "Active";
            activeLot.transactions = new List<LotTransaction>(new[] {
                // FIX order sale
                new LotTransaction
                {
                    status = "Completed",
                    type = "Sale",
                    orderId = 123,
                    orderType = "LongSharesSale",
                    sharesFilled = 30
                },
                // non-FIX/historic sale
                new LotTransaction
                {
                    status = "Completed",
                    type = "Sale",
                    orderId = null,
                    orderType = null,
                    sharesFilled = 30
                },
                // transfer
                new LotTransaction
                {
                    status = "Completed",
                    type = "TransferIntoPartnerAccount",
                    orderId = null,
                    orderType = null,
                    sharesFilled = 30
                }
            });
            var lots = new List<ILongSharesLot>(new[] { activeLot });

            var uut = this.CreateLongSharesRepoPartialMock();
            uut.RecalculateAvailableShares(lots);

            Assert.Equal(100, activeLot.numberofshares);
            Assert.Equal(10, activeLot.availableshares);
            Assert.Equal(0, activeLot.sharesPending);
            Assert.Equal(60, activeLot.sharessold);
            Assert.Equal(90, activeLot.sharesSoldOrTransfered);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void HandleLotDeactivation_HandlesFinalDepletionOfActiveLot()
        {
            const decimal trxId = 1;
            const decimal lotNumOfShares = 100;
            var lotUnderTest = new EMS_LONG_SHARES_LOT()
            {
                STATUS = "Active",
                NUMBEROFSHARES = lotNumOfShares,

                EMS_LONG_SHARES_TRANSACTION = new List<EMS_LONG_SHARES_TRANSACTION>()
                {
                    new EMS_LONG_SHARES_TRANSACTION()
                    {
                        STATUS = "Completed",
                        TRANSACTIONTYPE = "Sale",
                        SHARESREQUESTED = lotNumOfShares,
                        SHARESFILLED = lotNumOfShares
                    }
                }
            };

            var db = Substitute.For<IOracleContext>();
            db.WithMockData(d => d.EMS_LONG_SHARES_TRANSACTIONS, new List<EMS_LONG_SHARES_TRANSACTION>()
            {
                new EMS_LONG_SHARES_TRANSACTION()
                {
                    TRANSACTIONID = trxId,
                    EMS_LONG_SHARES_LOT = lotUnderTest
                }
            });

            var uut = CreateLongSharesRepoPartialMock(dbCtx: db);
            uut.HandleLotDeactivation(new List<decimal> { trxId });

            Assert.Equal("InActive", lotUnderTest.STATUS);
            db.Received(1).SaveChanges();
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(100, 90, 90, "Completed", "Sale")]
        [InlineData(100, 100, 99, "Completed", "Sale")]
        [InlineData(100, 100, 0, "Pending", "Sale")]
        [InlineData(100, 100, 99, "Completed", "TransferOutOfPartnerAccount")]
        public void HandleLotDeactivation_HandlesNonDepletedActiveLot(decimal lotNumOfShares, decimal sharesRequested, decimal sharesFilled, string trxStatus, string trxType)
        {
            const decimal trxId = 1;
            var lotUnderTest = new EMS_LONG_SHARES_LOT()
            {
                STATUS = "Active",
                NUMBEROFSHARES = lotNumOfShares,

                EMS_LONG_SHARES_TRANSACTION = new List<EMS_LONG_SHARES_TRANSACTION>()
                {
                    new EMS_LONG_SHARES_TRANSACTION()
                    {
                        STATUS = trxStatus,
                        TRANSACTIONTYPE = trxType,
                        SHARESREQUESTED = sharesRequested,
                        SHARESFILLED = sharesFilled
                    }
                }
            };

            var db = Substitute.For<IOracleContext>();
            db.WithMockData(d => d.EMS_LONG_SHARES_TRANSACTIONS, new List<EMS_LONG_SHARES_TRANSACTION>()
            {
                new EMS_LONG_SHARES_TRANSACTION()
                {
                    TRANSACTIONID = trxId,
                    EMS_LONG_SHARES_LOT = lotUnderTest
                }
            });

            var uut = CreateLongSharesRepoPartialMock(dbCtx: db);
            uut.HandleLotDeactivation(new List<decimal> { trxId });

            Assert.Equal("Active", lotUnderTest.STATUS);
            db.Received(0).SaveChanges();
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(100, "Completed", 90, "Completed", 10, true)]
        [InlineData(100, "Completed", 90, "Pending", 10, false)]
        public void HandleLotDeactivation_HandlesMultipleLotTransactions(decimal lotNumOfShares, string t1Status, decimal t1Filled, string t2Status, decimal t2Filled, bool expectInActive)
        {
            const decimal trxId = 1;
            var lotUnderTest = new EMS_LONG_SHARES_LOT()
            {
                STATUS = "Active",
                NUMBEROFSHARES = lotNumOfShares,

                EMS_LONG_SHARES_TRANSACTION = new List<EMS_LONG_SHARES_TRANSACTION>()
                {
                    new EMS_LONG_SHARES_TRANSACTION()
                    {
                        STATUS = t1Status,
                        TRANSACTIONTYPE = "Sale",
                        SHARESREQUESTED = t1Filled,
                        SHARESFILLED = t1Filled
                    },
                    new EMS_LONG_SHARES_TRANSACTION()
                    {
                        STATUS = t2Status,
                        TRANSACTIONTYPE = "Sale",
                        SHARESREQUESTED = t2Filled,
                        SHARESFILLED = t2Filled
                    }
                }
            };

            var db = Substitute.For<IOracleContext>();
            db.WithMockData(d => d.EMS_LONG_SHARES_TRANSACTIONS, new List<EMS_LONG_SHARES_TRANSACTION>()
            {
                new EMS_LONG_SHARES_TRANSACTION()
                {
                    TRANSACTIONID = trxId,
                    EMS_LONG_SHARES_LOT = lotUnderTest
                }
            });

            var uut = CreateLongSharesRepoPartialMock(dbCtx: db);
            uut.HandleLotDeactivation(new List<decimal> { trxId });

            if (expectInActive)
            {
                Assert.Equal("InActive", lotUnderTest.STATUS);
                db.Received(1).SaveChanges();
            }
            else
            {
                Assert.Equal("Active", lotUnderTest.STATUS);
                db.Received(0).SaveChanges();
            }
        }

        [Theory]
        [Trait("TestCategory", "UnitTest")]
        [InlineData(1000, 100, true)]
        [InlineData(1000, 1000, true)]
        [InlineData(1000, 0, true)]
        [InlineData(0, 0, true)]
        [InlineData(0, 1, false)]
        [InlineData(1, 2, false)]
        [InlineData(-1, 0, false)]
        public void HasCashBalance(int balanceAvailable, int exerciseCost, bool expectedHasBalance)
        {
            int companyId = 1;
            int eqHolderId = 2;
            decimal exerciseId = 3;
            int brokerId = 4;
            string ticker = "ticker";
            string accNum = "accnum";
            decimal partnerId = 5;
            var partDict = new Dictionary<string, string>();

            var compRepoSub = Substitute.For<ICompanyRepository>();
            compRepoSub.GetTickerSymbol(companyId).Returns(ticker);

            var brokerRepoSub = Substitute.For<IBrokerRepository>();
            brokerRepoSub.GetBrokerId(companyId).Returns(brokerId);
            brokerRepoSub.GetAccountNumberAndAdvisorId(brokerId, eqHolderId).Returns(new EquityHolderAccountAndAdvisorId { AccountNumber = accNum });

            var partIntSub = Substitute.For<IPartnerIntegrationRepository>();
            partIntSub.GetPartnerDictionary((int)partnerId).Returns(partDict);

            var taskCompletionSource = new TaskCompletionSource<BalanceAndPositions>();
            taskCompletionSource.SetResult(new BalanceAndPositions
            {
                CashBalance = balanceAvailable
            });

            var clientSub = Substitute.For<IPartnerAPIClient>();
            clientSub.GetAccountBalanceAndPositionsAsync(accNum, ticker, Arg.Any<CancellationToken>())
                .Returns(taskCompletionSource.Task);

            var partFacSub = Substitute.For<IPartnerAPIClientFactory>();
            partFacSub.GetPartnerAPIClient(partDict).Returns(clientSub);

            var uut = CreateLongSharesRepoPartialMock(companyRepository: compRepoSub,
                brokerRepository: brokerRepoSub,
                partnerIntegrationRepository: partIntSub,
                partnerAPIClientFactory: partFacSub);

            uut.WhenForAnyArgs(u => u.GetPartner(Arg.Any<decimal>())).DoNotCallBase();
            uut.GetPartner(companyId).Returns(new Entities.PartnerIntegration.PARTINT_PARTNER() { PARTNERID = partnerId });
            uut.WhenForAnyArgs(u => u.GetTotalFeesForExercise(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<decimal[]>())).DoNotCallBase();
            uut.GetTotalFeesForExercise(companyId, eqHolderId, exerciseId).Returns(exerciseCost);
            uut.WhenForAnyArgs(u => u.GetUnsettledExerciseIds(Arg.Any<int>(), Arg.Any<int>())).DoNotCallBase();
            uut.GetUnsettledExerciseIds(companyId, eqHolderId).Returns(new decimal[] { });

            var actual = uut.HasCashBalance(companyId, eqHolderId, exerciseId);
            Assert.Equal(expectedHasBalance, actual);
        }

        private LongSharesRepository CreateLongSharesRepoMock(
            IOracleContext dbCtx = null,
            IOrderRepository orderRepository = null,
            ILongSharesLotUpdateManagerFactory lsUpdFac = null,
            IBrokerRepository brokerRepository = null,
            IAwardRepository awardRepository = null,
            IESPPDispositionsRepository esppDispRepsitory = null,
            IFeatureRepository featureRepo = null,
            IPartnerAPIClientFactory partnerAPIClientFactory = null,
            ILongSharesLotRepository longSharesLotRepository = null,
            ICompanyRepository companyRepository = null,
            ISecuritiesRepository securitiesRepository = null,
            IPartnerIntegrationRepository partnerIntegrationRepository = null,
            ISchemaPropertiesRepository schemaPropertiesRepository = null,
            ITransactionRepository transactionRepository = null,
            ILogger<LongSharesRepository> logger = null)
        {
            var subLogger = logger ?? Substitute.For<ILogger<LongSharesRepository>>();
            var uut = Substitute.For<LongSharesRepository>(
                dbCtx, brokerRepository, partnerIntegrationRepository, featureRepo, transactionRepository, new LongSharesEnumTranslator(),
                new PreclearanceEnumTranslator(), new AwardEnumTranslator(), new ExerciseEnumTranslator(), null, new TaxEnumTranslator(), new TransactionEnumTranslator(), orderRepository, lsUpdFac,
                esppDispRepsitory, awardRepository, new ESPPEnumTranslator(), null, partnerAPIClientFactory, new BlackoutPeriodElectionTranslator(),
                longSharesLotRepository, companyRepository, securitiesRepository, schemaPropertiesRepository, subLogger);
            return uut;
        }

        private LongSharesRepository CreateLongSharesRepoPartialMock(
            IOracleContext dbCtx = null,
            IOrderRepository orderRepository = null,
            ILongSharesLotUpdateManagerFactory lsUpdFac = null,
            IBrokerRepository brokerRepository = null,
            IAwardRepository awardRepository = null,
            IESPPDispositionsRepository esppDispRepsitory = null,
            IFeatureRepository featureRepo = null,
            IPartnerAPIClientFactory partnerAPIClientFactory = null,
            ILongSharesLotRepository longSharesLotRepository = null,
            ICompanyRepository companyRepository = null,
            ISecuritiesRepository securitiesRepository = null,
            IPartnerIntegrationRepository partnerIntegrationRepository = null,
            ISchemaPropertiesRepository schemaPropertiesRepository = null,
            ILogger<LongSharesRepository> logger = null)
        {
            var subLogger = logger ?? Substitute.For<ILogger<LongSharesRepository>>();
            var uut = Substitute.ForPartsOf<LongSharesRepository>(
                dbCtx, brokerRepository, partnerIntegrationRepository, featureRepo, null, new LongSharesEnumTranslator(),
                new PreclearanceEnumTranslator(), new AwardEnumTranslator(), new ExerciseEnumTranslator(), null, new TaxEnumTranslator(), new TransactionEnumTranslator(), orderRepository, lsUpdFac,
                esppDispRepsitory, awardRepository, new ESPPEnumTranslator(), null, partnerAPIClientFactory, new BlackoutPeriodElectionTranslator(),
                longSharesLotRepository, companyRepository, securitiesRepository, schemaPropertiesRepository, subLogger);
            return uut;
        }

        private static IList<LongSharesLot> GetRawLotsForLongSharesSaleTransactionTesting(LotStatus[] includeStatusFilter = null)
        {
            var lots = new List<LongSharesLot>
            {
                new LongSharesLot
                {
                    availableshares = 100,
                    lotdate = new DateTime(2019, 9, 15),
                    lotid = 1,
                    numberofshares = 200,
                    sharesPending = 0,
                    sourceevent = "OptionExercise",
                    status = "Active"
                },
                new LongSharesLot
                {
                    availableshares = 100,
                    lotid = 2,
                    sharesPending = 0,
                    status = "Active"
                },
                new LongSharesLot
                {
                    availableshares = 0,
                    lotid = 3,
                    sharesPending = 100,
                    status = "Active"
                },
                new LongSharesLot
                {
                    availableshares = 0,
                    lotid = 4,
                    sharesPending = 0,
                    status = "Active"
                },
                // LS Sale, LS Transfer Out, LS Transfer In Existing
                new LongSharesLot
                {
                    availableshares = 100,
                    costbasis = 12.34m,
                    lotdate = new DateTime(2019, 10, 31),
                    lotid = 5,
                    numberofshares = 200,
                    sourceevent = "OptionExercise",
                    status = "Active"
                },
                // LS Transfer In New
                new LongSharesLot
                {
                    availableshares = 500,
                    costbasis = 123.45m,
                    lotdate = new DateTime(2020, 1, 1),
                    lotid = 6,
                    numberofshares = 500,
                    sourceevent = "TransferIntoPartnerAccount",
                    status = "Active"
                },
                new LongSharesLot
                {
                    availableshares = 100,
                    lotid = 7,
                    sharesPending = 0,
                    status = "Pending"
                }
            };

            if (includeStatusFilter == null)
            {
                return lots;
            }
            else
            {
                var translator = new LongSharesEnumTranslator();
                return lots.Where(l => includeStatusFilter
                        .Any(s => l.status.Equals(translator.TranslateLotStatus(s),
                            StringComparison.OrdinalIgnoreCase)))
                        .ToList();
            }
        }

        private static IQueryable<LotWithMeta> GetLotDataForQueryFilterTesting(int companyId, int equityHolderId)
        {
            const string cashPaymentMethod = "CASH";
            const string sameDaySalePaymentMethod = "PROCEEDS";
            const string whtcPaymentMethod = "WHTC";

            var equityHolderEntity = new EMS_EQUITYHOLDER
            {
                COMPANYID = companyId,
                EQUITYHOLDERCODE = $"eqh_code_{equityHolderId}",
                EQUITYHOLDERID = equityHolderId
            };

            var list = new List<LotWithMeta>
                       {
                           new LotWithMeta
                           {
                               AvailableSaleDate = null,
                               AwardId = null,
                               AwardNumber = null,
                               EquityHoldeCode = equityHolderEntity.EQUITYHOLDERCODE,
                               GrantId = 1000,
                               GrantNumber = "1000",
                               GrantPayMethod = sameDaySalePaymentMethod,
                               GrantType = "I",
                               Lot = new EMS_LONG_SHARES_LOT
                                     {
                                         BS__EMS_SECURITIES = new BS__EMS_SECURITIES
                                                              {
                                                                  COMPANYID = companyId,
                                                                  SECURITYID = 10000,
                                                                  SECURITYNAME = "test_00"
                                                              },
                                         BS__EMS_STOCK_OPTION_EXERCISE = new BS__EMS_STOCK_OPTION_EXERCISE
                                                                         {
                                                                             BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT
                                                                                                    {
                                                                                                        GRANTID = 1000,
                                                                                                        GRANTNUMBER = "1000"
                                                                                                    },
                                                                             EXERCISEID = 100,
                                                                             GRANTPRICEPAYMENTMETHOD = sameDaySalePaymentMethod,
                                                                             TAXPAYMENTMETHOD = sameDaySalePaymentMethod
                                                                         },
                                         COMPANYID = companyId,
                                         EMS_EQUITYHOLDER = equityHolderEntity,
                                         EMS_LONG_SHARES_TRANSACTION = Enumerable.Empty<EMS_LONG_SHARES_TRANSACTION>().ToList(),
                                         EQUITYHOLDERID = equityHolderId,
                                         EXERCISEID = 100,
                                         LOTID = 1,
                                         STATUS = "Active"
                                     },
                               OfferingPeriodId = null,
                               OfferingPeriodNum = null,
                               PurchasePeriodNum = null,
                               SecurityName = "test_00",
                               ShareElectionMethod = "SR",
                               TaxPayMethod = sameDaySalePaymentMethod,
                               Transactions = Enumerable.Empty<LotTransaction>()
                           },
                           new LotWithMeta
                           {
                               AvailableSaleDate = null,
                               AwardId = null,
                               AwardNumber = null,
                               EquityHoldeCode = equityHolderEntity.EQUITYHOLDERCODE,
                               GrantId = 1001,
                               GrantNumber = "1001",
                               GrantPayMethod = sameDaySalePaymentMethod,
                               GrantType = "N",
                               Lot = new EMS_LONG_SHARES_LOT
                                     {
                                         BS__EMS_SECURITIES = new BS__EMS_SECURITIES
                                                              {
                                                                  COMPANYID = companyId,
                                                                  SECURITYID = 10001,
                                                                  SECURITYNAME = "test_01"
                                                              },
                                         BS__EMS_STOCK_OPTION_EXERCISE = new BS__EMS_STOCK_OPTION_EXERCISE
                                                                         {
                                                                             BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT
                                                                                                    {
                                                                                                        EMS_EQUITYHOLDER = equityHolderEntity,
                                                                                                        GRANTID = 1001,
                                                                                                        GRANTNUMBER = "1001"
                                                                                                    },
                                                                             EXERCISEID = 101,
                                                                             GRANTPRICEPAYMENTMETHOD = sameDaySalePaymentMethod,
                                                                             GRANTID = 1001,
                                                                             TAXPAYMENTMETHOD = null
                                                                         },
                                         COMPANYID = companyId,
                                         EMS_EQUITYHOLDER = equityHolderEntity,
                                         EMS_LONG_SHARES_TRANSACTION = Enumerable.Empty<EMS_LONG_SHARES_TRANSACTION>().ToList(),
                                         EQUITYHOLDERID = equityHolderId,
                                         EXERCISEID = 101,
                                         LOTID = 2,
                                         STATUS = "Active"
                                     },
                               OfferingPeriodId = null,
                               OfferingPeriodNum = null,
                               PurchasePeriodNum = null,
                               SecurityName = "test_01",
                               ShareElectionMethod = "SA",
                               TaxPayMethod = sameDaySalePaymentMethod,
                               Transactions = Enumerable.Empty<LotTransaction>()
                           },
                           new LotWithMeta
                           {
                               AvailableSaleDate = null,
                               AwardId = null,
                               AwardNumber = null,
                               EquityHoldeCode = equityHolderEntity.EQUITYHOLDERCODE,
                               GrantId = 1002,
                               GrantNumber = "1002",
                               GrantPayMethod = sameDaySalePaymentMethod,
                               GrantType = "I",
                               Lot = new EMS_LONG_SHARES_LOT
                                     {
                                         BS__EMS_SECURITIES = new BS__EMS_SECURITIES
                                                              {
                                                                  COMPANYID = companyId,
                                                                  SECURITYID = 10002,
                                                                  SECURITYNAME = "test_02"
                                                              },
                                         BS__EMS_STOCK_OPTION_EXERCISE = new BS__EMS_STOCK_OPTION_EXERCISE
                                                                         {
                                                                             BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT
                                                                                                    {
                                                                                                        GRANTID = 1002,
                                                                                                        GRANTNUMBER = "1002"
                                                                                                    },
                                                                             EXERCISEID = 102,
                                                                             GRANTPRICEPAYMENTMETHOD = null,
                                                                             TAXPAYMENTMETHOD = sameDaySalePaymentMethod
                                                                         },
                                         COMPANYID = companyId,
                                         EMS_EQUITYHOLDER = equityHolderEntity,
                                         EMS_LONG_SHARES_TRANSACTION = Enumerable.Empty<EMS_LONG_SHARES_TRANSACTION>().ToList(),
                                         EQUITYHOLDERID = equityHolderId,
                                         EXERCISEID = 102,
                                         LOTID = 3,
                                         STATUS = "Active"
                                     },
                               OfferingPeriodId = null,
                               OfferingPeriodNum = null,
                               PurchasePeriodNum = null,
                               SecurityName = "test_02",
                               ShareElectionMethod = "SR",
                               TaxPayMethod = null,
                               Transactions = Enumerable.Empty<LotTransaction>()
                           },
                           new LotWithMeta
                           {
                               AvailableSaleDate = null,
                               AwardId = null,
                               AwardNumber = null,
                               EquityHoldeCode = equityHolderEntity.EQUITYHOLDERCODE,
                               GrantId = 1003,
                               GrantNumber = "1003",
                               GrantPayMethod = whtcPaymentMethod,
                               GrantType = "I",
                               Lot = new EMS_LONG_SHARES_LOT
                                     {
                                         BS__EMS_SECURITIES = new BS__EMS_SECURITIES
                                                              {
                                                                  COMPANYID = companyId,
                                                                  SECURITYID = 10003,
                                                                  SECURITYNAME = "test_03"
                                                              },
                                         BS__EMS_STOCK_OPTION_EXERCISE = new BS__EMS_STOCK_OPTION_EXERCISE
                                                                         {
                                                                             BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT
                                                                                                    {
                                                                                                        GRANTID = 1003,
                                                                                                        GRANTNUMBER = "1003"
                                                                                                    },
                                                                             EXERCISEID = 103,
                                                                             GRANTPRICEPAYMENTMETHOD = null,
                                                                             TAXPAYMENTMETHOD = null
                                                                         },
                                         COMPANYID = companyId,
                                         EMS_EQUITYHOLDER = equityHolderEntity,
                                         EMS_LONG_SHARES_TRANSACTION = Enumerable.Empty<EMS_LONG_SHARES_TRANSACTION>().ToList(),
                                         EQUITYHOLDERID = equityHolderId,
                                         EXERCISEID = 103,
                                         LOTID = 4,
                                         STATUS = "Active"
                                     },
                               OfferingPeriodId = null,
                               OfferingPeriodNum = null,
                               PurchasePeriodNum = null,
                               SecurityName = "test_03",
                               ShareElectionMethod = "X",
                               TaxPayMethod = whtcPaymentMethod,
                               Transactions = Enumerable.Empty<LotTransaction>()
                           },
                           new LotWithMeta
                           {
                               AvailableSaleDate = null,
                               AwardId = null,
                               AwardNumber = null,
                               EquityHoldeCode = equityHolderEntity.EQUITYHOLDERCODE,
                               GrantId = 1004,
                               GrantNumber = "1004",
                               GrantPayMethod = cashPaymentMethod,
                               GrantType = "I",
                               Lot = new EMS_LONG_SHARES_LOT
                                     {
                                         BS__EMS_SECURITIES = new BS__EMS_SECURITIES
                                                              {
                                                                  COMPANYID = companyId,
                                                                  SECURITYID = 10004,
                                                                  SECURITYNAME = "test_04"
                                                              },
                                         BS__EMS_STOCK_OPTION_EXERCISE = new BS__EMS_STOCK_OPTION_EXERCISE
                                                                         {
                                                                             BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT
                                                                                                    {
                                                                                                        GRANTID = 1004,
                                                                                                        GRANTNUMBER = "1004"
                                                                                                    },
                                                                             EXERCISEID = 104,
                                                                             GRANTPRICEPAYMENTMETHOD = null,
                                                                             TAXPAYMENTMETHOD = null
                                                                         },
                                         COMPANYID = companyId,
                                         EMS_EQUITYHOLDER = equityHolderEntity,
                                         EMS_LONG_SHARES_TRANSACTION = Enumerable.Empty<EMS_LONG_SHARES_TRANSACTION>().ToList(),
                                         EQUITYHOLDERID = equityHolderId,
                                         EXERCISEID = 104,
                                         LOTID = 5,
                                         STATUS = "Active"
                                     },
                               OfferingPeriodId = null,
                               OfferingPeriodNum = null,
                               PurchasePeriodNum = null,
                               SecurityName = "test_04",
                               ShareElectionMethod = "N",
                               TaxPayMethod = null,
                               Transactions = Enumerable.Empty<LotTransaction>()
                           }
                       };

            return list.AsQueryable().AsExpandable();
        }
    }
}