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
using EM.Entities.LongShares;
using Castle.Core.Logging;
using Microsoft.Extensions.Logging;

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
        public void QueueBatchedLotsForProcessing()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            LongSharesBackgroundJobs.QueueBatchedLotsForProcessing();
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

            decimal[] actual = ((LongSharesBackgroundJobs)LongSharesBackgroundJobs).GetLotsPendingProcessingNotification(batchLotIds);
            Assert.Equal(2, actual.Length);
            Assert.Contains(actual, x => x == 121);
            Assert.Contains(actual, x => x == 161);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SendBeginProcessingNotificationIntegration()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            LongSharesBackgroundJobs.SendBeginProcessingNotification();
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

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void SendBeginProcessingNotification_Success()
        {
            IDictionary<decimal, EMS_LONG_SHARES_EVENT_LOG[]> companyPendingLotsLkp = new Dictionary<decimal, EMS_LONG_SHARES_EVENT_LOG[]>()
            {
                {
                    1000,
                    new []
                    {
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 1,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 0
                        },
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 2,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 0
                        },
                    }
                },
                {
                    2000,
                    new []
                    {
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 10,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 0
                        },
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 20,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 0
                        },
                    }
                }
            };
            IList<PartnerCompanies> partners = new List<PartnerCompanies>
            {
                new PartnerCompanies()
                {
                    PartnerId = 123,
                    CompanyIds = new List<decimal>() { 1000, 2000 }
                }
            };
            var partDict = new Dictionary<string, string>();

            var dbContextSub = Substitute.For<IOracleContext>();
            var compRepoSub = Substitute.For<ICompanyRepository>();
            compRepoSub.GetTickerSymbols(1000m, 2000m).Returns(new Dictionary<decimal, string>()
            {
                { 1000, "test1" },
                { 2000, "test2" }
            });
            var partIntRepoSub = Substitute.For<IPartnerIntegrationRepository>();
            partIntRepoSub.GetPartnerDictionary(123).Returns(partDict);
            var apiClientSub = Substitute.For<IPartnerAPIClient>();
            apiClientSub.GetMaxApiRetries().Returns(3);
            apiClientSub.BeginProcessingNotification("test1").Returns(GetMockTask(true));
            apiClientSub.BeginProcessingNotification("test2").Returns(GetMockTask(true));
            var partApiFactSub = Substitute.For<IPartnerAPIClientFactory>();
            partApiFactSub.GetPartnerAPIClient(partDict).Returns(apiClientSub);

            var uut = GetLongSharesBackgroundJobs(
                dbContext: dbContextSub,
                companyRepo: compRepoSub,
                partnerRepo: partIntRepoSub,
                partnerApiFactory: partApiFactSub);
            uut.WhenForAnyArgs(x => x.GetCompanyPendingProcessingLotsLkp()).DoNotCallBase();
            uut.GetCompanyPendingProcessingLotsLkp().Returns(companyPendingLotsLkp);
            uut.WhenForAnyArgs(x => x.GetPartnerCompanies(Arg.Any<decimal[]>())).DoNotCallBase();
            uut.GetPartnerCompanies(Arg.Any<decimal[]>()).Returns(partners);

            uut.SendBeginProcessingNotification();

            Assert.True(companyPendingLotsLkp.Values.SelectMany(v => v).All(v => v.RETRYCOUNT == 0 && v.EVENTSTATUS == "Requested"));
            dbContextSub.Received(2).SaveChanges();
            uut.Received(1).GetPartnerCompanies(Arg.Is<decimal[]>(x => x.Length == 2 && x[0] == 1000 && x[1] == 2000));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void SendBeginProcessingNotification_FailureBumpRetries()
        {
            IDictionary<decimal, EMS_LONG_SHARES_EVENT_LOG[]> companyPendingLotsLkp = new Dictionary<decimal, EMS_LONG_SHARES_EVENT_LOG[]>()
            {
                {
                    1000,
                    new []
                    {
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 1,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 0
                        },
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 2,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 0
                        },
                    }
                },
                {
                    2000,
                    new []
                    {
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 10,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 0
                        },
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 20,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 0
                        },
                    }
                }
            };
            IList<PartnerCompanies> partners = new List<PartnerCompanies>
            {
                new PartnerCompanies()
                {
                    PartnerId = 123,
                    CompanyIds = new List<decimal>() { 1000, 2000 }
                }
            };
            var partDict = new Dictionary<string, string>();

            var dbContextSub = Substitute.For<IOracleContext>();
            var compRepoSub = Substitute.For<ICompanyRepository>();
            compRepoSub.GetTickerSymbols(1000m, 2000m).Returns(new Dictionary<decimal, string>()
            {
                { 1000, "test1" },
                { 2000, "test2" }
            });
            var partIntRepoSub = Substitute.For<IPartnerIntegrationRepository>();
            partIntRepoSub.GetPartnerDictionary(123).Returns(partDict);
            var apiClientSub = Substitute.For<IPartnerAPIClient>();
            apiClientSub.GetMaxApiRetries().Returns(3);
            apiClientSub.BeginProcessingNotification(Arg.Any<string>()).Returns(GetMockTask(false));
            var partApiFactSub = Substitute.For<IPartnerAPIClientFactory>();
            partApiFactSub.GetPartnerAPIClient(partDict).Returns(apiClientSub);

            var uut = GetLongSharesBackgroundJobs(
                dbContext: dbContextSub,
                companyRepo: compRepoSub,
                partnerRepo: partIntRepoSub,
                partnerApiFactory: partApiFactSub);
            uut.WhenForAnyArgs(x => x.GetCompanyPendingProcessingLotsLkp()).DoNotCallBase();
            uut.GetCompanyPendingProcessingLotsLkp().Returns(companyPendingLotsLkp);
            uut.WhenForAnyArgs(x => x.GetPartnerCompanies(Arg.Any<decimal[]>())).DoNotCallBase();
            uut.GetPartnerCompanies(Arg.Any<decimal[]>()).Returns(partners);

            uut.SendBeginProcessingNotification();

            Assert.True(companyPendingLotsLkp.Values.SelectMany(v => v).All(v => v.RETRYCOUNT == 1 && v.EVENTSTATUS == "Queued"));
            dbContextSub.Received(2).SaveChanges();
            uut.Received(1).GetPartnerCompanies(Arg.Is<decimal[]>(x => x.Length == 2 && x[0] == 1000 && x[1] == 2000));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void SendBeginProcessingNotification_FailureErrorOnMaxRetries()
        {
            IDictionary<decimal, EMS_LONG_SHARES_EVENT_LOG[]> companyPendingLotsLkp = new Dictionary<decimal, EMS_LONG_SHARES_EVENT_LOG[]>()
            {
                {
                    1000,
                    new []
                    {
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 1,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 2
                        },
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 2,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 2
                        },
                    }
                },
                {
                    2000,
                    new []
                    {
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 10,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 2
                        },
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 20,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 2
                        },
                    }
                }
            };
            IList<PartnerCompanies> partners = new List<PartnerCompanies>
            {
                new PartnerCompanies()
                {
                    PartnerId = 123,
                    CompanyIds = new List<decimal>() { 1000, 2000 }
                }
            };
            var partDict = new Dictionary<string, string>();

            var dbContextSub = Substitute.For<IOracleContext>();
            var compRepoSub = Substitute.For<ICompanyRepository>();
            compRepoSub.GetTickerSymbols(1000m, 2000m).Returns(new Dictionary<decimal, string>()
            {
                { 1000, "test1" },
                { 2000, "test2" }
            });
            var partIntRepoSub = Substitute.For<IPartnerIntegrationRepository>();
            partIntRepoSub.GetPartnerDictionary(123).Returns(partDict);
            var apiClientSub = Substitute.For<IPartnerAPIClient>();
            apiClientSub.GetMaxApiRetries().Returns(3);
            apiClientSub.BeginProcessingNotification(Arg.Any<string>()).Returns(GetMockTask(false));
            var partApiFactSub = Substitute.For<IPartnerAPIClientFactory>();
            partApiFactSub.GetPartnerAPIClient(partDict).Returns(apiClientSub);

            var uut = GetLongSharesBackgroundJobs(
                dbContext: dbContextSub,
                companyRepo: compRepoSub,
                partnerRepo: partIntRepoSub,
                partnerApiFactory: partApiFactSub);
            uut.WhenForAnyArgs(x => x.GetCompanyPendingProcessingLotsLkp()).DoNotCallBase();
            uut.GetCompanyPendingProcessingLotsLkp().Returns(companyPendingLotsLkp);
            uut.WhenForAnyArgs(x => x.GetPartnerCompanies(Arg.Any<decimal[]>())).DoNotCallBase();
            uut.GetPartnerCompanies(Arg.Any<decimal[]>()).Returns(partners);

            uut.SendBeginProcessingNotification();

            Assert.True(companyPendingLotsLkp.Values.SelectMany(v => v).All(v => v.RETRYCOUNT == 3 && v.EVENTSTATUS == "Error"));
            dbContextSub.Received(2).SaveChanges();
            uut.Received(1).GetPartnerCompanies(Arg.Is<decimal[]>(x => x.Length == 2 && x[0] == 1000 && x[1] == 2000));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void SendBeginProcessingNotification_FailureException()
        {
            IDictionary<decimal, EMS_LONG_SHARES_EVENT_LOG[]> companyPendingLotsLkp = new Dictionary<decimal, EMS_LONG_SHARES_EVENT_LOG[]>()
            {
                {
                    1000,
                    new []
                    {
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 1,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 0
                        },
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 2,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 0
                        },
                    }
                },
                {
                    2000,
                    new []
                    {
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 10,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 0
                        },
                        new EMS_LONG_SHARES_EVENT_LOG
                        {
                            LOTID = 20,
                            EVENTSTATUS = "Queued",
                            RETRYCOUNT = 0
                        },
                    }
                }
            };
            IList<PartnerCompanies> partners = new List<PartnerCompanies>
            {
                new PartnerCompanies()
                {
                    PartnerId = 123,
                    CompanyIds = new List<decimal>() { 1000, 2000 }
                }
            };
            var partDict = new Dictionary<string, string>();

            var dbContextSub = Substitute.For<IOracleContext>();
            var compRepoSub = Substitute.For<ICompanyRepository>();
            compRepoSub.GetTickerSymbols(1000m, 2000m).Returns(new Dictionary<decimal, string>()
            {
                { 1000, "test1" },
                { 2000, "test2" }
            });
            var partIntRepoSub = Substitute.For<IPartnerIntegrationRepository>();
            partIntRepoSub.GetPartnerDictionary(123).Returns(partDict);
            var apiClientSub = Substitute.For<IPartnerAPIClient>();
            apiClientSub.GetMaxApiRetries().Returns(3);
            apiClientSub.BeginProcessingNotification(Arg.Any<string>()).Returns(GetMockTaskWithException<bool>());
            var partApiFactSub = Substitute.For<IPartnerAPIClientFactory>();
            partApiFactSub.GetPartnerAPIClient(partDict).Returns(apiClientSub);

            var uut = GetLongSharesBackgroundJobs(
                dbContext: dbContextSub,
                companyRepo: compRepoSub,
                partnerRepo: partIntRepoSub,
                partnerApiFactory: partApiFactSub);
            uut.WhenForAnyArgs(x => x.GetCompanyPendingProcessingLotsLkp()).DoNotCallBase();
            uut.GetCompanyPendingProcessingLotsLkp().Returns(companyPendingLotsLkp);
            uut.WhenForAnyArgs(x => x.GetPartnerCompanies(Arg.Any<decimal[]>())).DoNotCallBase();
            uut.GetPartnerCompanies(Arg.Any<decimal[]>()).Returns(partners);

            uut.SendBeginProcessingNotification();

            Assert.True(companyPendingLotsLkp.Values.SelectMany(v => v).All(v => v.RETRYCOUNT == 1 && v.EVENTSTATUS == "Queued"));
            dbContextSub.Received(2).SaveChanges();
            uut.Received(1).GetPartnerCompanies(Arg.Is<decimal[]>(x => x.Length == 2 && x[0] == 1000 && x[1] == 2000));
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void SplitRequestsIntoBatches()
        {
            int batchSize = 5;
            var original = Enumerable.Range(0, 22).Select(x => x).ToArray();

            var uut = GetLongSharesBackgroundJobs();
            var actual = uut.SplitRequestsIntoBatches(original, batchSize).ToArray();

            // original sequence is split into n-1 full batches and 1 partially filled batch
            Assert.Equal(5, actual.Length);
            // first 4 batches are all full
            Assert.True(actual.Take(4).All(l => l.Count == batchSize));
            // last batch is partially filled with 2 elements
            Assert.Equal(2, actual.Last().Count);
            // all elements are accounted for after the split and order is maintained
            Assert.Equal(original, actual.SelectMany(x => x).ToArray());
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void SplitRequestsIntoBatches_EmptyRequests()
        {
            int batchSize = 5;
            var original = Enumerable.Empty<int>();

            var uut = GetLongSharesBackgroundJobs();
            var actual = uut.SplitRequestsIntoBatches(original, batchSize).ToArray();

            // one empty batch
            Assert.Empty(actual);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void SplitRequestsIntoBatches_NoBatchSize()
        {
            var original = Enumerable.Range(0, 22).Select(x => x).ToArray();

            var uut = GetLongSharesBackgroundJobs();
            var actual = uut.SplitRequestsIntoBatches(original, null).ToArray();

            // one batch same size as the original sequence
            Assert.Single(actual);
            Assert.Equal(22, actual.First().Count);
            // all elements are accounted for after the split and order is maintained
            Assert.Equal(original, actual.SelectMany(x => x).ToArray());
        }

        private Task<T> GetMockTaskWithException<T>()
        {
            var task = Task.Factory.StartNew<T>(() =>
            {
                throw new Exception("Test Exception");
            });
            task.ConfigureAwait(false);
            return task;
        }

        private Task<T> GetMockTask<T>(T value)
        {
            var task =  Task.FromResult(value);
            task.ConfigureAwait(false);
            return task;
        }

        private LongSharesBackgroundJobs GetLongSharesBackgroundJobs(
            IOracleContext dbContext = null,
            ILongSharesRepository longSharesRepo = null,
            ILongSharesLotUpdateManagerFactory lotUpdateManagerFactory = null,
            IPartnerIntegrationRepository partnerRepo = null,
            IPartnerAPIClientFactory partnerApiFactory = null,
            ILongSharesLotRepository lsLotRepo = null,
            IBrokerRepository brokerRepo = null,
            ICompanyRepository companyRepo = null,
            ISchemaPropertiesRepository schemaPropertiesRepository = null)
        {
            ILogger<LongSharesBackgroundJobs> logger = Substitute.For<ILogger<LongSharesBackgroundJobs>>();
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
                new FeatureCodeEnumTranslator(),
                schemaPropertiesRepository,
                logger);
        }
    }
}
