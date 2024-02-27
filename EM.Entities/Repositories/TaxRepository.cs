using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Enums;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.Taxes;
using EM.Utilities.Extensions;
using LinqKit;
using NewRelic.Api.Agent;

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

        [Transaction]
        public List<TaxItem> GetTaxItems(int companyId)
        {
            return QueryTaxItems(companyId, null);
        }

        [Transaction]
        public TaxItem GetTaxItem(int companyId, int taxItemId)
        {
            return QueryTaxItems(companyId, taxItemId).FirstOrDefault();
        }

        [Transaction]
        public Dictionary<string, string> GetTaxItemTransactionTypes()
        {
            var entities = context.EMS_TRANSACTION_TYPES.Select(x => new
            {
                transactionTypeCode = x.TRANSACTIONTYPECODE,
                description = x.DESCRIPTION
            }).ToList();

            return entities.ToDictionary(x => x.transactionTypeCode, x => x.description);
        }

        [Transaction]
        public List<TaxItemTransaction> GetTaxItemTransactions(int companyId)
        {
            var taxItemTransactions = new List<TaxItemTransaction>();
            var transactions = context.EMS_TRANSACTION_TYPES.OrderBy(x => x.DESCRIPTION).Select(x => new
            {
                code = x.TRANSACTIONTYPECODE,
                Description = x.DESCRIPTION,
                TaxItems = x.EMS_TAX_ITEM_TRANSACTIONS.Where(y => y.EMS_TAX_ITEM.COMPANYID == companyId).Select(y => new
                {
                    taxItemId = y.TAXITEMID,
                    itemName = y.EMS_TAX_ITEM.ITEMNAME,
                    city = y.EMS_TAX_ITEM.CITY,
                    country = y.EMS_TAX_ITEM.BS__LOOKUP_VALUE.DESCRIPTION,
                    district = y.EMS_TAX_ITEM.BS__LOOKUP_VALUE1.DESCRIPTION,
                    state = y.EMS_TAX_ITEM.BS__LOOKUP_VALUE2.DESCRIPTION
                })
            }).ToList();

            foreach (var transaction in transactions)
            {
                var taxItemTransaction = new TaxItemTransaction();
                var taxItems = new List<TaxItem>();
                taxItemTransaction.TransactionTypeCode = transaction.code;
                taxItemTransaction.Description = transaction.Description;
                foreach (var entity in transaction.TaxItems)
                {
                    var taxItem = new TaxItem();
                    taxItem.Id = entity.taxItemId.ToInt();
                    taxItem.Name = entity.itemName + " - " + ShouldAppendToString(entity.city) + ShouldAppendToString(entity.district) + ShouldAppendToString(entity.state) +
                       ShouldAppendToString(entity.country, false);
                    taxItems.Add(taxItem);
                }
                taxItemTransaction.TaxItems = taxItems;
                taxItemTransactions.Add(taxItemTransaction);
            }

            return taxItemTransactions;
        }

        [Transaction]
        public ISaveResult SaveTaxItemTransactions(List<TaxItemTransaction> taxItemTransactions, int companyId, int userId)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    context.EMS_TAX_ITEM_TRANSACTIONS.RemoveRange(
                        context.EMS_TAX_ITEM_TRANSACTIONS.Where(x => x.EMS_TAX_ITEM.COMPANYID == companyId));
                    foreach (var transaction in taxItemTransactions)
                    {

                        foreach (var taxItem in transaction.TaxItems)
                        {
                            var taxItemTransaction = new EMS_TAX_ITEM_TRANSACTIONS();
                            context.EMS_TAX_ITEM_TRANSACTIONS.Add(taxItemTransaction);
                            taxItemTransaction.TAXITEMID = taxItem.Id;
                            taxItemTransaction.TRANSACTIONTYPECODE = transaction.TransactionTypeCode;
                            taxItemTransaction.LASTMODUSERID = userId;
                            taxItemTransaction.LASTMODDATETIME = DateTime.Now;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error updating transactions");
                    result.Errors.Add("Error updating transaction");
                    trans.Rollback();
                    return result;
                }
                result.RecordsChanged = context.SaveChanges();
                trans.Commit();
            }
            return result;
        }

        [Transaction]
        public ISaveResult SaveTaxItem(TaxItem taxItem, int companyId, int userId)
        {
            var result = new SaveResult();
            var lookup = new ReverseLookup(context);
            var translator = new TaxEnumTranslator();
            var planEnumTranslator = new PlanEnumTranslator();
            EMS_TAX_ITEM entity;
            if (taxItem.Id > 0)
            {
                entity = context.EMS_TAX_ITEMS.FirstOrDefault(x => x.TAXITEMID == taxItem.Id && x.COMPANYID == companyId);
            }
            else
            {
                entity = new EMS_TAX_ITEM();
                var key = context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_TAX_ITEM.NEXTVAL FROM DUAL").FirstOrDefault().ToInt();
                entity.TAXITEMID = key;
                taxItem.Id = key;
                result.CreatedIds.Add(key);
                context.EMS_TAX_ITEMS.Add(entity);
                entity.COMPANYID = companyId;
            }

            if (entity != null)
            {
                entity.CITY = taxItem.City;
                entity.ITEMNAME = taxItem.Name;
                entity.ITEMCODE = taxItem.Code;
                entity.DEFAULTTAXITEMFLAG = taxItem.DefaultTaxItem ? "Y" : "N";
                entity.FICAMEDICAREFLAG = taxItem.IsFICAMedicare ? "Y" : "N";
                entity.COUNTRYLOOKUPID =
                    lookup.LookupUsingValue(taxItem.Country, LookupCategory.Country, false, companyId)
                        .Select(x => x.LOOKUPID)
                        .FirstOrDefault();
                entity.STATEORPROVINCELOOKUPID = !string.IsNullOrEmpty(taxItem.StateOrProvince) ? (decimal?)
                    lookup.LookupUsingValue(taxItem.StateOrProvince, LookupCategory.State, false, companyId)
                        .Select(x => x.LOOKUPID)
                        .FirstOrDefault() : null;
                entity.DISTRICTORREGIONLOOKUPID = !string.IsNullOrEmpty(taxItem.District) ? (decimal?) lookup.LookupUsingValue(taxItem.District, LookupCategory.DistrictOrRegion, true, companyId)
                        .Select(x => x.LOOKUPID)
                        .FirstOrDefault() : null;
                entity.APPLYTO = translator.TranslateTaxAddressApplication(taxItem.ApplyTo);
                entity.ROUNDING = planEnumTranslator.TranslateRoundingRule(taxItem.RoundingRule, "EMS_ROUNDING"); // ems_rounding table has the same rounding rule magic strings
                entity.PRECISION = taxItem.Precision;
                entity.MINYTDCOMP = taxItem.MinAnnualSupplementalCompensation;
                entity.MAXYTDCOMP = taxItem.MaxAnnualSupplementalCompensation;
                entity.BROKERJURISDICTIONID = (taxItem.BrokerJurisdictionId == 0) ? null : taxItem.BrokerJurisdictionId;

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "error saving changes");
                    result.Errors.Add("Error saving changes.");
                    return result;
                }
                try
                {
                    SaveTaxItemRates(taxItem.TaxItemRates, userId, taxItem.Id);
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error saving tax item rates");
                    result.Errors.Add("error saving tax item rates");
                    return result;
                }
            }
            else
            {
                result.Errors.Add("Unable to find tax item to update ");
                return result;
            }

            return result;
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
                    entity = new EMS_TAX_ITEM_DETAIL {TAXITEMID = taxItemId};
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

        [Transaction]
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

        [Transaction]
        public List<ExerciseTaxItem> GetTaxItemsForExercise(int companyId, int transactionId, decimal taxableGain)
        {
            bool isMulticurrencyEnabled = featureRepository.IsMulticurrencyEnabled(companyId);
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
                                      ApplyTo = context.EMS_TAX_ITEMS.Where(a=>a.COMPANYID == companyId && a.ITEMNAME == x.TAXITEMNAME).Max(a=>a.APPLYTO),
                                      x.ADDITIONALTAX,
                                      Cost = OracleFunctions.F_EMS_TRANSACTION_TAXITEM_COST(x.TRANSACTIONID, x.TRANSACTIONTYPECODE, x.SEQUENCENUM, taxableGain),
                                      TaxItemCost = isMulticurrencyEnabled ? OracleFunctions.F_EMS_TRANSACTION_TAXITEMCOST(x.TRANSACTIONID, x.TRANSACTIONTYPECODE, x.SEQUENCENUM, taxableGain) : null,
                                      x.TAXITEMFXRATE,
                                      x.TAXITEMAMOUNT
                                  });

            var trans = new TransactionEnumTranslator();
            var taxItems = new List<ExerciseTaxItem>();
            foreach (var entity in entities.ToList())
            {
                var tax = new ExerciseTaxItem();
                tax.TransactionType = trans.TranslateTransactionType(entity.TRANSACTIONTYPECODE, true);
                tax.TaxItemName = entity.TAXITEMNAME;
                tax.ApplyTo = entity.ApplyTo == null ? TaxAddressApplication.Work : entity.ApplyTo == "RESI" ? TaxAddressApplication.Residence : TaxAddressApplication.Work;
                tax.AnnualSalaryLimit = entity.ANNUALSALARYLIMIT;
                tax.IsRate = entity.RATEORAMOUNTCODE == "R";
                tax.Rate = entity.RATEORAMOUNT;
                tax.Cost = entity.Cost ?? 0;
                tax.AdditionalTax = entity.ADDITIONALTAX ?? 0;
                tax.SequenceNumber = entity.SEQUENCENUM.ToInt();
                tax.TaxItemCost = entity.TaxItemCost ?? 0;
                tax.TaxItemFxRate = entity.TAXITEMFXRATE ?? 0;
                tax.TaxItemAmount = entity.TAXITEMAMOUNT ?? 0;

                taxItems.Add(tax);
            }
            return taxItems;
        }

        [Transaction]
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

        [Transaction]
        public ISaveResult SetTaxWithholding(int companyId, TaxWithholding taxWithholding, int equityHolderId, int userId, string columnField, string oldValue)
        {
            int taxyear = 0 ; int taxItemId = 0;
            //To handle update to existing entity
            if(columnField == null && oldValue == null)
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

        [Transaction]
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

        [Transaction]
        public List<TaxableEvent> GetTaxEventsByAward(int companyId, int awardId)
        {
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
                        e.ADDITIONALTAX,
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
        private List<TaxItem> QueryTaxItems(int companyId, int? taxItemId)
        {
            var isMulticurrencyEnabled = featureRepository.IsMulticurrencyEnabled(companyId);
            var isoCurrencyCodeQuery = IsoCurrencyCodeQuery(companyId);

            var taxItems = new List<TaxItem>();

            var predicate = PredicateBuilder.True<EMS_TAX_ITEM>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (taxItemId.HasValue)
            {
                predicate = predicate.And(x => x.TAXITEMID == taxItemId.Value);
            }

            var entities = context.EMS_TAX_ITEMS.AsExpandable().Where(predicate).Select(x => new
            {
                TaxItemId = x.TAXITEMID,
                City = x.CITY,
                Code = x.ITEMCODE,
                Country = context.BS__LOOKUP_VALUES.Where(y => y.COMPANYID == companyId && y.LOOKUPID == x.COUNTRYLOOKUPID).Max(y => y.DESCRIPTION),
                State = context.BS__LOOKUP_VALUES.Where(y => y.COMPANYID == companyId && y.LOOKUPID == x.STATEORPROVINCELOOKUPID).Max(y => y.DESCRIPTION),
                District = context.BS__LOOKUP_VALUES.Where(y => y.COMPANYID == companyId && y.LOOKUPID == x.DISTRICTORREGIONLOOKUPID).Max(y => y.VALUE),
                FicaFlag = x.FICAMEDICAREFLAG,
                Name = x.ITEMNAME,
                RoundingCode = x.ROUNDING,
                DefaultCode = x.DEFAULTTAXITEMFLAG,
                BrokerJurisdictionId = x.BROKERJURISDICTIONID,
                Precision = x.PRECISION,
                MaxAnnualSupplementalCompensation = x.MAXYTDCOMP,
                MinAnnualSupplementalCompensation = x.MINYTDCOMP,
                ApplyTo = x.APPLYTO,
                EffectiveDate = (DateTime?)x.EMS_TAX_ITEM_DETAIL.Max(y => y.EFFECTIVEDATE),
                IsoCurrencyCode = isMulticurrencyEnabled
                        ? isoCurrencyCodeQuery.Invoke(x)
                        : null,
            }).OrderBy(x => x.Name);

            var planTranslator = new PlanEnumTranslator();
            var taxTranslator = new TaxEnumTranslator();
            foreach (var entity in entities.ToList())
            {
                var item = new TaxItem();
                item.BrokerJurisdictionId = entity.BrokerJurisdictionId;
                item.City = entity.City;
                item.Code = entity.Code;
                item.Country = entity.Country;
                item.DefaultTaxItem = entity.DefaultCode == "Y";
                item.District = entity.District;
                item.IsFICAMedicare = entity.FicaFlag == "Y";
                item.Name = entity.Name;
                item.RoundingRule = planTranslator.TranslateRoundingRule(entity.RoundingCode);
                item.Precision = entity.Precision.ToInt();
                item.StateOrProvince = entity.State;
                item.MaxAnnualSupplementalCompensation = entity.MaxAnnualSupplementalCompensation;
                item.MinAnnualSupplementalCompensation = entity.MinAnnualSupplementalCompensation;
                item.ApplyTo = string.IsNullOrEmpty(entity.ApplyTo) ? TaxAddressApplication.Residence : taxTranslator.TranslateTaxAddressApplication(entity.ApplyTo);
                item.Id = entity.TaxItemId.ToInt();
                item.TaxItemEffectiveDate = entity.EffectiveDate;
                item.IsoCurrencyCode = !string.IsNullOrEmpty(entity.IsoCurrencyCode) ? entity.IsoCurrencyCode : "";

                if (taxItemId.HasValue)
                {
                    item.TaxItemRates = GetTaxItemRates(entity.TaxItemId.ToInt());
                }
                else
                {
                    var rateOrAmountEntities =
                    context.EMS_TAX_ITEMS.AsExpandable()
                        .Where(x => x.TAXITEMID == item.Id && x.COMPANYID == companyId)
                        .Select(x => x.EMS_TAX_ITEM_DETAIL.Where(y => y.EFFECTIVEDATE == entity.EffectiveDate.Value));
                    foreach (var rateOrAmountEntity in rateOrAmountEntities.ToList())
                    {
                        var rateOrAmountItem = rateOrAmountEntity.FirstOrDefault();
                        if (rateOrAmountItem != null)
                        {
                            item.MostRecentRateOrAmount = rateOrAmountItem.RATEORAMOUNTCODE == "R"
                                ? rateOrAmountItem.RATEORAMOUNT + "%"
                                : "$" + rateOrAmountItem.RATEORAMOUNT;
                            item.WithholdingSalaryLimit = rateOrAmountItem.ANNUALSALARYLIMIT?.ToString("C2");
                        }

                    }
                }
                taxItems.Add(item);
            }

            return taxItems;
        }

        [Trace]
        private List<TaxItemRate> GetTaxItemRates(int taxItemId)
        {
            var rates = new List<TaxItemRate>();
            var translator = new TaxEnumTranslator();
            var entities = context.EMS_TAX_ITEM_DETAILS.Where(x => x.TAXITEMID == taxItemId).ToList();
            foreach (var entity in entities)
            {
                var rate = new TaxItemRate();
                rate.TaxItemId = entity.TAXITEMID.ToInt();
                rate.AnnualSalaryLimit = entity.ANNUALSALARYLIMIT;
                rate.EffectiveDate = entity.EFFECTIVEDATE;
                rate.RateOrAmountCode = translator.TranslateTaxItemType(entity.RATEORAMOUNTCODE);
                rate.Rate = entity.RATEORAMOUNT;
                rates.Add(rate);
            }
            return rates;
        }

        [Trace]
        private string ShouldAppendToString(string toAppend, bool appendComma = true)
        {
            return string.IsNullOrEmpty(toAppend) ? string.Empty : toAppend.Trim() + (appendComma ? ", " : String.Empty);
        }
    }
}
