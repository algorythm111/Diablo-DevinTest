using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares;
using EM.BusinessLogic.LongShares.Enums;
using EM.Entities.Helpers;
using EM.Entities.LongShares;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;

namespace EM.Entities.Repositories
{
    public class LongSharesRepository : SessionInfoRepository, ILongSharesRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IBrokerRepository _brokerRepository;

        public LongSharesRepository(IOracleContext databaseContext, IBrokerRepository brokerRepository) : base(databaseContext)
        {
            _brokerRepository = brokerRepository;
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
                                // Create an entry in the ems_long_shares_transaction for the SharesDepositConfirmation.
                                EMS_LONG_SHARES_TRANSACTION lsTransaction = new EMS_LONG_SHARES_TRANSACTION();
                                lsTransaction.STATUS = (d.Result == 200) ? TransactionStatus.Confirmed.ToString() : TransactionStatus.Error.ToString();
                                lsTransaction.TRANSACTIONSHARES = lsLot.NUMBEROFSHARES;
                                lsTransaction.TRANSACTIONTYPE = TransactionType.Deposit.ToString();
                                lsTransaction.LOTID = lsLot.LOTID;
                                lsTransaction.MARKETPRICE = lsLot.COSTBASIS;
                                lsTransaction.TRANSACTIONDATE = DateTime.Now;
                                lsTransaction.LASTMODUSERID = userId;
                                lsTransaction.REQUESTTRANSACTIONID = d.DepositID;
                                CreateLongSharesTransaction(lsTransaction);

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
                                        lsLot.STATUS = "Active";
                                    }
                                }
                                else
                                {
                                    lsLot.STATUS = "Error";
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
                                if (!IsTransactionFound(d.LotId, TransactionType.RSSale.ToString(), TransactionStatus.Requested.ToString()))
                                {
                                    // Add error code to resultDetails
                                    resultDetails.Add((int)ConfirmationError.RSSALE_REQUEST_NOT_FOUND);
                                }

                                // Validate if RS Sale Request is already completed.
                                if (IsTransactionFound(d.LotId, TransactionType.RSSale.ToString(), TransactionStatus.Completed.ToString()))
                                {
                                    // Add error code to resultDetails
                                    resultDetails.Add((int)ConfirmationError.RSSALE_REQUEST_COMPLETE);
                                }

                                if (resultDetails.Count <= 0)
                                {
                                    // Create an entry in the ems_long_shares_transaction for the RSSalesConfirmation.
                                    EMS_LONG_SHARES_TRANSACTION lsTransaction = new EMS_LONG_SHARES_TRANSACTION();
                                    lsTransaction.STATUS = (d.RemainingSharesToBeSold == 0) ? TransactionStatus.Completed.ToString() : TransactionStatus.Confirmed.ToString();
                                    lsTransaction.TRANSACTIONSHARES = d.SharesSold;
                                    lsTransaction.TRANSACTIONTYPE = TransactionType.RSSale.ToString();
                                    lsTransaction.LOTID = lsLot.LOTID;
                                    lsTransaction.MARKETPRICE = d.SalePrice;
                                    lsTransaction.TRANSACTIONDATE = DateTime.Now;
                                    lsTransaction.LASTMODUSERID = userId;
                                    int result = AddSalesConfirmation(lsTransaction);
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

        public List<LongSharesLot> GetLongShares(int companyId, int roleId)
        {
            try
            {
                return this.GetLongSharesRaw(companyId, roleId, null).ToList();
            }
            catch (Exception ex)
            {
                Log.Error("Unable to get long shares list.", ex);
            }
            return new List<LongSharesLot>();
        }
        public List<LongSharesLot> GetLongSharesForEquityHolder(int companyId, int roleId, int equityHolderId)
        {
            try
            {
                if (!this.LongSharesFeatureEnabledForParticipant(companyId))
                {
                    return new List<LongSharesLot>();
                }

                return this.GetLongSharesRaw(companyId, roleId, equityHolderId).ToList();
            }
            catch (Exception ex)
            {
                Log.Error("Unable to get long shares list.", ex);
            }
            return new List<LongSharesLot>();
        }
        public LongSharesLotDetail GetLongSharesLotDetail(int companyId, int roleId, int lotId)
        {
            var longSharesLotDetail = new LongSharesLotDetail();

            try
            {
                longSharesLotDetail = context.Database.SqlQuery<LongSharesLotDetail>(
                    @"begin pkg_ems_long_shares.sp_get_long_shares_details(in_companyid => :COMPANYID, in_roleid => :ROLEID, in_lotid => :LOTID, out_recordset => :RECORDSET); end;",
                    new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("ROLEID",    roleId),
                    new OracleParameter("LOTID",     lotId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).FirstOrDefault();
            }
            catch (Exception ex)
            {
                Log.Error("Unable to get long shares transaction detail.", ex);
            }
            return longSharesLotDetail;
        }
        #endregion

        #region Public non-interface methods
        public decimal CalculateSharesAvailableForSale(decimal lotShares, decimal sharesTransferedInto, decimal sharesSold, decimal sharesTransferedOut)
        {
            return (lotShares + sharesTransferedInto) - (sharesSold + sharesTransferedOut);
        }

        public decimal CalculateSharesSoldOrTransfered(decimal lotShares, decimal sharesTransferedOut)
        {
            return lotShares + sharesTransferedOut;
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

        private int AddSalesConfirmation(EMS_LONG_SHARES_TRANSACTION lsTransaction)
        {
            int result = 0;

            try
            {
                // Create an entry in the ems_long_shares_transaction for the SalesConfirmation.
                CreateLongSharesTransaction(lsTransaction);

                // Set result to 200 (Successful)
                result = (int)ResultCodes.SUCCESSFUL;
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to add sales confirmation transaction for long shares - ", ex);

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

        private decimal GetTotalSharesConfirmed(int lotid, string transactionType, string transactionStatus)
        {
            decimal totalShares = 0;

            try
            {
                string txnSharesSql = $"select nvl(sum(lst.transactionshares), 0) " +
                                       "  from ems_long_shares_transaction lst " +
                                       " where lst.lotid = :LOTID " +
                                       "   and lst.transactiontype = :TRANSACTIONTYPE " +
                                       "   and lst.status = :TRANSACTIONSTATUS ";

                var p1 = new OracleParameter("LOTID", lotid);
                var p2 = new OracleParameter("TRANSACTIONTYPE", transactionType);
                var p3 = new OracleParameter("TRANSACTIONSTATUS", transactionStatus);
                var parameters = new object[] { p1, p2, p3 };
                totalShares =
                    context.Database.SqlQuery<decimal>(txnSharesSql, parameters).FirstOrDefault();
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to get confirmed " + transactionType + " total shares - ", ex);
            }

            return totalShares;
        }

        private bool IsTransactionFound(int lotid, string transactionType, string transactionStatus)
        {
            int txnRecordCount = 0;

            try
            {

                txnRecordCount = context.EMS_LONG_SHARES_TRANSACTIONS.Count(y => y.LOTID == lotid
                                                                               && y.TRANSACTIONTYPE == transactionType
                                                                               && y.STATUS == transactionStatus);
            }
            catch (Exception ex)
            {
                //catch and log exception
                Log.Error("Failed to check if transaction is found - ", ex);
            }

            return (txnRecordCount > 0) ? true : false;
        }

        private RSSalesConfirmationResult CreateRSSalesConfResultObject(int lotId, List<int> resultDetail)
        {
            var RSSalesConfResult = new RSSalesConfirmationResult();

            RSSalesConfResult.LotId = lotId;
            RSSalesConfResult.Result = (resultDetail.Count == 0) ? (int)ResultCodes.SUCCESSFUL : (resultDetail.Contains((int)ConfirmationError.UNKNOWN) ? (int) ResultCodes.INTERNAL_SERVER_ERROR : (int) ResultCodes.BAD_REQUEST); 
            RSSalesConfResult.ResultDetail = resultDetail;

            return RSSalesConfResult;
        }

        private bool LongSharesFeatureEnabledForParticipant(int companyId)
        {
            bool enabled = context.EMS_COMPANY_EXTENDED.Where(ce => ce.COMPANYID == companyId && ce.PPT_PRT_SHOWLONGSHARES.ToUpper() == "Y")
                .Join(
                    context.EMS_FEATURE_PARTNER_ISSUERS.Where(fpi => fpi.ENABLED.ToUpper() == "Y"),
                    ce => ce.COMPANYID,
                    fpi => fpi.COMPANYID,
                    (ce, fpi) => fpi
                )
                .Join(
                    context.EMS_FEATURE_PARTNERS.Where(fp => fp.ENABLED.ToUpper() == "Y"),
                    fpi => new { fpi.FEATUREID, fpi.PARTNERID },
                    fp => new { fp.FEATUREID, fp.PARTNERID },
                    (fpi, fp) => fp.FEATUREID
                )
                .Join(
                    context.EMS_FEATURES.Where(f => f.FEATURECODE.ToUpper() == "LONGSHARES"),
                    fp => fp,
                    f => f.FEATUREID,
                    (fp, f) => true
                )
                .FirstOrDefault();

            return enabled;
        }

        private IEnumerable<LongSharesLot> GetLongSharesRaw(int companyId, int roleId, int? equityHolderId)
        {
            const string sql =
                @"select
                    lsl.lotid,
                    lsl.lotdate,
                    lsl.numberofshares,
                    lsl.costbasis,
                    e.equityholdercode,
                    f_ems_equityholder_name(e.equityholderid, 'H', :companyid, :roleid) name,
                    s.securityname,
                    nvl(pkg_ems_long_shares.f_get_transaction_shares(lsl.lotid, 'TransferIntoPartnerAccount'), 0) transferInPartner,
                    nvl(pkg_ems_long_shares.f_get_transaction_shares(lsl.lotid, 'TransferOutOfPartnerAccount'), 0) transferOutPartner,
                    nvl(pkg_ems_long_shares.f_get_transaction_shares(lsl.lotid, 'sale'),0) as sharessold,
                    lsl.status,
                    lsl.acquisitionsource as sourceevent,
                    case
                        when lsl.acquisitionsource = 'ESPP' then (
                            select 'OP'||op.offeringperiodnum||'PP'||pp.purchaseperiodnum
                            from espp_employee_transaction et
                            inner join espp_purchase_period pp on pp.purchaseperiodid = et.purchaseperiodid
                            inner join espp_offering_period op on op.offeringperiodid = pp.offeringperiodid
                            where et.employeetransactionid = lsl.employeetransactionid )
                        when lsl.acquisitionsource = 'OptionExercise' then (
                            select og.grantnumber
                            from bs__ems_stock_option_exercise soe
                            inner join bs__ems_option_grant og on og.grantid = soe.grantid
                            where soe.exerciseid = lsl.exerciseid )
                        when lsl.acquisitionsource = 'RSRelease' then (
                            select r.awardnumber
                            from ems_rs_taxable_event rte
                            inner join ems_rs_award r on r.rsawardid = rte.rsawardid
                            where rte.rstaxableeventid = lsl.rstaxableeventid )
                        else null
                    end as sourceid,
                    lot.granttype,
                    lot.grantpricepaymentmethod,
                    lot.taxpaymentmethod
                from ems_long_shares_lot lsl
                inner join ems_equityholder e
                    on e.equityholderid = lsl.equityholderid
                inner join bs__ems_securities s
                    on s.securityid = lsl.securityid
                left join (
                    select
                        ls.lotid,
                        ls.acquisitionsource,
                        case when ls.exerciseid is not null then ls.exerciseid
                            when ls.rstaxableeventid is not null then ls.rstaxableeventid
                            else null end as txnid,
                        case when ls.exerciseid is not null then g.optiontypecode
                            when ls.rstaxableeventid is not null then r.restrictedstocktypecode
                            else '' end as granttype,
                        case when ls.exerciseid is not null then ex.grantpricepaymentmethod
                            when ls.rstaxableeventid is not null then ''
                            else '' end as grantpricepaymentmethod,
                        case when ls.exerciseid is not null then ex.taxpaymentmethod
                            when ls.rstaxableeventid is not null then rte.taxpaymentmethod
                            else '' end as taxpaymentmethod
                    from ems_long_shares_lot ls
                    left join bs__ems_stock_option_exercise ex
                        on ex.exerciseid = ls.exerciseid
                    left join bs__ems_option_grant g
                        on g.grantid = ex.grantid
                    left join ems_rs_taxable_event rte
                        on rte.rstaxableeventid = ls.rstaxableeventid
                    left join ems_rs_award r
                        on r.rsawardid = rte.rsawardid
                    where ls.companyid = :companyid 
                ) lot
                    on lot.lotid = lsl.lotid
                where lsl.companyid = :companyid
                    and (:equityholderid is null or lsl.equityholderid = :equityholderid)
                order by lsl.lotdate desc";
            var companyIdParam = new OracleParameter(":companyid", companyId);
            var roleidParam = new OracleParameter(":roleid", roleId);
            var eqHolderIdParam = new OracleParameter(":equityholderid", equityHolderId);
            var qryParams = new object[] { companyIdParam, roleidParam, companyIdParam, companyIdParam, eqHolderIdParam, eqHolderIdParam };

            var entities = context.Database.SqlQuery<LongSharesLot>(sql, qryParams).ToList();

            var awardTrans = new AwardEnumTranslator();
            return entities.Select(e =>
            {
                if (!string.IsNullOrEmpty(e.granttype))
                {
                    e.granttype = awardTrans.TranslateAwardType(e.granttype).ToString();
                }
                e.sharesSoldOrTransfered = this.CalculateSharesSoldOrTransfered(e.sharessold, e.transferOutPartner);
                e.availableshares = this.CalculateSharesAvailableForSale(e.numberofshares, e.transferInPartner, e.sharessold, e.transferOutPartner);
                
                return e;
            })
            .ToList();
        }
        #endregion
    }
}
