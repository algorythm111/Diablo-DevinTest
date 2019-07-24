using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.Entities.Features;
using EM.Entities.Functions;
using EM.Entities.LongShares;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using Newtonsoft.Json;

namespace EM.Entities.Repositories
{
    public class LongSharesRepository : SessionInfoRepository, ILongSharesRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IBrokerRepository _brokerRepository;
        private readonly IPartnerIntegrationRepository _partnerIntegrationRepository;

        public LongSharesRepository(IOracleContext databaseContext, 
                                    IBrokerRepository brokerRepository,
                                    IPartnerIntegrationRepository partnerIntegrationRepository) : base(databaseContext)
        {
            _brokerRepository = brokerRepository;
            _partnerIntegrationRepository = partnerIntegrationRepository;
        }

        #region public methods
        public ISaveResult SharesDepositConfirmed(int userId, SharesDepositConfirmed bo)
        {
            var result = new SaveResult();

            //begin transaction
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    if (bo != null)
                    {
                        bo.deposits.ForEach(d =>
                        {
                            var lsLot = context.EMS_LONG_SHARES_LOTS.FirstOrDefault(a => a.LOTID == d.LotId);
                            if (lsLot != null)
                            {
                                // Create an entry in the ems_long_shares_event_log for the SharesDepositConfirmation.
                                EMS_LONG_SHARES_EVENT_LOG lsEventLog = new EMS_LONG_SHARES_EVENT_LOG();
                                lsEventLog.EVENTDATE = DateTime.Now;
                                lsEventLog.EVENTTYPE = TransactionType.Deposit.ToString();
                                lsEventLog.EVENTSTATUS = (d.Result == 200) ? TransactionStatus.Confirmed.ToString() : TransactionStatus.Error.ToString();
                                lsEventLog.LOTID = lsLot.LOTID;
                                lsEventLog.DEPOSITID = d.DepositID;
                                lsEventLog.LASTMODUSERID = userId;
                                CreateLongSharesEventLog(lsEventLog);

                                if (d.Result != 200)
                                {
                                    if (d.ResultDetail != null && d.ResultDetail.Count > 0)
                                    {
                                        d.ResultDetail.ForEach(e =>
                                        {
                                            // Add the resultdetail into the ems_long_shares_event_error
                                            EMS_LONG_SHARES_EVENT_ERROR lseventerror;
                                            lseventerror = new EMS_LONG_SHARES_EVENT_ERROR();
                                            var lsEventErrorId =
                                                context.Database.SqlQuery<Int64>(
                                                    "select seq_ems_longshares_event_error.NextVal from dual").FirstOrDefault();

                                            lseventerror.LSEVENTERRORID = lsEventErrorId;
                                            lseventerror.LOTID = d.LotId;
                                            lseventerror.TRANSACTIONID = d.DepositID;
                                            lseventerror.ERRORCODE = e;
                                            lseventerror.ERRORDESCRIPTION = ((ConfirmationError)e).GetDescription();
                                            lseventerror.LOGDATE = DateTime.Now;
                                            context.EMS_LONG_SHARES_EVENT_ERRORS.Add(lseventerror);
                                        });
                                    }
                                }

                                // Check if Result == 200 (Shares Deposit Confirmed Successful)
                                if (d.Result == 200)
                                {
                                    // Update Lot Status based on the sum of the Shares Deposit Confirmed successfully.
                                    decimal totalSharesConfirmed = GetTotalSharesConfirmed(d.LotId, TransactionType.Deposit.ToString(), TransactionStatus.Confirmed.ToString());
                                    if (totalSharesConfirmed >= lsLot.NUMBEROFSHARES && lsLot.STATUS != "Active")
                                    {
                                        lsLot.STATUS = LotStatus.Active.ToString();
                                    }
                                }
                                else
                                {
                                    lsLot.STATUS = LotStatus.Error.ToString();
                                }
                            }
                        });

                        //save changes
                        result.RecordsChanged += context.SaveChanges();
                        trans.Commit();
                    }
                }
                catch (Exception ex)
                {
                    //catch and log exception
                    Log.Error("Failed to update long shares - ", ex);
                    result.Errors.Add("Database error during save operation.");

                    //rollback transaction
                    trans.Rollback();
                }
            }

            return result;
        }

        public int UpdateLots(int companyId, int userId, Lot bo)
        {
            int lotId = 0;

            try
            {
                var brokerRelation = _brokerRepository.GetBrokerRelation(companyId);
                var brokerId = brokerRelation.DefaultBrokerId ?? brokerRelation.FixBrokerId;
                if (!brokerId.HasValue)
                {
                    throw new ArgumentNullException(nameof(brokerId));
                }

                // Check if lotid exists
                var lsLot = context.EMS_LONG_SHARES_LOTS.FirstOrDefault(a => a.LOTID == bo.LotId);
                if (bo.UpdateType == TransactionType.TransferOutOfPartnerAccount.ToString())
                {
                    if (lsLot == null)
                    {
                        throw new ArgumentNullException(nameof(bo.LotId), "Lot ID not found.");
                    }
                    else
                    {
                        // Get Shares Outstanding
                        decimal sharesOutstanding = GetSharesOutstanding((int)lsLot.LOTID, (decimal)lsLot.NUMBEROFSHARES);

                        // If shares Outstanding is < transfer out shares, throw an error.
                        if (sharesOutstanding < bo.NumberOfShares)
                        {
                            throw new ArgumentException(nameof(bo.NumberOfShares), "TransferOutOfPartnerAccount shares cannot be greater than shares outstanding.");
                        }
                    }
                }

                // Create LOT record for Transfer Into Partner Account
                if (lsLot == null)
                {
                    // Get EquityHolderID from ems_participant_advisor 
                    // using brokerid and accountnumber
                    int equityHolderId = GetEquityHolderId(brokerId, bo.AccountNumber);

                    // Get Security ID
                    var sec = context.BS__EMS_SECURITIES.
                              Where(s => s.TICKERSYMBOL == bo.TickerSymbol).
                              Select(s => new
                              {
                                  s.SECURITYID
                              }).OrderByDescending(s => s.SECURITYID).FirstOrDefault();

                    var securityId = (sec?.SECURITYID == null) ? 0 : (int)sec.SECURITYID;

                    // Create Long Shares Lot 
                    lotId = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_lotid.nextval from dual").FirstOrDefault().ToInt();

                    var p1 = new OracleParameter("IN_SECURITYID", securityId);
                    var p2 = new OracleParameter("IN_ACQUISITIONSOURCE", bo.UpdateType);
                    var p3 = new OracleParameter("IN_LASTMODUSERID", userId);
                    var p4 = new OracleParameter("IN_RSTAXABLEEVENTID", DBNull.Value);
                    var p5 = new OracleParameter("IN_NUMBEROFSHARES", bo.NumberOfShares);
                    var p6 = new OracleParameter("IN_LASTMODDATETIME", DateTime.Now);
                    var p7 = new OracleParameter("IN_EQUITYHOLDERID", equityHolderId);
                    var p8 = new OracleParameter("IN_EXERCISEID", DBNull.Value);
                    var p9 = new OracleParameter("IN_COSTBASIS", bo.CostBasis);
                    var p10 = new OracleParameter("IN_STATUS", "Active");
                    var p11 = new OracleParameter("IN_LOTDATE", bo.TransactionDateTime);
                    var p12 = new OracleParameter("IN_LOTID", lotId);
                    var p13 = new OracleParameter("IN_COMPANYID", companyId);
                    var p14 = new OracleParameter("IN_EMPLOYEETRANSACTIONID", DBNull.Value);

                    var lsParams = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13, p14 };

                    context.Database.ExecuteSqlCommand(
                        "BEGIN " +
                        "PKG_EMS_LONG_SHARES.INSERT_LOT(" +
                        "IN_SECURITYID => :IN_SECURITYID, " +
                        "IN_ACQUISITIONSOURCE => :IN_ACQUISITIONSOURCE, " +
                        "IN_LASTMODUSERID => :IN_LASTMODUSERID, " +
                        "IN_RSTAXABLEEVENTID => :IN_RSTAXABLEEVENTID, " +
                        "IN_NUMBEROFSHARES => :IN_NUMBEROFSHARES, " +
                        "IN_LASTMODDATETIME => :IN_LASTMODDATETIME, " +
                        "IN_EQUITYHOLDERID => :IN_EQUITYHOLDERID, " +
                        "IN_EXERCISEID => :IN_EXERCISEID, " +
                        "IN_COSTBASIS => :IN_COSTBASIS, " +
                        "IN_STATUS => :IN_STATUS, " +
                        "IN_LOTDATE => :IN_LOTDATE, " +
                        "IN_LOTID => :IN_LOTID, " +
                        "IN_COMPANYID => :IN_COMPANYID, " +
                        "IN_EMPLOYEETRANSACTIONID => :IN_EMPLOYEETRANSACTIONID); " +
                        "END; ",
                        lsParams);
                }

                if (lsLot != null || bo.UpdateType == TransactionType.TransferOutOfPartnerAccount.ToString())
                {
                    // Set lotid
                    lotId = (int)lsLot.LOTID;

                    // Get the next long shares lot transaction id
                    int transId = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_transid.nextval from dual").FirstOrDefault().ToInt();

                    // Create an entry in the ems_long_shares_transaction for Transfers only
                    EMS_LONG_SHARES_TRANSACTION lsTransaction = new EMS_LONG_SHARES_TRANSACTION();
                    lsTransaction.STATUS = TransactionStatus.Completed.ToString();
                    lsTransaction.TRANSACTIONSHARES = bo.NumberOfShares;
                    lsTransaction.TRANSACTIONTYPE = bo.UpdateType;
                    lsTransaction.LOTID = lotId;
                    lsTransaction.MARKETPRICE = bo.CostBasis;
                    lsTransaction.TRANSACTIONDATE = bo.TransactionDateTime;
                    lsTransaction.LASTMODUSERID = userId;
                    CreateLongSharesTransaction(lsTransaction);

                    // Update Lot Status by checking the SharesOutstanding
                    // If SharesOutstanding <= 0 then lotStatus = 'InActive', else it will be 'Active'
                    decimal sharesOutstanding = GetSharesOutstanding(lotId, (decimal)lsLot.NUMBEROFSHARES);

                    if (sharesOutstanding > 0)
                    {
                        lsLot.STATUS = LotStatus.Active.ToString();
                    }
                    else
                    {
                        lsLot.STATUS = LotStatus.InActive.ToString();
                    }

                    var result = new SaveResult();
                    result.RecordsChanged = context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                // Set lotid to -1
                lotId = -1;

                //catch and log exception
                Log.Error("Failed to update lot - ", ex);

            }

            return lotId;
        }

        public LotDetails GetLotDetail(int companyId, string accountNumber)
        {
            var lotsDetail = new LotDetails();

            try
            {
                var brokerRelation = _brokerRepository.GetBrokerRelation(companyId);
                var brokerId = brokerRelation.DefaultBrokerId ?? brokerRelation.FixBrokerId;
                if (!brokerId.HasValue)
                {
                    throw new ArgumentNullException(nameof(brokerId));
                }

                // Get EquityHolderID from ems_participant_advisor 
                // using brokerid and accountnumber
                int equityHolderId = GetEquityHolderId(brokerId, accountNumber);

                var predicate = PredicateBuilder.True<EMS_LONG_SHARES_LOT>();
                predicate = predicate.And(x => x.COMPANYID == companyId);
                predicate = predicate.And(x => x.EQUITYHOLDERID == equityHolderId);

                var holdingsList = QueryHoldings(predicate);
                lotsDetail = new LotDetails { Holdings = holdingsList };

            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to get lot details - ", ex);
            }

            return lotsDetail;
        }

        public RSSalesConfirmationResponse RSSalesConfirmation(int userId, RSSalesConfirmationRequests bo)
        {
            var salesConfirmationResponse = new RSSalesConfirmationResponse();
            salesConfirmationResponse.confirmationResult = new List<RSSalesConfirmationResult>();

            //begin transaction
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    if (bo != null)
                    {
                        bo.confirmations.ForEach(d =>
                        {
                            var resultDetails = new List<int>();

                            // Validate SharesSold 
                            if (d.SharesSold <= 0)
                            {
                                // Add error code to resultDetails
                                resultDetails.Add((int)ConfirmationError.SHARES_SOLD_VALUE_ERR_MSG);
                            }

                            // Validate SalePrice
                            if (d.SalePrice <= 0)
                            {
                                // Add error code to resultDetails
                                resultDetails.Add((int)ConfirmationError.SALE_PRICE_VALUE_ERR_MSG);
                            }

                            var lsLot = context.EMS_LONG_SHARES_LOTS.FirstOrDefault(a => a.LOTID == d.LotId);
                            if (lsLot != null)
                            {
                                // Validate if RS Sale Request transaction exists
                                if (!IsLongSharesEventFound(d.LotId, TransactionType.RSSale.ToString(), TransactionStatus.Requested.ToString()))
                                {
                                    // Add error code to resultDetails
                                    resultDetails.Add((int)ConfirmationError.RSSALE_REQUEST_NOT_FOUND);
                                }

                                // Validate if RS Sale Request is already completed.
                                if (IsLongSharesEventFound(d.LotId, TransactionType.RSSale.ToString(), TransactionStatus.Completed.ToString()))
                                {
                                    // Add error code to resultDetails
                                    resultDetails.Add((int)ConfirmationError.RSSALE_REQUEST_COMPLETE);
                                }

                                if (resultDetails.Count <= 0)
                                {
                                    // Create an entry in the ems_long_shares_event_log for the RSSalesConfirmation.
                                    EMS_LONG_SHARES_EVENT_LOG lsEventLog = new EMS_LONG_SHARES_EVENT_LOG();
                                    lsEventLog.EVENTDATE = DateTime.Now;
                                    lsEventLog.EVENTTYPE = TransactionType.RSSale.ToString();
                                    lsEventLog.EVENTSTATUS = (d.RemainingSharesToBeSold == 0) ? TransactionStatus.Completed.ToString() : TransactionStatus.Confirmed.ToString();
                                    lsEventLog.LOTID = lsLot.LOTID;
                                    lsEventLog.SHARESSOLD = d.SharesSold;
                                    lsEventLog.SALEPRICE = d.SalePrice;
                                    lsEventLog.LASTMODUSERID = userId;
                                    int result = CreateLongSharesEventLog(lsEventLog);
                                    if (result == (int)ResultCodes.INTERNAL_SERVER_ERROR)
                                    {
                                        resultDetails.Add((int)ConfirmationError.UNKNOWN);
                                    }
                                }
                            }
                            else
                            {
                                // Add error code to resultDetails
                                resultDetails.Add((int)ConfirmationError.LOT_ID_NOT_FOUND);
                            }

                            // Add the confirmation result to the RSSaleConfirmationResponse
                            salesConfirmationResponse.confirmationResult.Add(CreateRSSalesConfResultObject(d.LotId, resultDetails));
                        });

                        //save changes
                        context.SaveChanges();
                        trans.Commit();
                    }
                }
                catch (Exception ex)
                {
                    //catch and log exception
                    Log.Error("Failed to update Long Shares RS Sale Confirmation - ", ex);

                    //rollback transaction
                    trans.Rollback();
                }
            }
            return salesConfirmationResponse;
        }

        public List<LongShare> GetEquityHolderLongshares(int equityHolderId)
        {
            //TODO(Dheeraj): WIP

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_long_shares.GetDataDiscrepancies(incompanyid => :incompanyid,
                                                                outcursor => :outcursor);
                        end;";

            var entities = context.EMS_LONG_SHARES_LOTS.Where(l => l.EQUITYHOLDERID == equityHolderId).Select(x => new LongShare()
            {
                LotId = (int)x.LOTID,
                AcquireDate = x.LOTDATE.Value,
                OriginalSharesAquired = (int)x.NUMBEROFSHARES,
                PurchasePrice = x.COSTBASIS.Value,
                ShareSource = x.ACQUISITIONSOURCE,
                SharesSold = 0,
                SharesAvailable = 0
            });


            foreach(var entity in entities)
            {
                var p1 = new OracleParameter("in_lotid", entity.LotId);
                var p2 = new OracleParameter("in_transactiontype", "purchase");
                var parameters = new object[] { p1, p2 };

                entity.SharesSold = context.Database.SqlQuery<int>(sql, parameters).ToInt();
            }
            return entities.ToList();
        }


        public void QueueLotsForProcessing()
        {
            try
            {
                //Get all long shares lots with status of 'Created'
                IQueryable<EMS_LONG_SHARES_LOT> entities = context.EMS_LONG_SHARES_LOTS.Where(n => n.STATUS == LotStatus.Created.ToString());

                foreach (EMS_LONG_SHARES_LOT entity in entities)
                {
                    // Queue Long Shares Lot Deposit Transaction
                    QueueLongSharesLots(entity, TransactionType.Deposit.ToString());

                    // If Acquisition source is RSRelease and Tax Payment Method = STC
                    // Queue long shares lot RSSale Transaction 
                    /* TO DO
                    if (entity.ACQUISITIONSOURCE == "RSRelease"
                    &&  entity.EMS_RS_TAXABLE_EVENT.TAXPAYMENTMETHOD == "STC")
                    {
                        QueueLongSharesLots(entity, TransactionType.RSSale.ToString());
                    }
                    */

                    entity.STATUS = LotStatus.Pending.ToString();
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Log.Error("Hangfire: Unable to queue lots for processing ", ex);
            }
        }

        public void ProcessQueuedLotTransactions()
        {
            try
            {
                var partners = context.EMS_FEATURE_PARTNERS
                      .Where(p => p.EMS_FEATURE.FEATURECODE == FeatureCode.LongShares.ToString()
                               && p.ENABLED == "Y")
                      .ToList<EMS_FEATURE_PARTNER>();

                partners.ForEach(p =>
                {
                    // Get Partner CompanyID
                    var partnerCompanyId = context.PARTINT_PARTNERS
                                           .Where(c => c.PARTNERID == p.PARTNERID)
                                           .Select(c => new { c.COMPANYID }).FirstOrDefault().ToInt();

                    // Get the ParnerDictionary records for Long Shares
                    var partnerDictionary = _partnerIntegrationRepository.GetPartnerDictionary(p.PARTNERID.ToInt());
                    if (partnerDictionary != null)
                    {
                        // Create an instance of the PatnerAPIClient
                        var partnerApiClient = new PartnerAPIClient(partnerDictionary, p.PARTNERID.ToInt(), partnerCompanyId);

                        // Process all queued shares deposit transactions  
                        ProcessQueuedSharesDepositItems(partnerApiClient);
                    }
                    else
                    {
                        throw new ArgumentNullException(nameof(partnerDictionary));
                    }
                });

            }
            catch (Exception ex)
            {
                Log.Error("Hangfire: Unable to Process Queued Lot Transactions", ex);
            }
        }
        #endregion

        #region private methods
        private decimal GetSharesOutstanding(int lotId, decimal lotNumberOfShares)
        {
            decimal sharesOutstanding = lotNumberOfShares;

            decimal totSalePending = GetTotalLSSaleByTransactionStatus(
                                                    lotId,
                                                    TransactionStatus.Requested.ToString());

            decimal totSaleCompleted = GetTotalLSSaleByTransactionStatus(
                                                    lotId,
                                                    TransactionStatus.Completed.ToString());

            decimal totSharesTransferredIn = GetTotalSharesTransferred(lotId, TransactionType.TransferIntoPartnerAccount.ToString());

            decimal totSharesTransferredOut = GetTotalSharesTransferred(lotId, TransactionType.TransferOutOfPartnerAccount.ToString());

            decimal totalTxnShares = totSalePending + totSaleCompleted + totSharesTransferredOut;

            decimal totalLotShares = lotNumberOfShares + totSharesTransferredIn;

            sharesOutstanding = totalLotShares - totalTxnShares;

            return sharesOutstanding;
        }

        private int GetEquityHolderId(int? brokerId, string accountNumber)
        {
            // Get EquityHolderID from ems_participant_advisor 
            // using brokerid and accountnumber
            var pa1 = new OracleParameter("ACCOUNTNUMBER", accountNumber);
            var pa2 = new OracleParameter("BROKERID", brokerId);
            var parameters = new object[] { pa1, pa2 };
            int equityHolderId =
                context.Database.SqlQuery<int>(
                    "select pa.equityholderid " +
                    "  from ems_participant_advisor pa " +
                    " where pa.accountnumber = crypt(:ACCOUNTNUMBER) " +
                    "   and pa.brokerid = :BROKERID",
                    parameters).FirstOrDefault();

            return equityHolderId;
        }

        private string GetLSSaleTransactionSharesQuery(string transactionStatus)
        {
            string txnSharesSql = $"select nvl(sum(lst.transactionshares), 0) " +
                                   "  from ems_long_shares_transaction lst " +
                                   " where lst.lotid = :PLOTID " +
                                   "   and lst.transactiontype = '" + TransactionType.LSSale.ToString() + "' " +
                                   "   and lst.status = '" + TransactionStatus.Requested.ToString() + "' " +
                                   "   and lst.fixorderid ";
            txnSharesSql += (transactionStatus == TransactionStatus.Completed.ToString()) ? " in " : " not in ";
            txnSharesSql += "(select lstc.fixorderid " +
                            "   from ems_long_shares_transaction lstc " +
                            "  where lstc.lotid = :CLOTID " +
                            "    and lstc.transactiontype = '" + TransactionType.LSSale.ToString() + "' " +
                            "    and lst.status = '" + TransactionStatus.Completed.ToString() + "')";
            return txnSharesSql;
        }

        private decimal GetTotalLSSaleByTransactionStatus(int lotId, string transactionStatus)
        {
            decimal totalShares = 0;

            try
            {
                var p1 = new OracleParameter("PLOTID", lotId);
                var p2 = new OracleParameter("CLOTID", lotId);
                var parameters = new object[] { p1, p2 };
                totalShares =
                    context.Database.SqlQuery<decimal>(GetLSSaleTransactionSharesQuery(transactionStatus), parameters).FirstOrDefault();

            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to get " + transactionStatus + " total shares - ", ex);
            }

            return totalShares;
        }

        private decimal GetTotalSharesTransferred(int lotId, string transactionType)
        {
            decimal totalSharesWithdrawn = 0;

            try
            {
                var p1 = new OracleParameter("LOTID", lotId);
                var p2 = new OracleParameter("TRANSACTIONTYPE", transactionType);
                var parameters = new object[] { p1, p2 };
                totalSharesWithdrawn =
                    context.Database.SqlQuery<decimal>(
                                   "select nvl(sum(lst.transactionshares), 0) " +
                                   "  from ems_long_shares_transaction lst " +
                                   " where lst.lotid = :LOTID " +
                                   "   and lst.transactiontype = :TRANSACTIONTYPE",
                        parameters).FirstOrDefault();

            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to get total shares withdrawn - ", ex);
            }

            return totalSharesWithdrawn;
        }

        private List<Holding> QueryHoldings(Expression<Func<EMS_LONG_SHARES_LOT, bool>> predicate)
        {
            var entities = context.EMS_LONG_SHARES_LOTS.AsExpandable().Where(predicate).Select(x => new
            {
                x.LOTID,
                x.LOTDATE,
                x.NUMBEROFSHARES,
                x.COSTBASIS,
                x.STATUS
            }).OrderBy(x => x.LOTID);

            var lots = new List<Holding>();
            foreach (var entity in entities.ToList())
            {
                var lotDetail = new Holding();
                lotDetail.LotID = (int)entity.LOTID;
                lotDetail.CreationDate = (DateTime)entity.LOTDATE;
                lotDetail.OriginalShares = (int)entity.NUMBEROFSHARES;
                lotDetail.SharesSold = (int)GetTotalLSSaleByTransactionStatus(lotDetail.LotID,
                                                           TransactionStatus.Completed.ToString());
                lotDetail.SalesPending = (int)GetTotalLSSaleByTransactionStatus(lotDetail.LotID,
                                                           TransactionStatus.Requested.ToString());

                lotDetail.DepositsPending = (("Active, InActive").Contains(entity.STATUS)) ? 0 : (int)entity.NUMBEROFSHARES;
                lotDetail.SharesTransferredOut = (int)GetTotalSharesTransferred(lotDetail.LotID, TransactionType.TransferOutOfPartnerAccount.ToString());
                lotDetail.SharesActive = (entity.STATUS != "Active") ? 0 : (lotDetail.OriginalShares -
                                                                           (lotDetail.SharesSold +
                                                                            lotDetail.SalesPending +
                                                                            lotDetail.SharesTransferredOut));
                lotDetail.CostBasis = (decimal)entity.COSTBASIS;
                lotDetail.Transactions = GetLotTransactions(lotDetail.LotID);
                lots.Add(lotDetail);
            }

            return lots;
        }

        private List<Transaction> GetLotTransactions(int lotId)
        {
            var entities = context.EMS_LONG_SHARES_TRANSACTIONS.Where(a => a.LOTID == lotId)
                                                               .OrderByDescending(a => a.TRANSACTIONID)
                                                               .ToList();

            var transactions = new List<Transaction>();
            foreach (var entity in entities)
            {
                var txn = new Transaction();
                txn.TransactionDate = (DateTime)entity.TRANSACTIONDATE;
                txn.FIXOrderId = (int)(entity.FIXORDERID ?? 0);
                txn.NumberOfShares = (int)entity.TRANSACTIONSHARES;
                txn.TransactionType = entity.TRANSACTIONTYPE;
                transactions.Add(txn);
            }
            return transactions;
        }

        private int CreateLongSharesEventLog(EMS_LONG_SHARES_EVENT_LOG lsEventLog)
        {
            int result = 0;

            try
            {
                var key = context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_LONG_SHARES_EVENT_LOG.NEXTVAL FROM DUAL");
                lsEventLog.EVENTID = key.FirstOrDefault();
                context.EMS_LONG_SHARES_EVENT_LOG.Add(lsEventLog);

                // Set result to 200 (Successful)
                result = (int)ResultCodes.SUCCESSFUL;
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to create event log for long shares - ", ex);

                // Set result to 500 (Internal Server Error)
                result = (int)ResultCodes.INTERNAL_SERVER_ERROR;
            }

            return result;
        }

        private void CreateLongSharesTransaction(EMS_LONG_SHARES_TRANSACTION lsTransaction)
        {
            try
            {
                // Get the next long shares lot transaction id
                int transId = context.Database.SqlQuery<decimal>("select seq_ems_long_shares_transid.nextval from dual").FirstOrDefault().ToInt();

                // Create Lot Transaction for Transfers only
                var p1 = new OracleParameter("IN_STATUS", lsTransaction.STATUS);
                var p2 = new OracleParameter("IN_TRANSACTIONSHARES", lsTransaction.TRANSACTIONSHARES);
                var p3 = new OracleParameter("IN_TRANSACTIONTYPE", lsTransaction.TRANSACTIONTYPE);
                var p4 = new OracleParameter("IN_LOTID", lsTransaction.LOTID);
                var p5 = new OracleParameter("IN_MARKETPRICE", lsTransaction.MARKETPRICE);
                var p6 = new OracleParameter("IN_TRANSACTIONDATE", lsTransaction.TRANSACTIONDATE);
                var p7 = new OracleParameter("IN_LASTMODUSERID", lsTransaction.LASTMODUSERID);
                var p8 = new OracleParameter("IN_TRANSACTIONID", transId);
                var p9 = new OracleParameter("IN_FIXORDERID", DBNull.Value);
                var p10 = new OracleParameter("IN_LASTMODDATETIME", DateTime.Now);
                var p11 = new OracleParameter("IN_REQUESTTRANSACTIONID", lsTransaction.REQUESTTRANSACTIONID);

                var lsTxnParams = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11 };

                context.Database.ExecuteSqlCommand(
                    "BEGIN " +
                    "PKG_EMS_LONG_SHARES.INSERT_TRANSACTION(" +
                    "IN_STATUS => :IN_STATUS, " +
                    "IN_TRANSACTIONSHARES => :IN_TRANSACTIONSHARES, " +
                    "IN_TRANSACTIONTYPE => :IN_TRANSACTIONTYPE, " +
                    "IN_LOTID => :IN_LOTID, " +
                    "IN_MARKETPRICE => :IN_MARKETPRICE, " +
                    "IN_TRANSACTIONDATE => :IN_TRANSACTIONDATE, " +
                    "IN_LASTMODUSERID => :IN_LASTMODUSERID, " +
                    "IN_TRANSACTIONID => :IN_TRANSACTIONID, " +
                    "IN_FIXORDERID => :IN_FIXORDERID, " +
                    "IN_LASTMODDATETIME => :IN_LASTMODDATETIME, " +
                    "IN_REQUESTTRANSACTIONID => :IN_REQUESTTRANSACTIONID); " +
                    "END; ",
                    lsTxnParams);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private decimal GetTotalSharesConfirmed(int lotid, string eventType, string eventStatus)
        {
            decimal totalShares = 0;

            try
            {
                totalShares = context.EMS_LONG_SHARES_EVENT_LOG
                                     .Where(e => e.LOTID == lotid
                                              && e.EVENTTYPE == eventType
                                              && e.EVENTSTATUS == eventStatus)
                                     .Sum(e => e.NUMBEROFSHARES);
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to get confirmed " + eventType + " total shares - ", ex);
            }

            return totalShares;
        }

        private bool IsLongSharesEventFound(int lotid, string eventType, string eventStatus)
        {
            int recordCount = 0;

            try
            {

                recordCount = context.EMS_LONG_SHARES_EVENT_LOG.Count(y => y.LOTID == lotid
                                                                           && y.EVENTTYPE == eventType
                                                                           && y.EVENTSTATUS == eventStatus);
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to check if event is found - ", ex);
            }

            return (recordCount > 0) ? true : false;
        }

        private RSSalesConfirmationResult CreateRSSalesConfResultObject(int lotId, List<int> resultDetail)
        {
            var RSSalesConfResult = new RSSalesConfirmationResult();

            RSSalesConfResult.LotId = lotId;
            RSSalesConfResult.Result = (resultDetail.Count == 0) ? (int)ResultCodes.SUCCESSFUL : (resultDetail.Contains((int)ConfirmationError.UNKNOWN) ? (int) ResultCodes.INTERNAL_SERVER_ERROR : (int) ResultCodes.BAD_REQUEST); 
            RSSalesConfResult.ResultDetail = resultDetail;

            return RSSalesConfResult;
        }

        private void QueueLongSharesLots(EMS_LONG_SHARES_LOT lot, string eventType)
        {
            // Create an entry in the ems_long_shares_event_log with status 'Queued'
            EMS_LONG_SHARES_EVENT_LOG lsEventLog = new EMS_LONG_SHARES_EVENT_LOG();
            lsEventLog.EVENTDATE = DateTime.Now;
            lsEventLog.EVENTTYPE = eventType;
            lsEventLog.EVENTSTATUS = TransactionStatus.Queued.ToString();
            lsEventLog.LOTID = lot.LOTID;
            if (eventType == TransactionType.Deposit.ToString())
            {
                lsEventLog.NUMBEROFSHARES = lot.NUMBEROFSHARES.Value;
                lsEventLog.COSTBASIS = lot.COSTBASIS.Value;
                lsEventLog.DATEACQUIRED = lot.LOTDATE.Value;
                lsEventLog.TAXFUNDAMOUNT = GetTaxFundingAmount(lot); 
                lsEventLog.EXERCISEFUNDAMOUNT = GetExerciseFundingAmount(lot);
                lsEventLog.DEPOSITID = context.Database
                                              .SqlQuery<Int64>("SELECT SEQ_EMS_LONG_SHARES_DEPOSIT_ID.NEXTVAL FROM DUAL")
                                              .FirstOrDefault();
            }
            lsEventLog.LASTMODUSERID = 0;
            CreateLongSharesEventLog(lsEventLog);
        }

        private string GetTickerSymbol(int companyId)
        {
            var company = context.BS__EMS_COMPANIES
                                     .Where(c => c.COMPANYID == companyId)
                                     .Select(c => new { c.TICKERSYMBOL }).FirstOrDefault();
            return company.TICKERSYMBOL;
        }

        private int GetBrokerId(int companyId)
        {
            var brokerRelation = _brokerRepository.GetBrokerRelation(companyId);
            var brokerId = brokerRelation.DefaultBrokerId ?? brokerRelation.FixBrokerId;
            if (!brokerId.HasValue)
            {
                return 0;
            }
            return brokerId.Value;
        }

        private string GetAccountNumber(int brokerId, decimal equityHolderId)
        {
            // Get AccountNumber from ems_participant_advisor 
            // using brokerid and equityholderid
            var pa1 = new OracleParameter("EQUITYHOLDERID", equityHolderId);
            var pa2 = new OracleParameter("BROKERID", brokerId);
            var parameters = new object[] { pa1, pa2 };
            string accountNumber =
                context.Database.SqlQuery<string>(
                    "select f_decrypt(pa.accountnumber) " +
                    "  from ems_participant_advisor pa " +
                    " where pa.equityholderid = :EQUITYHOLDERID " +
                    "   and pa.brokerid = :BROKERID",
                    parameters).FirstOrDefault();

            return accountNumber;
        }

        private decimal GetTaxFundingAmount(EMS_LONG_SHARES_LOT lot)
        {
            decimal taxFundingAmount = 0;
            if (lot.ACQUISITIONSOURCE == "OptionExercise")
            {
                var exercise = context.BS__EMS_STOCK_OPTION_EXERCISES
                                      .Where(e => e.EXERCISEID == lot.EXERCISEID)
                                      .Select(e => new
                                      {
                                          TaxPaymentMethod = e.TAXPAYMENTMETHOD,
                                          TaxFundingAmount = OracleFunctions.F_EMS_TRANSACTION_TAX_AMOUNT(e.EXERCISEID, "OptionExercise")
                                      }).FirstOrDefault();

                taxFundingAmount = (exercise.TaxPaymentMethod == "ACCOUNT") ? exercise.TaxFundingAmount : 0;

            }
            else if (lot.ACQUISITIONSOURCE == "RSRelease")
            {
                var rstaxevent = context.EMS_RS_TAXABLE_EVENTS
                                      .Where(e => e.RSTAXABLEEVENTID == lot.RSTAXABLEEVENTID)
                                      .Select(e => new
                                      {
                                          TaxPaymentMethod = e.TAXPAYMENTMETHOD,
                                          TaxFundingAmount = 
                                          OracleFunctions.F_EMS_TRANSACTION_TAX_AMOUNT(e.RSTAXABLEEVENTID,
                                                  e.RSTAXEVENTTYPECODE == "83b" 
                                                                        ? "83bElection"
                                                                        : e.RSTAXEVENTTYPECODE == "NV"
                                                                        ? "FullRSTax"
                                                                        : e.RSTAXEVENTTYPECODE == "DV"
                                                                        ? "RSTaxAtDeferral"
                                                                        : e.RSTAXEVENTTYPECODE == "DR"
                                                                        ? "RSTaxAtRelease"
                                                                        : e.RSTAXEVENTTYPECODE)
                                      }).FirstOrDefault();

                taxFundingAmount = (rstaxevent.TaxPaymentMethod == "ACCOUNT") ? rstaxevent.TaxFundingAmount : 0;          
            }

            return taxFundingAmount;
        }

        private decimal GetExerciseFundingAmount(EMS_LONG_SHARES_LOT lot)
        {
            decimal exerciseFundingAmount = 0;
            if (lot.ACQUISITIONSOURCE == "OptionExercise"
            &&  lot.BS__EMS_STOCK_OPTION_EXERCISE.TAXPAYMENTMETHOD == "ACCOUNT")
            {
                exerciseFundingAmount = lot.BS__EMS_STOCK_OPTION_EXERCISE.SHARESEXERCISED * lot.BS__EMS_STOCK_OPTION_EXERCISE.BS__EMS_OPTION_GRANT.GRANTPRICE.Value;
            }

            return exerciseFundingAmount;
        }

        private void ProcessQueuedSharesDepositItems(PartnerAPIClient partnerApiClient)
        {
            try
            {
                var depositRequests = new List<DepositRequest>();

                // Get all partner issuer
                var issuers = context.PARTINT_ISSUERS.Where(i => i.PARTNERID == partnerApiClient.PartnerId).ToList();

                // Process queued requests per partner issuer.
                foreach (var issuer in issuers)
                {
                    // Get all Queued Shares Deposit Request Event
                    var entities = context.EMS_LONG_SHARES_EVENT_LOG
                                            .Where(l => l.EVENTSTATUS == TransactionStatus.Queued.ToString()
                                                     && l.EVENTTYPE == TransactionType.Deposit.ToString()
                                                     && l.EMS_LONG_SHARES_LOT.COMPANYID == issuer.COMPANYID)
                                            .ToList();

                    foreach (var entity in entities)
                    {
                        // Process if retry count is less than MAXRETRYCOUNT
                        if (entity.RETRYCOUNT < partnerApiClient.APIMaxRetryCount)
                        {
                            // Get the Broker Id
                            var brokerId = GetBrokerId(entity.EMS_LONG_SHARES_LOT.COMPANYID.ToInt());
                            if (brokerId > 0)
                            {
                                var depositReq = new DepositRequest();
                                depositReq.DepositID = entity.DEPOSITID;
                                depositReq.AccountNumber = GetAccountNumber(brokerId, entity.EMS_LONG_SHARES_LOT.EQUITYHOLDERID.Value);
                                depositReq.LotId = entity.LOTID;
                                depositReq.TickerSymbol = GetTickerSymbol((int)entity.EMS_LONG_SHARES_LOT.COMPANYID);
                                depositReq.NumberOfShares = entity.NUMBEROFSHARES;
                                depositReq.CostBasis = entity.COSTBASIS;
                                depositReq.DateAcquired = DateTime.Today;
                                depositReq.ShareSource = entity.EMS_LONG_SHARES_LOT.ACQUISITIONSOURCE;
                                depositReq.TaxFundingAmount = entity.TAXFUNDAMOUNT;
                                depositReq.ExerciseFundingAmount = entity.EXERCISEFUNDAMOUNT;
                                depositRequests.Add(depositReq);
                            }

                            entity.RETRYCOUNT += 1;
                        }
                        else
                        {
                            entity.EVENTSTATUS = TransactionStatus.Error.ToString();
                        }
                        context.SaveChanges();
                    }
                }

                var sharesDepositRequests = new SharesDepositRequests();
                sharesDepositRequests.deposits = depositRequests;

                if (depositRequests.Count > 0)
                {
                    // Send Shares Deposit Requests
                    var depositResponse = SendSharesDepositRequest(partnerApiClient, sharesDepositRequests);

                    // Update the Deposit Request transactions status to 'Requested'
                    if (depositResponse != null)
                    {
                        UpdateLotDepositStatus(depositResponse);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private List<DepositResponse> SendSharesDepositRequest(PartnerAPIClient partnerApiClient, SharesDepositRequests sharesDepositRequests)
        {
            HttpStatusCode statusCode;
            var jsonRequest = JsonConvert.SerializeObject(sharesDepositRequests);
            var depositResponse = partnerApiClient.SendDepositRequest(jsonRequest, out statusCode);
            if (statusCode != HttpStatusCode.Accepted && statusCode != HttpStatusCode.OK)
            {
                throw new InvalidOperationException(
                      string.Format("Unexpected HTTP response status code.\r\n\tStatus Code: {0} ({1})\r\n\tRequest: {2}",
                      Enum.GetName(statusCode.GetType(), statusCode), (int)statusCode, "SharesDepositRequest"));
            }
            return depositResponse;
        }

        private void UpdateLotDepositStatus(List<DepositResponse> depositResponse)
        {
            
            depositResponse.ForEach(d =>
            {
                // Update long shares event log record
                var entity = context.EMS_LONG_SHARES_EVENT_LOG
                                    .Where(t => t.LOTID == d.LotId
                                             && t.EVENTSTATUS == TransactionStatus.Queued.ToString()
                                             && t.EVENTTYPE == TransactionType.Deposit.ToString())
                                    .FirstOrDefault();
                entity.EVENTSTATUS = (d.Result == 200) ? TransactionStatus.Requested.ToString() : TransactionStatus.Queued.ToString();
                entity.LASTMODDATETIME = DateTime.Now;
                context.SaveChanges();
            });
        }
        #endregion
    }
}
