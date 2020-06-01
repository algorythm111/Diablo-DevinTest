using EM.Entities.BackgroundJobs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using NSubstitute;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.Entities.Helpers;
using EM.BusinessLogic.LongShares;
using EM.Entities.Results;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Enums;
using EM.Entities.BackgroundJobs.Models;
using EM.Entities;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.LongShares.Enums;
using System.Net;

namespace EM.Tests.BackgroundJobsTests
{
    public class LongSharesBackgroundJobsTests : BaseTest
    {
        [Fact(Skip ="Dev Test")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CancelPendingBlackoutOrders()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            LongSharesBackgroundJobs.CancelPendingBlackoutOrders();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ProcessQueuedLotTransactions()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            LongSharesBackgroundJobs.ProcessQueuedLotTransactions();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompaniesPendingDepositNotifications()
        {
            var batchLotIds = new decimal[]
            {
                121,        // 156950 non-STC RS Requested
                161,        // 156950 non-STC RS Requested
                414,        // 156950 non-STC RS Error
                1000509     // 108791 non-STC RS Error
            };

            decimal[] actual = ((LongSharesBackgroundJobs)LongSharesBackgroundJobs).GetCompaniesPendingDepositNotifications(batchLotIds);
            Assert.Single(actual);
            Assert.Equal(156950, actual[0]);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SendBeginProcessingNotification()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var batchLotIds = new decimal[] { 108791 };
            LongSharesBackgroundJobs.SendBeginProcessingNotification(batchLotIds);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CancelLotSaleOrders()
        {
            decimal companyId = 1;
            decimal eqHolderId = 2;
            decimal orderId = 3;
            decimal securityId = 4;
            decimal trxId = 5;
            string trxStatus = "test";
            decimal lot1Id = 10;
            decimal lot2Id = 20;
            var pendingOrders = new[]
            {
                new PendingLongShareSaleOrder()
                {
                    CompanyId = companyId,
                    EquityHolderId = eqHolderId,
                    OrderId = orderId,
                    SecurityId = securityId,
                    TransactionId = trxId,
                    TransactionStatus = trxStatus
                }
            };

            var successResult = Substitute.For<ISaveResult>();
            successResult.Successful.Returns(true);
            successResult.Errors.Returns(new List<string>(0));

            var lotsToUpdate = new List<CompanyLotToUpdate>()
            {
                new CompanyLotToUpdate
                {
                    CompanyId = companyId,
                    LotId = lot1Id
                },
                new CompanyLotToUpdate
                {
                    CompanyId = companyId,
                    LotId = lot2Id
                }
            };

            var lsSub = Substitute.For<ILongSharesRepository>();
            // arg value will be asserted later
            lsSub.CancelLongShareSaleOrders(Arg.Any<CancelLsSaleOrderDto>()).Returns((successResult, lotsToUpdate));

            var lotUpdMgrSub = Substitute.For<ILongSharesLotUpdateManager>();
            var lotUpdFacSub = Substitute.For<ILongSharesLotUpdateManagerFactory>();
            lotUpdFacSub.CreateLotUpdateManager().Returns(lotUpdMgrSub);

            var uut = this.GetLongSharesBackgroundJobs(longSharesRepo: lsSub, lotUpdateManagerFactory: lotUpdFacSub);
            var actual = uut.CancelLotSaleOrders(pendingOrders);

            Assert.True(actual);
            lotUpdFacSub.Received(1).CreateLotUpdateManager();
            lotUpdMgrSub.Received(1).Add(companyId, lot1Id);
            lotUpdMgrSub.Received(1).Add(companyId, lot2Id);
            lotUpdMgrSub.Received(1).EnqueueUpdates();
            uut.Received(1).CancelCreatedTransactions(Arg.Is<decimal[]>(x => x.Length == 0));

            var cancelCalls = lsSub.ReceivedCalls().SelectMany(c => c.GetArguments())
                .Cast<CancelLsSaleOrderDto>()
                .ToArray();
            var firstCancelCall = cancelCalls[0];
            Assert.Single(cancelCalls);
            Assert.Equal(companyId, firstCancelCall.CompanyId);
            Assert.Equal(eqHolderId, firstCancelCall.EquityHolderId);
            Assert.Equal(orderId, firstCancelCall.OrderId);
            Assert.Equal(ExerciseCancellationReason.BlackoutPeriod, firstCancelCall.CancelReason);
            Assert.Equal((RoleEnum)(-118), firstCancelCall.Role);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CancelLotSaleOrders_CancelCreated()
        {
            decimal companyId = 1;
            decimal eqHolderId = 2;
            decimal? orderId = null;
            decimal securityId = 4;
            decimal trxId = 5;
            string trxStatus = "CREATED";
            var pendingOrders = new[]
            {
                new PendingLongShareSaleOrder()
                {
                    CompanyId = companyId,
                    EquityHolderId = eqHolderId,
                    OrderId = orderId,
                    SecurityId = securityId,
                    TransactionId = trxId,
                    TransactionStatus = trxStatus
                }
            };


            var lsSub = Substitute.For<ILongSharesRepository>();
            var lotUpdMgrSub = Substitute.For<ILongSharesLotUpdateManager>();
            var lotUpdFacSub = Substitute.For<ILongSharesLotUpdateManagerFactory>();
            lotUpdFacSub.CreateLotUpdateManager().Returns(lotUpdMgrSub);

            var uut = this.GetLongSharesBackgroundJobs(longSharesRepo: lsSub, lotUpdateManagerFactory: lotUpdFacSub);
            uut.WhenForAnyArgs(x => x.CancelCreatedTransactions(Arg.Any<decimal[]>())).DoNotCallBase();
            
            var actual = uut.CancelLotSaleOrders(pendingOrders);

            Assert.True(actual);
            lotUpdFacSub.Received(1).CreateLotUpdateManager();
            lotUpdMgrSub.DidNotReceive().Add(Arg.Any<decimal>(), Arg.Any<decimal>());
            lotUpdMgrSub.Received(1).EnqueueUpdates();
            lsSub.DidNotReceive().CancelLongShareSaleOrders(Arg.Any<CancelLsSaleOrderDto>());
            uut.Received(1).CancelCreatedTransactions(Arg.Is<decimal[]>(x => x.Length == 1 && x[0] == trxId));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void CancelLotSaleOrders_Error()
        {
            decimal companyId = 1;
            decimal eqHolderId = 2;
            decimal orderId = 3;
            decimal securityId = 4;
            decimal trxId = 5;
            string trxStatus = "test";
            decimal lot1Id = 10;
            decimal lot2Id = 20;
            var pendingOrders = new[]
            {
                new PendingLongShareSaleOrder()
                {
                    CompanyId = companyId,
                    EquityHolderId = eqHolderId,
                    OrderId = orderId,
                    SecurityId = securityId,
                    TransactionId = trxId,
                    TransactionStatus = trxStatus
                }
            };

            var failResult = Substitute.For<ISaveResult>();
            failResult.Successful.Returns(false);
            failResult.Errors.Returns(new List<string>(1) { "test error" });

            var lotsToUpdate = new List<CompanyLotToUpdate>()
            {
                new CompanyLotToUpdate
                {
                    CompanyId = companyId,
                    LotId = lot1Id
                },
                new CompanyLotToUpdate
                {
                    CompanyId = companyId,
                    LotId = lot2Id
                }
            };

            var lsSub = Substitute.For<ILongSharesRepository>();
            // arg value will be asserted later
            lsSub.CancelLongShareSaleOrders(Arg.Any<CancelLsSaleOrderDto>()).Returns((failResult, lotsToUpdate));

            var lotUpdMgrSub = Substitute.For<ILongSharesLotUpdateManager>();
            var lotUpdFacSub = Substitute.For<ILongSharesLotUpdateManagerFactory>();
            lotUpdFacSub.CreateLotUpdateManager().Returns(lotUpdMgrSub);

            var uut = this.GetLongSharesBackgroundJobs(longSharesRepo: lsSub, lotUpdateManagerFactory: lotUpdFacSub);
            var actual = uut.CancelLotSaleOrders(pendingOrders);

            Assert.False(actual);
            lotUpdFacSub.Received(1).CreateLotUpdateManager();
            lotUpdMgrSub.DidNotReceive().Add(Arg.Any<decimal>(), Arg.Any<decimal>());
            lotUpdMgrSub.Received(1).EnqueueUpdates();
            uut.Received(1).CancelCreatedTransactions(Arg.Is<decimal[]>(x => x.Length == 0));

            var cancelCalls = lsSub.ReceivedCalls().SelectMany(c => c.GetArguments())
                .Cast<CancelLsSaleOrderDto>()
                .ToArray();
            var firstCancelCall = cancelCalls[0];
            Assert.Single(cancelCalls);
            Assert.Equal(companyId, firstCancelCall.CompanyId);
            Assert.Equal(eqHolderId, firstCancelCall.EquityHolderId);
            Assert.Equal(orderId, firstCancelCall.OrderId);
            Assert.Equal(ExerciseCancellationReason.BlackoutPeriod, firstCancelCall.CancelReason);
            Assert.Equal((RoleEnum)(-118), firstCancelCall.Role);
        }

        private LongSharesBackgroundJobs GetLongSharesBackgroundJobs(
            IOracleContext dbContext = null,
            ILongSharesRepository longSharesRepo = null,
            ILongSharesLotUpdateManagerFactory lotUpdateManagerFactory = null,
            IPartnerIntegrationRepository partnerRepo = null,
            IPartnerAPIClientFactory partnerApiFactory = null,
            ILongSharesLotRepository lsLotRepo = null,
            IBrokerRepository brokerRepo = null,
            ICompanyRepository companyRepo = null)
        {
            return Substitute.ForPartsOf<LongSharesBackgroundJobs>(
                dbContext,
                longSharesRepo,
                lotUpdateManagerFactory,
                partnerRepo,
                partnerApiFactory,
                lsLotRepo,
                brokerRepo,
                companyRepo,
                new BlackoutPeriodElectionTranslator(),
                new LongSharesEnumTranslator(),
                new FeatureCodeEnumTranslator());
        }
    }
}
