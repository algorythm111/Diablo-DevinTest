using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.DataAccess;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Enums;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.Taxes;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;

namespace EM.Entities.Repositories
{
    public class TaxRepository : SessionInfoRepository, ITaxRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<TaxRepository>();
        private readonly ILongSharesQueryFactory lsQuery;
        private readonly IFeatureRepository featureRepository;

        public TaxRepository(IOracleContext dbContext, ILongSharesQueryFactory lsQuery, IFeatureRepository featureRepository) : base(dbContext)
        {
            this.lsQuery = lsQuery;
            this.featureRepository = featureRepository;
        }

        [Trace]
        public List<TaxItem> GetTaxItems(int companyId)
        {
            return QueryTaxItems(companyId);
        }

        [Trace]
        public TaxItem GetTaxItem(int companyId, int taxItemId)
        {
            return QueryTaxItems(companyId, taxItemId).FirstOrDefault();
        }

        [Trace]
        public Dictionary<string, string> GetTaxItemTransactionTypes()
        {
            var entities = context.EMS_TRANSACTION_TYPES.Select(x => new
            {
                transactionTypeCode = x.TRANSACTIONTYPECODE,
                description = x.DESCRIPTION
            }).ToList();

            return entities.ToDictionary(x => x.transactionTypeCode, x => x.description);
        }

        public async Task<List<TaxItemTransaction>> GetTaxItemTransactionsAsync(int companyId, CancellationToken cancellationToken = default)
        {
            var transactionsDataQuery = context.EMS_TAX_ITEM_TRANSACTIONS
                .Where(y => y.EMS_TAX_ITEM.COMPANYID == companyId)
                .Select(y => new
                {
                    TransactionTypeCode = y.TRANSACTIONTYPECODE,
                    TaxItemId = (int)y.TAXITEMID,
                });

            var transactionsData = await transactionsDataQuery.ToListAsync(cancellationToken);

            var taxItemLookup = transactionsData.GroupBy(x => x.TransactionTypeCode)
                .ToDictionary(g => g.Key, g => g.ToList());

            var taxItemTransactions = await context.EMS_TRANSACTION_TYPES
                .OrderBy(x => x.DESCRIPTION)
                .Select(x => new TaxItemTransaction
                {
                    TransactionTypeCode = x.TRANSACTIONTYPECODE,
                    Description = x.DESCRIPTION,
                })
                .ToListAsync(cancellationToken);

            foreach (var transaction in taxItemTransactions)
            {
                if (taxItemLookup.TryGetValue(transaction.TransactionTypeCode, out var relatedTaxItems))
                {
                    transaction.TaxItems = relatedTaxItems.Select(entity => new TaxItem()
                    {
                        Id = entity.TaxItemId,
                    }).ToList();
                }
            }

            return taxItemTransactions;
        }

        [Trace]
        public async Task<ISaveResult> SaveTaxItemTransactions(List<TaxItemTransaction> taxItemTransactions, int companyId, int userId, CancellationToken cancellationToken = default)
        {
            // This method uses row SQL because LINQ was very inefficient for this bulk operation.
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                string deleteSql = @"
                    DELETE FROM EMS_TAX_ITEM_TRANSACTIONS
                    WHERE TAXITEMID IN (
                        SELECT TAXITEMID FROM EMS_TAX_ITEM WHERE COMPANYID = :companyId
                )";

                var p0 = new OracleParameter("companyId", OracleDbType.Int32) { Value = companyId };
                result.RecordsChanged += await context.Database.ExecuteSqlCommandAsync(
                    deleteSql, cancellationToken, p0);

                if (taxItemTransactions.Any())
                {
                    var transactionsToInsert = taxItemTransactions.SelectMany(
                        transaction => transaction.TaxItems.Select(taxItem => new EMS_TAX_ITEM_TRANSACTIONS
                        {
                            TAXITEMID = taxItem.Id,
                            TRANSACTIONTYPECODE = transaction.TransactionTypeCode,
                            LASTMODUSERID = userId,
                            LASTMODDATETIME = DateTime.Now
                        })).ToList();

                    const int batchSize = 500;

                    for (int i = 0; i < transactionsToInsert.Count; i += batchSize)
                    {
                        var currentBatch = transactionsToInsert.Skip(i).Take(batchSize).ToList();
                        var sqlBuilder = new StringBuilder();
                        sqlBuilder.AppendLine("INSERT ALL");

                        var parameters = new List<OracleParameter>();
                        int paramIndex = 0;

                        foreach (var item in currentBatch)
                        {
                            sqlBuilder.AppendLine($"INTO EMS_TAX_ITEM_TRANSACTIONS (TAXITEMID, TRANSACTIONTYPECODE, LASTMODUSERID, LASTMODDATETIME)");
                            sqlBuilder.AppendLine($"VALUES (:taxItemId{paramIndex}, :transactionTypeCode{paramIndex}, :lastModUserId{paramIndex}, :lastModDateTime{paramIndex})");

                            parameters.Add(new OracleParameter($"taxItemId{paramIndex}", OracleDbType.Int32) { Value = item.TAXITEMID });
                            parameters.Add(new OracleParameter($"transactionTypeCode{paramIndex}", OracleDbType.Varchar2) { Value = item.TRANSACTIONTYPECODE });
                            parameters.Add(new OracleParameter($"lastModUserId{paramIndex}", OracleDbType.Int32) { Value = item.LASTMODUSERID });
                            parameters.Add(new OracleParameter($"lastModDateTime{paramIndex}", OracleDbType.Date) { Value = item.LASTMODDATETIME });

                            paramIndex++;
                        }
                        sqlBuilder.AppendLine("SELECT 1 FROM DUAL"); // Required for INSERT ALL

                        result.RecordsChanged += await context.Database.ExecuteSqlCommandAsync(
                            sqlBuilder.ToString(), cancellationToken, parameters.ToArray<object>());
                    }
                }

                trans.Commit();
            }

            return result;
        }

        [Trace]
        public bool IsValidDefaultTaxResidualItem(TaxItem taxItem, int companyId)
        {
            if (taxItem.DefaultTaxResidualItem.ToString().ToUpper() == "TRUE")
            {
                var taxGroupNames = taxItem.TaxGroups.Select(tg => tg.Value).ToList();
                var defaultTaxItems = context.EMS_TAX_ITEMS
                                     .Where(x => x.COMPANYID == companyId &&
                                                 x.DEFAULTTAXITEMRESIDUALFLAG == "Y" &&
                                                 x.APPLYTO == "TXGP" &&
                                                 x.TaxGroups.Any(tg => taxGroupNames.Contains(tg.BS__LOOKUP_VALUE.VALUE)))
                                     .Select(x => x.TAXITEMID)
                                     .ToList();
                if (defaultTaxItems.Where(x => x != taxItem.Id).Any())
                {
                    return false;
                }
            }
            return true;
        }

        [Trace]
        public ISaveResult SaveTaxItem(TaxItem taxItem, int companyId, int userId)
        {
            if (taxItem == null) throw new ArgumentNullException(nameof(taxItem));

            if (context.EMS_TAX_ITEMS.Any(x => x.COMPANYID == companyId && x.ITEMNAME == taxItem.Name && x.TAXITEMID != taxItem.Id))
            {
                return ResultErrorFactory.GetErrorResult("Tax item name already exists.");
            }
            if (!IsValidDefaultTaxResidualItem(taxItem, companyId))
            {
                return ResultErrorFactory.GetErrorResult("Only one tax item can have the residual default setting enabled for a group.");
            }
            using (var tr = context.BeginTransaction())
            {
                EMS_TAX_ITEM entity;
                if (taxItem.Id > 0)
                {
                    entity = context.EMS_TAX_ITEMS.FirstOrDefault(x => x.TAXITEMID == taxItem.Id && x.COMPANYID == companyId);

                    if (entity == null)
                    {
                        return ResultErrorFactory.GetErrorResult("Unable to find tax item to update.");
                    }
                }
                else
                {
                    entity = new EMS_TAX_ITEM()
                    {
                        TAXITEMID = context.Database.SqlQuery<long>("SELECT SEQ_EMS_TAX_ITEM.NEXTVAL FROM DUAL").FirstOrDefault(),
                        COMPANYID = companyId,
                    };
                    context.EMS_TAX_ITEMS.Add(entity);
                }

                var lookup = new ReverseLookup(context);
                var translator = new TaxEnumTranslator();
                var planEnumTranslator = new PlanEnumTranslator();

                entity.CITY = taxItem.City;
                entity.ITEMNAME = taxItem.Name;
                entity.ITEMCODE = taxItem.Code;
                entity.DEFAULTTAXITEMFLAG = taxItem.DefaultTaxItem ? "Y" : "N";
                entity.APPLYTO = translator.TranslateTaxAddressApplication(taxItem.ApplyTo);
                entity.DEFAULTTAXITEMRESIDUALFLAG = entity.APPLYTO == "TXGP" && taxItem.DefaultTaxResidualItem ? "Y" : "N";

                entity.FICAMEDICAREFLAG = taxItem.IsFICAMedicare ? "Y" : "N";
                entity.COUNTRYLOOKUPID = !string.IsNullOrEmpty(taxItem.Country)
                    ? (decimal?)lookup.LookupUsingValue(taxItem.Country, LookupCategory.Country, false, companyId)
                        .Select(x => x.LOOKUPID).FirstOrDefault() : null;
                entity.STATEORPROVINCELOOKUPID = !string.IsNullOrEmpty(taxItem.StateOrProvince)
                    ? (decimal?)lookup.LookupUsingValue(taxItem.StateOrProvince, LookupCategory.State, false, companyId)
                        .Select(x => x.LOOKUPID).FirstOrDefault() : null;
                entity.DISTRICTORREGIONLOOKUPID = !string.IsNullOrEmpty(taxItem.District)
                    ? (decimal?)lookup.LookupUsingValue(taxItem.District, LookupCategory.DistrictOrRegion, true, companyId)
                        .Select(x => x.LOOKUPID).FirstOrDefault() : null;

                entity.ROUNDING = planEnumTranslator.TranslateRoundingRule(taxItem.RoundingRule, "EMS_ROUNDING"); // ems_rounding table has the same rounding rule magic strings
                entity.PRECISION = taxItem.Precision;
                entity.MINYTDCOMP = taxItem.MinAnnualSupplementalCompensation;
                entity.MAXYTDCOMP = taxItem.MaxAnnualSupplementalCompensation;
                entity.BROKERJURISDICTIONID = (taxItem.BrokerJurisdictionId == 0) ? null : taxItem.BrokerJurisdictionId;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;

                // Map TaxType to TAXTYPELOOKUPID
                entity.TAXTYPELOOKUPID = !string.IsNullOrEmpty(taxItem.TaxType)
                    ? (decimal?)lookup.LookupUsingValue(taxItem.TaxType, LookupCategory.TaxType, true, companyId)
                        .Select(x => x.LOOKUPID).FirstOrDefault() : null;

                // Filter out invalid lookups coming from the user (e.g. from other company or category)
                List<decimal> incomingTaxGroupLookupIds = taxItem.TaxGroups.Select(x => (decimal)x.Id).ToList();
                List<decimal> validTaxGroupLookupIds = context.BS__LOOKUP_VALUES
                    .Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.TaxGroup)
                    .Select(x => x.LOOKUPID)
                    .Where(x => incomingTaxGroupLookupIds.Contains(x))
                    .ToList();

                // delete removed tax groups
                foreach (var taxGroup in entity.TaxGroups.ToList())
                {
                    if (!validTaxGroupLookupIds.Contains(taxGroup.TAXGROUPLOOKUPID))
                    {
                        context.Entry(taxGroup).State = System.Data.Entity.EntityState.Deleted;
                    }
                }

                // add new tax groups
                foreach (decimal id in validTaxGroupLookupIds)
                {
                    if (entity.TaxGroups.All(x => x.TAXGROUPLOOKUPID != id))
                    {
                        entity.TaxGroups.Add(new EMS_TAX_ITEM_GROUP()
                        {
                            TAXITEMID = entity.TAXITEMID,
                            TAXGROUPLOOKUPID = id,
                            LASTMODUSERID = userId,
                        });
                    }
                }

                // verify the tax item list is not empty when the tax item is set to apply to tax group
                if (taxItem.ApplyTo == TaxAddressApplication.TaxGroup && entity.TaxGroups.Count == 0)
                {
                    return ResultErrorFactory.GetErrorResult("Tax item must have at least one tax group.");
                }

                var recordsChanged = context.SaveChanges();
                var result = new SaveResult(recordsChanged, (int)entity.TAXITEMID);

                SaveTaxItemRates(taxItem.TaxItemRates, userId, (int)entity.TAXITEMID);
                result.RecordsChanged += context.SaveChanges();

                tr.Commit();

                return result;
            }
        }

        [Trace]
        private void SaveTaxItemRates(List<TaxItemRate> rates, int userId, int taxItemId)
        {
            var effectiveDates = new List<DateTime>();
            var translator = new TaxEnumTranslator();
            foreach (var rate in rates)
            {
                var entity =
                    context.EMS_TAX_ITEM_DETAILS.FirstOrDefault(
                        x => x.EFFECTIVEDATE == rate.EffectiveDate && x.TAXITEMID == taxItemId);
                if (entity == null)
                {
                    entity = new EMS_TAX_ITEM_DETAIL { TAXITEMID = taxItemId };
                    context.EMS_TAX_ITEM_DETAILS.Add(entity);
                }
                effectiveDates.Add(rate.EffectiveDate);
                entity.EFFECTIVEDATE = rate.EffectiveDate;
                entity.RATEORAMOUNTCODE = translator.TranslateTaxItemType(rate.RateOrAmountCode);
                entity.RATEORAMOUNT = rate.Rate;
                entity.ANNUALSALARYLIMIT = rate.AnnualSalaryLimit;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
            }
            context.EMS_TAX_ITEM_DETAILS.RemoveRange(
                context.EMS_TAX_ITEM_DETAILS.Where(
                    x => x.TAXITEMID == taxItemId && !effectiveDates.Contains(x.EFFECTIVEDATE)));

        }

        [Trace]
        public ISaveResult DeleteTaxItem(int taxItemId, int companyId, int userId)
        {
            var result = new SaveResult();
            var entity = context.EMS_TAX_ITEMS.FirstOrDefault(x => x.TAXITEMID == taxItemId && x.COMPANYID == companyId);
            if (entity != null)
            {
                try
                {
                    context.EMS_TAX_ITEMS.Remove(entity);
                    context.EMS_TAX_ITEM_TRANSACTIONS.RemoveRange(entity.EMS_TAX_ITEM_TRANSACTIONS);
                    context.EMS_TAX_ITEM_DETAILS.RemoveRange(entity.EMS_TAX_ITEM_DETAIL);
                    context.EMS_TAX_ITEM_WITHHOLDINGS.RemoveRange(entity.EMS_TAX_ITEM_WITHHOLDING);
                    var transactionTaxList = entity.EMS_TRANSACTION_TAX_LIST.Where(x => x.TAXITEMID == taxItemId);
                    foreach (var item in transactionTaxList)
                    {
                        item.TAXITEMID = null;
                        item.LASTMODDATETIME = DateTime.Now;
                        item.LASTMODUSERID = userId;
                    }
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to delete tax item");
                    result.Errors.Add("Unable to delet tax item");
                    return result;
                }
            }
            else
            {
                Log.Error("Could not find the tax item to delete");
                result.Errors.Add("Could not find the tax item to delete");
                return result;
            }
            return result;
        }

        [Trace]
        public List<ExerciseTaxItem> GetTaxItemsForTransaction(int companyId, int transactionId, decimal taxableGain)
        {
            List<TransactionType> transactionTypesRE = new List<TransactionType>
            {
                TransactionType.RSAREDate, TransactionType.RSAREVestWRel, TransactionType.RSUREDate, TransactionType.RSUREVestWRel, TransactionType.RSUREVestWDef
            };
            bool isRetirementEligibilityRuleEnabled = featureRepository.IsFeatureEnabled(FeatureCode.EnableRetirementEligibilityRule, companyId).Enabled;

            var entities = context.EMS_TRANSACTION_TAX_LISTS
                                  .Where(x => x.COMPANYID == companyId
                                           && x.TRANSACTIONID == transactionId)
                                  .Select(x => new
                                  {
                                      x.TRANSACTIONTYPECODE,
                                      x.SEQUENCENUM,
                                      x.TAXITEMNAME,
                                      x.ANNUALSALARYLIMIT,
                                      x.RATEORAMOUNT,
                                      x.RATEORAMOUNTCODE,
                                      x.TAXITEMDUEAMOUNT,
                                      x.TAXITEMRESIDUALAMOUNT,
                                      x.TAXITEMPAIDAMOUNT,
                                      ApplyTo = context.EMS_TAX_ITEMS.Where(a => a.COMPANYID == companyId && a.ITEMNAME == x.TAXITEMNAME).Max(a => a.APPLYTO),
                                      x.ADDITIONALTAX,
                                      Cost = OracleFunctions.F_EMS_TRANSACTION_TAXITEM_COST(x.TRANSACTIONID, x.TRANSACTIONTYPECODE, x.SEQUENCENUM, taxableGain)
                                  });

            var trans = new TransactionEnumTranslator();
            var taxtr = new TaxEnumTranslator();
            var taxItems = new List<ExerciseTaxItem>();
            foreach (var entity in entities.ToList())
            {
                var tax = new ExerciseTaxItem();
                tax.TransactionType = trans.TranslateTransactionType(entity.TRANSACTIONTYPECODE, true);
                tax.TaxItemName = entity.TAXITEMNAME;
                tax.ApplyTo = entity.ApplyTo == null ? TaxAddressApplication.Work : taxtr.TranslateTaxAddressApplication(entity.ApplyTo);
                tax.AnnualSalaryLimit = entity.ANNUALSALARYLIMIT;
                tax.IsRate = entity.RATEORAMOUNTCODE == "R";
                tax.Rate = entity.RATEORAMOUNT;

                var NonRETaxCost = isRetirementEligibilityRuleEnabled && transactionTypesRE.Contains(tax.TransactionType) ? GetNonRETaxItemCost(transactionId, entity.TRANSACTIONTYPECODE, entity.SEQUENCENUM) : 0;
                tax.Cost = NonRETaxCost - entity.ADDITIONALTAX > 0 ? NonRETaxCost : (entity.Cost ?? 0);
                tax.AdditionalTax = entity.ADDITIONALTAX ?? 0;
                tax.TaxItemDueAmount = entity.TAXITEMDUEAMOUNT ?? 0;
                tax.TaxItemResidualAmount = entity.TAXITEMRESIDUALAMOUNT ?? 0;
                tax.TaxItemPaidAmount = entity.TAXITEMPAIDAMOUNT ?? 0;
                tax.SequenceNumber = entity.SEQUENCENUM.ToInt();

                taxItems.Add(tax);
            }
            return taxItems;
        }

        [Trace]
        public List<TaxWithholding> GetTaxWithholdings(int equityHolderId, int companyId)
        {
            bool isMulticurrencyEnabled = featureRepository.IsMulticurrencyEnabled(companyId);
            var isoCurrencyCodeQuery = IsoCurrencyCodeQuery(companyId);
            var translateRoundingRule = TranslateRoundingRule();

            var entities = context.EMS_TAX_ITEM_WITHHOLDINGS.AsExpandable()
                    .Where(x => x.EQUITYHOLDERID == equityHolderId && x.COMPANYID == companyId)
                    .Select(x => new TaxWithholding
                    {
                        TaxYear = (int)x.TAXYEAR,
                        YTDAmount = x.AMOUNT,
                        TaxItem = new TaxItem()
                        {
                            City = x.EMS_TAX_ITEM.CITY,
                            Code = x.EMS_TAX_ITEM.ITEMCODE,
                            Country = x.EMS_TAX_ITEM.BS__LOOKUP_VALUE.DESCRIPTION,
                            DefaultTaxItem = x.EMS_TAX_ITEM.DEFAULTTAXITEMFLAG == "Y",
                            DefaultTaxResidualItem = x.EMS_TAX_ITEM.DEFAULTTAXITEMRESIDUALFLAG == "Y",
                            District = x.EMS_TAX_ITEM.BS__LOOKUP_VALUE2.DESCRIPTION,
                            IsFICAMedicare = x.EMS_TAX_ITEM.FICAMEDICAREFLAG == "Y",
                            Name = x.EMS_TAX_ITEM.ITEMNAME,
                            RoundingRule = translateRoundingRule.Invoke(x.EMS_TAX_ITEM.ITEMCODE),
                            StateOrProvince = x.EMS_TAX_ITEM.BS__LOOKUP_VALUE1.DESCRIPTION,
                            Id = (int)x.TAXITEMID,
                            IsoCurrencyCode = isMulticurrencyEnabled
                                ? isoCurrencyCodeQuery.Invoke(x.EMS_TAX_ITEM)
                                : null,
                        }
                    }).OrderByDescending(x => x.TaxYear);

            var withholdings = entities.ToList();
            return withholdings;
        }

        [Trace]
        public ISaveResult SetTaxWithholding(int companyId, TaxWithholding taxWithholding, int equityHolderId, int userId, string columnField, string oldValue)
        {
            int taxyear = 0;
            int taxItemId = 0;
            //To handle update to existing entity
            if (columnField == null && oldValue == null)
            {
                taxyear = taxWithholding.TaxYear;
                taxItemId = taxWithholding.TaxItem.Id;
            }
            else if (columnField != null && oldValue != null)
            {
                if (columnField.ToLower() == "taxyear")
                {
                    taxyear = Convert.ToInt32(oldValue);
                    taxItemId = taxWithholding.TaxItem.Id;
                }
                if (columnField.ToLower() == "taxitem")
                {
                    taxyear = taxWithholding.TaxYear;
                    taxItemId = Convert.ToInt32(oldValue);
                }
            }

            var entity = context.EMS_TAX_ITEM_WITHHOLDINGS.FirstOrDefault(
                x =>
                    x.COMPANYID == companyId && x.TAXYEAR == taxyear &&
                    x.TAXITEMID == taxItemId && x.EQUITYHOLDERID == equityHolderId);
            if (entity != null)
            {
                context.EMS_TAX_ITEM_WITHHOLDINGS.Remove(entity);
            }

            entity = new EMS_TAX_ITEM_WITHHOLDING();
            entity.COMPANYID = companyId;
            entity.EQUITYHOLDERID = equityHolderId;
            entity.TAXYEAR = taxWithholding.TaxYear;
            entity.TAXITEMID = taxWithholding.TaxItem.Id;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;
            entity.AMOUNT = Math.Round(taxWithholding.YTDAmount, 2).ToDecimal();
            context.EMS_TAX_ITEM_WITHHOLDINGS.Add(entity);

            var result = new SaveResult();
            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error saving tax withholding");
                result.Errors.Add("Error saving to the database");
            }


            return result;
        }

        [Trace]
        public ISaveResult DeleteTaxWithholding(int withholdingId, int companyId, int equityHolderId, int taxYear, decimal ytdAmount)
        {
            var result = new SaveResult();

            try
            {

                var entity = context.EMS_TAX_ITEM_WITHHOLDINGS.First(x => x.TAXITEMID == withholdingId && x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId && x.TAXYEAR == taxYear && x.AMOUNT == ytdAmount);

                context.EMS_TAX_ITEM_WITHHOLDINGS.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting Tax Withholding");
                result.AddError("Unable to delete Tax Withholding");
            }
            return result;
        }

        [Trace]
        public List<TaxableEvent> GetTaxEventsByAward(int companyId, int awardId)
        {
            var retirementEligibilityRuleEnabled = featureRepository.IsFeatureEnabled(FeatureCode.EnableRetirementEligibilityRule, companyId).Enabled;
            List<string> nonRETaxItemEvents = new List<string> { "RSUREVestWRel", "RSUREVestWDef", "RSAREVestWRel" };

            var lotsQry = lsQuery.GetHasLsLotsQry(LotSource.RSRelease);
            var entities = context.EMS_RS_TAXABLE_EVENTS
                .Where(x => x.EMS_RS_AWARD.COMPANYID == companyId && x.RSAWARDID == awardId)
                .LeftJoin(
                    lotsQry,
                    e => e.RSTAXABLEEVENTID,
                    l => l.RSTAXABLEEVENTID,
                    (e, l) => new
                    {
                        EventCodeTranslated = "",
                        Id = e.RSTAXABLEEVENTID,
                        EventCode = e.RSTAXEVENTTYPECODE,
                        ProcessDate = e.EVENTDATE,
                        SchedDate = e.EVENTSCHEDULEDDATE,
                        e.SHARESTAXED,
                        e.DESHARESTAXED,
                        e.MARKETPRICEATTAXABLEEVENT,
                        e.TRADEPRICE,
                        PurchPrice = e.EMS_RS_AWARD.PURCHASEPRICE,
                        e.SHARESWITHHELDFORTAXES,
                        TaxableComp =
                            OracleFunctions.F_EMS_TRANSACTION_TAXABLE_GAIN(e.RSAWARDID.Value,
                                OracleFunctions.F_EMS_GET_TRX_TYPE_RS(e.RSTAXABLEEVENTID),
                                e.SHARESTAXED + e.DESHARESTAXED, null, null, e.EVENTDATE, null,
                                e.MARKETPRICEATTAXABLEEVENT, null, null, null, 0, e.RSTAXABLEEVENTID),
                        TaxAmount =
                            OracleFunctions.F_EMS_TRANSACTION_TAX_AMOUNT(e.RSTAXABLEEVENTID,
                                e.RSTAXEVENTTYPECODE == "83b"
                                    ? "83bElection"
                                    : e.RSTAXEVENTTYPECODE == "NV"
                                        ? "FullRSTax"
                                        : e.RSTAXEVENTTYPECODE == "DV"
                                            ? "RSTaxAtDeferral"
                                            : e.RSTAXEVENTTYPECODE == "DR"
                                                ? "RSTaxAtRelease"
                                                : e.RSTAXEVENTTYPECODE),

                        NonRETaxAmount = OracleFunctions.F_EMS_TRANSACTION_TAX_AMOUNT(
                           e.RSTAXABLEEVENTID,
                           e.RSTAXEVENTTYPECODE == "RSAREVestWRel"
                               ? "RSAREDate"
                               : (e.RSTAXEVENTTYPECODE == "RSUREVestWRel" || e.RSTAXEVENTTYPECODE == "RSUREVestWDef"
                                   ? "RSUREDate"
                                   : e.RSTAXEVENTTYPECODE)
                        ),
                        ADDITIONALTAX = OracleFunctions.F_EMS_ROUND(e.ADDITIONALTAX, "f", 6),
                        e.BROKERFEES,
                        e.SHARESSOLD,
                        e.RESIDUALCASHPAID,
                        ShareElectionCode = e.SHPAYRESCODE,
                        TaxPaymentCode = e.TAXPAYMENTMETHOD,
                        HasLongSharesLots = l != null && l.HasLongSharesLots,
                    })
                .OrderBy(a => a.ProcessDate)
                .ThenBy(a => a.SchedDate);

            var taxTranslator = new TaxEnumTranslator();
            var taxEvents = new List<TaxableEvent>();
            foreach (var entity in entities)
            {
                var taxEvent = new TaxableEvent();
                taxEvent.Id = entity.Id.ToInt();
                taxEvent.TaxEventType = taxTranslator.TranslateRSTaxEventType(entity.EventCode);
                taxEvent.ProcessedEventDate = entity.ProcessDate.Value;
                taxEvent.ScheduledDate = entity.SchedDate.Value;
                taxEvent.SharesTaxed = entity.SHARESTAXED ?? 0;
                taxEvent.DEUSharesTaxed = entity.DESHARESTAXED ?? 0;
                taxEvent.FairMarketValueAtEvent = entity.MARKETPRICEATTAXABLEEVENT ?? 0;
                taxEvent.TradePrice = entity.TRADEPRICE ?? 0;
                taxEvent.PurchasePrice = entity.PurchPrice ?? 0;
                taxEvent.WithheldSharesForTaxes = entity.SHARESWITHHELDFORTAXES ?? 0;
                taxEvent.TaxableGain = entity.TaxableComp;
                taxEvent.TaxAmount = entity.TaxAmount;
                taxEvent.AdditionalTax = entity.ADDITIONALTAX ?? 0;
                taxEvent.BrokerFees = entity.BROKERFEES ?? 0;
                taxEvent.SharesSold = entity.SHARESSOLD ?? 0;
                taxEvent.ResidualCashPaid = entity.RESIDUALCASHPAID ?? 0;
                //taxEvent.ShareElectionMethod = awardTranslator.TranslateShareElectionMethod(entity.ShareElectionCode);
                taxEvent.TaxPaymentMethod = taxTranslator.TranslateTaxPaymentMethod(entity.TaxPaymentCode ?? string.Empty);
                taxEvent.HasLongSharesLots = entity.HasLongSharesLots;

                if(retirementEligibilityRuleEnabled)
                {
                    if(nonRETaxItemEvents.Contains(entity.EventCode)) // Non-RE Tax amount added to Tax value
                    {
                        taxEvent.TaxAmount += entity.NonRETaxAmount;
                    }
                    if(entity.EventCode == "RSUREDate") // Circular Tax value added to Tax 
                    {
                        taxEvent.TaxAmount += context.EMS_TRANSACTION_TAX_LISTS.Where(x => x.TRANSACTIONID == entity.Id && x.RETCIRCULARTAXAPPLY == "Y").Select(x => x.TAXITEMPAIDAMOUNT ?? 0).Sum();
                    }
                }
                taxEvents.Add(taxEvent);
            }
            return taxEvents;
        }

        // tax item options for particpant tax withholding
        public List<TaxItem> GetSimpleTaxItems(int companyId)
        {
            var isMulticurrencyEnabled = featureRepository.IsMulticurrencyEnabled(companyId);
            var isoCurrencyCodeQuery = IsoCurrencyCodeQuery(companyId);

            var query = context.EMS_TAX_ITEMS.AsExpandable()
                .Where(x => x.COMPANYID == companyId)
                .Select(tax => new TaxItem
                {
                    Name = tax.ITEMNAME,
                    Id = (int)tax.TAXITEMID,
                    IsoCurrencyCode = isMulticurrencyEnabled
                        ? isoCurrencyCodeQuery.Invoke(tax)
                        : null,
                })
                .OrderBy(x => x.Name);

            var taxItems = query.ToList();
            return taxItems;
        }

        [Trace]
        private Expression<Func<EMS_TAX_ITEM, string>> IsoCurrencyCodeQuery(int companyId)
        {
            // 21 = CountryCurrency
            return t => context.BS__LOOKUP_VALUES
                .Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == 21 && x.VALUE == t.BS__LOOKUP_VALUE.VALUE)
                .Select(x => x.DESCRIPTION.Substring(2, 3).ToUpper()).FirstOrDefault();
        }

        [Trace]
        private Expression<Func<string, RoundingRule>> TranslateRoundingRule()
        {
            return code =>
                code.ToUpper().Trim() == "D" ? RoundingRule.Down :
                code.ToUpper().Trim() == "DOWN" ? RoundingRule.Down :
                code.ToUpper().Trim() == "FLOOR" ? RoundingRule.Down :
                code.ToUpper().Trim() == "U" ? RoundingRule.Up :
                code.ToUpper().Trim() == "UP" ? RoundingRule.Up :
                code.ToUpper().Trim() == "CEIL" ? RoundingRule.Up :
                code.ToUpper().Trim() == "FIVE4" ? RoundingRule.Standard54 :
                code.ToUpper().Trim() == "5" ? RoundingRule.Standard54 : default;
        }

        [Trace]
        private List<TaxItem> QueryTaxItems(int companyId, int? taxItemId = null)
        {
            var translateTaxAddressApplication = TaxEnumTranslator.TranslateTaxAddressApplication();

            var predicate = PredicateBuilder.True<EMS_TAX_ITEM>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (taxItemId.HasValue)
            {
                predicate = predicate.And(x => x.TAXITEMID == taxItemId.Value);
            }

            var query = context.EMS_TAX_ITEMS.AsExpandable().Where(predicate).Select(x => new TaxItem()
            {
                Id = (int)x.TAXITEMID,
                City = x.CITY,
                Code = x.ITEMCODE,
                Country = x.BS__LOOKUP_VALUE.DESCRIPTION,
                StateOrProvince = x.BS__LOOKUP_VALUE2.DESCRIPTION,
                District = x.BS__LOOKUP_VALUE1.VALUE,
                IsFICAMedicare = x.FICAMEDICAREFLAG.ToUpper().Equals("Y"),
                Name = x.ITEMNAME,
                RoundingRule = PlanEnumTranslator.RoundingRuleSelector.Invoke(x.ROUNDING),
                DefaultTaxItem = x.DEFAULTTAXITEMFLAG.ToUpper().Equals("Y"),
                DefaultTaxResidualItem = x.DEFAULTTAXITEMRESIDUALFLAG.ToUpper().Equals("Y"),
                BrokerJurisdictionId = x.BROKERJURISDICTIONID,
                TaxType = x.TaxType.VALUE,
                Precision = (int)x.PRECISION,
                MaxAnnualSupplementalCompensation = x.MAXYTDCOMP,
                MinAnnualSupplementalCompensation = x.MINYTDCOMP,
                ApplyTo = translateTaxAddressApplication.Invoke(x.APPLYTO),
                TaxItemEffectiveDate = (DateTime?)x.EMS_TAX_ITEM_DETAIL.Max(y => y.EFFECTIVEDATE),
                TaxGroups = x.TaxGroups.OrderBy(a => a.BS__LOOKUP_VALUE.VALUE).Select(
                    a => LookupDal.LookupValueSelector.Invoke(a.BS__LOOKUP_VALUE)).ToList(),
                MostRecentRateOrAmount = x.EMS_TAX_ITEM_DETAIL.OrderByDescending(d => d.EFFECTIVEDATE).Select(
                    d => d.RATEORAMOUNTCODE.ToUpper().Equals("R")
                        ? OracleFunctions.CONCAT(OracleFunctions.RTRIM(OracleFunctions.F_TO_CHAR(d.RATEORAMOUNT, "FM999999999999999999990.99999999999999999"), "."), "%")
                        : OracleFunctions.RTRIM(OracleFunctions.F_TO_CHAR(d.RATEORAMOUNT, "FM$999,999,999,999,999,999,990.99999999999999999"), "."))
                    .FirstOrDefault(),
                WithholdingSalaryLimit = x.EMS_TAX_ITEM_DETAIL.OrderByDescending(d => d.EFFECTIVEDATE).Select(
                    d => OracleFunctions.F_TO_CHAR(d.ANNUALSALARYLIMIT.Value, "$999,999,999,999,999,999,990.00")).FirstOrDefault(),
            }).OrderBy(x => x.Name);

            // materialize the query
            var taxItems = query.ToList();

            if (taxItemId.HasValue)
            {
                foreach (var taxItem in taxItems)
                {
                    taxItem.TaxItemRates = GetTaxItemRates(taxItemId.Value);
                }
            }

            return taxItems;
        }

        [Trace]
        private List<TaxItemRate> GetTaxItemRates(int taxItemId)
        {
            var translateTaxItemType = TaxEnumTranslator.TranslateTaxItemType();
            var query = context.EMS_TAX_ITEM_DETAILS.AsExpandable()
                .Where(x => x.TAXITEMID == taxItemId).Select(entity => new TaxItemRate()
                {
                    TaxItemId = (int)entity.TAXITEMID,
                    AnnualSalaryLimit = entity.ANNUALSALARYLIMIT,
                    EffectiveDate = entity.EFFECTIVEDATE,
                    RateOrAmountCode = translateTaxItemType.Invoke(entity.RATEORAMOUNTCODE),
                    Rate = entity.RATEORAMOUNT,
                });

            // materialize the query
            var rates = query.ToList();

            return rates;
        }

        [Trace]
        private decimal GetNonRETaxItemCost(decimal TRANSACTIONID, string TRANSACTIONTYPECODE, decimal SEQUENCENUM)
        {
            var taxEvent = context.EMS_RS_TAXABLE_EVENTS.Where(x => x.RSTAXABLEEVENTID == TRANSACTIONID).Select(e => new { e.RSTAXEVENTTYPECODE, e.NONRETAXABLECOMP }).FirstOrDefault();
            decimal inTaxableGain = taxEvent == null || taxEvent.RSTAXEVENTTYPECODE == TRANSACTIONTYPECODE ? 0 : (taxEvent.NONRETAXABLECOMP ?? 0);
            // Build the SQL query to call the function
            string sql = "SELECT F_EMS_TRANSACTION_TAXITEM_COST(:TRANSACTIONID, :TRANSACTIONTYPECODE, :SEQUENCENUM, :TAXABLEGAIN, :INCLUDEADDITIONALTAX, :SKIPTAXABLEGAIN) FROM DUAL";

            // Call the function using Database.SqlQuery
            var result = context.Database.SqlQuery<decimal?>(
                sql,
                new Oracle.ManagedDataAccess.Client.OracleParameter("TRANSACTIONID", TRANSACTIONID),
                new Oracle.ManagedDataAccess.Client.OracleParameter("TRANSACTIONTYPECODE", TRANSACTIONTYPECODE),
                new Oracle.ManagedDataAccess.Client.OracleParameter("SEQUENCENUM", SEQUENCENUM),
                new Oracle.ManagedDataAccess.Client.OracleParameter("TAXABLEGAIN", inTaxableGain),
                new Oracle.ManagedDataAccess.Client.OracleParameter("INCLUDEADDITIONALTAX", "Y"),
                new Oracle.ManagedDataAccess.Client.OracleParameter("SKIPTAXABLEGAIN", "Y")
            ).FirstOrDefault() ?? 0;

            return result;
        }
    }
}
