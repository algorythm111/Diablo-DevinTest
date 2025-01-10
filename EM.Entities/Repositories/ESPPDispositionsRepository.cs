using Datadog.Trace.Annotations;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Equityholders;
using EM.Entities.ESPP;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class ESPPDispositionsRepository : SessionInfoRepository, IESPPDispositionsRepository, IFieldLevelRestrictionFilter
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<ESPPDispositionsRepository>();
        private readonly IFeatureRepository featureRepository;
        private Expression<Func<EMS_EQUITYHOLDER, bool>> restrictionPredicate;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;

        public ESPPDispositionsRepository(IOracleContext dbContext, 
            IFeatureRepository featureRepository, 
            IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository) : base(dbContext)
        {         
            this.featureRepository = featureRepository;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
        }

        [Trace]
        public ISaveResult DeleteEsppDisposition(int esppDispositionId)
        {
            var result = new SaveResult();
            var disposition =
                context.ESPP_DISPOSITIONS.FirstOrDefault(x => x.DISPOSITIONID == esppDispositionId);
            if (disposition == null)
            {
                result.Errors.Add("Could not find the disposition to delete.");
                return result;
            }
            try
            {
                context.ESPP_DISPOSITIONS.Remove(disposition);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting ESPP disposition with id {EsppDispositionId}", esppDispositionId);
                result.Errors.Add("There was an error deleting ESPP disposition.");
                return result;
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteEsppDispositionPurchaseLots(int dispositionId)
        {
            var result = new SaveResult();
            try
            {
                var lotsCount =
                    context.ESPP_SALE_DISP_PURCH_LOTS.Where(x => x.DISPOSITIONID == dispositionId).ToList().Count;
                if (lotsCount > 0)
                {
                    var dispLotsToDelete =
                        context.ESPP_SALE_DISP_PURCH_LOTS.Where(x => x.DISPOSITIONID == dispositionId);
                    context.ESPP_SALE_DISP_PURCH_LOTS.RemoveRange(dispLotsToDelete);
                    result.RecordsChanged += context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting ESPP disposition lot with id {EsppDispositionLotId}", dispositionId);
                result.Errors.Add("There was an error deleting ESPP disposition lot.");
                return result;
            }
            return result;
        }

        [Trace]
        public ESPPDisposition GetEsppDisposition(int companyId, int dispositionId)
        {
            var predicate = PredicateBuilder.True<ESPP_DISPOSITIONS>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            predicate = predicate.And(x => x.DISPOSITIONID == dispositionId);
            return QueryEsppDispositions_1(predicate, IsMultiCurrencyEnabled(companyId)).FirstOrDefault();
        }

        [Trace]
        public List<ESPPDisposition> GetEsppDispositions(int companyId)
        {
            var predicate = PredicateBuilder.True<ESPP_DISPOSITIONS>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            return QueryEsppDispositions(predicate, IsMultiCurrencyEnabled(companyId));
        }

        [Trace]
        public List<ESPPDisposition> GetEsppDispositionsByEquityHolderId(int companyId, int equityHolderId)
        {
            var predicate = PredicateBuilder.True<ESPP_DISPOSITIONS>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.EQUITYHOLDERID == equityHolderId);
            return QueryEsppDispositions_1(predicate, IsMultiCurrencyEnabled(companyId));
        }

        [Trace]
        public List<ESPPDispositionShallow> GetEsppDispositionsByEquityHolderIdShallow(int companyId, int equityHolderId)
        {
            var begin = DateTime.Now;
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (equityHolderId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(equityHolderId), "Argument must be greater than zero.");
            }
            var dispositionsRaw = context.Database.SqlQuery<ESPPDispositionRaw>(
                @"begin pkg_espp_dispositions.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var dispositions = MapRawToBusinessObject(dispositionsRaw, IsMultiCurrencyEnabled(companyId));
            Log.Debug("Method: {MethodName}, Execution Time: {TotalMilliseconds} Milliseconds, Record Count: {DispositionCount}", System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, dispositions.Count);
            return dispositions;
        }

        [Trace]
        private List<ESPPDispositionShallow> MapRawToBusinessObject(List<ESPPDispositionRaw> raw, bool isMulticurrencyEnabled = false)
        {
            var dispositions = new List<ESPPDispositionShallow>();
            var translator = new ESPPEnumTranslator();
            ESPPDispositionShallow disposition;
            foreach (var record in raw)
            {
                disposition = new ESPPDispositionShallow();
                disposition.BrokerFees = record.BROKERFEES;
                disposition.Commission = record.COMMISSION;
                disposition.DispositionDate = record.DISPOSITIONDATE?.Date ?? new DateTime();
                disposition.DispositionNumber = record.DISPOSITIONNUMBER;
                disposition.DispositionPrice = record.SALEPRICE;
                disposition.DispositionSequenceNumber = record.SEQUENCENR.ToInt();
                disposition.DispositionType = translator.TranslateEsppDispositionType(record.DISPOSITIONTYPE);
                disposition.EquityHolderId = record.EQUITYHOLDERID.ToInt();
                disposition.FeesPaid = record.FEESPAID;
                disposition.Id = record.DISPOSITIONID.ToInt();
                disposition.SecFee = record.SECFEE;
                disposition.Shares = record.NRSHARES;
                disposition.ShippingAndHandling = record.SHIPPINGANDHANDLING;
                disposition.TransactionFees = record.TRANSACTIONFEES;
                disposition.DispositionCurrency = isMulticurrencyEnabled ? record.DISPOSITIONCURRENCY??string.Empty: null;
                dispositions.Add(disposition);
            }
            return dispositions;
        }

        [Trace]
        private Expression<Func<ESPP_DISPOSITIONS, bool>> BuildFilterPredicate(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<ESPP_DISPOSITIONS>();

            if (filters != null)
            {
                if (filters.ContainsKey("equityHolder.displayName"))
                {
                    var searchItem = filters["equityHolder.displayName"].FirstOrDefault();
                    if (searchItem.Contains(","))
                    {
                        var lastname = searchItem.Split(',')[0].Trim();
                        var firstname = searchItem.Split(',')[1].Trim();
                        predicate =
                            predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(firstname.ToLower()) && x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(lastname.ToLower()));
                    }
                    else
                    {
                        predicate =
                            predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem.ToLower()) || x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem.ToLower()));
                    }
                }

                if (filters.ContainsKey("equityHolder.equityHolderCode"))
                {
                    var searchItem = filters["equityHolder.equityHolderCode"].FirstOrDefault();
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem.ToLower()));
                }
                if (filters.ContainsKey("dispositionSequenceNumber"))
                {
                    var searchItem = filters["dispositionSequenceNumber"].FirstOrDefault();
                    //predicate = predicate.And(x => x.SEQUENCENR.ToString().Contains(searchItem));

                    predicate = predicate.And(x => x.SEQUENCENR.ToChar().Contains(searchItem));
                }
                if (filters.ContainsKey("dispositionNumber"))
                {
                    var searchItem = filters["dispositionNumber"].FirstOrDefault();
                    predicate = predicate.And(x => x.DISPOSITIONNUMBER.ToLower().Contains(searchItem.ToLower()));
                }

                if (filters.ContainsKey("dispositionType") && filters["dispositionType"].Count > 0)
                {
                    var searchItems = filters["dispositionType"].ToList();
                    var translator = new ESPPEnumTranslator();
                    var codes = new List<string>();
                    foreach (var item in searchItems)
                    {
                        var code = translator.TranslateEsppDispositionType(item.GetValueFromDescription<ESPPDispositionType>());
                        codes.Add(code);
                    }
                    predicate = predicate.And(x => codes.Contains(x.DISPOSITIONTYPE));

                }

                if (filters.ContainsKey("dispositionDate") && filters["dispositionDate"].Count == 2)
                {
                    if (filters["dispositionDate"][0] != "")
                    {
                        var startDate = filters["dispositionDate"][0].ToDateTime();
                        predicate = predicate.And(x => x.DISPOSITIONDATE >= startDate);
                    }
                    if (filters["dispositionDate"][1] != "")
                    {
                        var endDate = filters["dispositionDate"][1].ToDateTime();
                        predicate = predicate.And(x => x.DISPOSITIONDATE <= endDate);
                    }
                }
                if (filters.ContainsKey("shares"))
                {
                    var searchItem = filters["shares"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => x.NRSHARES == searchItem);
                }

                if (filters.ContainsKey("dispositionPrice"))
                {
                    var searchItem = filters["dispositionPrice"].FirstOrDefault().ToDecimal();
                    predicate = predicate.And(x => x.SALEPRICE == searchItem);
                }
            }
            return predicate;
        }

        [Trace]
        public int CountEsppDispositions(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<ESPP_DISPOSITIONS>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }
            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.ESPP_DISPOSITIONS.AsExpandable().Where(predicate).Count();
            return count;

        }

        [Trace]
        public async Task<bool> ValidateFilter(Dictionary<string, int> ids, int userId, int companyId, EquityHolderFilterLevel level)
        {
            var id = 0;
            if (ids.ContainsKey("id"))
            {
                id = ids["id"];
            }
            restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);

            switch (level)
            {
                case EquityHolderFilterLevel.Disposition:
                    var predicateDispositionEvent = PredicateBuilder.True<ESPP_DISPOSITIONS>();
                    predicateDispositionEvent = predicateDispositionEvent.And(x => x.DISPOSITIONID == id);
                    if (restrictionPredicate != null)
                    {
                        predicateDispositionEvent = predicateDispositionEvent.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
                    }
                    return await context.ESPP_DISPOSITIONS.AsExpandable().AnyAsync(predicateDispositionEvent);

            }
            return true;
        }

        [Trace]
        public List<ESPPDisposition> GetEsppDispositionsWithPaging(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var dispositions = new List<ESPPDisposition>();
            var translator = new ESPPEnumTranslator();

            var predicate = PredicateBuilder.True<ESPP_DISPOSITIONS>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }
            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }


            var entities = context.ESPP_DISPOSITIONS.AsExpandable().Where(predicate)
                .Select(x => new
                {
                    Id = x.DISPOSITIONID,
                    dispositionSequenceNumber = x.SEQUENCENR,
                    dispositionNumber = x.DISPOSITIONNUMBER,
                    esppDispositionType = x.DISPOSITIONTYPE,
                    dispositionDate = x.DISPOSITIONDATE,
                    shares = x.NRSHARES,
                    dispositionPrice = x.SALEPRICE,
                    equityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    firstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    lastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    equityholderId = x.EQUITYHOLDERID,
                    ownerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                    dispositionCurrency = x.DISPOSITIONCURRENCY

                }).Sort(GetSort(sortColumn), sortDescending);

            var materialized = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
            foreach (var entity in materialized)
            {
                var disposition = new ESPPDisposition();
                disposition.Id = entity.Id.ToInt();
                disposition.DispositionId = entity.Id.ToInt();
                disposition.DispositionSequenceNumber = entity.dispositionSequenceNumber.ToInt();
                disposition.DispositionNumber = entity.dispositionNumber;
                disposition.DispositionDate = entity.dispositionDate?.Date ?? new DateTime();
                disposition.Shares = entity.shares;
                disposition.DispositionPrice = entity.dispositionPrice;
                disposition.DispositionType = translator.TranslateEsppDispositionType(entity.esppDispositionType);

                disposition.EquityHolder = new EquityHolder
                {
                    Id = Convert.ToInt32(entity.equityholderId),
                    EquityHolderCode = entity.equityHolderCode,
                    FirstName = entity.firstName,
                    LastName = entity.lastName,
                    OwnerName = entity.ownerName
                };

                disposition.DispositionCurrency = IsMultiCurrencyEnabled(companyId) ? entity.dispositionCurrency??string.Empty:null;

                dispositions.Add(disposition);
            }

            return dispositions;
        }

        [Trace]
        private string GetSort(string sortCol)
        {
            if (sortCol == "equityHolder.displayName") return "lastName";
            if (sortCol == "equityHolder.equityHolderCode") return "equityHolderCode";
            if (sortCol == "dispositionSequenceNumber") return "dispositionSequenceNumber";
            if (sortCol == "dispositionNumber") return "dispositionNumber";
            if (sortCol == "dispositionType") return "esppDispositionType";
            if (sortCol == "dispositionDate") return "dispositionDate";
            if (sortCol == "shares") return "shares";
            if (sortCol == "dispositionPrice") return "dispositionPrice";
            return "dispositionDate";
        }
        [Trace]
        public void SetRestrictionPredicate(int userId, int companyId)
        {
            if (restrictionPredicate == null)
            {
                restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            }
        }
        [Trace]
        private List<ESPPDisposition> QueryEsppDispositions(Expression<Func<ESPP_DISPOSITIONS, bool>> predicate, bool isMultiCurrencyEnabled = false)
        {
            var dispositions = new List<ESPPDisposition>();

            var entities = context.ESPP_DISPOSITIONS.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.DISPOSITIONID,
                dispositionSequenceNumber = x.SEQUENCENR,
                dispositionNumber = x.DISPOSITIONNUMBER,
                esppDispositionType = x.DISPOSITIONTYPE,
                dispositionDate = x.DISPOSITIONDATE,
                shares = x.NRSHARES,
                dispositionPrice = x.SALEPRICE,
                equityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                firstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                lastName = x.EMS_EQUITYHOLDER.LASTNAME,
                equityholderId = x.EQUITYHOLDERID,
                dispositionCurrency = x.DISPOSITIONCURRENCY
            }).ToList();


            var translator = new ESPPEnumTranslator();

            foreach (var entity in entities)
            {
                var disposition = new ESPPDisposition();
                disposition.Id = entity.Id.ToInt();
                disposition.DispositionId = entity.Id.ToInt();
                disposition.DispositionSequenceNumber = entity.dispositionSequenceNumber.ToInt();
                disposition.DispositionNumber = entity.dispositionNumber;
                disposition.DispositionDate = entity.dispositionDate?.Date ?? new DateTime();
                disposition.Shares = entity.shares;
                disposition.DispositionPrice = entity.dispositionPrice;
                disposition.DispositionType = translator.TranslateEsppDispositionType(entity.esppDispositionType);
                disposition.DispositionCurrency = isMultiCurrencyEnabled ? entity.dispositionCurrency??string.Empty : null;

                disposition.EquityHolder = new EquityHolder
                {
                    Id = Convert.ToInt32(entity.equityholderId),
                    EquityHolderCode = entity.equityHolderCode,
                    FirstName = entity.firstName,
                    LastName = entity.lastName
                };
                dispositions.Add(disposition);
            }

            return dispositions;
        }

        [Trace]
        private List<ESPPDisposition> QueryEsppDispositions_1(Expression<Func<ESPP_DISPOSITIONS, bool>> predicate, bool isMulticurrencyEnabled = false)
        {
            var dispositions = new List<ESPPDisposition>();

            var entities = context.ESPP_DISPOSITIONS.AsExpandable().Where(predicate).Select(x => new
            {
                id = x.DISPOSITIONID,
                dispositionSequenceNumber = x.SEQUENCENR,
                dispositionNumber = x.DISPOSITIONNUMBER,
                esppDispositionType = x.DISPOSITIONTYPE,
                dispositionDate = x.DISPOSITIONDATE,
                shares = x.NRSHARES,
                dispositionPrice = x.SALEPRICE,
                equityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                companyId = x.EMS_EQUITYHOLDER.COMPANYID,
                firstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                lastName = x.EMS_EQUITYHOLDER.LASTNAME,
                ownerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                shippingAndHandling = x.SHIPPINGANDHANDLING,
                brokerFees = x.BROKERFEES,
                transactionFees = x.TRANSACTIONFEES,
                commission = x.COMMISSION,
                secFee = x.SECFEE,
                feesPaid = x.FEESPAID,
                equityholderId = x.EQUITYHOLDERID,
                dispositionCurrency = x.DISPOSITIONCURRENCY
            }).ToList();

            var translator = new ESPPEnumTranslator();

            foreach (var entity in entities)
            {
                var disposition = new ESPPDisposition();
                disposition.Id = entity.id.ToInt();
                disposition.DispositionId = entity.id.ToInt();
                disposition.DispositionSequenceNumber = entity.dispositionSequenceNumber.ToInt();
                disposition.DispositionNumber = entity.dispositionNumber;
                disposition.DispositionDate = entity.dispositionDate?.Date ?? new DateTime();
                disposition.Shares = entity.shares;
                disposition.DispositionPrice = entity.dispositionPrice;
                disposition.DispositionType = translator.TranslateEsppDispositionType(entity.esppDispositionType);
                disposition.ShippingAndHandling = entity.shippingAndHandling;
                disposition.BrokerFees = entity.brokerFees;
                disposition.TransactionFees = entity.transactionFees;
                disposition.SecFee = entity.secFee;
                disposition.Commission = entity.commission;
                disposition.FeesPaid = entity.feesPaid;
                disposition.EquityHolder = new EquityHolder
                {
                    Id = Convert.ToInt32(entity.equityholderId),
                    EquityHolderCode = entity.equityHolderCode,
                    FirstName = entity.firstName,
                    LastName = entity.lastName,
                    OwnerName = entity.ownerName
                };
                if (entity.companyId.HasValue)
                {
                    disposition.DispositionPurchaseLots = GetPurchaseLots((int)entity.companyId.Value, disposition.EquityHolder.Id, disposition.DispositionDate, disposition.DispositionId);
                }
                disposition.DispositionCurrency = isMulticurrencyEnabled ? entity.dispositionCurrency: null;
                dispositions.Add(disposition);
            }

            return dispositions;
        }

        [Trace]
        public ISaveResult SaveEsppDisposition(int userId, ESPPDisposition disposition)
        {
            ISaveResult result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                result = PersistDispositionNoTransaction(userId, disposition, disposition.Id == 0);
                if (result == null || !result.Successful)
                {
                    trans.Rollback();
                }
                else
                {
                    trans.Commit();
                }
            }
            return result;
        }

        [Trace]
        public ISaveResult SaveEsppDispositionNoTransaction(int userId, ESPPDisposition disposition)
        {
            return PersistDispositionNoTransaction(userId, disposition, disposition.Id == 0);
        }

        [Trace]
        public ISaveResult PersistDispositionNoTransaction(int userId, ESPPDisposition disp, bool createNew)
        {
            var result = new SaveResult();

            ESPP_DISPOSITIONS entity;
            var translator = new ESPPEnumTranslator();

            if (createNew)
            {
                entity = new ESPP_DISPOSITIONS();
                context.ESPP_DISPOSITIONS.Add(entity);
                var key = context.Database.SqlQuery<int>("SELECT SEQ_ESPP_DISPOSITION.NEXTVAL FROM DUAL").FirstOrDefault();
                var seqNr = context.Database.SqlQuery<int>("SELECT SEQ_ESPP_DISPO_SEQNR.NEXTVAL FROM DUAL").FirstOrDefault();
                entity.DISPOSITIONID = key;
                disp.Id = key;
                entity.SEQUENCENR = seqNr;
                result.CreatedIds.Add(key);
            }
            else
            {
                entity = context.ESPP_DISPOSITIONS.FirstOrDefault(x => x.DISPOSITIONID == disp.DispositionId);
            }

            if (entity == null)
            {
                result.Errors.Add("Unable to find the disposition to update");
                return result;
            }
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;
            entity.DISPOSITIONNUMBER = disp.DispositionNumber;
            entity.DISPOSITIONTYPE = translator.TranslateEsppDispositionType(disp.DispositionType);
            entity.DISPOSITIONDATE = disp.DispositionDate;
            entity.NRSHARES = disp.Shares;
            entity.SALEPRICE = disp.DispositionPrice;
            entity.SHIPPINGANDHANDLING = disp.ShippingAndHandling;
            entity.BROKERFEES = disp.BrokerFees;
            entity.TRANSACTIONFEES = disp.TransactionFees;
            entity.SECFEE = disp.SecFee;
            entity.FEESPAID = disp.FeesPaid;
            entity.COMMISSION = disp.Commission;
            entity.EQUITYHOLDERID = disp.EquityHolder.Id;
            entity.DISPOSITIONCURRENCY = disp.DispositionCurrency;

            if (createNew)
            {
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    result.Errors.Add("There was an issue saving the ESPP Disposition.");
                    Log.Error(ex, "There was an error saving the ESPP Disposition");
                    return result;
                }
            }

            try
            {
                UpdateDispositionPurchaseLot(disp.Id, disp.DispositionPurchaseLots, disp.DispositionPrice, disp.DispositionDate, translator.TranslateEsppDispositionType(disp.DispositionType), userId);
                result.RecordsChanged += context.SaveChanges();
                result.CreatedIds.Add(entity.DISPOSITIONID.ToInt());
            }
            catch (Exception ex)
            {
                result.Errors.Add("Database error while saving ESPP disposition purchase lots.");
                Log.Error(ex, "There was an error saving the ESPP disposition purchase lots");
                return result;
            }

            return result;
        }

        [Trace]
        public ISaveResult UpdateDispositionPurchaseLot(int userId, ESPPDispositionPurchaseLot dispPurchLot)
        {
            return PersistEmployeeTransaction(userId, dispPurchLot, dispPurchLot.EmployeeTransactionid == 0);
        }

        [Trace]
        public ISaveResult PersistEmployeeTransaction(int userId, ESPPDispositionPurchaseLot dispPurchLot, bool createNew)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                ESPP_EMPLOYEE_TRANSACTION entity;

                if (createNew)
                {
                    trans.Rollback();
                    result.Errors.Add("Create new employee transaction not supported.");
                    Log.Error("There was an error saving the ESPP Employee Transaction");
                    return result;
                }
                else
                {
                    entity = context.ESPP_EMPLOYEE_TRANSACTIONS.FirstOrDefault(x => x.EMPLOYEETRANSACTIONID == dispPurchLot.EmployeeTransactionid || x.CHILDPURCHASEID == dispPurchLot.EmployeeTransactionid);
                }

                if (entity == null)
                {
                    result.Errors.Add("Unable to find the disposition to update");
                    return result;
                }
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.TRANSACTIONDATE = dispPurchLot.PurchaseDate;
                entity.TRANSACTIONSHARES = dispPurchLot.PurchasedShares;
                entity.PURCHASEPRICE = dispPurchLot.PurchasePrice;

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    result.Errors.Add("Database error while saving ESPP disposition purchase lots.");
                    Log.Error(ex, "There was an error saving the ESPP disposition purchase lots");
                    return result;
                }

                return result;
            }
        }

        [Trace]
        private void UpdateDispositionPurchaseLot(int dispositionId, List<ESPPDispositionPurchaseLot> lots, decimal? dispositionPrice, DateTime dispositionDate, string dispositionType, int userId)
        {
            DeleteEsppDispositionPurchaseLots(dispositionId);

            foreach (var lot in lots)
            {
                if (lot.LotShares > 0)
                {
                    var entity = new ESPP_SALE_DISP_PURCH_LOT();
                    context.ESPP_SALE_DISP_PURCH_LOTS.Add(entity);
                    var key = context.Database.SqlQuery<int>("SELECT SEQ_ESPP_SALE_DISP_PURCH_LOT.NEXTVAL FROM DUAL").FirstOrDefault();
                    entity.PURCHASELOTID = key;

                    try
                    {
                        var p1 = new OracleParameter("InFlag423", OracleDbType.Varchar2, 10, lot.Qualified423Plan, ParameterDirection.Input);
                        var p2 = new OracleParameter("InDispoPrice", dispositionPrice);
                        var p3 = new OracleParameter("InLotShares", lot.LotShares);
                        var p4 = new OracleParameter("InPurchPrice", lot.PurchasePrice);
                        var p5 = new OracleParameter("InPurchDateFMV", lot.PurchaseDateFMV);
                        var p6 = new OracleParameter("InGrantDateFMV", lot.GrantDateFMV);
                        var p7 = new OracleParameter("InGrantDate", lot.EnrollmentGrantDate);
                        var p8 = new OracleParameter("InPurchaseDate", lot.PurchaseDate);
                        var p9 = new OracleParameter("InDiscount", lot.DiscountRate);
                        var p10 = new OracleParameter("InDispoDate", dispositionDate);
                        var p11 = new OracleParameter("InDispoType", OracleDbType.Varchar2, 10, dispositionType, ParameterDirection.Input);
                        var p12 = new OracleParameter("OutTaxTreatQDDD", OracleDbType.Varchar2, ParameterDirection.Output);
                        var p13 = new OracleParameter("OutOI", OracleDbType.Decimal, ParameterDirection.Output);
                        var p14 = new OracleParameter("OutCG", OracleDbType.Decimal, ParameterDirection.Output);
                        var p15 = new OracleParameter("OutTaxPrice", OracleDbType.Decimal, ParameterDirection.Output);
                        p12.Size = 2;

                        var parameters = new object[]
                            {p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13, p14, p15};
                        context.Database.ExecuteSqlCommand(
                            "BEGIN PKG_ESPP_DISPOSITIONS.SP_ESPP_GET_TT_TP_OI_CG(InFlag423 => :InFlag423," +
                            " InDispoPrice => :InDispoPrice," +
                            " InLotShares => :InLotShares, " +
                            "InPurchPrice => :InPurchPrice," +
                            "InPurchDateFMV => :InPurchDateFMV," +
                            "InGrantDateFMV => :InGrantDateFMV," +
                            "InGrantDate => :InGrantDate," +
                            "InPurchaseDate => :InPurchaseDate," +
                            "InDiscount => :InDiscount," +
                            "InDispoDate => :InDispoDate," +
                            "InDispoType => :InDispoType," +
                            "OutTaxTreatQDDD => :OutTaxTreatQDDD," +
                            "OutOI => :OutOI," +
                            "OutCG => :OutCG," +
                            "OutTaxPrice => :OutTaxPrice);END;", parameters);

                        var taxTreatOutput = p12.Value.ToString();
                        var OIOutput = p13.Value.ToDecimal();
                        var CGOutput = p14.Value.ToDecimal();
                        var taxPriceOutput = p15.Value.ToDecimal();


                        entity.LASTMODDATETIME = DateTime.Now;
                        entity.LASTMODUSERID = userId;
                        entity.EMPLOYEETRANSACTIONID = lot.EmployeeTransactionid;
                        entity.DISPOSITIONID = dispositionId;
                        entity.NRSHARES = lot.LotShares;
                        entity.QD_DDFLAG = taxTreatOutput;
                        entity.ORDINARYINCOME = OIOutput;
                        entity.CAPITALGAINS = CGOutput;
                        entity.TAXPRICE = taxPriceOutput;


                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed in PKG_ESPP_DISPOSITIONS.SP_ESPP_GET_TT_TP_OI_CG().");
                    }


                }
            }

        }

        [Trace]
        public List<ESPPDispositionPurchaseLot> GetPurchaseLots(int companyId, decimal eqhId, DateTime dispositionDt, int? dispositionId)
        {
            var isMultiCurrencyEnabled = IsMultiCurrencyEnabled(companyId);
            var dispositionLots = new List<ESPPDispositionPurchaseLot>();
            var entities = (from e in context.ESPP_EMPLOYEE_TRANSACTIONS
                            from en in context.ESPP_EMPLOYEE_ENROLLMENTS
                            where e.TRANSACTIONTYPECODE == "PURCHASE"
                               && e.EQUITYHOLDERID == eqhId
                               && e.TRANSACTIONDATE <= dispositionDt
                               && e.EMS_EQUITYHOLDER.COMPANYID == companyId
                               && e.EQUITYHOLDERID == en.EQUITYHOLDERID && en.ENROLLMENTSTATUS == "Y" && en.OFFERINGPERIODID == e.ESPP_PURCHASE_PERIOD.OFFERINGPERIODID
                               && en.ASOFDATE == context.ESPP_EMPLOYEE_ENROLLMENTS.Where(y => y.EQUITYHOLDERID == e.EQUITYHOLDERID && y.ENROLLMENTSTATUS == "Y"
                               && y.OFFERINGPERIODID == en.OFFERINGPERIODID && y.ASOFDATE <= e.TRANSACTIONDATE).Max(y => y.ASOFDATE)

                            select new
                            {
                                e.TRANSACTIONDATE,
                                e.PURCHASEPRICE,
                                e.TRANSACTIONSHARES,
                                e.EMPLOYEETRANSACTIONID,
                                e.EQUITYHOLDERID,
                                e.PURCHASEID,
                                DISCOUNTRATE = context.ESPP_OFFERING_PERIODS.Where(x => x.OFFERINGPERIODID == e.ESPP_PURCHASE_PERIOD.OFFERINGPERIODID).Select(x => x.DISCOUNTRATE / 100),
                                QUALIFIED423PLAN = OracleFunctions.F_WRAP_EQH_QUALIFIEDSTATUS(eqhId, e.ESPP_PURCHASE_PERIOD.PURCHASEPERIODID, e.ESPP_PURCHASE_PERIOD.OFFERINGPERIODID, e.ESPP_PURCHASE.ESPPPLANID),
                                ESPPPLANNUM = context.ESPP_PLANS.Where(x => x.ESPPPLANID == e.ESPP_PURCHASE.ESPPPLANID).Select(x => x.ESPPPLANNUM),
                                e.ESPP_PURCHASE.FMVONPURCHDATE,
                                en.FMVATGRANT,
                                en.GRANTDATE,
                                sharesAvailableToSell = OracleFunctions.F_WRAP_SHRS_AVAIL_FOR_SALE(eqhId, e.PURCHASEID, "Y"),
                                e.CHILDPURCHASEID,
                                displot = context.ESPP_SALE_DISP_PURCH_LOTS.Where(x => x.EMPLOYEETRANSACTIONID == e.EMPLOYEETRANSACTIONID && x.DISPOSITIONID == dispositionId).Select(y => new
                                {
                                    y.QD_DDFLAG,
                                    y.NRSHARES,
                                    y.TAXPRICE,
                                    y.ORDINARYINCOME,
                                    y.CAPITALGAINS,
                                    y.PURCHASELOTID

                                })
                                ,
                                shareprecision = context.ESPP_RNDG_AND_PRCSN.Where(x => x.ESPPPLANID == e.ESPP_PURCHASE.ESPPPLANID).Select(x => x.PRECISION),
                                PlanSecurityCurrency = isMultiCurrencyEnabled ? e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY : null
                            }).ToList().OrderByDescending(y => y.TRANSACTIONDATE);

            foreach (var entity in entities)
            {
                var dLot = new ESPPDispositionPurchaseLot();
                var pnum = entity.ESPPPLANNUM.ToArray();
                var pPrecision = entity.shareprecision.ToArray();
                var discountRate = entity.DISCOUNTRATE.ToArray();

                dLot.PurchaseDate = entity.TRANSACTIONDATE;
                dLot.GrantDateFMV = entity.FMVATGRANT;
                dLot.PlanNumber = pnum.Length > 0 ? pnum[0] : null;
                dLot.PurchaseDateFMV = entity.FMVONPURCHDATE;
                dLot.PurchasePrice = entity.PURCHASEPRICE;
                dLot.PurchasedShares = entity.TRANSACTIONSHARES;
                dLot.SharesAvailableToSell = entity.sharesAvailableToSell;
                dLot.Qualified423Plan = entity.QUALIFIED423PLAN;
                dLot.EmployeeTransactionid = entity.EMPLOYEETRANSACTIONID;
                dLot.EnrollmentGrantDate = entity.GRANTDATE;
                dLot.DiscountRate = discountRate[0];
                dLot.InitialSharesAvailableToSell = entity.sharesAvailableToSell;
                dLot.ChildPurchaseId = entity.CHILDPURCHASEID?.ToInt();
                dLot.SharePrecision = pPrecision[0].ToInt();
                dLot.PlanSecurityCurrency = isMultiCurrencyEnabled ? entity.PlanSecurityCurrency : null;
                var l = entity.displot.ToList();
                foreach (var lot in l)
                {
                    dLot.LotShares = lot.NRSHARES;
                    dLot.TaxTreatment = lot.QD_DDFLAG;
                    dLot.PurchaseLotId = lot.PURCHASELOTID;
                    dLot.TaxPrice = lot.TAXPRICE;
                    dLot.OrdinaryIncome = lot.ORDINARYINCOME;
                    dLot.CapitalGain = lot.CAPITALGAINS;
                    dLot.InitialSharesAvailableToSell = entity.sharesAvailableToSell + lot.NRSHARES;
                }
                if (dLot.SharesAvailableToSell > 0 || dLot.LotShares > 0)
                {
                    dispositionLots.Add(dLot);
                }
            }

            return dispositionLots;
        }

        public bool IsMultiCurrencyEnabled(int companyId)
        {
            return featureRepository.IsMulticurrencyEnabled(companyId);
        }

       
    }
}

