using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Helpers;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Termination;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Common;
using EM.DTO.Documents.Enums;
using EM.Entities.Awards;
using EM.Entities.DataAccess;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Extensions;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using EM.Entities.TransferAgent;
using EM.Entities.Workflow;
using EM.Utilities.Extensions;
using Hangfire;
using LinqKit;
using Medallion.Threading;
using Oracle.ManagedDataAccess.Client;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocToPDFConverter;
using Syncfusion.Pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static EM.Entities.DataAccess.GrantDal;

namespace EM.Entities.Repositories
{
    public class TransactionRepository : SessionInfoRepository, ITransactionRepository, IFieldLevelRestrictionFilter
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<TransactionRepository>();

        private readonly ITaxRepository _taxRepo;
        private readonly IAwardRepository _awardRepo;
        private readonly IEquityHolderRepository _equityHolderRepo;
        private readonly IFeatureRepository _featureRepository;
        private readonly ISecuritiesRepository _securityRepo;
        private readonly IBrokerRepository _brokerRepo;
        private readonly ISeedCapitalRepository _seedCapRepo;
        private readonly ILongSharesQueryFactory _longSharesQuery;
        private readonly ILongSharesLotRepository _longSharesLotRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IDocumentManagementRepository _documentManagementRepository;
        private readonly IOracleFunctions _oracleFunctions;
        private readonly IDistributedLockProvider _synchronizationProvider;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;
        private readonly ITransactionAttributeMappingRepository _transactionAttributeMappingRepository;
        private Expression<Func<EMS_EQUITYHOLDER, bool>> restrictionPredicate;

        public TransactionRepository(
            IOracleContext databaseContext,
            IAwardRepository awardRepo,
            ITaxRepository taxRepo,
            IEquityHolderRepository equityHolderRepo,
            IFeatureRepository featureRepository,
            ISecuritiesRepository securityRepo,
            IBrokerRepository brokerRepo,
            ISeedCapitalRepository seedCapRepo,
            ILongSharesQueryFactory longSharesQuery,
            ILongSharesLotRepository longSharesLotRepository,
            IPlanRepository planRepository,
            IDocumentManagementRepository documentManagementRepository,
            IOracleFunctions oracleFunctions,
            IDistributedLockProvider synchronizationProvider,
            IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository,
            ITransactionAttributeMappingRepository transactionAttributeMappingRepository
            ) : base(databaseContext)
        {
            _awardRepo = awardRepo;
            _taxRepo = taxRepo;
            _equityHolderRepo = equityHolderRepo;
            _featureRepository = featureRepository;
            _securityRepo = securityRepo;
            _brokerRepo = brokerRepo;
            _seedCapRepo = seedCapRepo;
            _longSharesQuery = longSharesQuery;
            _longSharesLotRepository = longSharesLotRepository;
            _planRepository = planRepository;
            _documentManagementRepository = documentManagementRepository;
            _oracleFunctions = oracleFunctions;
            _synchronizationProvider = synchronizationProvider;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
            _transactionAttributeMappingRepository = transactionAttributeMappingRepository;
        }

        /// <summary>
        /// If an exercise was created by a role in this collection then lot creation is allowed.
        /// </summary>
        public static HashSet<RoleEnum> RolesAllowedForLotCreation { get; } =
            new HashSet<RoleEnum>
            {
                RoleEnum.Advisor,
                RoleEnum.Broker_CSR,
                RoleEnum.Employee,
                RoleEnum.NewAdvisor
            };

        [Trace]
        public int GetPendingExerciseByStatusCount(int companyId, string status, DateTime searchStart,
            DateTime searchEnd)
        {
            var count =
                context.BS__EMS_STOCK_OPTION_EXERCISES.Count(
                    x =>
                        x.BS__EMS_OPTION_GRANT.COMPANYID == companyId && x.STATUS == status &&
                        x.SYSENTRYDATE >= searchStart && x.SYSENTRYDATE <= searchEnd);
            return count;
        }

        [Trace]
        public List<OptionExercise> GetExercisesForGrant(int companyId, int grantId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_STOCK_OPTION_EXERCISE>();
            predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.COMPANYID == companyId);
            predicate = predicate.And(x => x.GRANTID == grantId);

            var exercises = QueryExercises(companyId, 1000, 1, predicate, grantId);
            return exercises;
        }

        [Trace]
        public List<OptionExercise> GetExercises(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var sort = ParseExerciseSortColumn(sortColumn);
            var predicate = PredicateBuilder.True<BS__EMS_STOCK_OPTION_EXERCISE>();
            predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.COMPANYID == companyId);

            if (filters != null)
            {
                var filterPredicate = BuildExerciseFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }

            var exercises = QueryExercises(companyId, pageSize, page, predicate, null, null, sort, sortDescending);
            return exercises;
        }

        [Trace]
        public List<ExerciseAndEvent> GetExerciseAndEvents(int companyId, int pageSize, int page,
            Dictionary<string, List<String>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var exercisesAndEvents = new List<ExerciseAndEvent>();
            var exercises = QueryExerciseEntities(companyId, filters);
            var events = QueryRSEventsEntities(companyId, filters);
            var piuRepurchase = QueryPiuRepurchaseEventsEntities(companyId, filters);
            var entities = sortDescending
                ? piuRepurchase.Union(events).Union(exercises).OrderByDescending(GetSortExpression(sortColumn))
                : piuRepurchase.Union(events).Union(exercises).OrderBy(GetSortExpression(sortColumn));

            var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
            
            var transactionTranslator = new TransactionEnumTranslator();
            var exerciseTranslator = new ExerciseEnumTranslator();
            var awardTranslator = new AwardEnumTranslator();
            var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
            foreach (var entity in materializedEntities)
            {
                var transaction = new ExerciseAndEvent();
                transaction.Id = entity.Id;
                transaction.SequenceNumber = entity.SequenceNumber;
                transaction.ClientSequenceNumber = entity.ClientSequenceNumber;
                transaction.TransactionReferenceId = entity.TransactionReferenceId == null ? entity.Id : entity.TransactionReferenceId;
                transaction.EquityHolder = entity.EquityHolder;
                transaction.EquityHolder.Id = entity.EquityHolder.EquityHolderId;
                transaction.GrantNumber = entity.GrantNumber;
                transaction.GrantDate = entity.GrantDate;
                transaction.SharesGranted = entity.SharesGranted;
                transaction.GrantPrice = entity.GrantPrice;
                transaction.ExerciseStatusString = entity.ExerciseStatusString;
                transaction.HasLongSharesLots = entity.HasLongSharesLots;
                transaction.HasCreatedLongSharesLots = entity.HasCreatedLongSharesLots;
                transaction.AwardPaymentMethod = entity.AwardPaymentMethod;
                transaction.TaxPaymentMethod = entity.TaxPaymentMethod;
                var prorationTermAction = TerminationEnumTranslator.TranslateComplexTerminationAction(ComplexTerminationAction.Prorate);

                transaction.GrantHasTerminationWithProration = context.EMS_RS_TERM_RVS.Any(x =>x.TERMINATIONACTION == prorationTermAction && x.RSAWARDID == entity.GrantId); 

                if (!string.IsNullOrEmpty(entity.TransactionTypeString))
                {
                    transaction.TransactionType =
                        transactionTranslator.TranslateTransactionType(GetTransactionCode(entity.TransactionTypeString), true);
                }
                if (!string.IsNullOrEmpty(entity.ExerciseStatusString))
                {
                    transaction.ExerciseStatus = exerciseTranslator.TranslateExerciseStatus(entity.ExerciseStatusString);
                }
                transaction.EventDate = entity.EventDate;
                if (transaction.TransactionType != TransactionType.OptionExercise && entity.SequenceNumber != 0)
                {
                    transaction.EventShares = entity.EventShares ?? 0 + entity.SharesDistributed ?? 0;
                }
                else
                {
                    transaction.EventShares = entity.EventShares;
                }
                transaction.AwardType = awardTranslator.TranslateAwardType(entity.AwardTypeString);
                transaction.IsEvent = entity.IsEvent;
                transaction.GrantId = entity.GrantId;
                transaction.IsPiuPerformance = entity.IsPiuPerformance;
                // group all option exercise transaction types into "Option Exercise". Only show one type of option exercise
                if (transaction.SequenceNumber != null && transaction.ExerciseStatusString != null)
                {
                    transaction.TransactionType = TransactionType.OptionExercise;
                }
                if (multicurrencyEnabled)
                {
                    transaction.GrantPriceInput = entity.GrantPriceInput;
                    transaction.StockExchangeCurrency = entity.StockExchangeCurrency;
                }
                transaction.TickerSymbol = entity.TickerSymbol;
                transaction.Plan = entity.Plan;
                exercisesAndEvents.Add(transaction);
            }
            return exercisesAndEvents;
        }

        [Trace]
        private IQueryable<ExerciseAndEvent> QueryRSEventsEntities(int companyId, Dictionary<string, List<string>> filters)
        {
            var taxPaymentMethodTranslator = TaxEnumTranslator.GetTaxPaymentMethodTranslator();
            var predicate = PredicateBuilder.True<EMS_RS_TAXABLE_EVENT>();
            predicate = predicate.And(x => x.EMS_RS_AWARD.COMPANYID == companyId);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_RS_AWARD.EMS_EQUITYHOLDER));
            }

            if (filters != null)
            {
                var filterPredicate = BuildRSEventFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }
            List<string> retirementEligibilityTypes = new List<string> { TransactionType.RSAREVestWRel.ToString(), TransactionType.RSAREDate.ToString() };
            bool isRetirementEligibilityRuleEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnableRetirementEligibilityRule, companyId).Enabled;
            if (!isRetirementEligibilityRuleEnabled)
            {
                // If the retirement eligibility rule is disabled, we need to exclude RSA events.
                predicate = predicate.And(x => !retirementEligibilityTypes.Contains(x.RSTAXEVENTTYPECODE));
            }
            var lotsQry = _longSharesQuery.GetHasLsLotsQry(BusinessLogic.LongShares.Enums.LotSource.RSRelease);
            var entities = context.EMS_RS_TAXABLE_EVENTS.AsExpandable()
                .Where(predicate)
                .LeftJoin(
                    lotsQry,
                    e => e.RSTAXABLEEVENTID,
                    l => l.RSTAXABLEEVENTID,
                    (e, l) => new ExerciseAndEvent()
                    {
                        Id = (int)e.RSTAXABLEEVENTID,
                        SequenceNumber = null,
                        ClientSequenceNumber = null,
                        TransactionReferenceId = e.TRANSACTIONREFERENCEID,
                        EquityHolder = new EquityHolder
                        {
                            EquityHolderId = (int)e.EMS_RS_AWARD.EQUITYHOLDERID.Value,
                            EquityHolderCode = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.EQUITYHOLDERCODE),
                            FirstName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.FIRSTNAME),
                            MiddleName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.MIDDLENAME),
                            LastName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.LASTNAME),
                            OwnerName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.OWNERNAME),
                        },
                        GrantNumber = e.EMS_RS_AWARD.AWARDNUMBER,
                        GrantDate = e.EMS_RS_AWARD.AWARDDATE,
                        GrantPrice = e.EMS_RS_AWARD.GRANTPRICE,
                        SharesGranted = e.EMS_RS_AWARD.SHARESORUNITSISSUED,
                        TransactionTypeString = e.RSTAXEVENTTYPECODE,
                        ExerciseStatusString = null,
                        EventDate = e.EVENTDATE,
                        EventShares = e.SHARESTAXED,
                        AwardTypeString = e.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE,
                        IsEvent = true,
                        GrantId = e.EMS_RS_AWARD.RSAWARDID,
                        HasLongSharesLots = l != null && l.HasLongSharesLots,
                        HasCreatedLongSharesLots = l != null && l.HasCreatedLongSharesLots,
                        IsPiuPerformance = e.EMS_RS_AWARD.PIUVESTINGTYPE == "P",
                        AwardPaymentMethod = null,
                        TaxPaymentMethod = taxPaymentMethodTranslator.Invoke(e.TAXPAYMENTMETHOD),
                        GrantPriceInput = new CurrencyInput
                        {
                            Currency = null,
                            Value = 0m
                        },
                        StockExchangeCurrency = null,
                        TickerSymbol = e.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.TICKERSYMBOL,
                        Plan = e.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME
                    });
            return entities;
        }

        [Trace]
        private IQueryable<ExerciseAndEvent> QueryExerciseEntities(int companyId, Dictionary<string, List<string>> filters)
        {
            var awardPaymentMethodTranslator = AwardEnumTranslator.GetAwardPaymentMethodTranslator();
            var taxPaymentMethodTranslator = TaxEnumTranslator.GetTaxPaymentMethodTranslator();
            var predicate = PredicateBuilder.True<BS__EMS_STOCK_OPTION_EXERCISE>();
            var grantPriceInputSelector = GrantPriceInputSelector();
            var grantPriceInputCurrencySelector = GrantPriceInputCurrencySelector();
            predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.COMPANYID == companyId);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER));
            }

            if (filters != null)
            {
                var filterPredicate = BuildExerciseFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }
           // EMS_OPT_TERM_RVS
            var lotsQry = _longSharesQuery.GetHasLsLotsQry(BusinessLogic.LongShares.Enums.LotSource.OptionExercise);

            var entities = context.BS__EMS_STOCK_OPTION_EXERCISES.AsExpandable()
                .Where(predicate)
                .LeftJoin(
                    lotsQry,
                    e => e.EXERCISEID,
                    l => l.EXERCISEID,
                    (e, l) => new ExerciseAndEvent()
                    {
                        Id = (int)e.EXERCISEID,
                        SequenceNumber = e.EXERCISESEQUENCENO,
                        ClientSequenceNumber = e.CLIENTSEQUENCENO,
                        TransactionReferenceId = e.TRANSACTIONREFERENCEID,
                        EquityHolder = new EquityHolder
                        {
                            EquityHolderId = (int)e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID.Value,
                            EquityHolderCode = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID).Max(y => y.EQUITYHOLDERCODE),
                            FirstName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID).Max(y => y.FIRSTNAME),
                            MiddleName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID).Max(y => y.MIDDLENAME),
                            LastName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID).Max(y => y.LASTNAME),
                            OwnerName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID).Max(y => y.OWNERNAME),

                        }, 
                        GrantNumber = e.BS__EMS_OPTION_GRANT.GRANTNUMBER,
                        GrantDate = e.BS__EMS_OPTION_GRANT.GRANTDATE,
                        GrantPrice = e.BS__EMS_OPTION_GRANT.GRANTPRICE,
                        SharesGranted = e.BS__EMS_OPTION_GRANT.SHARESGRANTED,
                        TransactionTypeString = e.TRANSACTIONTYPECODE,
                        ExerciseStatusString = e.STATUS,
                        EventDate = e.EXERCISEDATE,
                        EventShares = e.SHARESEXERCISED,
                        AwardTypeString = e.BS__EMS_OPTION_GRANT.OPTIONTYPECODE,
                        IsEvent = false,
                        GrantId = e.BS__EMS_OPTION_GRANT.GRANTID,
                        HasLongSharesLots = l != null && l.HasLongSharesLots,
                        HasCreatedLongSharesLots = l != null && l.HasCreatedLongSharesLots,
                        IsPiuPerformance = false,
                        AwardPaymentMethod = awardPaymentMethodTranslator.Invoke(e.GRANTPRICEPAYMENTMETHOD),
                        TaxPaymentMethod = taxPaymentMethodTranslator.Invoke(e.TAXPAYMENTMETHOD),
                        GrantPriceInput = new CurrencyInput
                        {
                            Currency = grantPriceInputCurrencySelector.Invoke(e.BS__EMS_OPTION_GRANT),
                            Value = grantPriceInputSelector.Invoke(e.BS__EMS_OPTION_GRANT) ?? 0m
                        },
                        StockExchangeCurrency = e.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                        TickerSymbol = e.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.TICKERSYMBOL,
                        Plan = e.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME
                    });

            return entities;
        }

        [Trace]
        private IQueryable<ExerciseAndEvent> QueryPiuRepurchaseEventsEntities(int companyId, Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<EMS_STOCK_REPURCHASE>();
            predicate = predicate.And(x => x.EMS_RS_AWARD.COMPANYID == companyId);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_RS_AWARD.EMS_EQUITYHOLDER));
            }

            if (filters != null)
            {
                var filterPredicate = BuildPiuRepurchaseEventFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }
            var entities = context.EMS_STOCK_REPURCHASES.AsExpandable().Where(predicate).Select(e => new ExerciseAndEvent
            {
                Id = (int)e.ID,
                SequenceNumber = null,
                ClientSequenceNumber = null,
                TransactionReferenceId = null,
                EquityHolder = new EquityHolder
                {
                    EquityHolderId = (int)e.EMS_RS_AWARD.EQUITYHOLDERID.Value,
                    EquityHolderCode = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.EQUITYHOLDERCODE),
                    FirstName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.FIRSTNAME),
                    MiddleName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.MIDDLENAME),
                    LastName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.LASTNAME),
                    OwnerName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == e.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.OWNERNAME),
                }, 
                GrantNumber = e.EMS_RS_AWARD.AWARDNUMBER,
                GrantDate = e.EMS_RS_AWARD.AWARDDATE,
                GrantPrice = e.EMS_RS_AWARD.GRANTPRICE,
                SharesGranted = e.EMS_RS_AWARD.SHARESORUNITSISSUED,
                TransactionTypeString = "PIU Repurchase",
                ExerciseStatusString = null,
                EventDate = e.REPURCHASEDATE,
                EventShares = e.SHARESREPURCHASED,
                AwardTypeString = e.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE,
                IsEvent = true,
                GrantId = e.EMS_RS_AWARD.RSAWARDID,
                HasLongSharesLots = false,
                HasCreatedLongSharesLots = false,
                IsPiuPerformance = e.EMS_RS_AWARD.PIUVESTINGTYPE == "P",
                AwardPaymentMethod = null,
                TaxPaymentMethod = null,
                GrantPriceInput = new CurrencyInput
                {
                    Currency = null,
                    Value = 0m
                },
                StockExchangeCurrency = e.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                TickerSymbol = e.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.TICKERSYMBOL,
                Plan = e.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME
            });
            return entities;
        }

        [Trace]
        private Expression<Func<ExerciseAndEvent, object>> GetSortExpression(string sortCol)
        {
            Expression<Func<ExerciseAndEvent, object>> sortExpression = x => new { x.Id };
            if (sortCol == "sequenceNumber") return x => new { x.SequenceNumber };
            if (sortCol == "equityHolder.displayName") return x => new { x.EquityHolder.LastName };
            if (sortCol == "equityHolder.equityHolderCode") return x => new { x.EquityHolder.EquityHolderCode };
            if (sortCol == "clientSequenceNumber") return x => new { x.ClientSequenceNumber };
            if (sortCol == "transactionReferenceId") return x => new { x.TransactionReferenceId };
            if (sortCol == "grantNumber") return x => new { x.GrantNumber };
            if (sortCol == "awardType") return x => new { x.AwardTypeString };
            if (sortCol == "grantDate") return x => new { x.GrantDate };
            if (sortCol == "grantPrice") return x => new { x.GrantPrice };
            if (sortCol == "grantPriceInput.value") return x => new { x.GrantPriceInput.Value };
            if (sortCol == "sharesGranted") return x => new { x.SharesGranted };
            if (sortCol == "transactionType") return x => new { x.TransactionTypeString };
            if (sortCol == "exerciseStatus") return x => new { x.ExerciseStatusString };
            if (sortCol == "exerciseDate") return x => new { x.EventDate };
            if (sortCol == "eventShares") return x => new { x.EventShares };
            if (sortCol == "eventDate") return x => new { x.EventDate };
            if (sortCol == "awardPaymentMethod") return x => new { x.AwardPaymentMethod };
            if (sortCol == "taxPaymentMethod") return x => new { x.TaxPaymentMethod };
            if (sortCol == "plan") return x => new { x.Plan };
            if (sortCol == "tickerSymbol") return x => new { x.TickerSymbol };
            return sortExpression;
        }

        [Trace]
        private string ParseExerciseSortColumn(string sortCol)
        {
            // translate JS column defs to EF anon projection sort keys
            if (sortCol == "equityHolder.displayName") return "Equityholder.LastName";
            if (sortCol == "equityHolder.equityHolderCode") return "Equityholder.EqhCode";
            if (sortCol == "stockOption.awardNumber") return "StockOption.GrantNumber";
            if (sortCol == "stockOption.awardType") return "StockOption.AwardCode";
            if (sortCol == "stockOption.grantDate") return "StockOption.GrantDate";
            if (sortCol == "grantPrice") return "GrantPrice";
            if (sortCol == "stockOption.sharesGranted") return "StockOption.SharesGranted";
            if (sortCol == "transactionType") return "MainTransCode";
            if (sortCol == "exerciseDate") return "EXERCISEDATE";
            if (sortCol == "sharesExercised") return "SHARESEXERCISED";
            if (sortCol == "sharesDistributed") return "SharesIssued";
            return "EXERCISEDATE";
        }

        [Trace]
        public List<PendingExerciseApproval> GetPendingExerciseApprovals(int companyId)
        {
            var entities = from q in context.EMS_WORKFLOW_QUEUES
                           from e in context.BS__EMS_STOCK_OPTION_EXERCISES
                           from i in context.EMS_WORKFLOW_ITEMS
                           from t in context.EMS_WORKFLOW_TYPES
                           where
                           q.WORKFLOWTYPEID == t.WORKFLOWTYPEID &&
                           q.WORKFLOWITEMID == i.WORKFLOWITEMID &&
                           t.WORKFLOWTYPE == "ACTION" &&
                           q.STATUSCODE == "A" &&
                           e.EXERCISEID == q.TRANSACTIONID &&
                           q.COMPANYID == companyId &&
                           e.TRANSCODE == "EXER" &&
                           q.ASOFDATE == context.EMS_WORKFLOW_QUEUES.Where(y => y.TRANSACTIONID == q.TRANSACTIONID).Max(y => y.ASOFDATE)
                           select new
                           {
                               e.EXERCISEID,
                               WorkflowId = q.WORKFLOWQUEUEID,
                               PlanId = e.BS__EMS_OPTION_GRANT.STOCKOPTIONPLANID,
                               PlanName = e.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                               GrantNumber = OracleFunctions.F_BS__EMS_FMT_GRANT_NUMBER(e.BS__EMS_OPTION_GRANT.GRANTID), //e.BS__EMS_OPTION_GRANT.GRANTNUMBER,
                               e.EXERCISEDATE,
                               e.SHARESEXERCISED,
                               e.SAMEDAYSALESHARES,
                               MarketPrice = OracleFunctions.F_EMS_GET_MARKET_PRICE2(e.GRANTID, e.EXERCISEDATE),
                               GrantPrice = e.BS__EMS_OPTION_GRANT.GRANTPRICE,
                               TransTax = OracleFunctions.F_EMS_TRANSACTION_TAX_AMOUNT(e.EXERCISEID, "OptionExercise"),
                               Participant = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(e.BS__EMS_OPTION_GRANT.EQUITYHOLDERID.Value, "F", companyId, null)
                           };

            var approvals = new List<PendingExerciseApproval>();
            foreach (var entity in entities.ToList())
            {
                var approval = new PendingExerciseApproval();
                approval.WorkflowId = entity.WorkflowId.ToInt();
                approval.ExerciseId = entity.EXERCISEID.ToInt();
                approval.Participant = entity.Participant;
                approval.PlanId = entity.PlanId.ToInt();
                approval.PlanName = entity.PlanName;
                approval.GrantNumber = entity.GrantNumber;
                approval.ExerciseDate = entity.EXERCISEDATE;
                approval.SharesExercised = entity.SHARESEXERCISED;
                approval.SameDaySaleShares = entity.SAMEDAYSALESHARES;
                approval.ClientExerciseId = entity.EXERCISEID.ToString();
                approval.MarketValue = approval.SharesExercised * (entity.MarketPrice ?? 0);
                approval.TotalDue = entity.TransTax + approval.MarketValue;

                approvals.Add(approval);
            }
            return approvals;
        }

        [Trace]
        private Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, bool>> BuildExerciseFilterPredicate(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<BS__EMS_STOCK_OPTION_EXERCISE>();
            var awardTrans = new AwardEnumTranslator();
            var transTrans = new TransactionEnumTranslator();
            var grantPriceInputSelector = GrantPriceInputSelector();
            var grantPriceInputCurrencySelector = GrantPriceInputCurrencySelector();

            if (filters.ContainsKey("isNotApproved"))
            {
                predicate = predicate.And(x => x.APPROVED == "N");
            }

            if (filters.ContainsKey("id") && filters["id"].Count > 0)
            {
                var searchItems = filters["id"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.EXERCISEID));
            }

            if (filters.ContainsKey("grantId") && filters["grantId"].Count > 0)
            {
                var searchItems = filters["grantId"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.GRANTID));
            }

            if(filters.ContainsKey("tickerSymbol") && filters["tickerSymbol"].Count > 0)
            {
                var searchItem = filters["tickerSymbol"].FirstOrDefault();
                predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.TICKERSYMBOL.ToLower().Contains(searchItem.ToLower()));
            }

            if (filters.ContainsKey("plan") && filters["plan"] != null && filters["plan"].Count > 0)
            {
                var searchItem = filters["plan"].FirstOrDefault()?.ToLower();
                if (!string.IsNullOrEmpty(searchItem))
                {
                    predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME.ToLower().Contains(searchItem));
                }
            }

            if (filters.ContainsKey("equityHolderId") && filters["equityHolderId"].Count > 0)
            {
                var searchItems = filters["equityHolderId"].Select(x => x.ToDecimal()).ToList();
                predicate =
                    predicate.And(x => searchItems.Contains(x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERID));
            }

            if (filters.ContainsKey("sequenceNumber") && filters["sequenceNumber"].Count > 0)
            {
                var searchItems = filters["sequenceNumber"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.EXERCISESEQUENCENO));
            }

            if (filters.ContainsKey("clientSequenceNumber") && filters["clientSequenceNumber"].Count > 0)
            {
                var searchItem = filters["clientSequenceNumber"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.CLIENTSEQUENCENO != null && x.CLIENTSEQUENCENO.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("transactionReferenceId") && filters["transactionReferenceId"].Count > 0)
            {
                // Checks to see if the search matches the ID fields exactly
                // NOTE: This should be testing if the ID fields contain the search text.  However, the ID fields are decimal values in the database 
                //       and code first converts tostring() to NCLOB (not NCHAR) and generates an error.  
                var searchItem = filters["transactionReferenceId"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.TRANSACTIONREFERENCEID != null ? x.TRANSACTIONREFERENCEID == searchItem : x.EXERCISEID == searchItem);
            }
            if (filters.ContainsKey("equityHolder.displayName") && filters["equityHolder.displayName"].Count > 0)
            {
                var searchItem = filters["equityHolder.displayName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem)
                                               || x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem)
                                               || x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("equityHolder.equityHolderCode") && filters["equityHolder.equityHolderCode"].Count > 0)
            {
                var searchItem = filters["equityHolder.equityHolderCode"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("grantPriceInput.value") && filters["grantPriceInput.value"].Count > 0)
            {
                var searchItem = filters["grantPriceInput.value"].FirstOrDefault();

                // Filter by price
                string number = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(number))
                {
                    var searchNumber = number.ToDecimal();
                    predicate = predicate.And(x => grantPriceInputSelector.Invoke(x.BS__EMS_OPTION_GRANT) == searchNumber
                                           || (int)grantPriceInputSelector.Invoke(x.BS__EMS_OPTION_GRANT) == searchNumber);
                }

                // Filter by currency code
                string letters = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrEmpty(letters))
                {
                    predicate = predicate.And(x => grantPriceInputCurrencySelector.Invoke(x.BS__EMS_OPTION_GRANT).StartsWith(letters));
                }
            }


            //grant/award number is modified with prefix and suffix
            if (filters.ContainsKey("grantNumber") && filters["grantNumber"].Count > 0)
            {
                var searchItem = filters["grantNumber"].FirstOrDefault()?.ToLower();
                //predicate = predicate.And(x => OracleFunctions.F_BS__EMS_FMT_GRANT_NUMBER(x.GRANTID).ToLower().Contains(searchItem));
                predicate = predicate.And(x => OracleFunctions.F_BS__EMS_FMT_GRANT_NUMBER(x.BS__EMS_OPTION_GRANT.GRANTID).ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("awardType") && filters["awardType"].Count > 0)
            {
                var searchItems = filters["awardType"].ToList();
                var codes = new List<string>();
                foreach (var item in searchItems)
                {
                    var code = awardTrans.TranslateAwardType(item.GetValueFromDescription<AwardType>(), "");
                    codes.Add(code);
                }
                predicate = predicate.And(x => codes.Contains(x.BS__EMS_OPTION_GRANT.OPTIONTYPECODE));
            }
            if (filters.ContainsKey("grantDate") && filters["grantDate"].Count == 2)
            {
                var startDate = filters["grantDate"][0].ToDateTime();
                var endDate = filters["grantDate"][1].ToDateTime();
                predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.GRANTDATE >= startDate && x.BS__EMS_OPTION_GRANT.GRANTDATE <= endDate);
            }
            if (filters.ContainsKey("grantPrice") && filters["grantPrice"].Count > 0)
            {
                var searchItem = filters["grantPrice"].FirstOrDefault();

                // Filter by price
                string number = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(number))
                {
                    var searchNumber = number.ToDecimal();
                    predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.MARKETPRICEATAWARD == searchNumber
                                                || (int)x.BS__EMS_OPTION_GRANT.MARKETPRICEATAWARD == searchNumber
                                                || x.BS__EMS_OPTION_GRANT.GRANTPRICE == searchNumber
                                                || (int)x.BS__EMS_OPTION_GRANT.GRANTPRICE == searchNumber);
                }

                // Filter by currency code
                string letters = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrEmpty(letters))
                {
                    predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(letters));
                }
            }
            if (filters.ContainsKey("sharesGranted") && filters["sharesGranted"].Count > 0)
            {
                var searchItem = filters["sharesGranted"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.SHARESGRANTED == searchItem);
            }

            // if transaction filter is used 
            if (filters.ContainsKey("transactionType") && filters["transactionType"].Count > 0)
            {
                var searchItems = filters["transactionType"].ToList();
                // and searchItems does not contain "Stock Option Exercise", return nothing for exercise, or return all exercise types
                if (!searchItems.Contains("Stock Option Exercise"))
                {
                    predicate = predicate.And(x => false);
                }

            }
            if (filters.ContainsKey("eventDate") && filters["eventDate"].Count == 2)
            {
                var startDate = filters["eventDate"][0].ToDateTime();
                var endDate = filters["eventDate"][1].ToDateTime();
                predicate = predicate.And(x => x.EXERCISEDATE >= startDate && x.EXERCISEDATE <= endDate);
            }
            if (filters.ContainsKey("eventShares") && filters["eventShares"].Count > 0)
            {
                var searchItem = filters["eventShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.SHARESEXERCISED == searchItem);
            }
            if (filters.ContainsKey("sharesDistributed") && filters["sharesDistributed"].Count > 0)
            {
                var searchItem = filters["sharesDistributed"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EXER_SHARES_ISSUED(x.EXERCISEID) == searchItem);
            }

            if (filters.ContainsKey("exerciseStatus") && filters["exerciseStatus"].Count > 0)
            {
                var exerTranslator = new ExerciseEnumTranslator();
                var searchItems = filters["exerciseStatus"].ToList();
                var codes = new List<string>();
                foreach (var searchItem in searchItems)
                {
                    if (string.IsNullOrEmpty(searchItem))
                    {
                        codes.Add(null);
                        continue;
                    }
                    var item = searchItem.GetValueFromDescription<ExerciseStatus>();
                    var code = exerTranslator.TranslateExerciseStatus(item);
                    codes.Add(code);
                }
                predicate = predicate.And(x => codes.Contains(x.STATUS));
            }

            if (filters.ContainsKey("awardPaymentMethod") && filters["awardPaymentMethod"].Count > 0)
            {
                var searchItems = filters["awardPaymentMethod"].ToList();
                var codes = searchItems.Select(
                    x => string.IsNullOrEmpty(x)
                        ? null
                        : awardTrans.TranslateAwardPaymentMethod(x.GetValueFromDescription<AwardPaymentMethod>()));
                predicate = predicate.And(x => codes.Contains(x.GRANTPRICEPAYMENTMETHOD));
            }

            if (filters.ContainsKey("taxPaymentMethod") && filters["taxPaymentMethod"].Count > 0)
            {
                var searchItems = filters["taxPaymentMethod"].ToList();
                var codes = searchItems.Select(
                    x => string.IsNullOrEmpty(x)
                        ? null
                        : new TaxEnumTranslator().TranslateTaxPaymentMethod(x.GetValueFromDescription<TaxPaymentMethod>()));
                predicate = predicate.And(x => codes.Contains(x.TAXPAYMENTMETHOD));
            }

            return predicate;
        }

        [Trace]
        public int GetExerciseCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<BS__EMS_STOCK_OPTION_EXERCISE>();
            predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.COMPANYID == companyId);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER));
            }

            if (filters != null)
            {
                var filterPredicate = BuildExerciseFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.BS__EMS_STOCK_OPTION_EXERCISES.AsExpandable().Where(predicate)
                .Select(e => true).ToList().Count();

            return count;
        }

        [Trace]
        public OptionExercise GetExercise(int companyId, int exerciseId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_STOCK_OPTION_EXERCISE>();
            predicate = predicate.And(x => x.BS__EMS_OPTION_GRANT.COMPANYID == companyId);
            predicate = predicate.And(x => x.EXERCISEID == exerciseId);

            var exercise = QueryExercises(companyId, 1, 1, predicate, null, exerciseId).FirstOrDefault();
            var orderId =
                context.EMS_ORDERS.Where(x => x.EXERCISEID == exerciseId).Select(x => x.ORDERID).FirstOrDefault();
            if (orderId > 0 && exercise != null)
            {
                exercise.Order = GetOrder(companyId, orderId.ToInt());
            }
            exercise.TransactionAttributes = _transactionAttributeMappingRepository.GetOptionExerciseTransactionAttributeMappings(exerciseId, companyId);
            return exercise;
        }

        [Trace]
        public ISaveResult CreateExercise(int companyId, int userId, int roleId, ExerciseSubmission exerSubmission)
        {
            var award = _awardRepo.GetStockOption(companyId, exerSubmission.AwardId);
            if (award == null)
            {
                award = _awardRepo.GetPerformanceStockOption(companyId, exerSubmission.AwardId);
                if (award == null)
                {
                    Log.Error("Unable to locate grant# {GrantId} for a new exercise", exerSubmission.AwardId);
                    var errResult = new SaveResult();
                    errResult.AddError("Unable to locate grant associated with exercise attempt.");
                    return errResult;
                }
            }

            ISaveResult result;

            this.context.Database.Connection.Open();

            var originalExerciseStatus = exerSubmission.ExerciseStatus;

            //set exercise status as modeled if the grant requires pending approval
            if (award.PlanProvisionOverride.RequireExerciseApproval)
            {
                exerSubmission.ExerciseStatus = ExerciseStatus.Modeled;
            }
            result = PersistExercise(companyId, userId, roleId, award, exerSubmission);

            //if exercise requires approval and original status is not modeled save as elected
            if (result.Successful && award.PlanProvisionOverride.RequireExerciseApproval && originalExerciseStatus != ExerciseStatus.Modeled)
            {
                var exer = GetExercise(companyId, result.CreatedIds[0]);
                if (exer.ExerciseStatus == ExerciseStatus.Modeled && !exer.ApprovalDate.HasValue)
                {
                    exer.ExerciseStatus = ExerciseStatus.Elected;
                    var updateResult = UpdateExercise(companyId, userId, roleId, exer, false, true);
                    if (updateResult.Successful)
                    {
                        result.Warnings.Add("This exercise is saved in Elected status as it requires approval.");
                    }
                    else
                    {
                        updateResult.Errors.ToList().ForEach(result.Errors.Add);
                    }
                }
            }

            return result;
        }

        [Trace]
        public ISaveResult UpdateExercise(int companyId, int userId, int roleId, OptionExercise exer, bool recalculate, bool useConnection = false)
        {
            ISaveResult result;
            if (useConnection)
            {
                result = PersistExercise(companyId, userId, roleId, null, null, exer, recalculate);
            }
            else
            {
                using (var ctx = context.Database.Connection)
                {
                    ctx.Open();
                    result = PersistExercise(companyId, userId, roleId, null, null, exer, recalculate);
                }
            }
            return result;

        }

        [Trace]
        public ISaveResult DeleteExercise(int companyId, int exerciseId)
        {
            var result = new SaveResult();
            var exercise =
                context.BS__EMS_STOCK_OPTION_EXERCISES.FirstOrDefault(
                    x => x.EXERCISEID == exerciseId && x.BS__EMS_OPTION_GRANT.COMPANYID == companyId);

            if (context.EMS_ORDERS.Any(x => x.EXERCISEID == exerciseId && x.COMPANYID == companyId))
            {
                result.AddError("Cannot delete exercise with associated broker order");
                return result;
            }

            if (exercise != null)
            {
                var exerDate = exercise.EXERCISEDATE;
                var grantId = exercise.GRANTID;
                context.BS__EMS_STOCK_OPTION_EXERCISES.Remove(exercise);
                result.RecordsChanged++;

                var cmdtext = "BEGIN SP_EMS_UPDATE_SHARES_EXPIRED(:in_grantID,:in_asofdate); END;";
                context.Database.ExecuteSqlCommand(cmdtext, grantId, exerDate);
                context.SaveChanges();
            }
            else
            {
                result.AddError("Could not locate exercise to delete");
            }


            return result;
        }

        [Trace]
        public ISaveResult UpdateExerciseApproval(int companyId, int exerciseId, bool isApproved, int userId, int roleId)
        {
            var queueId = context.EMS_WORKFLOW_QUEUES.Where(x => x.TRANSACTIONID == exerciseId && x.COMPANYID == companyId).Select(x => x.WORKFLOWQUEUEID).FirstOrDefault();
            var result = new SaveResult();

            try
            {
                var userParams = new[]
                {
                    new OracleParameter("IN_WORKFLOWQUEUEID", OracleDbType.Decimal).Value = queueId,
                    new OracleParameter("IN_USERID", OracleDbType.Decimal).Value = userId,
                    new OracleParameter("IN_ROLEID", OracleDbType.Decimal).Value = roleId,
                };
                if (isApproved)
                {
                    context.Database.ExecuteSqlCommand(
                    "BEGIN PKG_EMS_WORKFLOW.SP_UPDATE_EXERCISE_APPROVED(IN_WORKFLOWQUEUEID => :IN_WORKFLOWQUEUEID,IN_USERID => :IN_USERID,IN_ROLEID => :IN_ROLEID); END;",
                    userParams);
                }
                else
                {
                    context.Database.ExecuteSqlCommand(
                       "BEGIN PKG_EMS_WORKFLOW.SP_UPDATE_EXERCISE_DENIED(IN_WORKFLOWQUEUEID => :IN_WORKFLOWQUEUEID,IN_USERID => :IN_USERID,IN_ROLEID => :IN_ROLEID); END;",
                       userParams);
                }

                result.RecordsChanged++;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error updating approval");
                result.AddError("Error updating approval");
            }
            return result;
        }

        [Trace]
        public ISaveResult AddTaxItemToExercise(int companyId, int exerciseId, int userId, bool isRate, decimal rateOrAmount, decimal? taxitempaidamount, decimal? taxitemdueamount, decimal? taxitemresidualamount, string taxItemName, string taxItemCode)
        {

            var result = new SaveResult();
            var exercise = GetExercise(companyId, exerciseId);

            if (exercise.ExerciseStatus == ExerciseStatus.Settled)
            {
                result.AddError("Cannot add tax item as the exercise status is settled.");
                return result;
            }

            var trans = new TransactionEnumTranslator();
            var transCode = trans.TranslateTransactionType(exercise.TransactionType, true);
            var currentTaxSeqNum =
                context.EMS_TRANSACTION_TAX_LISTS.Where(
                        x => x.TRANSACTIONID == exerciseId && x.TRANSACTIONTYPECODE == transCode)
                    .Max(x => (decimal?)x.SEQUENCENUM);
            var nextTaxSeqNum = (currentTaxSeqNum ?? 0) + 1;

            var code = !string.IsNullOrEmpty(taxItemCode)
                ? taxItemCode
                : (taxItemName.Length > 25 ? taxItemName.Substring(0, 25) : taxItemName);

            var newEntry = new EMS_TRANSACTION_TAX_LIST
            {
                TRANSACTIONID = exerciseId,
                TRANSACTIONTYPECODE = transCode,
                SEQUENCENUM = nextTaxSeqNum,
                TAXITEMNAME = taxItemName,
                COMPANYID = companyId,
                RATEORAMOUNT = rateOrAmount,
                TAXITEMPAIDAMOUNT = taxitempaidamount,
                TAXITEMDUEAMOUNT = taxitemdueamount,
                TAXITEMRESIDUALAMOUNT = taxitemresidualamount,
                RATEORAMOUNTCODE = isRate ? "R" : "A",
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                ADDITIONALTAX = 0,
                TAXITEMCODE = code
            };
            context.EMS_TRANSACTION_TAX_LISTS.Add(newEntry);
            if (exercise.TaxPayment == TaxPaymentMethod.WithholdToCover || exercise.TaxPayment == TaxPaymentMethod.SellToCover)
            {
                var updateTaxPaidParams = new[]
                {
                        new OracleParameter("InTransactionID", OracleDbType.Decimal).Value = exerciseId,
                        new OracleParameter("InTransactionTypeCode", OracleDbType.Varchar2).Value =
                            trans.TranslateTransactionType(exercise.TransactionType, true),
                        new OracleParameter("InCompanyID", OracleDbType.Decimal).Value = companyId,
                        new OracleParameter("InTaxPaid", OracleDbType.Decimal).Value = 0,
                        new OracleParameter("InAdditionalTaxPaid", OracleDbType.Decimal).Value = 0,
                };

                context.Database.ExecuteSqlCommand(
                    "BEGIN PKG_EMS_TAXES.UPDATE_TAXPAID_TO_DEFAULT_TAX_ITEM(InTransactionID  => :InTransactionID,InTransactionTypeCode => :InTransactionTypeCode,InCompanyID => :InCompanyID, InTaxPaid => :InTaxPaid, InAdditionalTaxPaid => :InAdditionalTaxPaid); END;",
                    updateTaxPaidParams);
            }

            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to add tax item to exercise");
                result.AddError("Unable to add tax item to this exercise");
            }

            return result;

        }

        [Trace]
        public ISaveResult ReloadTaxesForExercise(int companyId, int exerciseId, int userId)
        {

            var result = new SaveResult();
            try
            {
                var trans = new TransactionEnumTranslator();
                var exercise = GetExercise(companyId, exerciseId);
                if (exercise.ExerciseStatus == ExerciseStatus.Settled)
                {
                    result.AddError("Cannot reload tax items as the exercise status is settled.");
                    return result;
                }

                var userParams = new[]
                {
                    new OracleParameter("InTransactionID", OracleDbType.Decimal).Value = exerciseId,
                    new OracleParameter("inTransactionTypeCode", OracleDbType.Varchar2).Value =
                        trans.TranslateTransactionType(exercise.TransactionType, true),
                    new OracleParameter("inUserID", OracleDbType.Decimal).Value = userId,
                };
                context.Database.ExecuteSqlCommand(
                    "BEGIN SP_EMS_RELOAD_TAX_ITEMS(InTransactionID => :InTransactionID,inTransactionTypeCode => :inTransactionTypeCode,inUserID => :inUserID); END;",
                    userParams);
                result.RecordsChanged++;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to reload taxes");
                result.AddError("Unable to reload taxes");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteTaxItemFromExercise(int companyId, int exerciseId, int taxSequenceNumber, int userId)
        {
            var result = new SaveResult();
            try
            {
                var trans = new TransactionEnumTranslator();
                var taxTrans = new TaxEnumTranslator();
                var planTrans = new PlanEnumTranslator();
                var exercise = GetExercise(companyId, exerciseId);
                if (exercise.ExerciseStatus == ExerciseStatus.Settled)
                {
                    result.AddError("Cannot delete tax item as the exercise status is settled.");
                    return result;
                }

                var transCode = trans.TranslateTransactionType(exercise.TransactionType, true);

                var userParams = new[]
                {
                    new OracleParameter("InTransactionID", OracleDbType.Decimal).Value = exerciseId,
                    new OracleParameter("inTransactionTypeCode", OracleDbType.Varchar2).Value = transCode,
                    new OracleParameter("inSequenceNum", OracleDbType.Decimal).Value = taxSequenceNumber,
                    new OracleParameter("inUserID", OracleDbType.Decimal).Value = userId
                };
                context.Database.ExecuteSqlCommand(
                    "BEGIN SP_EMS_DELETE_TAX_ITEM(InTransactionID => :InTransactionID,inTransactionTypeCode => :inTransactionTypeCode,inSequenceNum => :inSequenceNum,inUserID => :inUserID); END;",
                    userParams);
                result.RecordsChanged++;

                // see option_exercise_detail.aspx.vb line 4621
                var additionalTax =
                    context.EMS_TRANSACTION_TAX_LISTS.Where(x =>
                            x.LASTMODUSERID == userId && x.TRANSACTIONID == exerciseId &&
                            x.TRANSACTIONTYPECODE == transCode && x.SEQUENCENUM == taxSequenceNumber)
                        .Sum(x => x.ADDITIONALTAX);
                if ((additionalTax ?? 0) > 0)
                {
                    var entities = context.EMS_TRANSACTION_TAX_LISTS.Where(x =>
                        x.LASTMODUSERID == userId && x.TRANSACTIONID == exerciseId &&
                        x.TRANSACTIONTYPECODE == transCode && x.SEQUENCENUM == taxSequenceNumber);
                    foreach (var entity in entities)
                    {
                        entity.ADDITIONALTAX = 0;
                    }
                    context.SaveChanges();

                    userParams = new[]
                    {
                        new OracleParameter("InTransactionID", OracleDbType.Decimal).Value = exerciseId,
                        new OracleParameter("inTransactionTypeCode", OracleDbType.Varchar2).Value = transCode,
                        new OracleParameter("InTaxableGain", OracleDbType.Decimal).Value = exercise.TaxableGain,
                        new OracleParameter("InTaxPaymentMethod", OracleDbType.Varchar2).Value =
                            taxTrans.TranslateTaxPaymentMethod(exercise.TaxPayment),
                        new OracleParameter("InSharePayResCode", OracleDbType.Varchar2).Value =
                            planTrans.TranslateRoundingResidualTreatment(
                                exercise.UpResidualTreatment ?? RoundingResidualTreatment.Ignore,
                                exercise.GrantPriceRoundingRule ?? RoundingRule.Up, "EMS_ROUNDING"),
                        new OracleParameter("InTaxResidualAmt", OracleDbType.Decimal).Value = additionalTax,
                        new OracleParameter("inUserID", OracleDbType.Decimal).Value = userId
                    };
                    context.Database.ExecuteSqlCommand(
                        "BEGIN PKG_EMS_TAXES.APPLY_RESIDUAL_AMOUNT(InTransactionID => :InTransactionID, inTransactionTypeCode => :inTransactionTypeCode, InTaxableGain => :InTaxableGain, InTaxPaymentMethod => :InTaxPaymentMethod, InSharePayResCode => :InSharePayResCode, InTaxResidualAmt => :InTaxResidualAmt, inUserID => :inUserID); END;",
                        userParams);

                }

                // the above just zeroes out the rate and recalculates ytd tax withhold. need to torch the actual record.
                // commenting out the deletion part. Delete has a trigger that adds the items back... yeahhhhhhhhhhhhhhhhhh. triggers.
                //var killEntities =
                //    context.EMS_TRANSACTION_TAX_LISTS.Where(
                //        x =>
                //            x.COMPANYID == companyId && x.TRANSACTIONID == exerciseId &&
                //            x.SEQUENCENUM == taxSequenceNumber && x.TRANSACTIONTYPECODE == transCode);
                //context.EMS_TRANSACTION_TAX_LISTS.RemoveRange(killEntities);
                //context.SaveChanges();

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to reload taxes");
                result.AddError("Unable to reload taxes");
            }
            return result;
        }

        [Trace]
        public ISaveResult AddTaxItemToRSEvent(int companyId, int rsEventId, int userId, bool isRate, decimal rateOrAmount, decimal? taxitempaidamount, decimal? taxitemdueamount, decimal? taxitemresidualamount, string taxItemName, decimal? annualSalaryLimit, int taxItemId, string taxItemCode)
        {
            var p1 = new OracleParameter("intransactionid", rsEventId);
            var p2 = new OracleParameter("incompanyid", companyId);
            var p3 = new OracleParameter("intaxitemname", taxItemName);
            var p4 = new OracleParameter("intaxitemid", taxItemId);
            var p5 = new OracleParameter("inrateoramount", rateOrAmount);
            var p6 = new OracleParameter("inrateoramountcode", isRate ? "R" : "A");
            var p7 = new OracleParameter("inannualsalarylimit", annualSalaryLimit);
            var p8 = new OracleParameter("inuserid", userId);
            var p9 = new OracleParameter("intaxitemcode", taxItemCode);

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_rs_taxes.sp_ems_rs_new_tax_item(intransactionid => :intransactionid,
                                                                  incompanyid => :incompanyid,
                                                                  intaxitemname => :intaxitemname,
                                                                  intaxitemid => :intaxitemid,
                                                                  inrateoramount => :inrateoramount,
                                                                  inrateoramountcode => :inrateoramountcode,
                                                                  inannualsalarylimit => :inannualsalarylimit,
                                                                  inuserid => :inuserid,
                                                                  intaxitemcode => :intaxitemcode);
                        end;";

            var result = new SaveResult();
            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to create tax item");
                result.AddError("Unable to create tax item");
            }

            var rsEvent = context.EMS_RS_TAXABLE_EVENTS.FirstOrDefault(x =>
                x.RSTAXABLEEVENTID == rsEventId && x.EMS_RS_AWARD.COMPANYID == companyId);
            var translator = new TaxEnumTranslator();
            var awardType = context.EMS_RS_AWARDS.Where(x => x.RSAWARDID == rsEventId && x.COMPANYID == companyId).Select(x => x.RESTRICTEDSTOCKTYPECODE).FirstOrDefault();
            if (rsEvent != null && translator.TranslateTaxPaymentMethod(rsEvent.TAXPAYMENTMETHOD) == TaxPaymentMethod.WithholdToCover && awardType == "A")
            {
                var goodIssueCode = new List<string>() { "S", "N", "E", "W", "A", "R" };
                var repurchasedSecurityIssue = context.BS__EMS_SECURITY_ISSUES.Where(x =>
                    x.COMPANYID == companyId && x.RSAWARDID == rsEvent.RSAWARDID && x.ISSUETYPECODE == "P" && x.ISSUEDATE == rsEvent.EVENTDATE).ToList();
                var originalSecurityIssue = context.BS__EMS_SECURITY_ISSUES.FirstOrDefault(x =>
                    x.RSAWARDID == rsEvent.RSAWARDID
                    && goodIssueCode.Contains(x.ISSUETYPECODE)
                    && x.STATUS == "A"
                    && x.CERTIFICATENUMBER == context.BS__EMS_SECURITY_ISSUES.Where(y =>
                            y.SECURITYID == x.SECURITYID
                            && y.RSAWARDID == rsEvent.RSAWARDID
                            && y.STATUS == "A"
                            && y.SECURITYISSUEID > (context.BS__EMS_SECURITY_ISSUES.Where(z =>
                                                        z.SECURITYID == y.SECURITYID
                                                        && z.RSAWARDID == rsEvent.RSAWARDID
                                                        && z.STATUS == "A"
                                                        && z.SHAREPRICE == 0).Max(z => (decimal?)z.SECURITYISSUEID) ?? 0))
                        .Min(y => y.CERTIFICATENUMBER));
                if (repurchasedSecurityIssue.Count == 0 && originalSecurityIssue != null)
                {
                    RepurchaseSecurityIssue(companyId, originalSecurityIssue.SECURITYISSUEID, rsEvent.EVENTDATE ?? DateTime.Now, rsEvent.SHARESWITHHELDFORTAXES.ToDecimal(), 0, true);
                }
            }

            ISaveResult recalcLotResult = _longSharesLotRepository.RecalculateLotSharesForRSEvent(rsEventId, companyId);
            result.CreatedIds.AddRange(recalcLotResult.CreatedIds);
            result.RecordsChanged += recalcLotResult.RecordsChanged;

            return result;

        }

        [Trace]
        public ISaveResult ReloadTaxesForRSEvent(int companyId, int rsEventId, int userId)
        {
            var result = new SaveResult();
            try
            {
                var evt = GetRestrictedStockEvent(companyId, rsEventId);
                var trans = new TransactionEnumTranslator();
                var code = trans.TranslateTransactionType(evt.TransactionType, true);
                var userParams = new[]
                {
                    new OracleParameter("InTransactionID", OracleDbType.Decimal).Value = rsEventId,
                    new OracleParameter("inTransactionTypeCode", OracleDbType.Varchar2).Value = code,
                    new OracleParameter("inUserID", OracleDbType.Decimal).Value = userId,
                };
                context.Database.ExecuteSqlCommand(
                    "BEGIN SP_EMS_RELOAD_TAX_ITEMS_RS(InTransactionID => :InTransactionID,inTransactionTypeCode => :inTransactionTypeCode,inUserID => :inUserID); END;",
                    userParams);
                result.RecordsChanged++;

                ISaveResult recalcLotResult = _longSharesLotRepository.RecalculateLotSharesForRSEvent(rsEventId, companyId);
                result.CreatedIds.AddRange(recalcLotResult.CreatedIds);
                result.RecordsChanged += recalcLotResult.RecordsChanged;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to reload taxes");
                result.AddError("Unable to reload taxes");
            }

            return result;
        }

        [Trace]
        public ISaveResult DeleteTaxItemFromRSEvent(int companyId, int rsEventId, int taxSequenceNumber, int userId)
        {

            var p1 = new OracleParameter("intaxableeventtransactionid", rsEventId);
            var p2 = new OracleParameter("intaxitemsequencenr", taxSequenceNumber);
            var p3 = new OracleParameter("inuserid", userId);

            var parameters = new object[] { p1, p2, p3 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_rs_taxes.sp_ems_rs_delete_tax_item(intaxableeventtransactionid => :intaxableeventtransactionid,
                                                                  intaxitemsequencenr => :intaxitemsequencenr,
                                                                  inuserid => :inuserid);
                        end;";

            var result = new SaveResult();
            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);

                ISaveResult recalcLotResult = _longSharesLotRepository.RecalculateLotSharesForRSEvent(rsEventId, companyId);
                result.CreatedIds.AddRange(recalcLotResult.CreatedIds);
                result.RecordsChanged += recalcLotResult.RecordsChanged;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to delete tax item");
                result.AddError("Unable to delete tax item");
            }

            return result;
        }

        [Trace]
        public SecurityTransaction GetSecurityTransaction(int companyId, int securityTransactionId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_SECURITY_ISSUE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.SECURITYISSUEID == securityTransactionId);
            var issuance = QuerySecurityIssuances(companyId, 1, 1, predicate);
            return issuance.FirstOrDefault();
        }

        [Trace]
        public List<SecurityTransaction> GetSecurityTransactionsByAward(int companyId, int awardId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_SECURITY_ISSUE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.RSAWARDID == awardId);
            var issuances = QuerySecurityIssuances(companyId, 10000, 1, predicate);
            return issuances;
        }

        [Trace]
        public List<SecurityTransaction> GetSecurityTransactionsByExercise(int companyId, int exerciseId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_SECURITY_ISSUE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.EXERCISEID == exerciseId);
            var issuances = QuerySecurityIssuances(companyId, 10000, 1, predicate);
            return issuances;
        }

        [Trace]
        public List<SecurityTransaction> GetSecurityTransactions(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var sort = ParseSecurityTransactionSortColumn(sortColumn);
            var predicate = PredicateBuilder.True<BS__EMS_SECURITY_ISSUE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            if (filters != null)
            {
                var filterPredicate = BuildSecurityTransFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }
            var issuances = QuerySecurityIssuances(companyId, pageSize, page, predicate, sort, sortDescending);
            return issuances;
        }

        [Trace]
        private string ParseSecurityTransactionSortColumn(string sortCol)
        {
            // translate JS column defs to EF anon projection sort keys
            if (sortCol == "registeredOwner.displayName") return "LastName";
            if (sortCol == "registeredOwner.equityHolderCode") return "EqhCode";
            if (sortCol == "certificateNumber") return "CERTIFICATENUMBER";
            if (sortCol == "issueType") return "IssueCode";
            if (sortCol == "issueDate") return "ISSUEDATE";
            if (sortCol == "sharePrice") return "SHAREPRICE";
            if (sortCol == "sharesIssued") return "SharesIssued";
            if (sortCol == "security.displaySecurityName") return "Security.SecurityName";
            if (sortCol == "tickerSymbol") return "TickerSymbol";
            if (sortCol == "issueStatus") return "IssueStatus";
            return "Id";
        }

        [Trace]
        public int GetSecurityTransactionsCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<BS__EMS_SECURITY_ISSUE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            if (filters != null)
            {
                var filterPredicate = BuildSecurityTransFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.BS__EMS_SECURITY_ISSUES.AsExpandable().Where(predicate).Count();
            return count;
        }

        [Trace]
        public ISaveResult DeleteSecurityTransactions(int companyId, List<int> deletionIds, int userId)
        {
            var convertedIds = deletionIds.Select(id => id.ToDecimal()).ToList();
            var entities =
                context.BS__EMS_SECURITY_ISSUES.Where(
                    x => x.COMPANYID == companyId && convertedIds.Contains(x.SECURITYISSUEID)).ToList();

            var result = new SaveResult();
            var visitedIsserIds = new List<decimal>();

            try
            {
                //delete the security
                foreach (var entity in entities)
                {
                    var userParams = new[]
                    {
                        new OracleParameter("InSecurityIssueID", OracleDbType.Decimal).Value = entity.SECURITYISSUEID,
                        new OracleParameter("InUserID", OracleDbType.Varchar2).Value = userId,
                    };
                    context.Database.ExecuteSqlCommand(
                        "BEGIN SP_EMS_SECURITY_TXN_DEL(InSecurityIssueID => :InSecurityIssueID,InUserID => :InUserID); END;",
                        userParams);
                    result.RecordsChanged++;

                    // if there was a warrant attached, i.e. this transaction was a result of warrant exercise 
                    // then clear out the exercise date so the warrant can be reused.
                    // Issue type code = W means it was actually created from a warrant. Sanity Check!!!
                    if (entity.WARRANTID.HasValue && entity.ISSUETYPECODE == "W")
                    {
                        var warrant =
                            context.BS__EMS_WARRANTS.FirstOrDefault(x => x.WARRANTID == entity.WARRANTID.Value);
                        if (warrant != null)
                        {
                            warrant.EXERCISEDATE = null;
                            result.RecordsChanged += context.SaveChanges();
                        }
                    }
                }

                //revert the original to active
                foreach (var deletionId in convertedIds)
                {
                    // find the original
                    var origIssueId = entities.Where(x => x.SECURITYISSUEID == deletionId).Select(x => x.TRANSFERREFERENCEID).FirstOrDefault();

                    // update the original status
                    if (origIssueId != null && !visitedIsserIds.Contains((decimal)origIssueId))
                    {
                        visitedIsserIds.Add((decimal)origIssueId);
                        var origIssue = context.BS__EMS_SECURITY_ISSUES.FirstOrDefault(x => x.COMPANYID == companyId && x.SECURITYISSUEID == origIssueId);
                        if (origIssue == null)
                        {
                            result.AddError("Cannot locate original security issue");
                            return result;
                        }
                        origIssue.STATUS = "A";
                        origIssue.LASTMODDATETIME = DateTime.Now;
                        origIssue.CANCELLATIONDATE = null;

                        result.RecordsChanged += context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to delete selected security transactions");
                result.AddError("Unable to delete selected security transactions");
                return result;
            }

            foreach (var entity in entities)
            {
                try
                {
                    // delete all document package links of this security issue
                    var deleteResult = _documentManagementRepository
                        .DeleteDocumentPackageRecipientLinks(RecipientLinkType.SecurityIssue, (int)entity.SECURITYISSUEID, companyId);
                    result.RecordsChanged += deleteResult;
                    Log.Information("Automatically deleted {deleteResult} document package link(s) to SecurityIssue ID: {securityIssueId} for Company ID: {companyId}",
                        deleteResult, entity.SECURITYISSUEID, companyId);
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "Error deleting document package links for SecurityIssue ID: {securityIssueId}", entity.SECURITYISSUEID);
                    result.Warnings.Add("Unable to delete document package security transaction links.");
                }
            }

            return result;
        }

        [Trace]
        public ISaveResult CancelSecurityTransactions(int companyId, List<int> cancelIds, DateTime cancellationDate)
        {
            var convertedIds = cancelIds.Select(id => id.ToDecimal()).ToList();
            var entities =
                context.BS__EMS_SECURITY_ISSUES.Where(
                    x => x.COMPANYID == companyId && convertedIds.Contains(x.SECURITYISSUEID)).ToList();
            foreach (var entity in entities)
            {
                entity.STATUS = "C";
                entity.CANCELLATIONDATE = cancellationDate;
            }

            var result = new SaveResult();
            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to cancel selected security transactions");
                result.AddError("Unable to cancel selected security transactions");
            }
            return result;
        }

        [Trace]
        public ISaveResult UncancelSecurityTransactions(int companyId, List<int> uncancelIds)
        {
            var convertedIds = uncancelIds.Select(id => id.ToDecimal()).ToList();
            var entities =
                context.BS__EMS_SECURITY_ISSUES.Where(
                    x => x.COMPANYID == companyId && convertedIds.Contains(x.SECURITYISSUEID) && x.STATUS == "C").ToList();
            foreach (var entity in entities)
            {
                entity.STATUS = string.IsNullOrEmpty(entity.PREVIOUSSTATUS) ? "A" : entity.PREVIOUSSTATUS;

                entity.PREVIOUSSTATUS = "C";
                entity.CANCELLATIONDATE = null;
            }

            var result = new SaveResult();
            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to uncancel selected security transactions");
                result.AddError("Unable to uncancel selected security transactions");
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="existingSecTransId"></param>
        /// <param name="repurchaseDate"></param>
        /// <param name="sharesToRepurchase"></param>
        /// <param name="repurchasePrice"></param>
        /// <param name="taxPurpose">If buying for tax purpose then we create the residual as repurchased as well.</param>
        /// <returns></returns>
        [Trace]
        public ISaveResult RepurchaseSecurityIssue(int companyId, decimal existingSecTransId, DateTime repurchaseDate,
            decimal sharesToRepurchase, decimal repurchasePrice, bool taxPurpose = false)
        {
            var result = new SaveResult();

            var plans = context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            var maxSharePrecision = plans.Any() ? plans.Max(x => x.SHAREPRECISION).ToInt() : 0;
            var minShareToTransfer = (decimal)Math.Pow(10, maxSharePrecision * -1);

            if (sharesToRepurchase < minShareToTransfer)
            {
                result.AddError($"Must transfer at least {minShareToTransfer} share{(!minShareToTransfer.Equals(1) ? "s" : "")}");
                return result;
            }

            // update original issue
            var origIssue =
                context.BS__EMS_SECURITY_ISSUES.FirstOrDefault(
                    x => x.COMPANYID == companyId && x.SECURITYISSUEID == existingSecTransId);
            if (origIssue == null)
            {
                result.AddError("Cannot locate original security issue");
                return result;
            }
            if (origIssue.STATUS == "R")
            {
                result.AddError("Cannot repurchase from an already repurchased security issue.");
                return result;
            }
            if (origIssue.STATUS == "C")
            {
                result.AddError("Cannot repurchase from cancelled security issue.");
                return result;
            }
            origIssue.STATUS = "R";
            origIssue.LASTMODDATETIME = DateTime.Now;
            origIssue.CANCELLATIONDATE = repurchaseDate.Date;

            // are treasury shares effected?
            var lookup =
                context.BS__EMS_SECURITY_ISSUES.Where(
                    x => x.COMPANYID == companyId && x.SECURITYISSUEID == existingSecTransId).Select(x => new
                    {
                        CompanyTreasuryMethod = x.BS__EMS_COMPANY.TREASSTOCKACCTMETHOD,
                        LookupId = x.BS__EMS_SECURITIES.SECURITYTYPELOOKUPID
                    }).First();
            var treasurySharesEffected = lookup.CompanyTreasuryMethod != "R" && lookup.LookupId == 12;

            // create purchase transactions
            var newIssue = new BS__EMS_SECURITY_ISSUE();
            newIssue.SECURITYISSUEID =
                context.Database.SqlQuery<decimal>("select SEQ_BS__EMS_SECURITY_ISSUE.nextval from dual").First();
            newIssue.SECURITYID = origIssue.SECURITYID;
            newIssue.EQUITYHOLDERID = origIssue.EQUITYHOLDERID;
            newIssue.RSAWARDID = origIssue.RSAWARDID;
            newIssue.EXERCISEID = origIssue.EXERCISEID;
            newIssue.WARRANTID = origIssue.WARRANTID;
            newIssue.COMPANYID = origIssue.COMPANYID;
            newIssue.NUMBEROFSHARES = sharesToRepurchase;
            newIssue.SHAREPRICE = repurchasePrice;
            newIssue.ISSUEDATE = repurchaseDate.Date;
            newIssue.STATUS = "A";
            newIssue.ISSUETYPECODE = "P";
            newIssue.CANCELLATIONREFERENCEID = origIssue.SECURITYISSUEID;
            newIssue.LASTMODDATETIME = DateTime.Now;
            if (treasurySharesEffected)
            {
                newIssue.TREASURYSHARES = sharesToRepurchase;
                newIssue.COSTBASIS = origIssue.COSTBASIS;
            }
            else
            {
                newIssue.TREASURYSHARES = 0;
                newIssue.COSTBASIS = 0;
            }
            context.BS__EMS_SECURITY_ISSUES.Add(newIssue);
            result.CreatedIds.Add(newIssue.SECURITYISSUEID.ToInt());

            // create residual issue
            if (origIssue.NUMBEROFSHARES - sharesToRepurchase > 0)
            {
                var nextCertNumber = origIssue.BS__EMS_SECURITIES.NEXTCERTIFICATENUMBER ?? 1;

                var residualIssue = new BS__EMS_SECURITY_ISSUE();
                residualIssue.SECURITYISSUEID =
                    context.Database.SqlQuery<decimal>("select SEQ_BS__EMS_SECURITY_ISSUE.nextval from dual").First();
                residualIssue.SECURITYID = origIssue.SECURITYID;
                residualIssue.CERTIFICATENUMBER = nextCertNumber;
                residualIssue.EQUITYHOLDERID = origIssue.EQUITYHOLDERID;
                residualIssue.RSAWARDID = origIssue.RSAWARDID;
                residualIssue.EXERCISEID = origIssue.EXERCISEID;
                residualIssue.WARRANTID = origIssue.WARRANTID;
                residualIssue.COMPANYID = origIssue.COMPANYID;
                residualIssue.NUMBEROFSHARES = origIssue.NUMBEROFSHARES - sharesToRepurchase;
                residualIssue.SHAREPRICE = origIssue.SHAREPRICE;
                residualIssue.ISSUEDATE = repurchaseDate.Date;
                residualIssue.STATUS = "A";
                residualIssue.ISSUETYPECODE = taxPurpose ? "R" : "S";
                residualIssue.CANCELLATIONREFERENCEID = origIssue.SECURITYISSUEID;
                residualIssue.LASTMODDATETIME = DateTime.Now;
                if (treasurySharesEffected && sharesToRepurchase < (origIssue.TREASURYSHARES ?? 0))
                {
                    residualIssue.TREASURYSHARES = origIssue.TREASURYSHARES - sharesToRepurchase;
                }
                else
                {
                    residualIssue.TREASURYSHARES = 0;
                }
                context.BS__EMS_SECURITY_ISSUES.Add(residualIssue);
                result.CreatedIds.Add(residualIssue.SECURITYISSUEID.ToInt());
            }

            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to repurchase security issue");
                result.AddError("Unable to repurchase security issue");
            }

            return result;
        }

        [Trace]
        public ISaveResult CreateSecurityIssuance(int companyId, SecurityTransaction securityTransaction)
        {
            return PersistSecurityIssuance(companyId, securityTransaction);
        }

        [Trace]
        public ISaveResult UpdateSecurityIssuance(int companyId, SecurityTransaction securityTransaction)
        {
            return PersistSecurityIssuance(companyId, securityTransaction);
        }

        [Trace]
        public ISaveResult TransferSecurityIssue(int companyId, int existingSecTransId, List<SecurityTransfer> transferDetails, int roleId, int userId)
        {
            var result = new SaveResult();

            // update original issue
            var origIssue =
                context.BS__EMS_SECURITY_ISSUES.FirstOrDefault(
                    x => x.COMPANYID == companyId && x.SECURITYISSUEID == existingSecTransId);
            if (origIssue == null)
            {
                result.AddError("Cannot locate original security issue");
                return result;
            }
            origIssue.STATUS = "T";
            origIssue.LASTMODDATETIME = DateTime.Now;
            origIssue.CANCELLATIONDATE = transferDetails[0].TransferDate;
            origIssue.LASTMODROLEID = roleId;
            origIssue.LASTMODCOMPANYFIRMID = 0;
            origIssue.LASTMODEMPSALESREPID = userId;

            var nextCertNumber = origIssue.BS__EMS_SECURITIES.NEXTCERTIFICATENUMBER ?? 1;
            var remainedShares = origIssue.NUMBEROFSHARES;

            foreach (var transferDetail in transferDetails)
            {

                // create purchase transactions
                var newIssue = new BS__EMS_SECURITY_ISSUE();
                newIssue.SECURITYISSUEID =
                    context.Database.SqlQuery<decimal>("select SEQ_BS__EMS_SECURITY_ISSUE.nextval from dual").First();
                newIssue.SECURITYID = origIssue.SECURITYID;
                newIssue.CERTIFICATENUMBER = nextCertNumber;
                newIssue.EQUITYHOLDERID = transferDetail.TargetEquityholderId;
                newIssue.RSAWARDID = origIssue.RSAWARDID;
                newIssue.EXERCISEID = origIssue.EXERCISEID;
                newIssue.WARRANTID = origIssue.WARRANTID;
                newIssue.COMPANYID = origIssue.COMPANYID;
                newIssue.NUMBEROFSHARES = transferDetail.SharesTransferred;
                newIssue.SHAREPRICE = origIssue.SHAREPRICE;
                newIssue.ISSUEDATE = transferDetail.TransferDate;
                newIssue.STATUS = "A";
                newIssue.ISSUETYPECODE = "N";
                newIssue.CANCELLATIONREFERENCEID = origIssue.SECURITYISSUEID;
                newIssue.LASTMODDATETIME = DateTime.Now;
                newIssue.TREASURYSHARES = 0;
                newIssue.COSTBASIS = 0;
                newIssue.TRANSFERREFERENCEID = existingSecTransId;
                newIssue.LASTMODCOMPANYFIRMID = 0;
                newIssue.LASTMODEMPSALESREPID = userId;
                newIssue.LASTMODROLEID = roleId;
                context.BS__EMS_SECURITY_ISSUES.Add(newIssue);

                // update remaining shares
                remainedShares -= transferDetail.SharesTransferred;
                nextCertNumber++;
            }

            // create a residual issue when there are shares left
            if (origIssue.NUMBEROFSHARES > remainedShares && remainedShares > 0)
            {
                var residualIssue = new BS__EMS_SECURITY_ISSUE();
                residualIssue.SECURITYISSUEID =
                    context.Database.SqlQuery<decimal>("select SEQ_BS__EMS_SECURITY_ISSUE.nextval from dual").First();
                residualIssue.SECURITYID = origIssue.SECURITYID;
                residualIssue.CERTIFICATENUMBER = nextCertNumber;
                residualIssue.EQUITYHOLDERID = origIssue.EQUITYHOLDERID;
                residualIssue.RSAWARDID = origIssue.RSAWARDID;
                residualIssue.EXERCISEID = origIssue.EXERCISEID;
                residualIssue.WARRANTID = origIssue.WARRANTID;
                residualIssue.COMPANYID = origIssue.COMPANYID;
                residualIssue.NUMBEROFSHARES = remainedShares;
                residualIssue.SHAREPRICE = origIssue.SHAREPRICE;
                residualIssue.ISSUEDATE = transferDetails[0].TransferDate;
                residualIssue.STATUS = "A";
                residualIssue.ISSUETYPECODE = origIssue.ISSUETYPECODE;
                residualIssue.CANCELLATIONREFERENCEID = origIssue.SECURITYISSUEID;
                residualIssue.LASTMODDATETIME = DateTime.Now;
                residualIssue.TREASURYSHARES = 0;
                residualIssue.TRANSFERREFERENCEID = existingSecTransId;
                residualIssue.LASTMODCOMPANYFIRMID = 0;
                residualIssue.LASTMODEMPSALESREPID = userId;
                residualIssue.LASTMODROLEID = roleId;
                context.BS__EMS_SECURITY_ISSUES.Add(residualIssue);
            }

            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to transfer security issue");
                result.AddError("Unable to transfer security issue");
            }

            return result;
        }

        [Trace]
        public bool HasEnoughSharesIssued(int originalSecurityTransactionId, decimal shares)
        {
            var entity = context.BS__EMS_SECURITY_ISSUES.FirstOrDefault(x => x.SECURITYISSUEID == originalSecurityTransactionId);
            return (entity != null && entity.NUMBEROFSHARES >= shares);
        }

        [Trace]
        public bool IsNotAnAward(int originalSecurityTransactionId)
        {
            var entity = context.BS__EMS_SECURITY_ISSUES.FirstOrDefault(x => x.SECURITYISSUEID == originalSecurityTransactionId);
            if (entity != null)
            {
                var translator = new SecurityEnumTranslator();
                var issueType = translator.TranslateIssueType(entity.ISSUETYPECODE);
                return issueType != IssueType.OptionExercise && issueType != IssueType.RestrictedStock && issueType != IssueType.SARExercise;
            }
            return true;
        }

        [Trace]
        public RestrictedStockEvent GetRestrictedStockEvent(int companyId, int eventId)
        {
            var predicate = PredicateBuilder.True<EMS_RS_TAXABLE_EVENT>();
            predicate = predicate.And(x => x.EMS_RS_AWARD.COMPANYID == companyId);
            predicate = predicate.And(x => x.RSTAXABLEEVENTID == eventId);
            var ev = QueryRSEvents(companyId, 1, 1, predicate);
            var rsevent = ev.FirstOrDefault();
            rsevent.TransactionAttributes = _transactionAttributeMappingRepository.GetRsEventTransactionAttributeMappings(eventId, companyId);
            return rsevent;
        }

        [Trace]
        public List<RestrictedStockEvent> GetRestrictedStockEvents(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var sort = ParseRSEventsSortColumn(sortColumn);
            var predicate = PredicateBuilder.True<EMS_RS_TAXABLE_EVENT>();
            predicate = predicate.And(x => x.EMS_RS_AWARD.COMPANYID == companyId);
            if (filters != null)
            {
                var filterPredicate = BuildRSEventFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }
            var events = QueryRSEvents(companyId, pageSize, page, predicate, sort, sortDescending);
            return events;
        }

        [Trace]
        private string ParseRSEventsSortColumn(string sortCol)
        {
            // translate JS column defs to EF anon projection sort keys
            if (sortCol == "equityHolder.displayName") return "Equityholder.LastName";
            if (sortCol == "equityHolder.equityHolderCode") return "Equityholder.Code";
            if (sortCol == "stockOption.awardNumber") return "Award.AwardNumber";
            if (sortCol == "stockOption.awardType") return "Award.AwardType";
            if (sortCol == "stockOption.grantDate") return "Award.GrantDate";
            if (sortCol == "grantPrice") return "Award.GrantPrice";
            if (sortCol == "stockOption.sharesGranted") return "Award.SharesGranted";
            if (sortCol == "transactionType") return "RSTAXEVENTTYPECODE";
            if (sortCol == "exerciseDate") return "EVENTDATE";
            if (sortCol == "transactionReferenceId") return "TRANSACTIONREFERENCEID";
            if (sortCol == "sharesExercised") return "Id";
            if (sortCol == "sharesDistributed") return "DESHARESTAXED";
            return "EVENTDATE";
        }

        [Trace]
        public int GetRestrictedStockEventCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<EMS_RS_TAXABLE_EVENT>();
            predicate = predicate.And(x => x.EMS_RS_AWARD.COMPANYID == companyId);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_RS_AWARD.EMS_EQUITYHOLDER));
            }

            if (filters != null)
            {
                var filterPredicate = BuildRSEventFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }
            List<string> retirementEligibilityTypes = new List<string> { TransactionType.RSAREVestWRel.ToString(), TransactionType.RSAREDate.ToString() };
            bool isRetirementEligibilityRuleEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnableRetirementEligibilityRule, companyId).Enabled;
            if (!isRetirementEligibilityRuleEnabled)
            {
                // If the retirement eligibility rule is disabled, we need to exclude RSA events.
                predicate = predicate.And(x => !retirementEligibilityTypes.Contains(x.RSTAXEVENTTYPECODE));
            }
            var count = context.EMS_RS_TAXABLE_EVENTS.AsExpandable().Where(predicate).Count();
            return count;
        }

        [Trace]
        private Expression<Func<EMS_RS_TAXABLE_EVENT, bool>> BuildRSEventFilterPredicate(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<EMS_RS_TAXABLE_EVENT>();
            var awardTrans = new AwardEnumTranslator();
            var transTrans = new TransactionEnumTranslator();
            // in case of sequence number or client sequence number we just return false because these are just for exercises
            if (filters.ContainsKey("sequenceNumber") || filters.ContainsKey("clientSequenceNumber"))
            {
                predicate = predicate.And(x => x.RSTAXABLEEVENTID == -1);
            }
            if (filters.ContainsKey("transactionReferenceId") && filters["transactionReferenceId"].Count > 0)
            {
                // Checks to see if the search matches the ID fields exactly
                // NOTE: This should be testing if the ID fields contain the search text.  However, the ID fields are decimal values in the database 
                //       and code first converts tostring() to NCLOB (not NCHAR) and generates an error.  
                var searchItem = filters["transactionReferenceId"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.TRANSACTIONREFERENCEID != null ? x.TRANSACTIONREFERENCEID == searchItem : x.RSTAXABLEEVENTID == searchItem);
            }
            if (filters.ContainsKey("exerciseStatus") && filters["exerciseStatus"].Count > 0)
            {
                var searchItems = filters["exerciseStatus"].Where(string.IsNullOrEmpty).ToList();
                if (!searchItems.Any())
                {
                    predicate = predicate.And(x => x.RSTAXABLEEVENTID == -9999999);
                    return predicate;
                }
            }

            if (filters.ContainsKey("id") && filters["id"].Count > 0)
            {
                var searchItems = filters["id"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.RSTAXABLEEVENTID));
            }
            if (filters.ContainsKey("equityHolderId") && filters["equityHolderId"].Count > 0)
            {
                var searchItems = filters["equityHolderId"].Select(x => x.ToDecimal()).ToList();
                predicate =
                    predicate.And(x => searchItems.Contains(x.EMS_RS_AWARD.EQUITYHOLDERID.Value));
            }

            if (filters.ContainsKey("grantId") && filters["grantId"].Count > 0)
            {
                var searchItems = filters["grantId"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.EMS_RS_AWARD.RSAWARDID));
            }
            if (filters.ContainsKey("equityHolder.displayName") && filters["equityHolder.displayName"].Count > 0)
            {
                var searchItem = filters["equityHolder.displayName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem)
                                               || x.EMS_RS_AWARD.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem)
                                               || x.EMS_RS_AWARD.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("equityHolder.equityHolderCode") && filters["equityHolder.equityHolderCode"].Count > 0)
            {
                var searchItem = filters["equityHolder.equityHolderCode"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem));
            }
            //grant/award number is modified with prefix and suffix
            if (filters.ContainsKey("grantNumber") && filters["grantNumber"].Count > 0)
            {
                var searchItem = filters["grantNumber"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMS_RS_AWARD.AWARDNUMBER.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("tickerSymbol") && filters["tickerSymbol"].Count > 0)
            {
                var searchItem = filters["tickerSymbol"].FirstOrDefault();
                predicate = predicate.And(x => x.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.TICKERSYMBOL.ToLower().Contains(searchItem.ToLower()));
            }

            if (filters.ContainsKey("plan") && filters["plan"] != null && filters["plan"].Count > 0)
            {
                var searchItem = filters["plan"].FirstOrDefault()?.ToLower();
                if (!string.IsNullOrEmpty(searchItem))
                {
                    predicate = predicate.And(x => x.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME.ToLower().Contains(searchItem));
                }
            }
            if (filters.ContainsKey("awardType") && filters["awardType"].Count > 0)
            {
                var searchItems = filters["awardType"].ToList();
                var codes = new List<string>();
                foreach (var item in searchItems)
                {
                    var code = awardTrans.TranslateAwardType(item.GetValueFromDescription<AwardType>(), "");
                    codes.Add(code);
                }
                predicate = predicate.And(x => codes.Contains(x.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE));
            }
            if (filters.ContainsKey("grantDate") && filters["grantDate"].Count == 2)
            {
                var startDate = filters["grantDate"][0].ToDateTime();
                var endDate = filters["grantDate"][1].ToDateTime();
                predicate = predicate.And(x => x.EMS_RS_AWARD.AWARDDATE >= startDate && x.EMS_RS_AWARD.AWARDDATE <= endDate);
            }
            if (filters.ContainsKey("grantPrice") && filters["grantPrice"].Count > 0)
            {
                var searchItem = filters["grantPrice"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.EMS_RS_AWARD.MARKETPRICEATAWARD == searchItem);
            }

            if (filters.ContainsKey("grantPriceInput.value") && filters["grantPriceInput.value"].Count > 0)
            {
                predicate = PredicateBuilder.False<EMS_RS_TAXABLE_EVENT>();
            }

            if (filters.ContainsKey("eventShares") && filters["eventShares"].Count > 0)
            {
                var searchItem = filters["eventShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.SHARESTAXED == searchItem);
            }
            if (filters.ContainsKey("transactionType") && filters["transactionType"].Count > 0)
            {
                var searchItems = filters["transactionType"].ToList();
                var codes = new List<string>();
                foreach (var item in searchItems)
                {
                    var code = transTrans.TranslateTransactionType(item.GetValueFromDescription<TransactionType>(), true, "EMS_RS_TAXABLE_EVENT");
                    codes.Add(code);
                }
                predicate = predicate.And(x => codes.Contains(x.RSTAXEVENTTYPECODE));
            }
            if (filters.ContainsKey("eventDate") && filters["eventDate"].Count == 2)
            {
                var startDate = filters["eventDate"][0].ToDateTime();
                var endDate = filters["eventDate"][1].ToDateTime();
                predicate = predicate.And(x => x.EVENTDATE >= startDate && x.EVENTDATE <= endDate);
            }
            if (filters.ContainsKey("sharesExercised") && filters["sharesExercised"].Count > 0)
            {
                // not for rs event
            }
            if (filters.ContainsKey("sharesGranted") && filters["sharesGranted"].Count > 0)
            {
                var searchItem = filters["sharesGranted"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.EMS_RS_AWARD.SHARESORUNITSISSUED == searchItem);
            }
            if (filters.ContainsKey("sharesDistributed") && filters["sharesDistributed"].Count > 0)
            {
                var searchItem = filters["sharesDistributed"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.DESHARESTAXED == searchItem);
            }

            if (filters.ContainsKey("awardPaymentMethod") && filters["awardPaymentMethod"].Count > 0)
            {
                if (!filters["awardPaymentMethod"].ToList().Any(x => string.IsNullOrEmpty(x)))
                {
                    predicate = predicate.And(x => false);
                }
            }

            if (filters.ContainsKey("taxPaymentMethod") && filters["taxPaymentMethod"].Count > 0)
            {
                var searchItems = filters["taxPaymentMethod"].ToList();
                var codes = searchItems.Select(
                    x => string.IsNullOrEmpty(x)
                        ? null
                        : new TaxEnumTranslator().TranslateTaxPaymentMethod(x.GetValueFromDescription<TaxPaymentMethod>()));
                predicate = predicate.And(x => codes.Contains(x.TAXPAYMENTMETHOD));
            }

            return predicate;
        }

        [Trace]
        public ISaveResult UpdateRestrictedStockEvent(int companyId, int userId, RestrictedStockEvent restrictedStockEvent)
        {
            var result = new SaveResult();
            var entity = context.EMS_RS_TAXABLE_EVENTS.FirstOrDefault(x => x.RSTAXABLEEVENTID == restrictedStockEvent.Id);
            if (entity == null)
            {
                result.AddError("Could not locate event to update");
                return result;
            }

            entity.EVENTDATE = restrictedStockEvent.EventDate;
            entity.TRADEPRICE = restrictedStockEvent.SalePrice;
            entity.SHARESSOLD = restrictedStockEvent.SharesSold;
            entity.BROKERFEES = restrictedStockEvent.FeesAndCommissions;
            entity.RESIDUALCASHPAID = restrictedStockEvent.CashDistributed;



            try
            {
                result.RecordsChanged = context.SaveChanges();
                UpdateTaxItems(companyId, restrictedStockEvent);
                if (restrictedStockEvent != null && restrictedStockEvent.TransactionAttributes != null && restrictedStockEvent.TransactionAttributes.Count > 0) _transactionAttributeMappingRepository.SaveTransactionAttributeRsEventMappings(restrictedStockEvent.TransactionAttributes, companyId, userId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to update event");
                result.AddError("Unable to update event");
            }

            return result;
        }

        [Trace]
        private void UpdateTaxItems(int companyId, RestrictedStockEvent restrictedStockEvent)
        {


            if (restrictedStockEvent.TaxItems != null && restrictedStockEvent.TaxItems.Any())
            {
                // Assume you have a collection of taxItems that you want to update
                foreach (var taxItem in restrictedStockEvent.TaxItems) // taxItems is a collection you're iterating over
                {
                    // Retrieve the existing entity from the database based on the TRANSACTIONID and SEQUENCENUM
                    var existingTaxItem = context.EMS_TRANSACTION_TAX_LISTS
                        .FirstOrDefault(t => t.TRANSACTIONID == restrictedStockEvent.Id && t.SEQUENCENUM == taxItem.SequenceNumber);

                    if (existingTaxItem != null)
                    {
                        // Update the properties
                        existingTaxItem.TAXITEMPAIDAMOUNT = taxItem.TaxItemPaidAmount;
                        existingTaxItem.TAXITEMDUEAMOUNT = taxItem.Cost;
                        existingTaxItem.TAXITEMRESIDUALAMOUNT = taxItem.TaxItemResidualAmount;

                        // Optionally, mark the entity as modified (Entity Framework usually tracks changes)
                        context.Entry(existingTaxItem).State = EntityState.Modified;
                    }
                    else
                    {
                        // If the item doesn't exist, you can choose to handle it (e.g., log it, skip it, or add a new one)
                        Console.WriteLine($"Tax item not found for TransactionID: {restrictedStockEvent.Id} and SequenceNumber: {taxItem.SequenceNumber}");
                    }
                }
                var result = new SaveResult();
                try
                {
                    result.RecordsChanged = context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to update event");
                    result.AddError("Unable to update event");
                }


            }
        }

        [Trace]
        public ISaveResult DeleteRestrictedStockEvent(int companyId, int eventId, int userId)
        {
            var result = new SaveResult();

            try
            {
                var userParams = new[]
                    {
                        new OracleParameter("InCompanyID", OracleDbType.Decimal).Value = companyId,
                        new OracleParameter("InRSTaxableEventID", OracleDbType.Decimal).Value = eventId,
                        new OracleParameter("InUserID", OracleDbType.Decimal).Value = userId
                    };
                context.Database.ExecuteSqlCommand(
                    "BEGIN SP_EMS_DEL_PERF_TAX_EVENTS(InCompanyID => :InCompanyID,InRSTaxableEventID => :InRSTaxableEventID,InUserID => :InUserID); END;",
                    userParams);
                result.RecordsChanged++;

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to delete event");
                result.AddError("Unable to delete event");
            }

            return result;
        }

        [Trace]
        public DateTime GetTransactionDate(int transactionId)
        {
            return
                context.BS__EMS_SECURITY_ISSUES.Where(x => x.SECURITYISSUEID == transactionId)
                    .Select(x => x.ISSUEDATE)
                    .FirstOrDefault().Value;
        }

        [Trace]
        public int GetPiuRepurchaseEventCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<EMS_STOCK_REPURCHASE>();
            predicate = predicate.And(x => x.EMS_RS_AWARD.COMPANYID == companyId);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_RS_AWARD.EMS_EQUITYHOLDER));
            }

            if (filters != null)
            {
                var filterPredicate = BuildPiuRepurchaseEventFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }
            var count = context.EMS_STOCK_REPURCHASES.AsExpandable().Where(predicate).Count();
            return count;
        }

        [Trace]
        private Expression<Func<EMS_STOCK_REPURCHASE, bool>> BuildPiuRepurchaseEventFilterPredicate(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<EMS_STOCK_REPURCHASE>();
            var awardTrans = new AwardEnumTranslator();
            var transTrans = new TransactionEnumTranslator();
            // in case of sequence number or client sequence number we just return false because these are just for exercises
            if (filters.ContainsKey("sequenceNumber") || filters.ContainsKey("clientSequenceNumber"))
            {
                predicate = predicate.And(x => x.ID == -1);
            }
            if (filters.ContainsKey("transactionReferenceId") && filters["transactionReferenceId"].Count > 0)
            {
                predicate = predicate.And(x => x.ID == -1);
            }
            if (filters.ContainsKey("exerciseStatus") && filters["exerciseStatus"].Count > 0)
            {
                predicate = predicate.And(x => x.ID == -1);
            }

            if (filters.ContainsKey("id") && filters["id"].Count > 0)
            {
                var searchItems = filters["id"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.ID));
            }
            if (filters.ContainsKey("equityHolderId") && filters["equityHolderId"].Count > 0)
            {
                var searchItems = filters["equityHolderId"].Select(x => x.ToDecimal()).ToList();
                predicate =
                    predicate.And(x => searchItems.Contains(x.EMS_RS_AWARD.EQUITYHOLDERID.Value));
            }

            if (filters.ContainsKey("grantId") && filters["grantId"].Count > 0)
            {
                var searchItems = filters["grantId"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.RSAWARDID));
            }
            if (filters.ContainsKey("equityHolder.displayName") && filters["equityHolder.displayName"].Count > 0)
            {
                var searchItem = filters["equityHolder.displayName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem)
                                               || x.EMS_RS_AWARD.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem)
                                               || x.EMS_RS_AWARD.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("equityHolder.equityHolderCode") && filters["equityHolder.equityHolderCode"].Count > 0)
            {
                var searchItem = filters["equityHolder.equityHolderCode"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem));
            }
            //grant/award number is modified with prefix and suffix
            if (filters.ContainsKey("grantNumber") && filters["grantNumber"].Count > 0)
            {
                var searchItem = filters["grantNumber"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMS_RS_AWARD.AWARDNUMBER.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("tickerSymbol") && filters["tickerSymbol"].Count > 0)
            {
                var searchItem = filters["tickerSymbol"].FirstOrDefault();
                predicate = predicate.And(x => x.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.TICKERSYMBOL.ToLower().Contains(searchItem.ToLower()));
            }

            if (filters.ContainsKey("plan") && filters["plan"] != null && filters["plan"].Count > 0)
            {
                var searchItem = filters["plan"].FirstOrDefault()?.ToLower();
                if (!string.IsNullOrEmpty(searchItem))
                {
                    predicate = predicate.And(x => x.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME.ToLower().Contains(searchItem));
                }
            }
            if (filters.ContainsKey("awardType") && filters["awardType"].Count > 0)
            {
                var searchItems = filters["awardType"].ToList();
                var codes = new List<string>();
                foreach (var item in searchItems)
                {
                    var code = awardTrans.TranslateAwardType(item.GetValueFromDescription<AwardType>(), "");
                    codes.Add(code);
                }
                predicate = predicate.And(x => codes.Contains(x.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE));
            }
            if (filters.ContainsKey("grantPriceInput.value") && filters["grantPriceInput.value"].Count > 0)
            {
                predicate = PredicateBuilder.False<EMS_STOCK_REPURCHASE>();
            }

            if (filters.ContainsKey("grantDate") && filters["grantDate"].Count == 2)
            {
                var startDate = filters["grantDate"][0].ToDateTime();
                var endDate = filters["grantDate"][1].ToDateTime();
                predicate = predicate.And(x => x.EMS_RS_AWARD.AWARDDATE >= startDate && x.EMS_RS_AWARD.AWARDDATE <= endDate);
            }
            if (filters.ContainsKey("grantPrice") && filters["grantPrice"].Count > 0)
            {
                var searchItem = filters["grantPrice"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.EMS_RS_AWARD.GRANTPRICE == searchItem);
            }
            if (filters.ContainsKey("eventShares") && filters["eventShares"].Count > 0)
            {
                var searchItem = filters["eventShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.SHARESREPURCHASED == searchItem);
            }
            if (filters.ContainsKey("transactionType") && filters["transactionType"].Count > 0)
            {
                var searchItems = filters["transactionType"].ToList();
                var codes = new List<string>();
                foreach (var item in searchItems)
                {
                    var code = transTrans.TranslateTransactionType(item.GetValueFromDescription<TransactionType>(), true, "EMS_STOCK_REPURCHASE");
                    codes.Add(code);
                }
                predicate = predicate.And(x => codes.Contains("PIU Repurchase"));
            }
            if (filters.ContainsKey("eventDate") && filters["eventDate"].Count == 2)
            {
                var startDate = filters["eventDate"][0].ToDateTime();
                var endDate = filters["eventDate"][1].ToDateTime();
                predicate = predicate.And(x => x.REPURCHASEDATE >= startDate && x.REPURCHASEDATE <= endDate);
            }
            if (filters.ContainsKey("sharesExercised") && filters["sharesExercised"].Count > 0)
            {
                predicate = predicate.And(x => x.ID == -1);
            }
            if (filters.ContainsKey("sharesGranted") && filters["sharesGranted"].Count > 0)
            {
                var searchItem = filters["sharesGranted"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.EMS_RS_AWARD.SHARESORUNITSISSUED == searchItem);
            }
            if (filters.ContainsKey("sharesDistributed") && filters["sharesDistributed"].Count > 0)
            {
                predicate = predicate.And(x => x.ID == -1);
            }

            if (filters.ContainsKey("taxPaymentMethod") && filters["taxPaymentMethod"].Count > 0)
            {
                if (!filters["taxPaymentMethod"].ToList().Any(x => string.IsNullOrEmpty(x)))
                {
                    predicate = predicate.And(x => false);
                }
            }

            if (filters.ContainsKey("awardPaymentMethod") && filters["awardPaymentMethod"].Count > 0)
            {
                if (!filters["awardPaymentMethod"].ToList().Any(x => string.IsNullOrEmpty(x)))
                {
                    predicate = predicate.And(x => false);
                }
            }

            return predicate;
        }

        [Trace]
        private ISaveResult PersistSecurityIssuance(int companyId, SecurityTransaction securityTransaction)
        {
            var result = new SaveResult();
            var trans = new SecurityEnumTranslator();

            BS__EMS_SECURITY_ISSUE issue;
            if (securityTransaction.Id == 0)
            {
                issue = new BS__EMS_SECURITY_ISSUE();
                issue.SECURITYISSUEID =
                    context.Database.SqlQuery<decimal>("select seq_bs__ems_security_issue.nextval from dual").First();
                issue.CERTIFICATENUMBER = securityTransaction.CertificateNumber;
                issue.COMPANYID = securityTransaction.CompanyId;
                issue.TREASURYSHARES = securityTransaction.SharesFromTreasury;
                issue.COSTBASIS = securityTransaction.TreasuryStockCostBasis;
                issue.STATUS = trans.TranslateIssueStatus(securityTransaction.IssueStatus);
                issue.ISSUETYPECODE = trans.TranslateIssueType(securityTransaction.IssueType);
                if (securityTransaction.AwardId > 0) issue.RSAWARDID = securityTransaction.AwardId;
                context.BS__EMS_SECURITY_ISSUES.Add(issue);
            }
            else
            {
                issue =
                    context.BS__EMS_SECURITY_ISSUES.First(
                        x => x.COMPANYID == companyId && x.SECURITYISSUEID == securityTransaction.Id);
                issue.CERTIFICATENUMBER = securityTransaction.CertificateNumber;
            }

            issue.CANCELLATIONDATE = securityTransaction.CancellationDate;
            issue.NUMBEROFSHARES = securityTransaction.SharesIssued;
            issue.ISSUEDATE = securityTransaction.IssueDate;
            issue.SECURITYID = securityTransaction.Security.Id;
            issue.SHAREPRICE = securityTransaction.SharePrice;
            issue.COMMENTS = securityTransaction.Comment;
            issue.CERTIFICATELOCATIONLOOKUPID = securityTransaction.CertificateLocationLookupId;
            issue.REGISTEREDNAME = securityTransaction.RegisteredOwner.DisplayName;
            if (securityTransaction.EquityholderId > 0)
            {
                issue.EQUITYHOLDERID = securityTransaction.EquityholderId;
            }
            else
            {
                issue.EQUITYHOLDERID = null;
            }
            issue.LASTMODDATETIME = DateTime.Now;

            try
            {
                result.RecordsChanged = context.SaveChanges();
                result.CreatedIds.Add(issue.SECURITYISSUEID.ToInt());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error persisting the security issue");
                result.AddError("Error saving to the database");
            }

            return result;
        }

        [Trace]
        public ISaveResult UpdateExerciseStatus(int companyId, int roleId, int exerciseId, string status)
        {
            var result = new SaveResult();
            var entity = context.BS__EMS_STOCK_OPTION_EXERCISES.FirstOrDefault(x => x.EXERCISEID == exerciseId);
            if (entity == null)
            {
                result.Errors.Add("Cannot update status, exercise not found");
                return result;
            }
            var exerTranslator = new ExerciseEnumTranslator();
            var s1 = exerTranslator.TranslateExerciseStatus(status);


            entity.STATUS =
                exerTranslator.TranslateExerciseStatus(s1);
            entity.SETTLEMENTDATE = entity.STATUS == "S" ? entity.SETTLEMENTDATE ?? DateTime.Now : (DateTime?)null;
            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error updating status of exercise");
                result.AddError("Error updating status");
            }

            return result;
        }

        [Trace]
        private ISaveResult PersistExercise(int companyId, int userId, int roleId, IStockOption award, ExerciseSubmission exerSubmission = null, OptionExercise exer = null, bool recalculate = false)
        {
            if (exerSubmission != null && exer != null)
                throw new ArgumentException("Cannot update and create an exercise simultaneously");
            if (exerSubmission == null && exer == null)
                throw new ArgumentException("Must supply an exercise submission or an existing exercise");
            int awardId = exerSubmission?.AwardId ?? exer.AwardId;

            award = award ?? _awardRepo.GetStockOption(companyId, awardId);
            if (award == null)
            {
                award = _awardRepo.GetPerformanceStockOption(companyId, awardId);
                if (award == null)
                {
                    Log.Error("Unable to locate grant# {GrantId} for a new exercise", awardId);
                    var errResult = new SaveResult();
                    errResult.AddError("Unable to locate grant associated with exercise attempt.");
                    return errResult;
                }
            }


            int brokerId = 0;
            List<CompanyBrokerSettings> lstCompanyBrokerSettings = _brokerRepo.GetAvailableBrokerSettings(companyId, null);
            if (lstCompanyBrokerSettings != null && lstCompanyBrokerSettings.Count > 0)
            {
                var obj = lstCompanyBrokerSettings.OrderByDescending(x => x.BrokerId).FirstOrDefault();
                brokerId = obj?.BrokerId ?? 0;
            }
            if (exerSubmission != null)
            {
                exerSubmission.BrokerId = brokerId;
            }
            if (exer != null)
            {
                exer.BrokerId = brokerId;
            }

            var result = new SaveResult();

            var oracleParams = exerSubmission != null
                ? ApplyCreateExerciseParams(companyId, userId, roleId, exerSubmission, award)
                : ApplyUpdateExerciseParams(companyId, userId, roleId, exer, award, recalculate);

            StringBuilder paramList = new StringBuilder();
            foreach (OracleParameter parameter in oracleParams)
            {
                paramList.Append(parameter.ParameterName);
                paramList.Append(" => :");
                paramList.Append(parameter.ParameterName);
                paramList.Append(",");
            }
            var cmdtext = paramList.ToString();
            cmdtext = cmdtext.Substring(0, cmdtext.Length - 1);

            context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_OPTION_EXERCISE.SAVE_EXERCISE(" + cmdtext + "); END;", oracleParams.ToArray());

            var id = oracleParams.First(x => x.ParameterName == "INOUTEXERCISEID").Value.ToInt();
            if (id == 0)
            {
                var errs = context.Database.SqlQuery<string>("SELECT ERRORMSG FROM EMS_ERROR_RESULT").ToList();
                if (errs.Any())
                {
                    foreach (var er in errs)
                    {
                        result.AddError(
                            er.Equals(
                                "Sale Price is required if selecting SA (Sell All) Share Election, or STC (sell to cover) for either Grant Price or Tax Payment method.")
                                ? "Sale Price is required if selecting Cashless or SA (Sell All) Share Election, or STC (sell to cover) for either Grant Price or Tax Payment method."
                                : er);
                    }
                }

                var errsSecondary = context.Database.SqlQuery<string>("SELECT MESSAGE FROM EMS_TEMP_MESSAGE").ToList();
                if (errsSecondary.Any())
                {
                    foreach (var er in errsSecondary)
                    {
                        result.AddError(er);
                    }
                }

                if (result.Successful) result.AddError("Error saving exercise");
            }
            else
            {
                result.CreatedIds.Add(id);
                result.RecordsChanged++;
            }

            // Set 10b5-1 flag for new exercises.
            if (result.Successful && exerSubmission != null && exerSubmission.Is10b51Trade)
            {
                var exercise = context.BS__EMS_STOCK_OPTION_EXERCISES.Find(id);
                if (exercise != null)
                {
                    exercise.IS10B51TRADE = "Y";
                    context.SaveChanges();
                }
            }

            if (result.Successful)
            {
                // check for required approvals. this is new code as approvals seem borked in legacy.
                ProcessApprovalNotications(id, userId, roleId);
                if (exer != null && exer.TransactionAttributes != null && exer.TransactionAttributes.Count > 0) _transactionAttributeMappingRepository.SaveTransactionAttributeOptionExerciseMappings(exer.TransactionAttributes, companyId, userId);
            }

            return result;

        }
        [Trace]
        public ISaveResult UpdateTaxItems(int companyId, OptionExercise exer)
        {

            var result = new SaveResult();

            if (exer.TaxItems != null && exer.TaxItems.Any())
            {

                // Assume you have a collection of taxItems that you want to update
                foreach (var taxItem in exer.TaxItems) // taxItems is a collection you're iterating over
                {
                    // Retrieve the existing entity from the database based on the TRANSACTIONID and SEQUENCENUM
                    var existingTaxItem = context.EMS_TRANSACTION_TAX_LISTS
                        .FirstOrDefault(t => t.TRANSACTIONID == exer.Id && t.TAXITEMNAME == taxItem.TaxItemName && t.RATEORAMOUNT == taxItem.Rate && t.COMPANYID == companyId && t.SEQUENCENUM == taxItem.SequenceNumber);

                    if (existingTaxItem != null)
                    {
                        // Update the properties
                        existingTaxItem.TAXITEMPAIDAMOUNT = taxItem.TaxItemPaidAmount;
                        existingTaxItem.TAXITEMDUEAMOUNT = taxItem.Cost;
                        existingTaxItem.TAXITEMRESIDUALAMOUNT = taxItem.TaxItemResidualAmount;

                        // Optionally, mark the entity as modified (Entity Framework usually tracks changes)
                        context.Entry(existingTaxItem).State = EntityState.Modified;
                    }
                    else
                    {
                        // If the item doesn't exist, you can choose to handle it (e.g., log it, skip it, or add a new one)
                        Console.WriteLine($"Tax item not found for TransactionID: {exer.Id} and SequenceNumber: {taxItem.SequenceNumber}");
                    }
                }
                try
                {
                    result.RecordsChanged = context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to update event");
                    result.AddError("Unable to update event");
                }


            }

            return result;
        }

        [Trace]
        private void ProcessApprovalNotications(int exerciseId, int userId, int roleId)
        {
            var entity = context.BS__EMS_STOCK_OPTION_EXERCISES.Where(x => x.EXERCISEID == exerciseId).Select(x => new
            {
                x.BS__EMS_OPTION_GRANT.REQUIREEXERCISEAPPROVAL,
                x.BS__EMS_OPTION_GRANT.COMPANYID,
                x.EXERCISEID,
                x.STATUS
            }).First();

            // if elected and approval required
            if (entity.REQUIREEXERCISEAPPROVAL == "Y" && entity.STATUS == "E")
            {
                var workflow = new EMS_WORKFLOW_QUEUE();
                workflow.WORKFLOWQUEUEID = context.Database.SqlQuery<long>("SELECT SEQ_EMS_WORKFLOW_QUEUE.NEXTVAL FROM DUAL").First();
                workflow.WORKFLOWTYPEID = 2; // action
                workflow.WORKFLOWITEMID = 1021; // Exercise Approval Needed
                workflow.TRANSACTIONID = entity.EXERCISEID;
                workflow.USERID = userId;
                workflow.ROLEID = roleId;
                workflow.COMPANYID = entity.COMPANYID ?? 0;
                workflow.STATUSCODE = "A";
                workflow.ASOFDATE = DateTime.Now;
                workflow.LASTMODDATETIME = DateTime.Now;
                workflow.LASTMODUSERID = userId;
                workflow.AUTOUPDATESTATUSCODE = "Y";
                workflow.DAYSBEFOREEVENT = 0;
                context.EMS_WORKFLOW_QUEUES.Add(workflow);
                context.SaveChanges();
            }
        }

        [Trace]
        private List<OracleParameter> ApplyCreateExerciseParams(int companyId, int userId, int roleId,
            ExerciseSubmission exerSubmission, IStockOption award)
        {
            var exerTranslator = new ExerciseEnumTranslator();
            var awardTranslator = new AwardEnumTranslator();
            var taxTranslator = new TaxEnumTranslator();

            var oracleParams = GenerateBaseSaveExerciseParameters();
            oracleParams.First(x => x.ParameterName == "INOUTEXERCISEID").Value = 0; // new exercise
            oracleParams.First(x => x.ParameterName == "INCOMPANYID").Value = companyId;
            oracleParams.First(x => x.ParameterName == "INGRANTID").Value = exerSubmission.AwardId;
            oracleParams.First(x => x.ParameterName == "INSTATUS").Value =
                exerTranslator.TranslateExerciseStatus(exerSubmission.ExerciseStatus);
            oracleParams.First(x => x.ParameterName == "INMARKETPRICE").Value = exerSubmission.FMVforExerciseDate;

            // set SAR FMV if this is a SAR
            if (award.AwardType == AwardType.CSAR || award.AwardType == AwardType.SSAR)
            {
                oracleParams.First(x => x.ParameterName == "INFMVSAR").Value = exerSubmission.FMVforExerciseDate;
            }

            // assign fmv for share payment, if we smell WHTC anywhere
            if (exerSubmission.AwardPaymentMethod == AwardPaymentMethod.WithholdToCover ||
                exerSubmission.TaxPaymentMethod == TaxPaymentMethod.WithholdToCover)
            {
                oracleParams.First(x => x.ParameterName == "INFMVSHARESWH").Value = exerSubmission.FMVforSharePayment;
            }
            else
            {
                oracleParams.First(x => x.ParameterName == "INFMVSHARESWH").Value = 0;
            }

            // assign fmv for share swaps, if doing a stock swap
            if (exerSubmission.AwardPaymentMethod == AwardPaymentMethod.StockSwap ||
                exerSubmission.TaxPaymentMethod == TaxPaymentMethod.StockSwap)
            {
                oracleParams.First(x => x.ParameterName == "INFMVSHARESSWAPPED").Value =
                    exerSubmission.FMVforSharePayment;
            }
            else
            {
                oracleParams.First(x => x.ParameterName == "INFMVSHARESSWAPPED").Value = 0;
            }

            oracleParams.First(x => x.ParameterName == "INEXERCISEDATE").Value = exerSubmission.ExerciseDate ?? new DateTime(1900, 1, 1);
            oracleParams.First(x => x.ParameterName == "INSHARESEXERCISED").Value = exerSubmission.SharesToExercise;
            oracleParams.First(x => x.ParameterName == "INSHAREELECTION").Value = exerSubmission.ShareElectionMethod ==
                                                                                  ShareElectionMethod.Undefined
                ? "X"
                : awardTranslator.TranslateShareElectionMethod(exerSubmission.ShareElectionMethod);
            oracleParams.First(x => x.ParameterName == "INGRANTPRICEPAYMENTMETHOD").Value =
                exerSubmission.AwardPaymentMethod == AwardPaymentMethod.Undefined
                    ? "X"
                    : awardTranslator.TranslateAwardPaymentMethod(exerSubmission.AwardPaymentMethod);
            oracleParams.First(x => x.ParameterName == "INTAXPAYMENTMETHOD").Value = exerSubmission.TaxPaymentMethod ==
                                                                                     TaxPaymentMethod.Undefined
                ? "X"
                : taxTranslator.TranslateTaxPaymentMethod(exerSubmission.TaxPaymentMethod);
            ;

            if (exerSubmission.ExerciseStatus == ExerciseStatus.Transacted ||
                exerSubmission.ExerciseStatus == ExerciseStatus.Settled ||
                exerSubmission.ExerciseStatus == ExerciseStatus.Final)
            {
                if (exerSubmission.ShareElectionMethod == ShareElectionMethod.SellAll ||
                    exerSubmission.ShareElectionMethod == ShareElectionMethod.SellRemaining ||
                    exerSubmission.AwardPaymentMethod == AwardPaymentMethod.SellToCover ||
                    exerSubmission.TaxPaymentMethod == TaxPaymentMethod.SellToCover)
                {
                    if (exerSubmission.SalePrice != 0)
                    {
                        oracleParams.First(x => x.ParameterName == "INDATETRADED").Value = exerSubmission.ExerciseDate ?? new DateTime(1900, 1, 1);
                    }
                }
            }

            // set attestation values
            if (exerSubmission.StockSwapMethod == StockSwapMethod.Attestation)
            {
                oracleParams.First(x => x.ParameterName == "INSTOCKSWAPMETHOD").Value = "A";
                oracleParams.First(x => x.ParameterName == "INSWAPSHARES").Value = 0;
            }
            // set stock surrender values
            else if (exerSubmission.StockSwapMethod == StockSwapMethod.Surrender)
            {
                oracleParams.First(x => x.ParameterName == "INSTOCKSWAPMETHOD").Value = "S";
                oracleParams.First(x => x.ParameterName == "INSWAPSHARES").Value = exerSubmission.SurrenderedShares;
            }
            // no attestation or surrender
            else
            {
                oracleParams.First(x => x.ParameterName == "INSTOCKSWAPMETHOD").Value = "X";
                oracleParams.First(x => x.ParameterName == "INSWAPSHARES").Value = 0;
            }

            oracleParams.First(x => x.ParameterName == "INPREOWNEDSHARESSOLD").Value = 0;
            oracleParams.First(x => x.ParameterName == "INPREOWNEDSHARESPRICE").Value = 0;
            oracleParams.First(x => x.ParameterName == "INCASH").Value = 0;
            oracleParams.First(x => x.ParameterName == "INLOANAMOUNT").Value = 0;
            oracleParams.First(x => x.ParameterName == "INCASHTRANSACTIONFLAG").Value = "N";
            oracleParams.First(x => x.ParameterName == "INCERTIFICATEDESTINATIONCODE").Value = "";
            oracleParams.First(x => x.ParameterName == "INLASTMODROLEID").Value = roleId;
            oracleParams.First(x => x.ParameterName == "INLASTMODUSERID").Value = userId;

            // set 83b election for NQSO
            if (award.AwardType == AwardType.NQSO)
            {
                if (exerSubmission.Take83bElection)
                {
                    oracleParams.First(x => x.ParameterName == "INTAKE83BELECTION").Value = "Y";
                    oracleParams.First(x => x.ParameterName == "INELECTION83BFILINGDATE").Value = exerSubmission.ElectionDateFor83b?.Date;
                }
                else
                {
                    oracleParams.First(x => x.ParameterName == "INTAKE83BELECTION").Value = "N";
                    oracleParams.First(x => x.ParameterName == "INELECTION83BFILINGDATE").Value = new DateTime(1900, 1, 1);
                }
            }
            else
            {
                oracleParams.First(x => x.ParameterName == "INTAKE83BELECTION").Value = "N";
                oracleParams.First(x => x.ParameterName == "INELECTION83BFILINGDATE").Value = new DateTime(1900, 1, 1);
            }

            // no idea what this does
            if (exerSubmission.BypassAutomaticExecution)
            {
                oracleParams.First(x => x.ParameterName == "INBYPASSAUTOEXECUTIONFLAG").Value = "Y";
            }
            else
            {
                oracleParams.First(x => x.ParameterName == "INBYPASSAUTOEXECUTIONFLAG").Value = "N";
            }

            // set the type of order type for FIX
            if (exerSubmission.BypassAutomaticExecution || exerSubmission.OrderActionType == OrderActionType.None)
            {
                oracleParams.First(x => x.ParameterName == "INORDERTYPE").Value = "NA";
            }
            else
            {
                if (exerSubmission.OrderActionType == OrderActionType.DayLimit)
                {
                    oracleParams.First(x => x.ParameterName == "INORDERTYPE").Value = "DAY";
                }
                else if (exerSubmission.OrderActionType == OrderActionType.GoodTillCancelled)
                {
                    oracleParams.First(x => x.ParameterName == "INORDERTYPE").Value = "GTC";
                }
                else
                {
                    oracleParams.First(x => x.ParameterName == "INORDERTYPE").Value = "MKT";
                    exerSubmission.LimitPrice = 0;
                }
            }

            oracleParams.First(x => x.ParameterName == "INLIMITPRICE").Value = exerSubmission.LimitPrice;

            // assign limit price if applicable
            if (exerSubmission.OrderActionType == OrderActionType.GoodTillCancelled ||
                exerSubmission.OrderActionType == OrderActionType.DayLimit)
            {
                oracleParams.First(x => x.ParameterName == "INTRADEPRICE").Value = exerSubmission.LimitPrice;
            }
            else if (exerSubmission.SalePrice != 0)
            {
                oracleParams.First(x => x.ParameterName == "INTRADEPRICE").Value = exerSubmission.SalePrice;
            }

            // set the broker, if available
            if (exerSubmission.BrokerId > 0)
            {
                oracleParams.First(x => x.ParameterName == "INBROKERID").Value = exerSubmission.BrokerId;
            }

            // set the advisor, if available
            if (exerSubmission.AdvisorId > 0)
            {
                oracleParams.First(x => x.ParameterName == "INADVISORID").Value = exerSubmission.AdvisorId;
            }

            // ignore blackout validations when creating 10b5-1 trade exercise
            if (exerSubmission.Is10b51Trade)
            {
                oracleParams.First(x => x.ParameterName == "IN_ACTION_VALIDATE_BLACKOUT").Value = "N";
            }

            return oracleParams;
        }

        [Trace]
        private List<OracleParameter> ApplyUpdateExerciseParams(int companyId, int userId, int roleId,
            OptionExercise exer, IStockOption award, bool recalculate)
        {
            // option_exercise_detail.aspx.vb line 1302
            var exerTranslator = new ExerciseEnumTranslator();
            var planTranslator = new PlanEnumTranslator();

            var oracleParams = GenerateBaseSaveExerciseParameters();

            if (award.AwardType == AwardType.CSAR || award.AwardType == AwardType.SSAR)
            {
                exer.FMVonExerciseDate = exer.SARAppreciationFMV;
            }

            oracleParams.First(x => x.ParameterName == "INOUTEXERCISEID").Value = exer.Id;
            oracleParams.First(x => x.ParameterName == "INCOMPANYID").Value = companyId;
            oracleParams.First(x => x.ParameterName == "INSTATUS").Value =
                exerTranslator.TranslateExerciseStatus(exer.ExerciseStatus);
            oracleParams.First(x => x.ParameterName == "INTRADEPRICE").Value = exer.SalePrice;


            oracleParams.First(x => x.ParameterName == "INGRANTID").Value = award.Id;

            oracleParams.First(x => x.ParameterName == "INEXERCISEDATE").Value = exer.ExerciseDate ?? new DateTime(1900, 1, 1);
            oracleParams.First(x => x.ParameterName == "INSETTLEMENTDATE").Value = exer.SettlementDate ?? new DateTime(1900, 1, 1);
            oracleParams.First(x => x.ParameterName == "INDATETRADED").Value = exer.DateTraded ?? exer.ExerciseDate ?? new DateTime(1900, 1, 1);
            oracleParams.First(x => x.ParameterName == "INTAXPAIDDATE").Value = exer.TaxPaymentDate ?? new DateTime(1900, 1, 1);
            //if (exer.SettlementDate.HasValue)
            //    oracleParams.First(x => x.ParameterName == "INSETTLEMENTDATE").Value = exer.SettlementDate?.Date;
            oracleParams.First(x => x.ParameterName == "INMARKETPRICE").Value = exer.FMVonExerciseDate;
            oracleParams.First(x => x.ParameterName == "INSHARESEXERCISED").Value = exer.SharesExercised;

            oracleParams.First(x => x.ParameterName == "INEXECUTEDATE").Value = exer.ExecutionDate ?? new DateTime(1900, 1, 1);
            oracleParams.First(x => x.ParameterName == "INCASHTRANSACTIONFLAG").Value = exer.IsCashTransaction
                ? "Y"
                : "N";
            oracleParams.First(x => x.ParameterName == "INCERTIFICATEDESTINATIONCODE").Value = "B";
            oracleParams.First(x => x.ParameterName == "INBROKERFEES").Value = exer.BrokerFees;
            oracleParams.First(x => x.ParameterName == "INTRANSACTIONFEES").Value = exer.TransactionFees;
            oracleParams.First(x => x.ParameterName == "INSHIPPINGHANDLINGFEE").Value = exer.ShippingHandlingFees;
            oracleParams.First(x => x.ParameterName == "INBRKCOMMISSIONRATE").Value = exer.CommissionRate;
            oracleParams.First(x => x.ParameterName == "INBRKCOMMISSIONAMOUNT").Value = exer.CommissionAmount;
            oracleParams.First(x => x.ParameterName == "INBRKCOMMISSIONBASIS").Value =
                exerTranslator.TranslateCommissionBasis(exer.CommissionBasis);
            oracleParams.First(x => x.ParameterName == "INBRKCOMMISSIONMINIMUM").Value = exer.CommissionMinimum;
            oracleParams.First(x => x.ParameterName == "INBRKBROKERFEES").Value = exer.BrokerFee;
            oracleParams.First(x => x.ParameterName == "INBRKTRANSACTIONFEES").Value = exer.BrokerTransactionFees;
            oracleParams.First(x => x.ParameterName == "INBRKOTHEREXP").Value = exer.OtherBrokerExpenses;
            if (exer.BrokerId.HasValue) oracleParams.First(x => x.ParameterName == "INBROKERID").Value = exer.BrokerId;
            if (exer.AdvisorId.HasValue)
                oracleParams.First(x => x.ParameterName == "INADVISORID").Value = exer.AdvisorId;
            oracleParams.First(x => x.ParameterName == "INBYPASSAUTOEXECUTIONFLAG").Value =
                exer.BypassAutomaticExecution ? "Y" : "N";
            oracleParams.First(x => x.ParameterName == "INSHIPPINGCHARGEPARTFLAG").Value =
                exer.ChargeParticipantForShippingFees ? "Y" : "N";
            oracleParams.First(x => x.ParameterName == "INBRKBROKERFEESCHARGEPARTFLAG").Value =
                exer.ChargeParticipantForBrokerFee ? "Y" : "N";
            oracleParams.First(x => x.ParameterName == "INBRKTRRANSFEESCHARGEPARTFLAG").Value =
                exer.ChargeParticipantForBrokerTransactionsFees ? "Y" : "N";
            oracleParams.First(x => x.ParameterName == "INMARGININTERESTFEE").Value = exer.MarginInterestFee;
            oracleParams.First(x => x.ParameterName == "INMARGININTCHARGEPARTFLAG").Value =
                exer.ChargeParticipantForMarginInterestFee ? "Y" : "N";
            oracleParams.First(x => x.ParameterName == "INREADYTOSETTLEOPSFLAG").Value = exer.ReleaseForSettlement
                ? "Y"
                : "N";
            oracleParams.First(x => x.ParameterName == "INDWACFEE").Value = exer.DwacFee;
            oracleParams.First(x => x.ParameterName == "INDWACCHARGEPARTFLAG").Value = exer.ChargeParticipantForDWACFee
                ? "Y"
                : "N";
            oracleParams.First(x => x.ParameterName == "INWIREFEE").Value = exer.WireFee;
            oracleParams.First(x => x.ParameterName == "INWIRECHARGEPARTFLAG").Value = exer.ChargeParticipantForWireFee
                ? "Y"
                : "N";
            oracleParams.First(x => x.ParameterName == "INCASHFROMACCOUNT").Value = exer.CashFromAccount;
            oracleParams.First(x => x.ParameterName == "INCOMMISSION").Value = exer.CommissionAmount;
            oracleParams.First(x => x.ParameterName == "INSECFEE").Value = exer.SecFee;
            oracleParams.First(x => x.ParameterName == "INSHIPPINGFEE").Value = exer.ShippingHandlingFees;
            oracleParams.First(x => x.ParameterName == "INPREOWNEDSHARESSOLD").Value = exer.PreOwnedSharesSold;
            oracleParams.First(x => x.ParameterName == "INPREOWNEDSHARESPRICE").Value = exer.PreOwnedSharesPrice;
            oracleParams.First(x => x.ParameterName == "INEARLYEXERCISE").Value = exer.IsEarlyExercise ? "Y" : "N";
            oracleParams.First(x => x.ParameterName == "INTAXWHINPAYROLL").Value = exer.WithholdTaxInPayroll ? "Y" : "N";
            oracleParams.First(x => x.ParameterName == "INISOEXERCISETAXEDASNQSOFLAG").Value = exer.ISOTaxedAsNQ
                ? "Y"
                : "N";
            oracleParams.First(x => x.ParameterName == "INEXERCISECOMMENT").Value = exer.Comment?.Length > 250
                ? exer.Comment?.Substring(0, 250)
                : exer.Comment ?? "";

            // set attestation values
            if (exer.StockSwapMethod == StockSwapMethod.Attestation)
            {
                oracleParams.First(x => x.ParameterName == "INSTOCKSWAPMETHOD").Value = "A";
                oracleParams.First(x => x.ParameterName == "INSWAPSHARES").Value = 0;
            }
            // set stock surrender values
            else if (exer.StockSwapMethod == StockSwapMethod.Surrender)
            {
                oracleParams.First(x => x.ParameterName == "INSTOCKSWAPMETHOD").Value = "S";
                oracleParams.First(x => x.ParameterName == "INSWAPSHARES").Value = exer.SurrenderedShares;
            }
            // no attestation or surrender
            else
            {
                oracleParams.First(x => x.ParameterName == "INSTOCKSWAPMETHOD").Value = "X";
                oracleParams.First(x => x.ParameterName == "INSWAPSHARES").Value = 0;
            }

            if (exer.SarRoundingRule != null)
                oracleParams.First(x => x.ParameterName == "INSARROUNDINGRULE").Value =
                    planTranslator.TranslateRoundingRule(exer.SarRoundingRule.Value, "EMS_ROUNDING");
            if (exer.GrantPriceRoundingRule != null)
                oracleParams.First(x => x.ParameterName == "INGRANTPRICEROUNDINGRULE").Value =
                    planTranslator.TranslateRoundingRule(exer.GrantPriceRoundingRule.Value, "EMS_ROUNDING");
            if (exer.TaxPaymentRoundingRule != null)
                oracleParams.First(x => x.ParameterName == "INTAXPAYMENTROUNDINGRULE").Value =
                    planTranslator.TranslateRoundingRule(exer.TaxPaymentRoundingRule.Value, "EMS_ROUNDING");
            if (exer.UpResidualTreatment != null)
                oracleParams.First(x => x.ParameterName == "INRESIDUALHANDLINGCODEUP").Value =
                    planTranslator.TranslateRoundingResidualTreatment(exer.UpResidualTreatment.Value, RoundingRule.Up,
                        "EMS_ROUNDING");
            if (exer.DownResidualTreatment != null)
                oracleParams.First(x => x.ParameterName == "INRESIDUALHANDLINGCODEDOWN").Value =
                    planTranslator.TranslateRoundingResidualTreatment(exer.DownResidualTreatment.Value,
                        RoundingRule.Down, "EMS_ROUNDING");

            if (award.AwardType == AwardType.NQSO && award.PlanProvisionOverride.AllowEarlyExercise)
            {
                if (exer.Elected83b)
                {
                    oracleParams.First(x => x.ParameterName == "INTAKE83BELECTION").Value = "Y";
                    oracleParams.First(x => x.ParameterName == "INELECTION83BFILINGDATE").Value =
                        exer.ElectionDate83b?.Date;
                }
                else
                {
                    oracleParams.First(x => x.ParameterName == "INTAKE83BELECTION").Value = "N";
                    oracleParams.First(x => x.ParameterName == "INELECTION83BFILINGDATE").Value = new DateTime(1900, 1, 1);
                }
            }
            else
            {
                oracleParams.First(x => x.ParameterName == "INTAKE83BELECTION").Value = "N";
                oracleParams.First(x => x.ParameterName == "INELECTION83BFILINGDATE").Value = new DateTime(1900, 1, 1);
            }

            oracleParams.First(x => x.ParameterName == "INCLIENTSEQUENCENO").Value = exer.ClientExerciseId.Length > 40
                ? exer.ClientExerciseId.Substring(0, 40)
                : exer.ClientExerciseId;
            oracleParams.First(x => x.ParameterName == "INFMVSHARESWH").Value = exer.WithholdToCoverFMV;
            oracleParams.First(x => x.ParameterName == "INFMVSHARESSWAPPED").Value = exer.StockSwapFMV;
            oracleParams.First(x => x.ParameterName == "INFMVSAR").Value = exer.SARAppreciationFMV;
            oracleParams.First(x => x.ParameterName == "INLASTMODROLEID").Value = roleId;
            oracleParams.First(x => x.ParameterName == "INLASTMODUSERID").Value = userId;
            oracleParams.First(x => x.ParameterName == "INSECURITYEQUITYHOLDERID").Value = exer.EquityHolderId;
            if (exer.CancellationReason != ExerciseCancellationReason.NotCancelled)
                oracleParams.First(x => x.ParameterName == "INCANCELLATIONREASONID").Value =
                    exerTranslator.TranslateExerciseCancellationReason(exer.CancellationReason);
            if (recalculate)
            {
                oracleParams.First(x => x.ParameterName == "IN_ACTION_GENERATE_TAXES").Value = "Y";
                oracleParams.First(x => x.ParameterName == "IN_ACTION_CALC_SHARE_ROUNDING").Value = "Y";
            }
            else
            {
                oracleParams.First(x => x.ParameterName == "IN_ACTION_GENERATE_TAXES").Value = "N";
                oracleParams.First(x => x.ParameterName == "IN_ACTION_CALC_SHARE_ROUNDING").Value = "N";
                oracleParams.First(x => x.ParameterName == "IN_ACTION_CALC_SDS_AND_SR").Value = "N";
                oracleParams.First(x => x.ParameterName == "INTAXABLECOMP").Value = exer.TaxableGain;
            }

            // Conditionally skip equity holder blackout validation
            var entry = context.BS__EMS_STOCK_OPTION_EXERCISES.FirstOrDefault(x => x.EXERCISEID == exer.Id);
            if (entry != null)
            {
                bool skipBlackoutCheck = false;
                bool exerciseDateChanged = !entry.EXERCISEDATE.Equals(exer.ExerciseDate);
                bool exerciseStatusChanged = !exerTranslator.TranslateExerciseStatus(entry.STATUS).Equals(exer.ExerciseStatus);
                bool is10b51Trade = entry.IS10B51TRADE == "Y";
                if (is10b51Trade && (exer.ExerciseStatus == ExerciseStatus.Settled || exer.ExerciseStatus == ExerciseStatus.Transacted))
                {
                    // 10b5-1 trades skip blackout check if there's no date change or new date matches 10b5-1 as of date eligibility
                    skipBlackoutCheck = !exerciseDateChanged ||
                        _equityHolderRepo.GetLatestAsOf10b51(exer.EquityHolderId, exer.CompanyId, exer.ExerciseDate.GetValueOrDefault().Date).Value;
                }
                else if (!exerciseDateChanged && !exerciseStatusChanged)
                {
                    // Skip blackout validation if exercise date and status didn't change
                    skipBlackoutCheck = true;
                }

                if (skipBlackoutCheck)
                {
                    oracleParams.First(x => x.ParameterName == "IN_ACTION_VALIDATE_BLACKOUT").Value = "N";
                }
            }

            return oracleParams;
        }

        [Trace]
        private List<OptionExercise> QueryExercises(int companyId, int pageSize, int page,
            Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, bool>> predicate, int? grantId = null,
            int? exerciseId = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var lotQry = _longSharesQuery.GetHasLsLotsQry(LotSource.OptionExercise);

            var roundingRules = _planRepository.GetRoundingRuleDefinitions(companyId);

            var entities = context.BS__EMS_STOCK_OPTION_EXERCISES
                .AsExpandable()
                .Where(predicate)
                .LeftJoin(
                    lotQry,
                    e => e.EXERCISEID,
                    l => l.EXERCISEID,
                    (x, l) => new
                    {
                        Id = x.EXERCISEID,
                        SecurityId = x.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.SECURITYID,
                        AwardId = x.GRANTID,
                        EquityholderId = x.BS__EMS_OPTION_GRANT.EQUITYHOLDERID,
                        x.BROKERID,
                        x.ADVISORID,
                        x.EXERCISESEQUENCENO,
                        MainTransCode = x.TRANSACTIONTYPECODE,
                        x.EXERCISEPRICE,
                        BackupTransCode =
                        OracleFunctions.F_WRAP_TAX_TRANS_TYPE_CODE(x.GRANTID, x.EXERCISEDATE, x.SAMEDAYSALESHARES,
                            x.SHAREELECTION),
                        x.CLIENTSEQUENCENO,
                        x.STATUS,
                        x.GRANTID,
                        PlanId = x.BS__EMS_OPTION_GRANT.STOCKOPTIONPLANID,
                        GrantPrice = x.BS__EMS_OPTION_GRANT.GRANTPRICE,
                        x.SHARESEXERCISED,
                        CashIssued = OracleFunctions.F_WRAP_PKG_EXER_CASH_ISSUED(x.EXERCISEID),
                        SharesIssued = OracleFunctions.F_WRAP_PKG_EXER_SHARES_ISSUED(x.EXERCISEID),
                        x.TAXPAIDDATE,
                        x.EXERCISEDATE,
                        x.DATETRADED,
                        x.TAXABLECOMP,
                        x.TAXPAYMENTMETHOD,
                        x.SHAREELECTION,
                        x.GRANTPRICEPAYMENTMETHOD,
                        x.SARROUNDINGRULE,
                        x.GRANTPRICEROUNDINGRULE,
                        x.TAXPAYMENTROUNDINGRULE,
                        x.RESIDUALHANDLINGCODEUP,
                        x.RESIDUALHANDLINGCODEDOWN,
                        x.CASHFROMACCOUNT,
                        x.PREOWNEDSHARESSOLD,
                        x.PREOWNEDSHARESPRICE,
                        x.TAXWHINPAYROLL,
                        ShippingFees = OracleFunctions.F_WRAP_PPT_EXER_COST(x.EXERCISEID, "SHIPPINGFEE"),
                        SecFees = OracleFunctions.F_WRAP_PPT_EXER_COST(x.EXERCISEID, "SECFEE"),
                        CommissionFees = OracleFunctions.F_WRAP_PPT_EXER_COST(x.EXERCISEID, "COMMISSIONFEE"),
                        BrokerFees = OracleFunctions.F_WRAP_PPT_EXER_COST(x.EXERCISEID, "BROKERFEE"),
                        TransactionFees = OracleFunctions.F_WRAP_PPT_EXER_COST(x.EXERCISEID, "TRANSACTIONFEE"),
                        OtherFees = OracleFunctions.F_WRAP_PPT_EXER_COST(x.EXERCISEID, ""),
                        TotalFees = OracleFunctions.F_WRAP_PKG_EXER_FEE_AMOUNT(x.EXERCISEID),
                        RequireApproval = x.BS__EMS_OPTION_GRANT.REQUIREEXERCISEAPPROVAL,
                        x.APPROVED,
                        x.APPROVEDATE,
                        x.EXECUTEDATE,
                        x.SETTLEMENTDATE,
                        TotalGrantPrice = OracleFunctions.F_WRAP_PKG_EXER_EXERCISE_COST(x.EXERCISEID),
                        x.MARKETPRICE,
                        x.FMVSHARESSWAPPED,
                        x.FMVSHARESWH,
                        x.FMVSAR,
                        x.CASHTRANSACTIONFLAG,
                        x.BYPASSAUTOEXECUTIONFLAG,
                        x.READYTOSETTLEOPSFLAG,
                        x.ISOEXERCISETAXEDASNQSOFLAG,
                        x.TAXABLECOMPSELLREMAINING,
                        x.SHARESSOLDVALUE,
                        x.TAKE83BELECTION,
                        x.ELECTION83BFILINGDATE,
                        x.EXERCISECOMMENT,
                        x.EARLYEXERCISE,
                        x.SAMEDAYSALESHARES,
                        x.TRADEPRICE,
                        x.STOCKSWAPMETHOD,
                        x.SWAPSHARES,
                        x.CANCELLATIONREASONID,
                        ExerCancelDate =
                        (DateTime?)x.EMS_EXERCISE_ACTION.Where(y => y.ACTIONTYPEID == 60).Max(y => y.ACTIONDATE),
                        StockOption = new
                        {
                            GrantNumber = x.BS__EMS_OPTION_GRANT.GRANTNUMBER,
                            AwardCode = x.BS__EMS_OPTION_GRANT.OPTIONTYPECODE,
                            GrantDate = x.BS__EMS_OPTION_GRANT.GRANTDATE,
                            SharesGranted = x.BS__EMS_OPTION_GRANT.SHARESGRANTED,
                            PrefixLocation = x.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRPREFIXLOCATION,
                            SuffixLocation = x.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRSUFFIXLOCATION,
                            PlanPrefix = x.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRPREFIX,
                            PlanSuffix = x.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.GRANTNBRSUFFIX,
                            StockProvisionPrefix = context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(a => a.STOCKOPTIONPLANID == x.BS__EMS_OPTION_GRANT.STOCKOPTIONPLANID && a.OPTIONTYPECODE == x.BS__EMS_OPTION_GRANT.OPTIONTYPECODE).Max(a => a.GRANTNBRPREFIX),
                            StockProvisionSuffix = context.BS__EMS_STK_OPT_PLAN_PROVISIONS.Where(a => a.STOCKOPTIONPLANID == x.BS__EMS_OPTION_GRANT.STOCKOPTIONPLANID && a.OPTIONTYPECODE == x.BS__EMS_OPTION_GRANT.OPTIONTYPECODE).Max(a => a.GRANTNBRSUFFIX)
                        },
                        EquityHolder = new
                        {
                            EqhCode =
                            context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.BS__EMS_OPTION_GRANT.EQUITYHOLDERID)
                                .Max(y => y.EQUITYHOLDERCODE),
                            FirstName =
                            context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.BS__EMS_OPTION_GRANT.EQUITYHOLDERID)
                                .Max(y => y.FIRSTNAME),
                            MiddleName =
                            context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.BS__EMS_OPTION_GRANT.EQUITYHOLDERID)
                                .Max(y => y.MIDDLENAME),
                            LastName =
                            context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.BS__EMS_OPTION_GRANT.EQUITYHOLDERID)
                                .Max(y => y.LASTNAME),
                            OwnerName =
                            context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.BS__EMS_OPTION_GRANT.EQUITYHOLDERID)
                                .Max(y => y.OWNERNAME),
                            ExcludeFICATax = context.EMS_EQUITYHOLDERS
                                .Where(y => y.EQUITYHOLDERID == x.BS__EMS_OPTION_GRANT.EQUITYHOLDERID)
                                .Max(y => y.EXCLUDEFICATAX)
                        },
                        // "A" is a magic string meaning hired. They can be term'd then rehired, so we want the oldest "hired" date after any terms (if any)
                        HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(x.BS__EMS_OPTION_GRANT.EQUITYHOLDERID.Value, "A", DateTime.Now),
                        // "T" is a magic string meaning terminated. We need to know the most recent time when this happened.
                        TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.BS__EMS_OPTION_GRANT.EQUITYHOLDERID.Value, DateTime.Now),
                        TermOptionTypeCheck = OracleFunctions.F_EMS_TERM_OPTION_TYPE(x.GRANTID, x.EXERCISEDATE),
                        TotalTaxesDue = OracleFunctions.F_WRAP_EXER_TAX_AMOUNT(x.EXERCISEID),
                        AwardCode = x.BS__EMS_OPTION_GRANT.OPTIONTYPECODE,
                        x.SHARESWHGRANTPRICE,
                        x.SHARESWHTAX,
                        x.SHARESWHVALUE,
                        x.SHARESWHTOTAL,
                        x.SHARESSWAPGRANTPRICE,
                        x.SHARESSWAPTAX,
                        x.SHARESSWAPVALUE,
                        x.SHARESSWAPTOTAL,
                        Residual = OracleFunctions.F_WRAP_EXER_RESIDUAL_AMOUNT(x.EXERCISEID),

                        x.SARVALUE,
                        x.SARAPPRECIATIONSHARES,
                        NetProceeds = OracleFunctions.F_WRAP_PKG_EXER_NET_PROCEEDS(x.EXERCISEID),
                        HasLongSharesLots = l != null && l.HasLongSharesLots,
                        HasCreatedLongSharesLots = l != null && l.HasCreatedLongSharesLots,
                        CreatedByRoleId = (decimal?)x.EMS_EXERCISE_ACTION
                            .Where(ea => "CREATED".Equals(ea.EMS_EXERCISE_ACTION_TYPE.ACTIONCODE.ToUpper()))
                            .Select(ea => ea.ROLEID)
                            .FirstOrDefault(),
                        SharePrecision = x.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.SHAREPRECISION
                    })
                .Sort(sortColumn, sortDescending);

            var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            var exercises = new List<OptionExercise>();
            var exerTranslator = new ExerciseEnumTranslator();
            var planTranslator = new PlanEnumTranslator();
            var awardTranslator = new AwardEnumTranslator();
            var taxTranslator = new TaxEnumTranslator();
            var transTranslator = new TransactionEnumTranslator();

            foreach (var entity in materializedEntities)
            {
                var exer = new OptionExercise();
                exer.Id = entity.Id.ToInt();
                exer.SecurityId = entity.SecurityId.ToInt();
                exer.AwardId = entity.AwardId.ToInt();
                exer.EquityHolderId = entity.EquityholderId.ToInt();
                exer.CompanyId = companyId;
                exer.BrokerId = entity.BROKERID?.ToInt() ?? 0;
                exer.AdvisorId = entity.ADVISORID?.ToInt() ?? 0;
                exer.ExercisePrice = entity.EXERCISEPRICE;
                exer.SequenceNumber = entity.EXERCISESEQUENCENO.ToInt();
                exer.TransactionType =
                    transTranslator.TranslateTransactionType(entity.MainTransCode ?? entity.BackupTransCode, true);
                exer.ClientExerciseId = entity.CLIENTSEQUENCENO ?? "";
                exer.ExerciseStatus = exerTranslator.TranslateExerciseStatus(entity.STATUS);
                exer.GrantPrice = entity.GrantPrice ?? 0;
                exer.PlanId = entity.PlanId.ToInt();
                exer.ExerciseDate = entity.EXERCISEDATE.Date;
                exer.DateTraded = entity.DATETRADED?.Date;
                exer.PaymentMethod = awardTranslator.TranslateAwardPaymentMethod(entity.GRANTPRICEPAYMENTMETHOD ?? "");
                exer.TaxPayment = taxTranslator.TranslateTaxPaymentMethod(entity.TAXPAYMENTMETHOD ?? "");
                exer.ShareElection = awardTranslator.TranslateShareElectionMethod(entity.SHAREELECTION ?? "");
                exer.HasLongSharesLots = entity.HasLongSharesLots;
                exer.HasCreatedLongSharesLots = entity.HasCreatedLongSharesLots;
                if (exer.TaxPayment == TaxPaymentMethod.SellAll && exer.ShareElection == ShareElectionMethod.SellAll) exer.PaymentMethod = AwardPaymentMethod.SellAll;
                if (!string.IsNullOrEmpty(entity.SARROUNDINGRULE) && entity.SARROUNDINGRULE != "X")
                    exer.SarRoundingRule = planTranslator.TranslateRoundingRule(entity.SARROUNDINGRULE);
                if (!string.IsNullOrEmpty(entity.GRANTPRICEROUNDINGRULE) && entity.GRANTPRICEROUNDINGRULE != "X")
                    exer.GrantPriceRoundingRule = planTranslator.TranslateRoundingRule(entity.GRANTPRICEROUNDINGRULE);
                if (!string.IsNullOrEmpty(entity.TAXPAYMENTROUNDINGRULE) && entity.TAXPAYMENTROUNDINGRULE != "X")
                    exer.TaxPaymentRoundingRule = planTranslator.TranslateRoundingRule(entity.TAXPAYMENTROUNDINGRULE);
                if (!string.IsNullOrEmpty(entity.RESIDUALHANDLINGCODEUP) && entity.RESIDUALHANDLINGCODEUP != "X")
                    exer.UpResidualTreatment =
                        planTranslator.TranslateRoundingResidualTreatment(entity.RESIDUALHANDLINGCODEUP);
                if (!string.IsNullOrEmpty(entity.RESIDUALHANDLINGCODEDOWN) && entity.RESIDUALHANDLINGCODEDOWN != "X")
                    exer.DownResidualTreatment =
                        planTranslator.TranslateRoundingResidualTreatment(entity.RESIDUALHANDLINGCODEDOWN);
                exer.TaxableGain = entity.TAXABLECOMP.ClampToZero();
                exer.TaxPaymentDate = entity.TAXPAIDDATE?.Date;
                exer.SharesExercised = entity.SHARESEXERCISED.ClampToZero();
                exer.CashDistributed = entity.CashIssued?.ClampToZero() ?? 0;
                exer.SharesDistributed = entity.SharesIssued?.ClampToZero() ?? 0;
                exer.ApprovalRequired = entity.RequireApproval == "Y";
                exer.IsApproved = entity.APPROVED == "Y";
                exer.ElectedDate = entity.EXECUTEDATE?.Date;
                exer.ExecutionDate = entity.EXECUTEDATE?.Date;
                exer.ApprovalDate = entity.APPROVEDATE?.Date;
                exer.SettlementDate = entity.SETTLEMENTDATE?.Date;
                exer.SharesEarlyExercised = entity.EARLYEXERCISE == "Y" ? entity.SHARESEXERCISED : 0;
                exer.SalePrice = entity.TRADEPRICE?.ClampToZero() ?? 0;
                exer.GrossProceeds = entity.SAMEDAYSALESHARES * (entity.TRADEPRICE?.ClampToZero() ?? 0);
                exer.CashFromAccount = entity.CASHFROMACCOUNT.ClampToZero();
                exer.PreOwnedSharesSold = entity.PREOWNEDSHARESSOLD.ClampToZero();
                exer.PreOwnedSharesPrice = entity.PREOWNEDSHARESPRICE.ClampToZero();
                exer.WithholdTaxInPayroll = entity.TAXWHINPAYROLL == "Y";
                exer.TotalTaxesDue = entity.TotalTaxesDue?.ClampToZero() ?? 0;
                exer.ExercisedSharesSold = entity.SAMEDAYSALESHARES.ClampToZero();


                exer.ShippingHandlingFees = entity.ShippingFees?.ClampToZero() ?? 0;
                exer.CommissionAmount = entity.CommissionFees?.ClampToZero() ?? 0;
                exer.SecFee = entity.SecFees?.ClampToZero() ?? 0;
                exer.BrokerFee = entity.BrokerFees?.ClampToZero() ?? 0;
                exer.TransactionFees = entity.TransactionFees?.ClampToZero() ?? 0;
                exer.FeesAndCommissions = entity.TotalFees?.ClampToZero() ?? 0;

                exer.FMVonExerciseDate = entity.MARKETPRICE.ClampToZero();
                exer.WithholdToCoverFMV = entity.FMVSHARESWH.ClampToZero();
                exer.StockSwapFMV = entity.FMVSHARESSWAPPED.ClampToZero();
                exer.SARAppreciationFMV = entity.FMVSAR.ClampToZero();
                exer.TotalGrantPrice = entity.TotalGrantPrice?.ClampToZero() ?? 0;
                exer.ValueOfSharesExercised = entity.SHARESSOLDVALUE.ClampToZero();
                exer.OrdinaryIncome = entity.TAXABLECOMP.ClampToZero();
                exer.SellRemainingTaxableGain = entity.TAXABLECOMPSELLREMAINING.ClampToZero();
                exer.ElectionDate83b = entity.ELECTION83BFILINGDATE?.Date;
                exer.IsEarlyExercise = entity.EARLYEXERCISE == "Y";
                exer.IsCashTransaction = entity.CASHTRANSACTIONFLAG == "Y";
                exer.BypassAutomaticExecution = entity.BYPASSAUTOEXECUTIONFLAG == "Y";
                exer.ReleaseForSettlement = entity.READYTOSETTLEOPSFLAG == "Y";
                exer.ISOTaxedAsNQ = entity.ISOEXERCISETAXEDASNQSOFLAG == "Y";
                exer.Comment = entity.EXERCISECOMMENT;
                exer.StockSwapMethod = exerTranslator.TranslateStockSwapMethod(entity.STOCKSWAPMETHOD ?? "");
                exer.SurrenderedShares = entity.SWAPSHARES.ClampToZero();
                exer.CancellationReason =
                    exerTranslator.TranslateExerciseCancellationReason(entity.CANCELLATIONREASONID?.ToInt() ?? 0);
                exer.ExerciseCancellationDate = entity.ExerCancelDate?.Date;

                // see pkg_ems_option_exercise.loadexercise line 3710
                var awardType = awardTranslator.TranslateAwardType(entity.AwardCode);
                if (awardType == AwardType.ISO)
                {
                    if (exer.ISOTaxedAsNQ) exer.TransactionType = TransactionType.ISOExerciseNQSO;
                    if (entity.TermOptionTypeCheck == "N") exer.TransactionType = TransactionType.ISOExerciseNQSO;
                }


                if (entity.StockOption?.AwardCode != null)
                {
                    var fact = new StockOptionFactory();
                    var option = fact.ConstructOption(awardType);
                    option.AwardNumber = entity.StockOption.GrantNumber;
                    option.GrantDate = entity.StockOption.GrantDate.Value.Date;
                    option.SharesGranted = entity.StockOption.SharesGranted ?? 0;

                    option.Prefix = entity.StockOption.PrefixLocation.Equals("P") ? entity.StockOption.PlanPrefix ?? string.Empty : entity.StockOption.StockProvisionPrefix ?? string.Empty;
                    option.Suffix = entity.StockOption.SuffixLocation.Equals("P") ? entity.StockOption.PlanSuffix ?? string.Empty : entity.StockOption.StockProvisionSuffix ?? string.Empty;

                    exer.StockOption = option;

                }

                if (entity.EquityHolder != null)
                {
                    var equityHolder = new EquityHolder();
                    equityHolder.EquityHolderCode = entity.EquityHolder.EqhCode;
                    equityHolder.FirstName = entity.EquityHolder.FirstName;
                    equityHolder.MiddleName = entity.EquityHolder.MiddleName;
                    equityHolder.LastName = entity.EquityHolder.LastName;
                    equityHolder.OwnerName = entity.EquityHolder.OwnerName;
                    equityHolder.ExcludeFICATax = "Y".Equals(entity.EquityHolder.ExcludeFICATax, StringComparison.OrdinalIgnoreCase);
                    equityHolder.EquityHolderCompanyInfo = new EquityHolderCompanyInfo();
                    if (entity.HireDate.HasValue && entity.TerminationDate.HasValue)
                    {
                        equityHolder.EquityHolderCompanyInfo.StatusAsOf = new DateTime(Math.Max(entity.HireDate.Value.Ticks, entity.TerminationDate.Value.Ticks));
                    }

                    if (equityHolder.ExcludeFICATax)
                    {
                        DeleteTransactionTaxList(companyId, equityHolder.EquityHolderCode);
                    }

                    exer.EquityHolder = equityHolder;
                }

                if (grantId != null || exerciseId != null)
                {
                    // see pkg_ems_option_exercise.load_exercise line 3890 for all these fees. the wrapper will need to call pkg_ems_option_exercise_cost.get_exercise_cost at line 645

                    exer.CommissionRate = 0; // can't do with a list. needs to call a SP
                    exer.CommissionBasis = CommissionBasis.PerShare; // can't do with a list
                    exer.CommissionMinimum = 0; // can't do with a list
                    exer.DwacFee = 0; // can't do with a list. needs to call a SP
                    exer.WireFee = 0; // can't do with a list. needs to call a SP
                    exer.MarginInterestFee = 0; // can't do with a list. needs to call a SP
                    exer.OtherBrokerExpenses = 0; // can't do with a list. needs to call a SP
                    exer.ChargeParticipantForShippingFees = false; // appears dead in diablo specs
                    exer.ChargeParticipantForBrokerFee = false; // appears dead in diablo specs
                    exer.ChargeParticipantForDWACFee = false; // appears dead in diablo specs
                    exer.ChargeParticipantForWireFee = false; // appears dead in diablo specs
                    exer.ChargeParticipantForBrokerTransactionsFees = false; // appears dead in diablo specs
                    exer.ChargeParticipantForMarginInterestFee = false; // appears dead in diablo specs

                    // TAX ITEMS
                    exer.TaxItems = _taxRepo.GetTaxItemsForTransaction(companyId, exerciseId ?? 0, exer.TaxableGain);

                    // SECURITY TRANSACTIONS
                    exer.SecurityTransactions = GetSecurityTransactionsByExercise(companyId, exerciseId ?? 0);


                    var company = context.BS__EMS_COMPANIES.FirstOrDefault(a => a.COMPANYID == companyId);
                    if (company != null)
                    {
                        exer.RequireSoaReleaseForSettlementOfSale = company.SOARELREQSETTLEMENTSALE == "Y";
                        exer.RequireSoaReleaseForSettlementOfNonSale = company.SOARELREQSETTLEMENTNONSALE == "Y";
                    }

                }
                if (exerciseId.HasValue)
                {
                    var parameters = new[]
                    {
                            new OracleParameter("INEXERCISEID", OracleDbType.Decimal).Value = exerciseId,
                    };
                    var otherCostParameters = new[]
                     {
                            new OracleParameter("P_EXERCISEID", OracleDbType.Decimal).Value = exerciseId,
                    };
                    // THIS IS BASED ON THE FUNCTION PKG_EMS_OPTION_EXERCISE_COST.GET_PART_EXERCISE_COST
                    exer.BrokerFees =
                        context.EMS_EXERCISE_COSTS.Where(
                            x => x.EMS_EXERCISE_COST_TYPE.EXERCISECOSTCODE == "BROKERFEE"
                            && x.EXERCISEID == exerciseId
                            && x.BRKSIDEONLYFLAG == "N"
                            && x.OVERRIDEFLAG == "N")
                            .Select(x => x.AMOUNT).FirstOrDefault();
                    exer.BrokerTransactionFees =
                        context.EMS_EXERCISE_COSTS.Where(
                            x => x.EMS_EXERCISE_COST_TYPE.EXERCISECOSTCODE == "TRANSACTIONFEE"
                            && x.EXERCISEID == exerciseId
                            && x.BRKSIDEONLYFLAG == "N"
                            && x.OVERRIDEFLAG == "N")
                            .Select(x => x.AMOUNT).FirstOrDefault();
                    exer.OtherBrokerExpenses =
                        context.Database.SqlQuery<decimal>(
                            "SELECT PKG_EMS_OPTION_EXERCISE_COST.GET_OTHER_COST_FOR_PARTICIPANT(P_EXERCISEID => :P_EXERCISEID) FROM DUAL",
                            otherCostParameters).FirstOrDefault().ToDecimal();
                    if (exer.PaymentMethod == AwardPaymentMethod.PayrollWithholding ||
                        exer.PaymentMethod == AwardPaymentMethod.Loan)
                    {
                        var residualAmount = context.Database.SqlQuery<decimal>(
                            "SELECT PKG_EMS_OPTION_EXERCISE.RESIDUAL_AMOUNT(INEXERCISEID=> :INEXERCISEID) FROM DUAL",
                            parameters).FirstOrDefault().ToDecimal();
                        exer.OtherFundsOwed = residualAmount +
                                              (entity.EXERCISEPRICE * entity.SHARESEXERCISED + exer.TotalTaxesDue);
                    }

                    //get net proceeds
                    exer.NetProceeds = entity.NetProceeds;
                    exer.SarAppreciationValue = entity.SARVALUE;
                    exer.SarAppreciationShares = entity.SARAPPRECIATIONSHARES;
                }

                var grantPriceRoundingRule = roundingRules.FirstOrDefault(rr => rr.StockOptionPlanId == entity.PlanId
                    && rr.RoundingPurposeCode == RoundingPurposeCodes.OptionGrantPricePaymentWithholdToCover);

                var sarTaxPaymentRoundingRule = roundingRules.FirstOrDefault(rr => rr.StockOptionPlanId == entity.PlanId
                    && rr.RoundingPurposeCode == RoundingPurposeCodes.OptionSARsTaxPaymentWithholdToCover);

                exer.SharesWithheldGrantPrice = MathHelper.Round(entity.SHARESWHGRANTPRICE, grantPriceRoundingRule.RoundingRule, entity.SharePrecision.ToInt());
                exer.SharesWithheldTax = MathHelper.Round(entity.SHARESWHTAX, sarTaxPaymentRoundingRule.RoundingRule, entity.SharePrecision.ToInt());
                exer.SharesWithheldValue = Math.Round(entity.SHARESWHVALUE, 2);
                exer.SharesWithheldTotal = entity.SHARESWHTOTAL;

                exer.SharesSwapGrantPrice = MathHelper.Round(entity.SHARESSWAPGRANTPRICE, grantPriceRoundingRule.RoundingRule, entity.SharePrecision.ToInt());
                exer.SharesSwapTax = MathHelper.Round(entity.SHARESSWAPTAX, sarTaxPaymentRoundingRule.RoundingRule, entity.SharePrecision.ToInt());
                exer.SharesSwapValue = Math.Round(entity.SHARESSWAPVALUE, 2);
                exer.SharesSwapTotal = entity.SHARESSWAPTOTAL;

                exer.Residual = entity.Residual;

                exer.RoleAllowedToCreateLots = entity.CreatedByRoleId.HasValue && entity.CreatedByRoleId.Value > 0 &&
                    RolesAllowedForLotCreation.Contains((RoleEnum)entity.CreatedByRoleId);

                exercises.Add(exer);
            }

            return exercises;
        }

        [Trace]
        private List<OracleParameter> GenerateBaseSaveExerciseParameters()
        {
            var oracleParams = new List<OracleParameter>
            {
                // param comments copied from proc
                new OracleParameter("INSOURCE", OracleDbType.Varchar2),
                // Null = WEB, Possible choices: WEB, UBSDBI, CITIDBI, EASIIMPORTER, CITIIMPORTER, BULK_INSERT, HISTORICALIMPORT
                new OracleParameter("INOUTEXERCISEID", OracleDbType.Decimal, ParameterDirection.InputOutput),
                // Pass 0 for new exercise, or a valid exerciseid
                new OracleParameter("INCOMPANYID", OracleDbType.Decimal),
                new OracleParameter("INGRANTID", OracleDbType.Decimal), // required for new exercise
                new OracleParameter("INEXERCISEDATE", OracleDbType.Date), // required for new exercise
                new OracleParameter("INSHARESEXERCISED", OracleDbType.Decimal), // required for new exercise
                new OracleParameter("INLASTMODUSERID", OracleDbType.Decimal), // required
                new OracleParameter("INLASTMODROLEID", OracleDbType.Decimal), // required
                new OracleParameter("INMARKETPRICE", OracleDbType.Decimal), // Taxable Comp FMV on Exercise Date
                new OracleParameter("INSWAPSHARES", OracleDbType.Decimal),
                new OracleParameter("INSTATUS", OracleDbType.Varchar2),
                new OracleParameter("INCASH", OracleDbType.Decimal),
                new OracleParameter("INPREOWNEDSHARESSOLD", OracleDbType.Decimal),
                new OracleParameter("INBROKERFEES", OracleDbType.Decimal),
                new OracleParameter("INEARLYEXERCISE", OracleDbType.Varchar2),
                new OracleParameter("INLOANAMOUNT", OracleDbType.Decimal),
                new OracleParameter("INTAXWHINPAYROLL", OracleDbType.Varchar2),
                new OracleParameter("INDATETRADED", OracleDbType.Date),
                new OracleParameter("INTRADEPRICE", OracleDbType.Decimal),
                new OracleParameter("INSHARESTRADED", OracleDbType.Decimal),
                new OracleParameter("INSAMEDAYSALESHARES", OracleDbType.Decimal),
                new OracleParameter("INDATETRANSFERRED", OracleDbType.Date),
                new OracleParameter("INSHARESTRANSFERRED", OracleDbType.Decimal),
                new OracleParameter("INEXECUTEDATE", OracleDbType.Date),
                new OracleParameter("INAPPROVEDATE", OracleDbType.Date),
                new OracleParameter("INSETTLEMENTDATE", OracleDbType.Date),
                new OracleParameter("INAPPROVED", OracleDbType.Varchar2),
                // CANNOT BE SET TO NULL (must be either N or Y, default N).
                new OracleParameter("INPREOWNEDSHARESPRICE", OracleDbType.Decimal),
                new OracleParameter("INCASHTRANSACTIONFLAG", OracleDbType.Varchar2),
                new OracleParameter("INCERTIFICATEDESTINATIONCODE", OracleDbType.Varchar2), // TO CLEAR VALUE, USE ' '
                new OracleParameter("INTAXPRICECODE", OracleDbType.Varchar2),
                // Set internally by default. See IN_ACTION_AUTOGEN_TAXPRICECODE for overrides.
                new OracleParameter("INCLIENTSEQUENCENO", OracleDbType.Varchar2), // TO CLEAR VALUE, USE ' '
                new OracleParameter("INENTRYDATETIME", OracleDbType.Date),
                new OracleParameter("INEXERCISECOMMENT", OracleDbType.Varchar2), // TO CLEAR VALUE, USE ' '
                new OracleParameter("INEXERCISEPRICE", OracleDbType.Decimal),
                // Required for CITI, since the Exercise Price may not always be synonomous with Grant Price (it may be Transfer Price)
                new OracleParameter("INTRANSFER", OracleDbType.Varchar2), // TO CLEAR VALUE, USE ' '
                new OracleParameter("INTRANSCODE", OracleDbType.Varchar2), // TO CLEAR VALUE, USE ' '
                new OracleParameter("INSALEPRICE", OracleDbType.Decimal),
                new OracleParameter("INCOMMISSION", OracleDbType.Decimal),
                new OracleParameter("INSECFEE", OracleDbType.Decimal),
                new OracleParameter("INSHIPPINGFEE", OracleDbType.Decimal),
                new OracleParameter("INTAXABLECOMP", OracleDbType.Decimal),
                new OracleParameter("INEXERCISETYPE", OracleDbType.Varchar2), // TO CLEAR VALUE, USE ' '
                new OracleParameter("INISOEXERCISETAXEDASNQSOFLAG", OracleDbType.Varchar2),
                new OracleParameter("INSHAREELECTION", OracleDbType.Varchar2),
                new OracleParameter("INSTOCKSWAPMETHOD", OracleDbType.Varchar2),
                // NOTE: Valid Values are X (Null), A or S.
                new OracleParameter("INGRANTPRICEPAYMENTMETHOD", OracleDbType.Varchar2),
                new OracleParameter("INTAXPAYMENTMETHOD", OracleDbType.Varchar2),
                new OracleParameter("INGRANTPRICEROUNDINGRULE", OracleDbType.Varchar2),
                new OracleParameter("INTAXPAYMENTROUNDINGRULE", OracleDbType.Varchar2),
                new OracleParameter("INRESIDUALHANDLINGCODEUP", OracleDbType.Varchar2),
                new OracleParameter("INRESIDUALHANDLINGCODEDOWN", OracleDbType.Varchar2),
                new OracleParameter("INSHARESSOLDGRANTPRICE", OracleDbType.Decimal),
                new OracleParameter("INSHARESSOLDTAX", OracleDbType.Decimal),
                new OracleParameter("INSHARESSOLDTOTAL", OracleDbType.Decimal),
                new OracleParameter("INSHARESWHGRANTPRICE", OracleDbType.Decimal),
                new OracleParameter("INSHARESWHTAX", OracleDbType.Decimal),
                new OracleParameter("INSHARESWHTOTAL", OracleDbType.Decimal),
                new OracleParameter("INSHARESSWAPGRANTPRICE", OracleDbType.Decimal),
                new OracleParameter("INSHARESSWAPTAX", OracleDbType.Decimal),
                new OracleParameter("INSHARESSWAPTOTAL", OracleDbType.Decimal),
                new OracleParameter("INFMVSHARESWH", OracleDbType.Decimal),
                new OracleParameter("INFMVSHARESSWAPPED", OracleDbType.Decimal),
                new OracleParameter("INFMVSAR", OracleDbType.Decimal),
                new OracleParameter("INSARROUNDINGRULE", OracleDbType.Varchar2),
                new OracleParameter("INSARAPPRECIATIONSHARES", OracleDbType.Decimal),
                new OracleParameter("INSARVALUE", OracleDbType.Decimal),
                new OracleParameter("INTAKE83BELECTION", OracleDbType.Varchar2),
                new OracleParameter("INELECTION83BFILINGDATE", OracleDbType.Date),
                new OracleParameter("INTAXPAIDDATE", OracleDbType.Date),
                new OracleParameter("INTRANSACTIONFEES", OracleDbType.Decimal),
                new OracleParameter("INSHIPPINGHANDLINGFEE", OracleDbType.Decimal),
                new OracleParameter("INSHIPPINGCHARGEPARTFLAG", OracleDbType.Varchar2),
                new OracleParameter("INDWACFEE", OracleDbType.Decimal),
                new OracleParameter("INDWACCHARGEPARTFLAG", OracleDbType.Varchar2),
                new OracleParameter("INWIREFEE", OracleDbType.Decimal),
                new OracleParameter("INWIRECHARGEPARTFLAG", OracleDbType.Varchar2),
                new OracleParameter("INMARGININTERESTFEE", OracleDbType.Decimal),
                new OracleParameter("INMARGININTCHARGEPARTFLAG", OracleDbType.Varchar2),
                new OracleParameter("INBRKCOMMISSIONRATE", OracleDbType.Decimal),
                new OracleParameter("INBRKCOMMISSIONAMOUNT", OracleDbType.Decimal),
                new OracleParameter("INBRKCOMMISSIONBASIS", OracleDbType.Varchar2),
                new OracleParameter("INBRKCOMMISSIONMINIMUM", OracleDbType.Decimal),
                new OracleParameter("INBRKBROKERFEES", OracleDbType.Decimal),
                new OracleParameter("INBRKBROKERFEESCHARGEPARTFLAG", OracleDbType.Varchar2),
                new OracleParameter("INBRKTRANSACTIONFEES", OracleDbType.Decimal),
                new OracleParameter("INBRKTRRANSFEESCHARGEPARTFLAG", OracleDbType.Varchar2),
                new OracleParameter("INBRKOTHEREXP", OracleDbType.Decimal),
                new OracleParameter("INCASHFROMACCOUNT", OracleDbType.Decimal),
                new OracleParameter("INTRANSACTIONTYPECODE", OracleDbType.Varchar2),
                // Automatically set in proc.  See IN_ACTION_GENERATE_TRANTYPE for override options
                new OracleParameter("INSECURITYEQUITYHOLDERID", OracleDbType.Decimal),
                new OracleParameter("INNOTAX1099FLAG", OracleDbType.Varchar2),
                // Y/N - No Tax 1099 - column in table that will delete taxes, default N (also, see IN_ACTION_EQH_NOTAX_OVERRIDE) NOTE: If NOTAX1099FLAG is set to 'Y', An implicit ACTION of deleting taxes will be taken.
                new OracleParameter("INBROKERID", OracleDbType.Decimal),
                new OracleParameter("INADVISORID", OracleDbType.Decimal),
                new OracleParameter("INDWACNUMBER", OracleDbType.Varchar2),
                new OracleParameter("INFIXPARTIALFILLOKFLAG", OracleDbType.Varchar2),
                new OracleParameter("INALLOWFIXWHENAPPRVREQFLAG", OracleDbType.Varchar2),
                new OracleParameter("INREADYTOSETTLEOPSFLAG", OracleDbType.Varchar2),
                new OracleParameter("INBROKERDISTRMETHODCASH", OracleDbType.Varchar2),
                new OracleParameter("INBROKERDISTRMETHODSHARES", OracleDbType.Varchar2),
                new OracleParameter("INBYPASSAUTOEXECUTIONFLAG", OracleDbType.Varchar2),
                new OracleParameter("INORDERTYPE", OracleDbType.Varchar2),
                new OracleParameter("INLIMITPRICE", OracleDbType.Decimal),
                new OracleParameter("INCANCELLATIONREASONID", OracleDbType.Varchar2),
                new OracleParameter("IN_ACTION_VALIDATE_FMV", OracleDbType.Varchar2),
                // Y/N: If N, FMV Validation will Not be performed.  Default Y.
                new OracleParameter("IN_ACTION_VALIDATE_BLACKOUT", OracleDbType.Varchar2),
                // Y/N. If N, Blackout validation will be skipped
                new OracleParameter("IN_ACTION_VALIDATE_SHARES", OracleDbType.Varchar2),
                // Y/N.  If N, will not validate Exercisable SHares, Share Balance and Vested Shares
                new OracleParameter("IN_ACTION_ALLOW_STATUS_ADVANCE", OracleDbType.Varchar2),
                // Y/N:  If Y, allow Executed SellAlls with No Approval Required to change status to "T" Transacted.
                new OracleParameter("IN_ACTION_EQH_NOTAX_OVERRIDE", OracleDbType.Varchar2),
                // Y/N: If Y, The System will set the INNOTAX1099FLAG to Y if the Equityholder Record show 1099.Default Y.
                new OracleParameter("IN_ACTION_AUTOGEN_TRANTYPE", OracleDbType.Varchar2),
                // Y/N: If Y, TransactionTypeCode is automatically generated by looking at certain attributes, ie. ISO SDS, etc.  Default Y.
                new OracleParameter("IN_ACTION_AUTOGEN_TAXPRICECODE", OracleDbType.Varchar2),
                // Y/N: If Y, TaxPriceCOde is automatically generated by looking at certain attributes, ie. SDS (Sell All, STC), etc.  Default Y.
                new OracleParameter("IN_ACTION_GENERATE_TAXES", OracleDbType.Varchar2),
                // Y/N: If N, taxes will be deleted and computations will not be performed. Default Y. NOTE: This may have an adverse impact on ISO shares if Generate Taxes is set to N.
                new OracleParameter("IN_ACTION_AUTOGEN_NULL_RNDRES", OracleDbType.Varchar2),
                // Y/N: If Y, Rounding and Residual rules that are null will automatically be calculated from plan level settings. Default Y.
                new OracleParameter("IN_ACTION_CALC_SHARE_ROUNDING", OracleDbType.Varchar2),
                // Y/N: If Y and share based payments, share rounding will be computed using system settings. Default Y.
                new OracleParameter("IN_ACTION_AUTOGEN_NULL_SAR", OracleDbType.Varchar2),
                // Y/N: If Y and SAR, this will generate SAR rounding and appreciation shares if NULL values are passed based upon plan settings. Default Y.
                new OracleParameter("IN_ACTION_CALC_SDS_AND_SR", OracleDbType.Varchar2),
                // Y/N: If Y, SDS Shares (SA, STC) and Sell Remaining computations will be used. Default Y.
                new OracleParameter("IN_ACTION_GENERATE_SECURITIES", OracleDbType.Varchar2),
                // Y/N: if N, Securities will NOT be issued.  Default Y.
                new OracleParameter("INSHARESSWAPVALUE", OracleDbType.Decimal),
                new OracleParameter("INSHARESSOLDVALUE", OracleDbType.Decimal),
                new OracleParameter("INSHARESWHVALUE", OracleDbType.Decimal)
            };

            foreach (var parameter in oracleParams)
            {
                parameter.Value = DBNull.Value;
            }

            return oracleParams;
        }

        [Trace]
        private List<SecurityTransaction> QuerySecurityIssuances(int companyId, int pageSize, int page,
            Expression<Func<BS__EMS_SECURITY_ISSUE, bool>> predicate, string sortColumn = "Id", bool sortDescending = false)
        {
            var entities = context.BS__EMS_SECURITY_ISSUES.AsExpandable().Where(predicate)
                .Select(x => new
                {
                    Id = x.SECURITYISSUEID,
                    AwardId = x.RSAWARDID,
                    x.CANCELLATIONDATE,
                    x.CERTIFICATENUMBER,
                    x.COMMENTS,
                    x.COSTBASIS,
                    x.ISSUEDATE,
                    IssueCode = x.ISSUETYPECODE,
                    IssueStatus = x.STATUS,
                    x.SHAREPRICE,
                    SharesIssued = x.NUMBEROFSHARES,
                    x.CERTIFICATELOCATIONLOOKUPID,
                    x.CERTIFICATELOCATION,
                    x.TREASURYSHARES,
                    FirstName = x.EQUITYHOLDERID.HasValue ? x.EMS_EQUITYHOLDER.FIRSTNAME : "",
                    MiddleName = x.EQUITYHOLDERID.HasValue ? x.EMS_EQUITYHOLDER.MIDDLENAME : "",
                    LastName = x.EQUITYHOLDERID.HasValue ? x.EMS_EQUITYHOLDER.LASTNAME : "",
                    OwnerName = x.EQUITYHOLDERID.HasValue ? x.EMS_EQUITYHOLDER.OWNERNAME : "",
                    EqhCode = x.EQUITYHOLDERID.HasValue ? x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE : "",
                    EqhId = x.EQUITYHOLDERID.HasValue ? x.EMS_EQUITYHOLDER.EQUITYHOLDERID : 0,
                    Security = new
                    {
                        SecurityId = x.SECURITYID,
                        SecurityName = x.BS__EMS_SECURITIES.SECURITYNAME,
                        SecuritySeries = x.BS__EMS_SECURITIES.SERIES,
                        NextCertNum = x.BS__EMS_SECURITIES.NEXTCERTIFICATENUMBER,
                        CertificatePrefix = x.BS__EMS_SECURITIES.CERTIFICATEPREFIX,
                        StockExchangeCurrency = x.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                    },
                    TickerSymbol = x.BS__EMS_SECURITIES.TICKERSYMBOL,
                    minSecurityIssueId = (from si in context.BS__EMS_SECURITY_ISSUES
                                          from r in context.EMS_RS_AWARDS
                                          where si.RSAWARDID == r.RSAWARDID
                                          && si.ISSUEDATE == r.AWARDDATE
                                          && (new[] { "A", "P", "PSS" }).Contains(r.RESTRICTEDSTOCKTYPECODE)
                                          && r.RSAWARDID == x.RSAWARDID
                                          select (decimal?)si.SECURITYISSUEID).Min()
                }).Sort(sortColumn, sortDescending);

            var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            var translator = new SecurityEnumTranslator();
            var issuances = new List<SecurityTransaction>();
            foreach (var entity in materializedEntities)
            {
                var issue = new SecurityTransaction();
                issue.Id = entity.Id.ToInt();
                issue.CompanyId = companyId;
                issue.AwardId = entity.AwardId.ToInt();
                issue.CancellationDate = entity.CANCELLATIONDATE?.Date;
                issue.CertificateNumber = entity.CERTIFICATENUMBER;
                issue.Comment = entity.COMMENTS;
                issue.CertificateLocationLookupId = entity.CERTIFICATELOCATIONLOOKUPID?.ToInt();
                issue.CertificateLocation = entity.CERTIFICATELOCATION?.VALUE;
                issue.IssueDate = entity.ISSUEDATE?.Date;
                issue.IssueStatus = translator.TranslateIssueStatus(entity.IssueStatus ?? "A");
                issue.IssueType = translator.TranslateIssueType(entity.IssueCode);
                issue.EquityholderId = entity.EqhId.ToInt();
                issue.RegisteredOwner = new EquityHolder()
                {
                    Id = entity.EqhId.ToInt(),
                    FirstName = entity.FirstName ?? "",
                    MiddleName = entity.MiddleName ?? "",
                    LastName = entity.LastName ?? "",
                    OwnerName = entity.OwnerName ?? "",
                    EquityHolderCode = entity.EqhCode ?? "",
                    CompanyId = companyId
                };
                issue.Security = new Security
                {
                    Id = entity.Security.SecurityId.ToInt(),
                    NextCertificateNumber = entity.Security.NextCertNum.ToInt(),
                    SecurityName = entity.Security.SecurityName,
                    Series = entity.Security.SecuritySeries,
                    CertificatePrefix = entity.Security.CertificatePrefix,
                    StockExchangeCurrency = entity.Security.StockExchangeCurrency
                };
                issue.TickerSymbol = entity.TickerSymbol;
                issue.SharePrice = entity.SHAREPRICE ?? 0;
                issue.SharesFromTreasury = entity.TREASURYSHARES ?? 0;
                issue.SharesIssued = entity.SharesIssued ?? 0;
                issue.TreasuryStockCostBasis = entity.COSTBASIS ?? 0;
                issue.DeleteFlag = entity.minSecurityIssueId != null && issue.Id == entity.minSecurityIssueId;
                issuances.Add(issue);

                if (pageSize == 1)
                {
                    issue.RegisteredOwner = _equityHolderRepo.FindById(entity.EqhId.ToInt(), companyId,
                        DateTime.Now.Date);
                    issue.Security = _securityRepo.GetSecurity(entity.Security.SecurityId.ToInt(), companyId);
                    if (issue.IssueStatus == IssueStatus.Transferred)
                    {
                        issue.TransferDetails = GetSecurityTransferDetails(companyId, issue.Id);
                    }
                }
            }
            return issuances;
        }

        [Trace]
        private List<SecurityTransfer> GetSecurityTransferDetails(int companyId, int securityTransactionsId)
        {
            var transfers = new List<SecurityTransfer>();
            var entities =
                context.BS__EMS_SECURITY_ISSUES.Where(
                    x => x.CANCELLATIONREFERENCEID == securityTransactionsId && x.COMPANYID == companyId)
                    .Select(x => new
                    {
                        issueDate = x.ISSUEDATE,
                        certificatePrefix = x.BS__EMS_SECURITIES.CERTIFICATEPREFIX,
                        certificateNumber = x.CERTIFICATENUMBER,
                        ownerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                        firstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                        lastName = x.EMS_EQUITYHOLDER.LASTNAME,
                        middleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                        shares = x.NUMBEROFSHARES,
                        securityIssueId = x.SECURITYISSUEID
                    }).ToList();
            foreach (var entity in entities)
            {
                var transfer = new SecurityTransfer();
                if (!string.IsNullOrEmpty(entity.ownerName))
                {
                    transfer.EquityholderName = entity.ownerName;

                }
                else
                {
                    transfer.EquityholderName = entity.lastName + ", " + entity.firstName + " " + entity.middleName;
                }
                if (entity.issueDate.HasValue) transfer.TransferDate = entity.issueDate.Value.Date;
                transfer.CertificateNumber = string.IsNullOrEmpty(entity.certificatePrefix)
                    ? entity.certificateNumber.ToString()
                    : entity.certificatePrefix + entity.certificateNumber.ToString();
                transfer.SharesTransferred = entity.shares.ToDecimal();
                transfer.SecurityIssueId = entity.securityIssueId.ToDecimal();
                transfers.Add(transfer);
            }
            return transfers;
        }

        [Trace]
        private List<RestrictedStockEvent> QueryRSEvents(int companyId, int pageSize, int page,
            Expression<Func<EMS_RS_TAXABLE_EVENT, bool>> predicate, string sortColumn = "Id", bool sortDescending = false)
        {
            List<TransactionType> retirementEligibilityTypes = new List<TransactionType> { TransactionType.RSUREVestWRel, TransactionType.RSUREVestWDef, TransactionType.RSAREVestWRel, TransactionType.RSAREDate, TransactionType.RSUREDate };
            bool isRetirementEligibilityRuleEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.EnableRetirementEligibilityRule, companyId).Enabled;

            // see option_exercise_tax_items20.ascx.vb line 213 (the name is all wrong, but that's par for the course in legacy)
            var entities = context.EMS_RS_TAXABLE_EVENTS.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.RSTAXABLEEVENTID,
                x.EVENTDATE,
                x.RSTAXEVENTTYPECODE,
                x.EVENTSCHEDULEDDATE,
                x.SHARESTAXED,
                x.DESHARESTAXED,
                RetirementEligibleShares = x.BS__EMS_VESTING_SCHED_SEGMENT.RETIREMENTELIGIBLESHARES,
                DivEquivalentVestingSchedules = x.EMS_RS_AWARD.EMS_DIV_EQUIVALENTS.Select(e => e.VESTINGSCHEDULEID),
                x.TAXPAYMENTMETHOD,
                x.SHAREELECTION,
                x.MARKETPRICEATTAXABLEEVENT,
                x.TAXABLECOMP,
                x.TRADEPRICE,
                x.SHARESSOLD,
                x.BROKERFEES,
                x.RESIDUALCASHPAID,
                x.RSAWARDID,
                x.SHARESWITHHELDFORTAXES,
                x.SHARESWITHHELDFORTAXESAPPLIED,
                x.SHARESWHFMV,
                x.SYSENTRYDATE,
                eqhId = x.EMS_RS_AWARD.EQUITYHOLDERID,
                Equityholder = new
                {
                    Code = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.EQUITYHOLDERCODE),
                    FirstName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.FIRSTNAME),
                    MiddleName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.MIDDLENAME),
                    LastName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.LASTNAME),
                    OwnerName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.EMS_RS_AWARD.EQUITYHOLDERID).Max(y => y.OWNERNAME),
                    ExcludeFICATax = context.EMS_EQUITYHOLDERS.Any(y => y.EQUITYHOLDERID == x.EMS_RS_AWARD.EQUITYHOLDERID && y.EXCLUDEFICATAX == "Y"),

                },
                // "A" is a magic string meaning hired. They can be term'd then rehired, so we want the oldest "hired" date after any terms (if any)
                HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(x.EMS_RS_AWARD.EQUITYHOLDERID.Value, "A", DateTime.Now),
                // "T" is a magic string meaning terminated. We need to know the most recent time when this happened.
                TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EMS_RS_AWARD.EQUITYHOLDERID.Value, DateTime.Now),
                Award = new
                {
                    AwardNumber = x.EMS_RS_AWARD.AWARDNUMBER,
                    GrantDate = x.EMS_RS_AWARD.AWARDDATE,
                    AwardType = x.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE,
                    MarketPriceAtAward = x.EMS_RS_AWARD.MARKETPRICEATAWARD,
                    GrantPrice = x.EMS_RS_AWARD.GRANTPRICE,
                    SharesGranted = x.EMS_RS_AWARD.SHARESORUNITSISSUED,
                    PerfAwardType = x.EMS_RS_AWARD.PERFAWARDTYPEID,
                    IsAuto = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.EMS_RS_AWARD.PERFSCHEDULEID).Max(y => y.AUTOGENERATED),
                    IsHybridModel = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.EMS_RS_AWARD.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL),
                    IsPerformanceBased = x.EMS_RS_AWARD.EMS_RS_AWARD_BANKING.Any()
                }
            }).Sort(sortColumn, sortDescending);

            var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            var events = new List<RestrictedStockEvent>();
            var taxTrans = new TaxEnumTranslator();
            var awardTrans = new AwardEnumTranslator();
            var transTrans = new TransactionEnumTranslator();
            foreach (var entity in materializedEntities)
            {
                var transCode = GetTransactionCode(entity.RSTAXEVENTTYPECODE);

                var evt = new RestrictedStockEvent();
                evt.Id = entity.Id.ToInt();
                evt.AwardId = entity.RSAWARDID.ToInt();
                evt.EquityholderId = entity.eqhId.ToInt();
                evt.EventDate = entity.EVENTDATE?.Date;
                evt.TransactionType = transTrans.TranslateTransactionType(transCode, true);
                evt.TaxEventType = taxTrans.TranslateRSTaxEventType(entity.RSTAXEVENTTYPECODE);
                evt.ProcessedEventDate = (isRetirementEligibilityRuleEnabled && (entity.RSTAXEVENTTYPECODE == "RSAREDate" || entity.RSTAXEVENTTYPECODE == "RSUREDate")) ? entity.SYSENTRYDATE : entity.EVENTDATE;
                evt.ScheduledDate = entity.EVENTSCHEDULEDDATE;
                evt.EventShares = entity.SHARESTAXED ?? 0;
                evt.DividendEquivalentShares = entity.DESHARESTAXED ?? 0;
                evt.REShares = entity.RetirementEligibleShares ?? 0;
                if (isRetirementEligibilityRuleEnabled && entity.DivEquivalentVestingSchedules != null && entity.DivEquivalentVestingSchedules.Any())
                {
                    evt.RetirementEligibleDEShares = GetReDeShares(entity.DivEquivalentVestingSchedules.ToList(), evt.ScheduledDate);
                }
                else
                {
                    evt.RetirementEligibleDEShares = 0;
                }
                evt.TaxPaymentMethod = taxTrans.TranslateTaxPaymentMethod(entity.TAXPAYMENTMETHOD ?? "");
                evt.ShareElectionMethod = awardTrans.TranslateShareElectionMethod(entity.SHAREELECTION ?? "");
                evt.FMVonEventDate = entity.MARKETPRICEATTAXABLEEVENT ?? 0;
                evt.OrdinaryIncome = entity.TAXABLECOMP;
                evt.SalePrice = entity.TRADEPRICE ?? 0;
                evt.SharesSold = entity.SHARESSOLD ?? 0;
                evt.FeesAndCommissions = entity.BROKERFEES ?? 0;
                evt.CashDistributed = entity.RESIDUALCASHPAID ?? 0;
                evt.SharesWithheldForTaxes = entity.SHARESWITHHELDFORTAXES ?? 0;
                evt.SharesWithheldForTaxesApplied = entity.SHARESWITHHELDFORTAXESAPPLIED ?? entity.SHARESWITHHELDFORTAXES ?? 0;
                evt.SharesWithheldFmvOverride = entity.SHARESWHFMV ?? 0;
                evt.CashDEUDistributions = GetCashDEUDistributions(evt.AwardId, evt.EventDate);
                evt.EquityHolder.Id = evt.EquityholderId;
                evt.EquityHolder.EquityHolderCode = entity.Equityholder.Code;
                evt.EquityHolder.FirstName = entity.Equityholder.FirstName;
                evt.EquityHolder.MiddleName = entity.Equityholder.MiddleName;
                evt.EquityHolder.LastName = entity.Equityholder.LastName;
                evt.EquityHolder.OwnerName = entity.Equityholder.OwnerName;
                evt.EquityHolder.EquityHolderCompanyInfo = new EquityHolderCompanyInfo();
                if (entity.HireDate.HasValue && entity.TerminationDate.HasValue)
                {
                    evt.EquityHolder.EquityHolderCompanyInfo.StatusAsOf = new DateTime(Math.Max(entity.HireDate.Value.Ticks, entity.TerminationDate.Value.Ticks));
                }
                var fac = new RestrictedAwardFactory();
                var awardType = awardTrans.TranslateAwardType(entity.Award.AwardType);
                if (awardType.IsPerformance(entity.Award.IsPerformanceBased))
                {
                    var isAuto = entity.Award.IsAuto == "Y";
                    evt.RestrictedAward = fac.ConstructPerformanceAward(awardType, isAuto);
                }
                else
                {
                    evt.RestrictedAward = fac.ConstructAward(awardType);
                }
                evt.RestrictedAward.AwardNumber = entity.Award.AwardNumber;
                evt.RestrictedAward.GrantDate = entity.Award.GrantDate.Value.Date;
                evt.RestrictedAward.MarketPriceAtAward = entity.Award.MarketPriceAtAward ?? 0;
                evt.RestrictedAward.GrantPrice = entity.Award.GrantPrice ?? 0;
                evt.RestrictedAward.SharesGranted = entity.Award.SharesGranted ?? 0;
                evt.RestrictedAward.IsHybridModel = entity.Award.IsHybridModel == "Y";

                if (pageSize == 1)
                {
                    if (entity.Equityholder.ExcludeFICATax) 
                    {
                        DeleteTransactionTaxList(companyId, evt.EquityHolder.EquityHolderCode);
                    }

                    // 83b Enum has underscore which needs to be removed before comparison.
                    if(!isRetirementEligibilityRuleEnabled || !retirementEligibilityTypes.Contains(transTrans.TranslateTransactionType(transCode, true)))
                    { 
                        evt.TaxItems = _taxRepo.GetTaxItemsForTransaction(companyId, evt.Id, evt.OrdinaryIncome).Where(k => k.TransactionType.ToString().Replace("_", "") == transCode).ToList();
                    }
                    else
                    {
                        evt.TaxItems = _taxRepo.GetTaxItemsForTransaction(companyId, evt.Id, evt.OrdinaryIncome).Where(k => retirementEligibilityTypes.Contains(k.TransactionType)).ToList();
                    }
                }

                events.Add(evt);
            }

            return events;
        }

        private decimal GetReDeShares(List<decimal?> vestingScheduleIds, DateTime? scheduleDate)
        {
            decimal totalShares = 0;
            
            foreach (var vestingScheduleId in vestingScheduleIds.Where(id => id.HasValue))
            {
                var maxAsOfDate = context.BS__EMS_VESTING_SCHED_SEGMENTS
                    .Where(s => s.VESTINGSCHEDULEID == vestingScheduleId)
                .Max(s => s.ASOFDATE);

                var segmentShares = context.BS__EMS_VESTING_SCHED_SEGMENTS
                    .Where(s =>
                        s.VESTINGSCHEDULEID == vestingScheduleId &&
                        s.ASOFDATE == maxAsOfDate &&
                        s.VESTDATE == scheduleDate)
                    .Sum(s => (decimal?)s.RETIREMENTELIGIBLESHARES ?? 0);

                totalShares += segmentShares;
            }
            return totalShares;
        }

        /// <summary>
        /// Deletes FICA tax items for the specific equity holder if they have the "Exclude
        /// FICA tax" flag set.
        /// </summary>
        /// <remarks>TODO The same method also exists in <see cref="EquityHolderRepository"/>. 
        /// Consolidate into a common service/location.</remarks>
        [Trace]
        private decimal DeleteTransactionTaxList(int companyId, string equityHolderCode)
        {
            var resultParam = new OracleParameter("result", OracleDbType.Decimal)
            {
                Direction = ParameterDirection.Output
            };

            var companyParam = new OracleParameter("p_company_id", OracleDbType.Decimal)
            {
                Direction = ParameterDirection.Input,
                Value = companyId
            };

            var codeParam = new OracleParameter("p_equityholdercode", OracleDbType.Varchar2)
            {
                Direction = ParameterDirection.Input,
                Value = equityHolderCode
            };

            context.Database.ExecuteSqlCommand(@"
                BEGIN 
                    :result := F_WRAP_PKG_EQH_DELETE_TRANSACTION_TAX_LIST(
                        p_company_id => :p_company_id,
                        p_equityholdercode => :p_equityholdercode
                    ); 
                END;", resultParam, companyParam, codeParam);

            return ((Oracle.ManagedDataAccess.Types.OracleDecimal)resultParam.Value).Value;
        }

        [Trace]
        private decimal GetCashDEUDistributions(int rsawardid, DateTime? vestdate)
        {
            var result = (from vss in context.BS__EMS_VESTING_SCHED_SEGMENTS
                          from de in context.EMS_DIV_EQUIVALENTS
                          where vss.VESTINGSCHEDULEID == de.VESTINGSCHEDULEID && de.RSAWARDID == rsawardid && vss.VESTDATE == vestdate && de.ISINPREVIEW == "N"
                          select new { vss.CASHDEU, vss.CASHDEUINTEREST }).ToList();
            return result.Sum(d => d.CASHDEU) + result.Sum(d => d.CASHDEUINTEREST);
        }

        [Trace]
        private string GetTransactionCode(string transactionCode)
        {
            switch (transactionCode)
            {
                case "83b":
                    return "83bElection";
                case "NV":
                    return "FullRSTax";
                case "DV":
                    return "RSTaxAtDeferral";
                case "DR":
                    return "RSTaxAtRelease";
                case "RSUREDate":
                    return "RSUREDate";
                case "RSUREVestWRel":
                    return "RSUREVestWRel";
                case "RSUREVestWDef":
                    return "RSUREVestWDef";
                case "DEUVestNotRel":
                    return "RSTaxAtDeferral";
                default:
                    return transactionCode;
            }
        }

        [Trace]
        private Expression<Func<BS__EMS_SECURITY_ISSUE, bool>> BuildSecurityTransFilterPredicate(
            Dictionary<string, List<string>> filters, int companyId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_SECURITY_ISSUE>();

            var securityTrans = new SecurityEnumTranslator();
            if (filters.ContainsKey("id"))
            {
                List<decimal> acceptableItems = filters["id"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => acceptableItems.Contains(x.SECURITYISSUEID));
            }

            if (filters.ContainsKey("registeredOwner.displayName") && filters["registeredOwner.displayName"].Count > 0)
            {
                var searchItem = filters["registeredOwner.displayName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem) || x.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem) || x.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("registeredOwner.equityHolderCode") && filters["registeredOwner.equityHolderCode"].Count > 0)
            {
                var searchItem = filters["registeredOwner.equityHolderCode"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("tickerSymbol") && filters["tickerSymbol"].Count > 0)
            {
                var searchItem = filters["tickerSymbol"].FirstOrDefault();
                predicate = predicate.And(x => x.BS__EMS_SECURITIES.TICKERSYMBOL.ToLower().Contains(searchItem.ToLower()));
            }

            if (filters.ContainsKey("certificateNumber") && filters["certificateNumber"].Count > 0)
            {
                var searchItem = filters["certificateNumber"].FirstOrDefault()?.ToLower();
                if (searchItem != null && "treasury".Contains(searchItem))
                {
                    predicate = predicate.And(x => x.ISSUETYPECODE == "P");
                }
                else if (!string.IsNullOrEmpty(searchItem))
                {
                    predicate =
                        predicate.And(
                            x =>
                                OracleFunctions.F_EMS_GET_CERT_PREFIX_AND_NUM(companyId, x.SECURITYISSUEID).ToLower().Contains(searchItem));

                }

            }

            if (filters.ContainsKey("issueType") && filters["issueType"].Count > 0)
            {
                var searchItems = filters["issueType"].ToList();
                var codes = new List<string>();
                foreach (var item in searchItems)
                {
                    var code = securityTrans.TranslateIssueType(item.GetValueFromDescription<IssueType>());
                    codes.Add(code);
                }
                predicate = predicate.And(x => codes.Contains(x.ISSUETYPECODE));
            }

            if (filters.ContainsKey("issueDate") && filters["issueDate"].Count == 2)
            {
                var startDate = filters["issueDate"][0].ToDateTime();
                var endDate = filters["issueDate"][1].ToDateTime();
                predicate = predicate.And(x => x.ISSUEDATE >= startDate && x.ISSUEDATE <= endDate);
            }

            if (filters.ContainsKey("sharePrice") && filters["sharePrice"].Count > 0)
            {
                var searchItem = filters["sharePrice"].FirstOrDefault();

                // Filter by sharePrice
                var number = searchItem.WithoutLetters();
                if (!string.IsNullOrWhiteSpace(number))
                {
                    var searchNumber = number.ToDecimal();
                    predicate = predicate.And(x => x.SHAREPRICE == searchNumber);
                }

                // Filter by currency code
                var letters = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrEmpty(letters))
                {
                    predicate = predicate.And(x => x.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(letters));
                }

            }

            if (filters.ContainsKey("sharesIssued") && filters["sharesIssued"].Count > 0)
            {
                var searchItem = filters["sharesIssued"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.NUMBEROFSHARES == searchItem);
            }

            if (filters.ContainsKey("security.displaySecurityName") && filters["security.displaySecurityName"].Count > 0)
            {
                var searchItem = filters["security.displaySecurityName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.BS__EMS_SECURITIES.SECURITYNAME.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("security.generatedStockCertLink") && filters["security.generatedStockCertLink"].Count > 0)
            {
                var searchItem = filters["security.generatedStockCertLink"].FirstOrDefault()?.ToUpper();
                predicate = predicate.And(x => x.BS__EMS_SECURITIES.ISDISPGENCERT.ToUpper().Equals(searchItem));
            }

            if (filters.ContainsKey("issueStatus") && filters["issueStatus"].Count > 0)
            {
                var searchItems = filters["issueStatus"].ToList();
                var codes = new List<string>();
                foreach (var item in searchItems)
                {
                    var code = securityTrans.TranslateIssueStatus(item.GetValueFromDescription<IssueStatus>());
                    codes.Add(code);
                }
                predicate = predicate.And(x => codes.Contains(x.STATUS));

            }

            return predicate;
        }

        #region Warrants

        [Trace]
        public List<Warrant> GetWarrants(int companyId)
        {
            return QueryWarrants(companyId, null);
        }

        [Trace]
        public Warrant GetWarrant(int companyId, int warrantId)
        {
            return QueryWarrants(companyId, warrantId).FirstOrDefault();
        }

        [Trace]
        public ISaveResult DeleteWarrant(int companyId, int warrantId)
        {
            var result = new SaveResult();
            var entity =
                context.BS__EMS_WARRANTS.FirstOrDefault(x => x.COMPANYID == companyId && x.WARRANTID == warrantId);
            if (entity == null)
            {
                result.Errors.Add("Unable to find the warrant to delete");
            }
            else
            {
                try
                {
                    context.BS__EMS_WARRANTS.Remove(entity);
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error trying to delete the warrant");
                    result.Errors.Add("There was an error trying to delete the warrant.");
                }
            }
            return result;
        }

        [Trace]
        public ISaveResult SaveWarrant(int companyId, Warrant warrant, bool createNew, int roleId, int userId)
        {
            var result = new SaveResult();
            BS__EMS_WARRANT entity;
            if (createNew)
            {
                entity = new BS__EMS_WARRANT();
                var key =
                    context.Database.SqlQuery<Int64>("SELECT SEQ_BS__EMS_WARRANT.NextVal FROM DUAL").FirstOrDefault();
                entity.WARRANTID = key.ToInt();
                context.BS__EMS_WARRANTS.Add(entity);
                result.CreatedIds.Add(key.ToInt());
                entity.COMPANYID = companyId;
            }
            else
            {
                entity = context.BS__EMS_WARRANTS.FirstOrDefault(x => x.COMPANYID == companyId && x.WARRANTID == warrant.Id);
            }
            var transactionTranslator = new TransactionEnumTranslator();
            if (entity == null)
            {
                result.Errors.Add("Could not find the warrant to update");
                return result;
            }
            entity.SECURITYID = warrant.UnderlyingSecurityId.ToDecimal();
            entity.WARRANTNUMBER = warrant.WarrantNumber;
            entity.EQUITYHOLDERID = warrant.EquityHolder.Id;
            entity.NUMBEROFSHARES = warrant.NumberOfShares;
            entity.SHAREPRICE = warrant.SharePrice;
            entity.ISSUEDATE = warrant.IssueDate?.Date;
            entity.EXPIRATIONDATE = warrant.ExpirationDate?.Date;
            if (warrant.WarrantStatus == WarrantStatus.Cancelled)
            {
                entity.CANCELLATIONDATE = warrant.CancellationDate;
            }
            else
            {
                entity.CANCELLATIONDATE = null;
            }
            entity.COMMENTS = warrant.Comment;
            entity.EXERCISEDATE = warrant.ExerciseDate?.Date;
            if (!string.IsNullOrEmpty(entity.EXERCISEDATE.ToString()))
            {
                warrant.WarrantStatus = WarrantStatus.Exercised;
                entity.STATUS = transactionTranslator.TranslateWarrantStatus(warrant.WarrantStatus);
            }
            if (warrant.WarrantStatus != WarrantStatus.Inactive && warrant.WarrantStatus != WarrantStatus.Exercised)
            {
                entity.STATUS = transactionTranslator.TranslateWarrantStatus(warrant.WarrantStatus);
            }
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;
            entity.LASTMODROLEID = roleId;
            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error saving changes");
                result.Errors.Add("There was an error trying to save changes.");
            }
            return result;
        }

        [Trace]
        public ISaveResult ExerciseWarrant(int companyId, Warrant warrant, int roleId, int userId)
        {
            var result = new SaveResult();
            var translator = new SecurityEnumTranslator();
            if (!warrant.ExerciseDate.HasValue)
            {
                result.Errors.Add("Exercise Date is required to exercise a warrant.");
                return result;
            }
            else if (warrant.WarrantStatus != WarrantStatus.Active)
            {
                result.Errors.Add("Cannot exercise an inactive warrant.");
                return result;
            }
            var securityIssue = new BS__EMS_SECURITY_ISSUE();
            securityIssue.SECURITYISSUEID = context.Database.SqlQuery<Int64>("SELECT SEQ_BS__EMS_SECURITY_ISSUE.NextVal FROM DUAL").FirstOrDefault();
            securityIssue.COMPANYID = companyId;
            securityIssue.EQUITYHOLDERID = warrant.EquityHolder.Id;
            securityIssue.STATUS = translator.TranslateIssueStatus(IssueStatus.Active);
            securityIssue.NUMBEROFSHARES = GetFactoredWarrants(warrant.IssueDate.Value, warrant.Id);
            securityIssue.SHAREPRICE = warrant.SharePrice;
            securityIssue.ISSUETYPECODE = translator.TranslateIssueType(IssueType.WarrantExercise);
            securityIssue.SECURITYID = warrant.UnderlyingSecurityId;
            securityIssue.CERTIFICATENUMBER =
                context.BS__EMS_SECURITIES.Where(x => x.SECURITYID == warrant.UnderlyingSecurityId)
                    .Select(x => x.NEXTCERTIFICATENUMBER)
                    .FirstOrDefault();
            securityIssue.ISSUEDATE = warrant.ExerciseDate;
            securityIssue.LASTMODDATETIME = DateTime.Now;
            securityIssue.LASTMODUSERID = userId;
            securityIssue.LASTMODROLEID = roleId;
            securityIssue.WARRANTID = warrant.Id;
            try
            {
                context.BS__EMS_SECURITY_ISSUES.Add(securityIssue);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Error exercising warrant.");
                Log.Error(ex, "Error exercising warrant");
                return result;
            }
            return SaveWarrant(companyId, warrant, false, roleId, userId);
        }

        [Trace]
        private decimal GetFactoredWarrants(DateTime issueDate, int warrantId)
        {
            var p1 = new OracleParameter("InWarrantId", warrantId);
            var p2 = new OracleParameter("InAsofDate", issueDate);
            var parameters = new Object[] { p1, p2 };

            return context.Database.SqlQuery<decimal>(
                            "select F_EMS_GET_FACTORED_WARRANTS(:InWarrantId, :InAsofDate) from dual", parameters)
                            .FirstOrDefault();
        }

        [Trace]
        private List<Warrant> QueryWarrants(int companyId, int? warrantId)
        {
            var warrants = new List<Warrant>();
            var translator = new TransactionEnumTranslator();
            var predicate = PredicateBuilder.True<BS__EMS_WARRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.STATUS != null);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            if (warrantId.HasValue)
            {
                predicate = predicate.And(x => x.WARRANTID == warrantId.Value);
            }
            var entities = context.BS__EMS_WARRANTS.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.WARRANTID,
                SecurityId = x.SECURITYID,
                SecurityName = x.BS__EMS_SECURITIES.SECURITYNAME,
                SecuritySeries = x.BS__EMS_SECURITIES.SERIES,
                NumberOfShares = x.NUMBEROFSHARES,
                IssueDate = x.ISSUEDATE,
                SharePrice = x.SHAREPRICE,
                ExpirationDate = x.EXPIRATIONDATE,
                CancellationDate = x.CANCELLATIONDATE,
                ExerciseDate = x.EXERCISEDATE,
                Status = x.STATUS,
                EquityholderId = x.EQUITYHOLDERID,
                OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                WarrantNumber = x.WARRANTNUMBER,
                CertificatePrefix = x.BS__EMS_SECURITIES.CERTIFICATEPREFIX,
                Comments = x.COMMENTS
            }).ToList();
            foreach (var entity in entities)
            {
                var warrant = new Warrant();
                warrant.Id = entity.Id.ToInt();
                warrant.UnderlyingSecurityId = entity.SecurityId.ToInt();
                warrant.UnderlyingSecurityName = entity.SecurityName;
                warrant.NumberOfShares = entity.NumberOfShares;
                warrant.SharePrice = entity.SharePrice;
                warrant.ExpirationDate = entity.ExpirationDate?.Date;
                warrant.ExerciseDate = entity.ExerciseDate;
                warrant.WarrantNumber = entity.WarrantNumber;
                warrant.IssueDate = entity.IssueDate?.Date;
                warrant.OwnerName = entity.OwnerName;
                warrant.CancellationDate = entity.CancellationDate;
                if (string.IsNullOrEmpty(warrant.OwnerName))
                {
                    warrant.OwnerName = entity.FirstName + " " + entity.MiddleName + " " + entity.LastName;
                }
                if (warrantId.HasValue && entity.ExerciseDate.HasValue)
                {
                    var certificateNumber =
                        context.BS__EMS_SECURITY_ISSUES.Where(x => x.WARRANTID == warrantId && x.COMPANYID == companyId)
                            .Select(x => x.CERTIFICATENUMBER).FirstOrDefault();

                    warrant.CertificateNumber = entity.CertificatePrefix + certificateNumber;
                }
                if (!string.IsNullOrEmpty(entity.SecuritySeries))
                {
                    warrant.UnderlyingSecurityName += " - " + entity.SecuritySeries;
                }
                if (entity.ExerciseDate.HasValue)
                {
                    warrant.WarrantStatus = WarrantStatus.Exercised;
                }
                else if (entity.ExpirationDate.HasValue && entity.ExpirationDate < DateTime.Now && entity.Status != "C")
                {
                    warrant.WarrantStatus = WarrantStatus.Inactive;
                }
                else
                {
                    warrant.WarrantStatus = translator.TranslateWarrantStatus(entity.Status);
                }
                if (warrantId.HasValue)
                {
                    warrant.EquityHolder = _equityHolderRepo.FindById(entity.EquityholderId.ToInt(), companyId, DateTime.Now);
                }
                warrant.Comment = entity.Comments;
                warrants.Add(warrant);
            }
            return warrants;
        }
        #endregion

        #region Seed Capital

        [Trace]
        [Obsolete("Use an approrpiate method on " + nameof(SeedCapitalTransactionRepository) + " instead")]
        public SeedCapitalSecurityTransaction GetSeedCapitalSecurityTransaction(int companyId, int seedCapitalSecurityTransactionId)
        {
            var predicate = PredicateBuilder.True<EMS_SEEDCAPITAL_SECURITY_ISSUE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.ID == seedCapitalSecurityTransactionId);
            var issuance = QuerySeedCapitalSecurityIssuances(companyId, 1, 1, predicate);
            return issuance.FirstOrDefault();
        }

        [Trace]
        [Obsolete("Use an approrpiate method on " + nameof(SeedCapitalTransactionRepository) + " instead")]
        public List<SeedCapitalSecurityTransaction> GetSeedCapitalSecurityTransactions(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "ISSUEDATE", bool sortDescending = false)
        {
            var sort = "ISSUEDATE";
            var predicate = PredicateBuilder.True<EMS_SEEDCAPITAL_SECURITY_ISSUE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            var issuances = QuerySeedCapitalSecurityIssuances(companyId, pageSize, page, predicate, sort, sortDescending);
            return issuances;
        }

        [Trace]
        [Obsolete("Use an approrpiate method on " + nameof(SeedCapitalTransactionRepository) + " instead")]
        public List<SeedCapitalSecurityTransactionWithOptions> GetSeedCapitalSecurityTransactionsWithOptions(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "ISSUEDATE", bool sortDescending = false)
        {
            var sort = "ISSUEDATE";
            var predicate = PredicateBuilder.True<EMS_SEEDCAPITAL_SECURITY_ISSUE>();
            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }
            predicate = predicate.And(x => x.COMPANYID == companyId);
            return QuerySeedCapitalSecurityIssuancesWithOptions(companyId, pageSize, page, predicate, sort, sortDescending);
        }

        [Trace]
        [Obsolete("Use an approrpiate method on " + nameof(SeedCapitalTransactionRepository) + " instead")]
        public List<SeedCapitalSecurityTransactionWithOptions> GetSeedCapitalSecurityTransactionsWithOptionsByGrantPackageCode(int companyId,
            int pageSize,
            int page,
            int grantPackageCode,
            Dictionary<string, List<string>> filters = null,
            string sortColumn = "ISSUEDATE",
            bool sortDescending = false)
        {
            var sort = "ISSUEDATE";
            var predicate = PredicateBuilder.True<EMS_SEEDCAPITAL_SECURITY_ISSUE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.GRANTPKGCODE == grantPackageCode);
            return QuerySeedCapitalSecurityIssuancesWithOptions(companyId, pageSize, page, predicate, sort, sortDescending);
        }

        [Trace]
        [Obsolete("Use an approrpiate method on " + nameof(SeedCapitalTransactionRepository) + " instead")]
        public ISaveResult CreateSeedCapitalSecurityIssuance(int companyId, int userId, int roleId, SeedCapitalSecurityTransaction seedCapitalSecurityTransaction)
        {
            return PersistSeedCapitalSecurityIssuance(companyId, userId, roleId, seedCapitalSecurityTransaction);
        }

        [Trace]
        [Obsolete("Use an approrpiate method on " + nameof(SeedCapitalTransactionRepository) + " instead")]
        public ISaveResult UpdateSeedCapitalSecurityIssuance(int companyId, int userId, int roleId, SeedCapitalSecurityTransaction seedCapitalSecurityTransaction)
        {
            return PersistSeedCapitalSecurityIssuance(companyId, userId, roleId, seedCapitalSecurityTransaction);
        }

        [Trace]
        [Obsolete("Use an approrpiate method on " + nameof(SeedCapitalTransactionRepository) + " instead")]
        public int GetSeedCapitalSecurityTransactionsCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<EMS_SEEDCAPITAL_SECURITY_ISSUE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            var count = context.EMS_SEEDCAPITAL_SEC_ISSUE.AsExpandable().Where(predicate).Count();
            return count;
        }

        [Trace]
        [Obsolete("Use an approrpiate method on " + nameof(SeedCapitalTransactionRepository) + " instead")]
        public ISaveResult ActivatePendingSeedCapitalIssuance(int Id, int companyId, int userId, int roleId)
        {
            var result = new SaveResult();
            var trans = new SecurityEnumTranslator();

            var issue = context.EMS_SEEDCAPITAL_SEC_ISSUE.AsExpandable()
                .First(x => x.COMPANYID == companyId && x.ID == Id);
            try
            {
                issue.ACTIVATEDDATE = DateTime.Now;
                issue.STATUS = trans.TranslateSeedCapitalSecurityIssueStatus(SeedCapitalSecurityIssueStatus.Active);


                decimal employeeRepId;
                decimal companyRepId;
                SetRepresentativeIds(issue.COMPANYID.ToInt(), roleId, userId, issue.EQUITYHOLDERID.ToInt(), out employeeRepId, out companyRepId);
                issue.LASTMODDATETIME = DateTime.Now;
                issue.LASTMODROLEID = roleId;
                issue.LASTMODUSERID = userId;
                issue.LASTMODCOMPANYFIRMID = companyRepId;
                issue.LASTMODEMPSALESREPID = employeeRepId;

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to activate seed capital issuance: {SeedCapitalIssuanceId}", Id);
                result.AddError("Unable to activate seed capital issuance");
            }

            return result;
        }

        [Trace]
        private ISaveResult PersistSeedCapitalSecurityIssuance(int companyId, int userId, int roleId, SeedCapitalSecurityTransaction seedCapitalSecurityTransaction)
        {
            var result = new SaveResult();
            var trans = new SecurityEnumTranslator();
            bool createNew = false;

            EMS_SEEDCAPITAL_SECURITY_ISSUE issue;
            if (seedCapitalSecurityTransaction.Id == 0)
            {
                createNew = true;
                issue = new EMS_SEEDCAPITAL_SECURITY_ISSUE();
                issue.ID =
                    context.Database.SqlQuery<decimal>("select seq_ems_seedcapital_sec_issue.nextval from dual").First();
                issue.COMPANYID = seedCapitalSecurityTransaction.CompanyId;
                issue.SEEDCAPITALID = seedCapitalSecurityTransaction.SeedCapitalId;
                issue.DEBTIDNUMBER = GenerateUniqueSeedCapitalIdNumber(companyId,
                    seedCapitalSecurityTransaction.SeedCapitalId).ToString();

                context.EMS_SEEDCAPITAL_SEC_ISSUE.Add(issue);
            }
            else
            {
                issue = context.EMS_SEEDCAPITAL_SEC_ISSUE.AsExpandable()
                    .Include(x => x.EMS_EQUITYHOLDER)
                    .Include(x => x.EmsSeedCapital)
                    .First(x => x.COMPANYID == companyId && x.ID == seedCapitalSecurityTransaction.Id);

                if (IsSeedCapitalIdNumberValidAndUnique(issue, seedCapitalSecurityTransaction.DebtIdNumber))
                {
                    issue.DEBTIDNUMBER = seedCapitalSecurityTransaction.DebtIdNumber;
                }
                else
                {
                    result.Errors.Add(
                        string.IsNullOrWhiteSpace(seedCapitalSecurityTransaction.DebtIdNumber)
                            ? "A Seed Capital ID number is required"
                            : "The Seed Capital ID number must be unique. The number " +
                              $"'{seedCapitalSecurityTransaction.DebtIdNumber}' " +
                              "is in use by another issuance.");
                    return result;
                }
            }

            issue.CERTIFICATENUMBER = seedCapitalSecurityTransaction.CertificateNumber;
            issue.ISSUEDATE = seedCapitalSecurityTransaction.IssueDate;
            issue.BOARDAPPROVALDATE = seedCapitalSecurityTransaction.BoardApprovalDate;
            issue.ACTIVATEDDATE = seedCapitalSecurityTransaction.ActivatedDate;
            issue.DEBTISSUED = seedCapitalSecurityTransaction.DebtIssued;
            issue.CONVERSIONPRICE = seedCapitalSecurityTransaction.ConversionPrice;
            issue.DISCOUNTPERCENTAGE = seedCapitalSecurityTransaction.DiscountPercentage;
            issue.ADDITIONALCONVERSIONCOST = seedCapitalSecurityTransaction.AdditionalConversionCost;
            issue.INTERESTSTARTDATE = seedCapitalSecurityTransaction.InterestStartDate;
            issue.INTERESTPAYMENTMETHOD = seedCapitalSecurityTransaction.InterestPaymentMethod;
            issue.INTERESTRATE = seedCapitalSecurityTransaction.InterestRate;
            issue.STATUS = trans.TranslateSeedCapitalSecurityIssueStatus(seedCapitalSecurityTransaction.Status)
                .ToString();
            issue.ISSUETYPECODE =
                trans.TranslateIssueType(seedCapitalSecurityTransaction.IssueTypeCode).ToString();
            issue.EQUITYHOLDERID = seedCapitalSecurityTransaction.EquityHolderId;

            var equityHolder = context.EMS_EQUITYHOLDERS
                .FirstOrDefault(eh => eh.EQUITYHOLDERID == seedCapitalSecurityTransaction.EquityHolderId);

            string equityHolderRegisteredName = null;
            if (string.IsNullOrWhiteSpace(seedCapitalSecurityTransaction.RegisteredName))
            {
                if (equityHolder == null)
                {
                    equityHolderRegisteredName = seedCapitalSecurityTransaction.RegisteredName ?? string.Empty;
                }
                else
                {
                    equityHolderRegisteredName = string.IsNullOrWhiteSpace(equityHolder.OWNERNAME)
                        ? $"{equityHolder.LASTNAME}, {equityHolder.FIRSTNAME} {equityHolder.MIDDLENAME ?? string.Empty}"
                            .Trim()
                        : equityHolder.OWNERNAME;
                }
            }

            issue.REGISTEREDNAME = equityHolderRegisteredName ?? seedCapitalSecurityTransaction.RegisteredName;
            issue.CONVERSIONDATE = seedCapitalSecurityTransaction.ConversionDate;
            issue.CONVERSIONSECURITYID = seedCapitalSecurityTransaction.ConversionSecurityId;
            issue.CONVERSIONREFERENCEID = seedCapitalSecurityTransaction.ConversionReferenceId;
            issue.GRANTACTIONACCEPTBYDATE = seedCapitalSecurityTransaction.GrantActionAcceptByDate;
            issue.GRANTPKGCODE = seedCapitalSecurityTransaction.GrantPkgCode;
            issue.GRANTACTIONSETUPCODE = seedCapitalSecurityTransaction.GrantActionSetupCode;
            issue.SPECIALINSTRUCTIONSCODE = seedCapitalSecurityTransaction.SpecialInstructionsCode;
            // check if grant action status code has changed here
            if (seedCapitalSecurityTransaction.GrantActionStatusCode != issue.GRANTACTIONSTATUSCODE)
            {
                issue.GRANTACTIONSTATUSCODE = seedCapitalSecurityTransaction.GrantActionStatusCode;
                if (!createNew)
                {
                    issue.GRANTACTIONCHANGEUSERID = userId;
                    issue.GRANTACTIONCHANGEDATETIME = DateTime.Now;
                }
            }
            issue.DELETEDDATE = seedCapitalSecurityTransaction.DeletedDate;
            issue.REPAYMENTDATE = seedCapitalSecurityTransaction.RepaymentDate;
            issue.DEBTMATURITYDATE = seedCapitalSecurityTransaction.DebtMaturityDate;
            issue.VALUATIONCAP = seedCapitalSecurityTransaction.ValuationCap;
            issue.WARRANTCOVERAGE = seedCapitalSecurityTransaction.WarrantCoverage;
            issue.WARRANTCOVERAGEPERCENTAGE = seedCapitalSecurityTransaction.WarrantCoveragePercentage;
            issue.ERRORINFO = seedCapitalSecurityTransaction.ErrorInfo;
            decimal employeeRepId;
            decimal companyRepId;
            SetRepresentativeIds(issue.COMPANYID.ToInt(), roleId, userId, issue.EQUITYHOLDERID.ToInt(), out employeeRepId, out companyRepId);
            issue.LASTMODDATETIME = DateTime.Now;
            issue.LASTMODROLEID = roleId;
            issue.LASTMODUSERID = userId;
            issue.LASTMODCOMPANYFIRMID = companyRepId;
            issue.LASTMODEMPSALESREPID = employeeRepId;

            try
            {
                result.RecordsChanged = context.SaveChanges();
                result.CreatedIds.Add(issue.ID.ToInt());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error persisting the seed capital security issue");
                result.AddError("Error saving to the database");
            }

            return result;
        }

        [Trace]
        private int GenerateUniqueSeedCapitalIdNumber(int companyId, decimal seedCapitalId)
        {
            var seedCapitalSecurity = context.SeedCapital.AsNoTracking()
                .Include(s => s.SeedCapitalIssuances)
                .Where(s => s.Id == seedCapitalId && s.CompanyId == companyId)
                .First();

            // default starting ID defined in seed capital security
            var startingIdNumber = seedCapitalSecurity.SeedCapitalStartingNumber;

            // Get all current Seed Capital ID numbers in use that can be converted to an integer
            // ignoring any custom seed capital ID number strings entered by users
            var existingSeedCapitalIdNumbers = seedCapitalSecurity.SeedCapitalIssuances
                .Where(i =>
                {
                    int numericIdNumber;
                    return int.TryParse(i.DEBTIDNUMBER, out numericIdNumber);
                })
                .Select(i => int.Parse(i.DEBTIDNUMBER))
                .Where(n => n >= startingIdNumber);

            // take the next largest seed capital ID number if any exist; otherwise use the default
            return existingSeedCapitalIdNumbers.Any()
                ? existingSeedCapitalIdNumbers.Max() + 1
                : startingIdNumber;
        }

        [Trace]
        private bool IsSeedCapitalIdNumberValidAndUnique(EMS_SEEDCAPITAL_SECURITY_ISSUE issuance,
            string newSeedCapitalIdNumber)
        {
            if (issuance == null || string.IsNullOrWhiteSpace(newSeedCapitalIdNumber))
            {
                return false;
            }

            // if there's no change between the value that was sent in the
            // DTO and what the entity's property is currently set to simply return
            if (issuance.DEBTIDNUMBER.Equals(newSeedCapitalIdNumber, StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }

            // Check all other company issuances associated with the same
            // security to be sure the specified newSeedCapitalIdNumber is unique
            return !issuance.EmsSeedCapital.SeedCapitalIssuances
                .Where(i => i.DEBTIDNUMBER.Equals(newSeedCapitalIdNumber, StringComparison.InvariantCultureIgnoreCase))
                .Any();
        }

        [Trace]
        private List<SeedCapitalSecurityTransaction> QuerySeedCapitalSecurityIssuances(int companyId, int pageSize, int page,
            Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, bool>> predicate, string sortColumn = "ISSUEDATE", bool sortDescending = false)
        {
            var comparisonDate = DateTime.Now.Date;  //needed to calculate 

            var entities = context.EMS_SEEDCAPITAL_SEC_ISSUE.AsExpandable().Where(predicate)
                .Include(x => x.EMS_EQUITYHOLDER)
                .Select(x => new
                {
                    x.ID,
                    x.COMPANYID,
                    x.CERTIFICATENUMBER,
                    x.ISSUEDATE,
                    x.BOARDAPPROVALDATE,
                    x.ACTIVATEDDATE,
                    x.DEBTISSUED,
                    x.CONVERSIONPRICE,
                    x.DISCOUNTPERCENTAGE,
                    x.ADDITIONALCONVERSIONCOST,
                    x.INTERESTSTARTDATE,
                    x.INTERESTPAYMENTMETHOD,
                    x.INTERESTRATE,
                    x.STATUS,
                    x.ISSUETYPECODE,
                    x.EQUITYHOLDERID,
                    x.SEEDCAPITALID,
                    x.CONVERSIONDATE,
                    x.CONVERSIONREFERENCEID,
                    x.CONVERSIONSECURITYID,
                    x.GRANTACTIONACCEPTBYDATE,
                    x.GRANTPKGCODE,
                    x.GRANTACTIONSETUPCODE,
                    x.SPECIALINSTRUCTIONSCODE,
                    x.GRANTACTIONCHANGEUSERID,
                    GRANTACTIONCHANGEDBYLOGINID = context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID).Max(z => z.LOGINID),
                    GRANTACTIONSTATUSCHANGEDBYFIRST =
                        context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID)
                            .Max(y => y.BS__EMS_CONTACT_INFO.FIRSTNAME),
                    GRANTACTIONSTATUSCHANGEDBYLAST = context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID)
                        .Max(y => y.BS__EMS_CONTACT_INFO.LASTNAME),
                    GRANTACTIONSTATUSCHANGEDBYNAME = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID, "A", null, null),
                    x.GRANTACTIONCHANGEDATETIME,
                    x.GRANTACTIONSTATUSCODE,
                    x.DELETEDDATE,
                    x.REPAYMENTDATE,
                    x.DEBTMATURITYDATE,
                    x.VALUATIONCAP,
                    x.WARRANTCOVERAGE,
                    x.WARRANTCOVERAGEPERCENTAGE,
                    x.ERRORINFO,
                    x.LASTMODDATETIME,
                    x.LASTMODROLEID,
                    x.LASTMODUSERID,
                    x.LASTMODCOMPANYFIRMID,
                    x.LASTMODEMPSALESREPID,
                    x.DEBTIDNUMBER,
                    x.EMS_EQUITYHOLDER,
                    EQH_STATUSCODE = OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "STATUSCODE"),
                    EQH_TERMINATIONDATE = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate),
                }).Sort(sortColumn, sortDescending);



            var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            var translator = new SecurityEnumTranslator();
            var eqhTranslator = new EquityHolderEnumTranslator();
            var issuances = new List<SeedCapitalSecurityTransaction>();
            foreach (var entity in materializedEntities)
            {
                var issue = new SeedCapitalSecurityTransaction();
                issue.Id = entity.ID.ToInt();
                issue.CompanyId = companyId;
                issue.CertificateNumber = entity.CERTIFICATENUMBER;
                issue.DebtIdNumber = entity.DEBTIDNUMBER;
                issue.IssueDate = entity.ISSUEDATE;
                issue.BoardApprovalDate = entity.BOARDAPPROVALDATE;
                issue.ActivatedDate = entity.ACTIVATEDDATE;
                issue.DebtIssued = entity.DEBTISSUED;
                issue.ConversionPrice = entity.CONVERSIONPRICE;
                issue.SeedCapitalId = entity.SEEDCAPITALID;
                // get seedCap data
                var seedCap = _seedCapRepo.GetSeedCapital(issue.SeedCapitalId.ToInt(), issue.CompanyId);
                issue.DiscountPercentage = entity.DISCOUNTPERCENTAGE ?? seedCap.DiscountPercentage ?? 0;
                issue.AdditionalConversionCost = entity.ADDITIONALCONVERSIONCOST;
                issue.InterestStartDate = entity.INTERESTSTARTDATE;
                issue.InterestPaymentMethod = entity.INTERESTPAYMENTMETHOD;
                issue.InterestRate = entity.INTERESTRATE;
                issue.Status = translator.TranslateSeedCapitalSecurityIssueStatus(entity.STATUS);
                issue.IssueTypeCode = translator.TranslateIssueType(entity.ISSUETYPECODE);
                issue.EquityHolderId = entity.EQUITYHOLDERID.ToInt();
                issue.EquityHolder = _equityHolderRepo.FindById(entity.EQUITYHOLDERID.ToInt(), companyId,
                    DateTime.Now.Date);
                issue.EqhAddress =
                    _equityHolderRepo.GetResidenceAddressHistory(entity.EQUITYHOLDERID.ToInt(), companyId)
                        .OrderByDescending(item => item.AsOfDate).FirstOrDefault();
                issue.EquityHolder.EquityHolderCompanyInfo.Status = eqhTranslator.TranslateEquityHolderStatus(entity.EQH_STATUSCODE);
                issue.EquityHolder.EquityHolderCompanyInfo.TerminationDate = entity.EQH_TERMINATIONDATE;
                issue.RegisteredName = string.IsNullOrWhiteSpace(entity.EMS_EQUITYHOLDER.OWNERNAME)
                    ? $"{entity.EMS_EQUITYHOLDER.LASTNAME}, {entity.EMS_EQUITYHOLDER.FIRSTNAME} {entity.EMS_EQUITYHOLDER.MIDDLENAME ?? string.Empty}"
                        .Trim()
                    : entity.EMS_EQUITYHOLDER.OWNERNAME;
                issue.ConversionDate = entity.CONVERSIONDATE;
                issue.ConversionReferenceId = entity.CONVERSIONREFERENCEID;
                if (entity.CONVERSIONREFERENCEID != null)
                {
                    issue.SecurityTransaction = GetSecurityTransaction(companyId, entity.CONVERSIONREFERENCEID.ToInt());
                }
                issue.ConversionSecurityId = entity.CONVERSIONSECURITYID;
                issue.GrantActionAcceptByDate = entity.GRANTACTIONACCEPTBYDATE;
                issue.GrantPkgCode = entity.GRANTPKGCODE;
                issue.GrantActionSetupCode = entity.GRANTACTIONSETUPCODE;
                issue.SpecialInstructionsCode = entity.SPECIALINSTRUCTIONSCODE;
                if (entity.GRANTACTIONCHANGEDBYLOGINID != null)
                {
                    var user = "";
                    if (entity.GRANTACTIONSTATUSCHANGEDBYLAST != null || entity.GRANTACTIONSTATUSCHANGEDBYFIRST != null)
                    {
                        if (entity.GRANTACTIONSTATUSCHANGEDBYLAST != null &&
                            entity.GRANTACTIONSTATUSCHANGEDBYFIRST != null)
                        {
                            user = entity.GRANTACTIONSTATUSCHANGEDBYLAST + ", " + entity.GRANTACTIONSTATUSCHANGEDBYFIRST;
                        }
                        else if (entity.GRANTACTIONSTATUSCHANGEDBYLAST != null)
                        {
                            user = entity.GRANTACTIONSTATUSCHANGEDBYLAST;
                        }
                        else
                        {
                            user = entity.GRANTACTIONSTATUSCHANGEDBYFIRST;
                        }
                    }
                    issue.GrantStatusChangeName = string.IsNullOrEmpty(user) ? entity.GRANTACTIONSTATUSCHANGEDBYNAME : user;
                    issue.GrantActionChangedByLoginId = entity.GRANTACTIONCHANGEDBYLOGINID;
                    issue.GrantActionChangeDateTime = entity.GRANTACTIONCHANGEDATETIME;
                }
                issue.GrantActionStatusCode = entity.GRANTACTIONSTATUSCODE;
                issue.DeletedDate = entity.DELETEDDATE;
                issue.RepaymentDate = entity.DELETEDDATE;
                issue.DebtMaturityDate = entity.DEBTMATURITYDATE;
                issue.ValuationCap = entity.VALUATIONCAP;
                issue.WarrantCoverage = entity.WARRANTCOVERAGE;
                issue.WarrantCoveragePercentage = entity.WARRANTCOVERAGEPERCENTAGE;
                issue.ErrorInfo = entity.ERRORINFO;

                SeedCapitalConversion seedCapConversion = _seedCapRepo.GetSeedCapitalConversion(issue.Id, companyId);
                issue.CalculateInterestAccruedAndConversionAmount(seedCap, seedCapConversion);

                // new issuance created without conversionPrice, need to use from seedCap if still 0
                decimal convPrice = issue.ConversionPrice ?? 0;
                decimal seedCapPrice = seedCap.ConversionPrice;
                // if transaction discount is null or 0, check seedCap for value. might still be null or 0
                decimal discount = Convert.ToDecimal(issue.DiscountPercentage);
                if (convPrice == 0 && seedCapPrice > 0)
                {
                    issue.CalculateIssuanceConversionShares(seedCapPrice, discount);
                }
                else if (convPrice > 0)
                {
                    issue.CalculateIssuanceConversionShares(convPrice, discount);
                }

                issuances.Add(issue);
            }
            return issuances;
        }

        /// <summary>
        /// populate data needed for Seed Capital List Page
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="predicate"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        [Trace]
        private List<SeedCapitalSecurityTransactionWithOptions> QuerySeedCapitalSecurityIssuancesWithOptions(int companyId,
            int pageSize, int page, Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, bool>> predicate,
            string sortColumn = "ISSUEDATE", bool sortDescending = false)
        {
            var entities = context.EMS_SEEDCAPITAL_SEC_ISSUE
                .Include(x => x.EMS_EQUITYHOLDER)
                .Include(x => x.EmsSeedCapital)
                .Include(x => x.BS__EMS_SECURITIES)
                .Include(x => x.EMS_SEEDCAPITAL_CONVERSIONS)
                .Include(x => x.BS__EMS_SECURITY_ISSUE
                    .CERTIFICATELOCATION)
                .AsExpandable()
                .Where(predicate)
                .Sort(sortColumn, sortDescending)
                .Skip(pageSize * (page - 1))
                .Take(pageSize)
                .ToList();

            //// Create a lookup of certificate locations
            //ILookup<decimal, Lookups.BS__LOOKUP_VALUE> certificateLocations = context.BS__LOOKUP_VALUES
            //    .Where(lv => lv.COMPANYID == companyId)
            //    .Where(lv => lv.BS__LOOKUP_CATEGORY.LOOKUPCATEGORY == "Certificate Location")
            //    .ToLookup(lv => lv.LOOKUPID);

            var issuances = new List<SeedCapitalSecurityTransactionWithOptions>();
            var translator = new SecurityEnumTranslator();

            foreach (var entity in entities)
            {
                var issuance = new SeedCapitalSecurityTransactionWithOptions
                {
                    ActivatedDate = entity.ACTIVATEDDATE,
                    AdditionalConversionCost = entity.ADDITIONALCONVERSIONCOST,
                    BoardApprovalDate = entity.BOARDAPPROVALDATE,
                    CertificateNumber = entity.CERTIFICATENUMBER,
                    CompanyId = companyId,
                    Conversion = _seedCapRepo.GetSeedCapitalConversion(entity.ID.ToInt(), companyId),
                    ConversionDate = entity.CONVERSIONDATE,
                    ConversionPrice = entity.CONVERSIONPRICE,
                    ConversionReferenceId = entity.CONVERSIONREFERENCEID,
                    ConversionSecurityId = entity.CONVERSIONSECURITYID,
                    ConversionSecurityName = entity.BS__EMS_SECURITIES.SECURITYNAME,
                    DebtIdNumber = entity.DEBTIDNUMBER,
                    DebtIssued = entity.DEBTISSUED,
                    DebtMaturityDate = entity.DEBTMATURITYDATE,
                    DiscountPercentage = entity.DISCOUNTPERCENTAGE ?? entity.EmsSeedCapital.DiscountPercentage ?? 0,
                    EquityHolder = new EquityHolder()
                    {
                        EquityHolderCode = entity.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                        EquityHolderId = entity.EMS_EQUITYHOLDER.EQUITYHOLDERID.ToInt(),
                        FirstName = entity.EMS_EQUITYHOLDER.FIRSTNAME,
                        LastName = entity.EMS_EQUITYHOLDER.LASTNAME,
                        MiddleName = entity.EMS_EQUITYHOLDER.MIDDLENAME,
                        OwnerName = entity.EMS_EQUITYHOLDER.OWNERNAME
                    },
                    EquityHolderId = entity.EQUITYHOLDERID.ToInt(),
                    FractionalSharePayoutMethod = entity.EmsSeedCapital.FractionalSharePayoutMethod,
                    GrantActionStatusCode = entity.GRANTACTIONSTATUSCODE,
                    GrantActionStatus = TranslateGrantActionStatusCode(entity.GRANTACTIONSTATUSCODE),
                    GrantActionSetupCode = entity.GRANTACTIONSETUPCODE,
                    GrantActionSetup = TranslateGrantActionSetupCode(entity.GRANTACTIONSETUPCODE),
                    Id = entity.ID.ToInt(),
                    InterestPaymentMethod = entity.INTERESTPAYMENTMETHOD,
                    InterestRate = entity.INTERESTRATE,
                    InterestStartDate = entity.INTERESTSTARTDATE,
                    IssueDate = entity.ISSUEDATE,
                    IssueTypeCode = translator.TranslateIssueType(entity.ISSUETYPECODE),
                    SecurityHolderCategory = GetSecurityHolderCategory(entity),
                    SecurityName = entity.EmsSeedCapital.SecurityName,
                    SeedCapital = _seedCapRepo.GetSeedCapital(entity.SEEDCAPITALID.ToInt(), companyId),
                    SeedCapitalId = entity.SEEDCAPITALID,
                    Status = translator.TranslateSeedCapitalSecurityIssueStatus(entity.STATUS),
                    WarrantCoverage = entity.WARRANTCOVERAGE,
                    WarrantCoveragePercentage = entity.WARRANTCOVERAGEPERCENTAGE,
                    CertificateLocation = entity.BS__EMS_SECURITY_ISSUE?.CERTIFICATELOCATION?.VALUE
                };

                //if (entity.BS__EMS_SECURITY_ISSUE?.CERTIFICATELOCATIONLOOKUPID is int certLocationLookupId)
                //{
                //    issuance.CertificateLocation = certificateLocations[certLocationLookupId].SingleOrDefault().VALUE;
                //}

                issuance.RegisteredName = issuance.EquityHolder.DisplayName;
                issuance.Security = new Security
                {
                    SecurityName = entity.BS__EMS_SECURITIES.SECURITYNAME
                };

                issuance.CalculateInterestAccruedAndConversionAmount(issuance.SeedCapital, issuance.Conversion);

                // new issuance created without conversionPrice, need to use from seedCap if still 0
                decimal conversionPrice = issuance.ConversionPrice ?? 0;
                decimal seedCapitalConversionPrice = issuance.SeedCapital.ConversionPrice;

                // if transaction discount is null or 0, check seedCap for value. might still be null or 0
                decimal discount = Convert.ToDecimal(issuance.DiscountPercentage);
                if (conversionPrice == 0 && seedCapitalConversionPrice > 0)
                {
                    issuance.CalculateIssuanceConversionShares(seedCapitalConversionPrice, discount);
                }
                else if (conversionPrice > 0)
                {
                    issuance.CalculateIssuanceConversionShares(conversionPrice, discount);
                }

                if (entity.EmsSeedCapital.InterestRateVariesOverTime.Equals("true", StringComparison.OrdinalIgnoreCase))
                {
                    issuance.InterestRate = entity.INTERESTRATE;
                    issuance.InterestStartDate = DateTime.Now;
                }

                issuances.Add(issuance);
            }

            return issuances;
        }

        [Trace]
        private string TranslateGrantActionSetupCode(int? GRANTACTIONSETUPCODE)
        {
            switch (GRANTACTIONSETUPCODE)
            {
                case 0: return "None";
                case 1: return "Acknowledgement";
                case 2: return "Acceptance Requested";
                case 3: return "Acceptance Required";
                default: return "N/A";
            }
        }

        [Trace]
        private string TranslateGrantActionStatusCode(int? GRANTACTIONSTATUSCODE)
        {
            switch (GRANTACTIONSTATUSCODE)
            {
                case 0: return "Pending";
                case 1: return "Acknowledged";
                case 2: return "Accepted";
                case 3: return "Declined";
                case 4:
                default:
                    return "None";
            }
        }

        [Trace]
        [Obsolete("Use an approrpiate method on " + nameof(SeedCapitalTransactionRepository) + " instead")]
        public ISaveResult DeleteSeedCapitalSecurityTransaction(int companyID, int id, int userID)
        {
            var result = new SaveResult();
            var predicate = PredicateBuilder.True<EMS_SEEDCAPITAL_SECURITY_ISSUE>();
            predicate = predicate.And(x => x.COMPANYID == companyID);
            predicate = predicate.And(x => x.ID == id);

            var entity = context.EMS_SEEDCAPITAL_SEC_ISSUE.AsExpandable().Where(predicate).FirstOrDefault();

            if (entity == null)
            {
                result.Errors.Add("Seed Capital Issuance not found.");
            }
            else
            {
                try
                {
                    context.EMS_SEEDCAPITAL_SEC_ISSUE.Remove(entity);
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error persisting the seed capital security issue");
                    result.AddError("There was a problem deleting the seed capital issuance");
                }
            }

            return result;
        }

        [Trace]
        private void SetRepresentativeIds(int companyId, int roleId, int userId, int equityHolderId, out decimal employeeRepId, out decimal companyRepId)
        {
            var role = GetRole(roleId);

            switch (role)
            {
                //case 2: {
                case RoleEnum.Employee:
                    {
                        companyRepId = companyId;
                        employeeRepId = equityHolderId;
                        break;
                    }
                //case 4:
                //case 22:
                case RoleEnum.Implementation_Admin:
                case RoleEnum.Stock_Option_Admin:
                    {
                        companyRepId = 0;
                        employeeRepId = userId;
                        break;
                    }
                default:
                    {
                        companyRepId = 0;
                        employeeRepId = 0;
                        break;
                    }
            }
        }

        [Trace]
        private static RoleEnum GetRole(int roleId)
        {
            try
            {
                return (RoleEnum)roleId;
            }
            catch
            {
                return RoleEnum.Undefined;
            }
        }

        [Trace]
        private string GetSecurityHolderCategory(EMS_SEEDCAPITAL_SECURITY_ISSUE entity)
        {
            if (entity == null || entity.EMS_EQUITYHOLDER == null || entity.EMS_EQUITYHOLDER.SECURITYHOLDERCATEGORYID == null)
            {
                return string.Empty;
            }

            var categoryValue = context.BS__LOOKUP_VALUES.AsNoTracking()
                .Where(lv => lv.LOOKUPID == entity.EMS_EQUITYHOLDER.SECURITYHOLDERCATEGORYID.Value)
                .Select(lv => lv.VALUE)
                .FirstOrDefault();

            return string.IsNullOrWhiteSpace(categoryValue) ? string.Empty : categoryValue;
        }

        #endregion Seed Capital

        #region Orders
        [Trace]
        public List<Order> GetOrders(int companyId)
        {
            var predicate = PredicateBuilder.True<EMS_ORDER>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            var orders = QueryOrders(predicate);
            return orders;
        }

        [Trace]
        public List<Order> GetOrdersForStcOrSdsByExerciseDate(int companyId, int equityHolderId, DateTime exerciseDate)
        {
            var predicate = PredicateBuilder.True<EMS_ORDER>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.EQUITYHOLDERID == equityHolderId);
            predicate = predicate.And(x => context.BS__EMS_STOCK_OPTION_EXERCISES
                .Any(e => e.EXERCISEID == x.EXERCISEID
                    && e.EXERCISEDATE == exerciseDate
                    && (new[] { "PROCEEDS", "STC" }.Contains(e.GRANTPRICEPAYMENTMETHOD) || new[] { "PROCEEDS", "STC" }.Contains(e.TAXPAYMENTMETHOD))));
            predicate = predicate.And(x => new[] { "PROCEEDS", "STC" }.Contains(x.GRANTPRICEPAYMENTMETHOD) || new[] { "PROCEEDS", "STC" }.Contains(x.TAXPAYMENTMETHOD));

            var orders = QueryOrders(predicate);
            return orders;
        }

        [Trace]
        public Order GetOrder(int companyId, int orderId)
        {
            var predicate = PredicateBuilder.True<EMS_ORDER>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.ORDERID == orderId);

            var order = QueryOrders(predicate);
            return order.FirstOrDefault();
        }

        [Trace]
        private List<Order> QueryOrders(Expression<Func<EMS_ORDER, bool>> predicate)
        {
            var entities = context.EMS_ORDERS.AsExpandable().Where(predicate).Select(x => new
            {
                x.ORDERID,
                x.ORDSEQUENCENO,
                x.TRANSACTIONTYPECODE,
                ExerSeqNo =
                x.EXERCISEID.HasValue
                    ? (decimal?)
                    context.BS__EMS_STOCK_OPTION_EXERCISES.Where(y => y.EXERCISEID == x.EXERCISEID.Value)
                        .Max(y => y.EXERCISESEQUENCENO)
                    : null,
                ExerDate =
                x.EXERCISEID.HasValue
                    ? (DateTime?)
                    context.BS__EMS_STOCK_OPTION_EXERCISES.Where(y => y.EXERCISEID == x.EXERCISEID.Value)
                        .Max(y => y.EXERCISEDATE)
                    : null,
                ExerShares =
                x.EXERCISEID.HasValue
                    ? (decimal?)
                    context.BS__EMS_STOCK_OPTION_EXERCISES.Where(y => y.EXERCISEID == x.EXERCISEID.Value)
                        .Max(y => y.SHARESEXERCISED)
                    : null,
                GrantId =
                x.EXERCISEID.HasValue
                    ? (decimal?)
                    context.BS__EMS_STOCK_OPTION_EXERCISES.Where(y => y.EXERCISEID == x.EXERCISEID.Value)
                        .Max(y => y.GRANTID)
                    : null,
                AwardId =
                x.RSTAXABLEEVENTID.HasValue
                    ? (decimal?)
                    context.EMS_RS_TAXABLE_EVENTS.Where(y => y.RSTAXABLEEVENTID == x.RSTAXABLEEVENTID)
                        .Max(y => y.RSAWARDID)
                    : null,
                x.FIXORDERID,
                ClientExerId =
                x.EXERCISEID.HasValue
                    ? context.BS__EMS_STOCK_OPTION_EXERCISES.Where(y => y.EXERCISEID == x.EXERCISEID.Value)
                        .Max(y => y.CLIENTSEQUENCENO)
                    : "",
                ExerciseStatus =
                x.EXERCISEID.HasValue
                    ? context.BS__EMS_STOCK_OPTION_EXERCISES.Where(y => y.EXERCISEID == x.EXERCISEID.Value)
                        .Max(y => y.STATUS)
                    : "",
                x.SECURITYID,
                x.EQUITYHOLDERID,
                x.COMPANYID,
                x.EXERCISEID,
                x.BROKERID,
                x.BROKERNAME,
                x.BROKERORDERID,
                x.BROKERSTATUS,
                x.STATUSMESSAGE,
                x.ORDERSUBMISSIONDATE,
                x.ORDEREXPIRATIONDATE,
                x.ADVISORID,
                x.ADVISORNAME,
                x.TICKERSYMBOL,
                x.REQUESTEDLIMITPRICE,
                x.REQUESTEDSHAREQUANTITY,
                x.FILLEDPRICE,
                x.FILLEDQUANTITY,
                x.FORM10B51FILEDFLAG,
                x.FORM144FILEDFLAG,
                x.ACTION,
                x.STATUS,
                x.STATUSLASTUPDATED,
                CancelReason =
                x.CANCELLATIONREASONID.HasValue ? x.EMS_EXERCISE_ORDER_CANC_REASON.CANCELLATIONREASON : null,
                x.CANCELREJECTED,
                x.GRANTPRICEPAYMENTMETHOD,
                x.TAXPAYMENTMETHOD,
                x.SHAREELECTION,
                x.ACCOUNTNUMBER,
                x.ORDERCOMMENTS,
                x.CREATEDATETIME,
                x.EXERERRORCODE,
                x.EQUITYHOLDERNAME,
                EqhCode =
                context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.EQUITYHOLDERID).Max(y => y.EQUITYHOLDERCODE),
                x.LASTMODDATETIME,
                x.FIRSTELECTEDSAVEUSERID,
                x.FIRSTELECTEDSAVEROLEID,
                x.FIRSTELECTEDSAVEDATE,
                ReleaseForSettle =
                context.BS__EMS_STOCK_OPTION_EXERCISES.Where(y => y.EXERCISEID == x.EXERCISEID)
                    .Max(y => y.READYTOSETTLEOPSFLAG),
                SettleDate =
                context.BS__EMS_STOCK_OPTION_EXERCISES.Where(y => y.EXERCISEID == x.EXERCISEID)
                    .Max(y => y.SETTLEMENTDATE),
                SalePrice =
                context.BS__EMS_STOCK_OPTION_EXERCISES.Where(y => y.EXERCISEID == x.EXERCISEID).Max(y => y.TRADEPRICE),
                SameDayShares =
                (decimal?)
                context.BS__EMS_STOCK_OPTION_EXERCISES.Where(y => y.EXERCISEID == x.EXERCISEID)
                    .Max(y => y.SAMEDAYSALESHARES),
                ContactId = context.BS__EMS_USERS.Where(y => y.USERID == x.ADVISORID).Max(y => y.CONTACTINFOID)

            }).OrderBy(x => x.ORDSEQUENCENO);

            var orders = new List<Order>();
            var taxTranslator = new TaxEnumTranslator();
            var awardTranslator = new AwardEnumTranslator();
            var transactionTranslator = new TransactionEnumTranslator();
            var exerciseTranslator = new ExerciseEnumTranslator();
            foreach (var entity in entities.ToList())
            {
                var order = new Order();
                order.Id = entity.ORDERID.ToInt();
                order.OrderSequenceNumber = entity.ORDSEQUENCENO.ToInt();
                order.ExerciseSequenceNumber = entity.ExerSeqNo.ToInt();
                order.TransactionType = transactionTranslator.TranslateTransactionType(entity.TRANSACTIONTYPECODE, true);
                order.FIXOrderId = entity.FIXORDERID.ToInt();
                order.ClientExerciseId = entity.ClientExerId;
                order.SecurityId = entity.SECURITYID.ToInt();
                order.EquityholderId = entity.EQUITYHOLDERID.ToInt();
                order.CompanyId = entity.COMPANYID.ToInt();
                order.ExerciseId = entity.EXERCISEID?.ToInt();
                order.BrokerId = entity.BROKERID?.ToInt();
                order.BrokerNameAtOrder = entity.BROKERNAME;
                order.BrokerOrderId = entity.BROKERORDERID;
                order.BrokerStatus = entity.BROKERSTATUS;
                order.StatusMessage = entity.STATUSMESSAGE;
                order.OrderSubmission = entity.ORDERSUBMISSIONDATE;
                order.OrderExpiration = entity.ORDEREXPIRATIONDATE;
                order.AdvisorId = entity.ADVISORID.ToInt();
                order.AdvisorNameAtOrder = entity.ADVISORNAME;
                order.Ticker = entity.TICKERSYMBOL;
                order.RequestedLimitPrice = entity.REQUESTEDLIMITPRICE;
                order.RequestedShares = entity.REQUESTEDSHAREQUANTITY;
                order.FilledQuantity = entity.FILLEDQUANTITY;
                order.FilledPrice = entity.FILLEDPRICE ?? 0;
                order.Form10B51Filed = entity.FORM10B51FILEDFLAG == "Y";
                order.Form144Filed = entity.FORM144FILEDFLAG == "Y";
                order.OrderActionType = transactionTranslator.TranslateOrderActionType(entity.ACTION ?? "", true);
                order.OrderStatus = transactionTranslator.TranslateOrderStatus(entity.STATUS ?? "", true);
                order.LastOrderStatusUpdate = entity.LASTMODDATETIME;
                order.OrderCancellationRejected = entity.CANCELREJECTED == "Y";
                order.AwardPaymentMethod = awardTranslator.TranslateAwardPaymentMethod(entity.GRANTPRICEPAYMENTMETHOD ?? "");
                order.TaxPaymentMethod = taxTranslator.TranslateTaxPaymentMethod(entity.TAXPAYMENTMETHOD);
                order.ShareElectionMethod = awardTranslator.TranslateShareElectionMethod(entity.SHAREELECTION ?? "");
                order.DestinationAccountNumber = entity.ACCOUNTNUMBER;
                order.OrderComments = entity.ORDERCOMMENTS;
                order.SystemEntryDate = entity.CREATEDATETIME;
                order.ExerciseErrorMessage = entity.EXERERRORCODE;
                order.ParticipantName = entity.EQUITYHOLDERNAME ?? "";
                order.ParticipantCode = entity.EqhCode ?? "";
                order.ExerciseDate = entity.ExerDate;
                order.ExercisedShares = entity.ExerShares;
                if (!string.IsNullOrEmpty(entity.ExerciseStatus))
                {
                    order.ExerciseStatus = exerciseTranslator.TranslateExerciseStatus(entity.ExerciseStatus);
                }
                order.AssociatedAwardId = entity.AwardId?.ToInt();
                order.AssociatedGrantId = entity.GrantId?.ToInt();
                order.LastUpdate = entity.LASTMODDATETIME;
                order.FirstElectedSaveUserId = entity.FIRSTELECTEDSAVEUSERID?.ToInt();
                order.FirstElectedSaveRoleId = entity.FIRSTELECTEDSAVEROLEID?.ToInt();
                order.FirstElectedSaveDate = entity.FIRSTELECTEDSAVEDATE;
                if (entity.SameDayShares > 0) order.SameDaySaleDate = entity.SettleDate;
                order.ReleaseForSettlement = entity.ReleaseForSettle == "Y";
                order.SettlementDate = entity.SettleDate?.Date;
                order.SalePrice = entity.SalePrice ?? 0;
                order.GrossProceeds = entity.SalePrice ?? 0 * entity.SameDayShares ?? 0;
                if (order.OrderStatus == OrderStatus.Busted) order.BustedTradeDate = entity.LASTMODDATETIME;
                order.LimitOrderExpiration = entity.ORDEREXPIRATIONDATE;
                if (order.OrderStatus == OrderStatus.Cancelled) order.OrderCancellationDate = entity.LASTMODDATETIME;
                if (!string.IsNullOrEmpty(entity.CancelReason))
                {
                    order.OrderCancellationReason =
                        transactionTranslator.TranslateOrderCancellationReason(entity.CancelReason);
                }
                order.Advisor = new Advisor()
                {
                    PhoneNumber = context.BS__EMS_CONTACT_INFO.Where(x => x.CONTACTINFOID == entity.ContactId).Select(x => x.OFFICEPHONE).FirstOrDefault()
                };
                var fixOrderDetails = context.EMS_FIX_ORDERS.Where(x => x.ORDERID == order.Id).Select(x => new
                {
                    x.FIXORDERID,
                    x.TRANSACTIONDATETIME,
                    x.BROKERSTATUS,
                    x.FIXMESSAGETYPE,
                    x.PRICE,
                    x.STATUSMESSAGE
                }).OrderBy(x => x.FIXORDERID);
                foreach (var fixOrder in fixOrderDetails.ToList())
                {
                    var fixOrderDetail = new FixOrder();
                    fixOrderDetail.Id = fixOrder.FIXORDERID.ToInt();
                    fixOrderDetail.TransactionDate = fixOrder.TRANSACTIONDATETIME;
                    fixOrderDetail.BrokerStatus = fixOrder.BROKERSTATUS;
                    fixOrderDetail.OrderType = transactionTranslator.TranslateOrderType(fixOrder.FIXMESSAGETYPE);
                    fixOrderDetail.Price = fixOrder.PRICE;
                    fixOrderDetail.StatusMessage = fixOrder.STATUSMESSAGE;
                    order.FixOrderDetails.Add(fixOrderDetail);
                }
                orders.Add(order);
            }

            return orders;
        }
        #endregion Orders

        [Trace]
        public List<LongSharesTransaction> GetLongSharesTransactions(int lotId, int companyId)
        {
            /*
             * TODO Validate:
             * 0. Move this logic to LSRepo
             * 1. LS feature is enabled for caller's company
             */
            var lsEnumTranslator = new LongSharesEnumTranslator();
            var result = context.EMS_LONG_SHARES_LOTS
                .Where(l => l.COMPANYID == companyId && l.LOTID == lotId)
                .SelectMany(l => l.EMS_LONG_SHARES_TRANSACTION)
                .Select(a =>
                    new
                    {
                        transactionid = a.TRANSACTIONID,
                        transactiondate = a.FULFILLDATETIME,
                        lotid = a.LOTID,
                        fixorderid = a.EMS_ORDER == null ? null : a.EMS_ORDER.FIXORDERID,
                        transactiontype = a.TRANSACTIONTYPE,
                        transactionshares = a.SHARESFILLED ?? a.SHARESREQUESTED,
                        marketprice = a.SALEPRICE,
                        status = a.STATUS
                    })
                .OrderBy(a => a.transactiondate)
                .ToArray()
                .Select(x => new LongSharesTransaction
                {
                    transactionid = x.transactionid,
                    transactiondate = x.transactiondate,
                    lotid = x.lotid,
                    fixorderid = x.fixorderid,
                    transactiontype = string.IsNullOrEmpty(x.transactiontype) ?
                        (LSTransactionType?)null :
                        lsEnumTranslator.TranslateLSTransactionType(x.transactiontype),
                    transactionshares = x.transactionshares,
                    marketprice = x.marketprice,
                    status = x.status
                })
                .ToList();

            return result;
        }

        [Trace]
        public List<PiuRepurchaseEvent> GetPiuRepurchaseEvents(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "Id",
            bool sortDescending = false)
        {
            var sort = ParseRSEventsSortColumn(sortColumn);
            var predicate = PredicateBuilder.True<EMS_STOCK_REPURCHASE>();
            predicate = predicate.And(x => x.EMS_RS_AWARD.COMPANYID == companyId);
            if (filters != null)
            {
                var filterPredicate = BuildPiuRepurchaseEventFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }
            var events = QueryPiuRepurchaseEvents(companyId, pageSize, page, predicate, sort, sortDescending);
            return events;
        }

        [Trace]
        public int GetPiuRepurchaseEventsCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<EMS_STOCK_REPURCHASE>();
            predicate = predicate.And(x => x.EMS_RS_AWARD.COMPANYID == companyId);
            if (filters != null)
            {
                var filterPredicate = BuildPiuRepurchaseEventFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }
            var count = context.EMS_STOCK_REPURCHASES.AsExpandable().Where(predicate).Count();
            return count;
        }

        [Trace]
        public PiuRepurchaseEvent GetPiuRepurchaseEvent(int companyId, int eventId)
        {
            var predicate = PredicateBuilder.True<EMS_STOCK_REPURCHASE>();
            predicate = predicate.And(x => x.EMS_RS_AWARD.COMPANYID == companyId);
            predicate = predicate.And(x => x.ID == eventId);
            var ev = QueryPiuRepurchaseEvents(companyId, 1, 1, predicate);
            return ev.FirstOrDefault();
        }

        [Trace]
        public ISaveResult UpdatePiuRepurchaseEvent(PiuRepurchaseEvent piuRepurchaseEvent, int companyId, int userId)
        {
            var result = new SaveResult();
            var entity = context.EMS_STOCK_REPURCHASES.FirstOrDefault(x => x.ID == piuRepurchaseEvent.Id);
            if (entity == null)
            {
                result.AddError("Could not locate the repurchase event to update");
                return result;
            }

            entity.REPURCHASEDATE = piuRepurchaseEvent.RepurchaseDate;
            entity.REPURCHASEPRICE = piuRepurchaseEvent.RepurchasePrice;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;
            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to update the repurchase event");
                result.AddError("Unable to update the repurchase event");
            }

            return result;
        }

        [Trace]
        private List<PiuRepurchaseEvent> QueryPiuRepurchaseEvents(int companyId, int? pageSize, int? page, Expression<Func<EMS_STOCK_REPURCHASE, bool>> predicate, string sortColumn = "Id", bool sortDescending = false)
        {
            // see option_exercise_tax_items20.ascx.vb line 213 (the name is all wrong, but that's par for the course in legacy)
            var entities = context.EMS_STOCK_REPURCHASES.AsExpandable()
                .Where(x => x.EMS_RS_AWARD.COMPANYID == companyId)
                .Where(predicate)
                .Select(x => new
                {
                    Id = x.ID,
                    AwardId = x.RSAWARDID,
                    RepurchaseDate = x.REPURCHASEDATE,
                    ScheduledDate = x.VESTDATE,
                    SharesRepurchased = x.SHARESREPURCHASED,
                    RepurchasePrice = x.REPURCHASEPRICE,
                    RepurchaseDateFmv = x.EMS_RS_AWARD.PIUDISTRIBUTIONMETHOD.Equals("S")
                    ?
                    OracleFunctions.F_WRAP_GET_MARKET_PRICE((DateTime)x.VESTDATE, x.EMS_RS_AWARD.STOCKOPTIONPLANID,
                        "PTAXCOMP", 0)
                    : x.EMS_RS_AWARD.PIUDISTRIBUTIONMETHOD.Equals("C") && x.EMS_RS_AWARD.PIUVESTINGTYPE.Equals("T")
                        ? OracleFunctions.F_WRAP_GET_MARKET_PRICE((DateTime)x.VESTDATE,
                            x.EMS_RS_AWARD.STOCKOPTIONPLANID, "PGROSSCASHVALUE", 0)
                        : OracleFunctions.F_WRAP_GET_MARKET_PRICE((DateTime)x.VESTDATE,
                            x.EMS_RS_AWARD.STOCKOPTIONPLANID, "PPGROSSCASHVALUE", 0),
                    RepurchaseCost = x.SHARESREPURCHASED * x.REPURCHASEPRICE,
                    eqhId = x.EMS_RS_AWARD.EQUITYHOLDERID,
                    Equityholder = new
                    {
                        Code = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.EMS_RS_AWARD.EQUITYHOLDERID)
                        .Max(y => y.EQUITYHOLDERCODE),
                        FirstName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.EMS_RS_AWARD.EQUITYHOLDERID)
                        .Max(y => y.FIRSTNAME),
                        MiddleName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.EMS_RS_AWARD.EQUITYHOLDERID)
                        .Max(y => y.MIDDLENAME),
                        LastName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.EMS_RS_AWARD.EQUITYHOLDERID)
                        .Max(y => y.LASTNAME),
                        OwnerName = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERID == x.EMS_RS_AWARD.EQUITYHOLDERID)
                        .Max(y => y.OWNERNAME),

                    },
                    // "A" is a magic string meaning hired. They can be term'd then rehired, so we want the oldest "hired" date after any terms (if any)
                    HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(x.EMS_RS_AWARD.EQUITYHOLDERID.Value, "A",
                    DateTime.Now),
                    // "T" is a magic string meaning terminated. We need to know the most recent time when this happened.
                    TerminationDate =
                    OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EMS_RS_AWARD.EQUITYHOLDERID.Value, DateTime.Now),
                    Award = new
                    {
                        AwardNumber = x.EMS_RS_AWARD.AWARDNUMBER,
                        GrantDate = x.EMS_RS_AWARD.AWARDDATE,
                        AwardType = x.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE,
                        MarketPriceAtAward = x.EMS_RS_AWARD.MARKETPRICEATAWARD,
                        GrantPrice = x.EMS_RS_AWARD.GRANTPRICE,
                        SharesGranted = x.EMS_RS_AWARD.SHARESORUNITSISSUED,
                        PlanName = x.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                        TickerSymbol = x.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.TICKERSYMBOL,
                        PerfAwardType = x.EMS_RS_AWARD.PERFAWARDTYPEID,
                        IsAuto = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.EMS_RS_AWARD.PERFSCHEDULEID)
                        .Max(y => y.AUTOGENERATED),
                        IsPerformanceBased = x.EMS_RS_AWARD.EMS_RS_AWARD_BANKING.Any()
                    }
                }).Sort(sortColumn, sortDescending);

            var pagedEntities = entities;

            // Perform paging if page and page size were provided
            if (page.HasValue && pageSize.HasValue)
            {
                pagedEntities = pagedEntities
                    .Skip(pageSize.Value * (page.Value - 1))
                    .Take(pageSize.Value);
            }

            var materializedEntities = pagedEntities.ToList();

            var events = new List<PiuRepurchaseEvent>();
            var taxTrans = new TaxEnumTranslator();
            var awardTrans = new AwardEnumTranslator();
            var transTrans = new TransactionEnumTranslator();
            foreach (var entity in materializedEntities)
            {
                var transCode = "PIU Repurchase";

                var evt = new PiuRepurchaseEvent();
                evt.Id = entity.Id.ToInt();
                evt.AwardId = entity.AwardId.ToInt();
                evt.EquityholderId = entity.eqhId.ToInt();
                evt.RepurchaseDate = entity.RepurchaseDate;
                evt.TransactionType = transTrans.TranslateTransactionType(transCode, true);
                evt.ScheduledDate = entity.ScheduledDate;
                evt.SharesRepurchased = entity.SharesRepurchased ?? 0;
                evt.RepurchasePrice = entity.RepurchasePrice ?? 0;
                evt.RepurchaseDateFmv = entity.RepurchaseDateFmv;
                evt.RepurchaseCost = entity.RepurchaseCost ?? 0;
                evt.EquityHolder.Id = evt.EquityholderId;
                evt.EquityHolder.EquityHolderCode = entity.Equityholder.Code;
                evt.EquityHolder.FirstName = entity.Equityholder.FirstName;
                evt.EquityHolder.MiddleName = entity.Equityholder.MiddleName;
                evt.EquityHolder.LastName = entity.Equityholder.LastName;
                evt.EquityHolder.OwnerName = entity.Equityholder.OwnerName;
                evt.EquityHolder.EquityHolderCompanyInfo = new EquityHolderCompanyInfo();
                if (entity.HireDate.HasValue && entity.TerminationDate.HasValue)
                {
                    evt.EquityHolder.EquityHolderCompanyInfo.StatusAsOf = new DateTime(Math.Max(entity.HireDate.Value.Ticks, entity.TerminationDate.Value.Ticks));
                }
                var fac = new RestrictedAwardFactory();
                var awardType = awardTrans.TranslateAwardType(entity.Award.AwardType);
                if (awardType.IsPerformance(entity.Award.IsPerformanceBased))
                {
                    var isAuto = entity.Award.IsAuto == "Y";
                    evt.RestrictedAward = fac.ConstructPerformanceAward(awardType, isAuto);
                }
                else
                {
                    evt.RestrictedAward = fac.ConstructAward(awardType);
                }
                evt.RestrictedAward.AwardNumber = entity.Award.AwardNumber;
                evt.RestrictedAward.GrantDate = entity.Award.GrantDate.Value.Date;
                evt.RestrictedAward.MarketPriceAtAward = entity.Award.MarketPriceAtAward ?? 0;
                evt.RestrictedAward.GrantPrice = entity.Award.GrantPrice ?? 0;
                evt.RestrictedAward.SharesGranted = entity.Award.SharesGranted ?? 0;
                evt.RestrictedAward.PlanName = entity.Award.PlanName;
                evt.RestrictedAward.TickerSymbol = entity.Award.TickerSymbol;

                events.Add(evt);
            }

            return events;
        }

        [Trace]
        public List<PiuRepurchaseEvent> GetPiuRepurchaseEventsByAward(int companyId, int awardId)
        {
            Expression<Func<EMS_STOCK_REPURCHASE, bool>> predicate = PredicateBuilder
                .True<EMS_STOCK_REPURCHASE>()
                .And(rp => rp.RSAWARDID == awardId);

            List<PiuRepurchaseEvent> repurchaseEvents = this.QueryPiuRepurchaseEvents(
                companyId: companyId,
                pageSize: null,
                page: null,
                predicate: predicate);

            return repurchaseEvents;
        }

        public async Task<ISaveResult> CreateTaLetter(int companyId, TaLetter model, int userId, CancellationToken ct = default)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            using (var tr = context.BeginTransaction())
            {
                if (await context.TA_LETTERS.CountAsync(x => x.TA_LETTER_TEMPLATE.COMPANYID == companyId, ct) >= 10)
                {
                    return ResultErrorFactory.GetErrorResult("Not more than 10 TA letters are allowed");
                }

                var taLetter = context.TA_LETTERS.Add(new TA_LETTER()
                {
                    SCHEDULE = model.Schedule,
                    LETTERNAME = model.LetterName,
                    LASTMODUSERID = userId,
                    CONTROLNUMBER = model.ControlNumber,
                    CONTROLNUMBERPREF = model.ControlNumberPrefix,
                    TA_LETTER_TEMPLATE = new TA_LETTER_TEMPLATE()
                    {
                        COMPANYID = companyId,
                        FILENAME = model.FileName,
                        CONTENTLENGTH = model.ContentLength,
                        CONTENTTYPE = model.ContentType,
                        LASTMODUSERID = userId,
                        TA_LETTER_TEMPLATE_DATA = new TA_LETTER_TEMPLATE_DATA()
                        {
                            DATA = model.Bytes,
                        }
                    }
                });

                var rc = await context.SaveChangesAsync(ct);
                tr.Commit();
                return new SaveResult(rc, (int)taLetter.LETTERID);
            }
        }

        public async Task<ISaveResult> UpdateTaLetter(int companyID, TaLetter model, int userID, CancellationToken ct = default)
        {
            var entity = await context.TA_LETTERS
                .FirstOrDefaultAsync(x => x.TA_LETTER_TEMPLATE.COMPANYID == companyID && x.LETTERID == model.Id, ct);

            if (entity == null) return ResultErrorFactory.GetErrorResult("TA letter not found. Please try again or contact support for assistance.");

            entity.SCHEDULE = model.Schedule;
            entity.LETTERNAME = model.LetterName;
            entity.LASTMODUSERID = userID;
            entity.LASTMODDATETIME = DateTime.Now;

            if (model.Bytes != null && model.Bytes.Length > 0)
            {
                entity.TA_LETTER_TEMPLATE.LASTMODDATETIME = DateTime.Now;
                entity.TA_LETTER_TEMPLATE.LASTMODUSERID = userID;
                entity.TA_LETTER_TEMPLATE.CONTENTTYPE = model.ContentType;
                entity.TA_LETTER_TEMPLATE.CONTENTLENGTH = model.ContentLength;
                entity.TA_LETTER_TEMPLATE.TA_LETTER_TEMPLATE_DATA.DATA = model.Bytes;
            }

            int rc = await context.SaveChangesAsync(ct);
            return new SaveResult(rc);
        }

        public async Task<ISaveResult> UpdateTaLetterControlNumber(int companyID, TaLetter model, int userID, CancellationToken ct = default)
        {
            using (var tr = context.BeginTransaction())
            {
                var entity = await context.TA_LETTERS
                    .FirstOrDefaultAsync(x => x.TA_LETTER_TEMPLATE.COMPANYID == companyID && x.LETTERID == model.Id, ct);

                if (entity == null) return ResultErrorFactory.GetErrorResult("TA letter not found. Please try again or contact support for assistance.");

                if (await context.TA_LETTER_LOG.AnyAsync(x => x.LETTERID == model.Id && x.COMPANYID == companyID && x.CONTROLNUMBER == model.ControlNumber, ct))
                {
                    long num = await context.TA_LETTER_LOG
                        .Where(x => x.LETTERID == model.Id && x.COMPANYID == companyID)
                        .MaxAsync(x => x.CONTROLNUMBER) + 1;
                    return ResultErrorFactory.GetErrorResult($"The Next Number entered has already been used, the next lowest unused number is {num}.");
                }

                entity.CONTROLNUMBER = model.ControlNumber;
                entity.CONTROLNUMBERPREF = model.ControlNumberPrefix;
                entity.LASTMODUSERID = userID;
                entity.LASTMODDATETIME = DateTime.Now;
                int rc = await context.SaveChangesAsync(ct);
                tr.Commit();
                return new SaveResult(rc);
            }
        }

        public async Task<List<TaLetter>> GetTaLetters(int companyId, CancellationToken ct = default)
        {
            var query = context.TA_LETTERS
                .Where(x => x.TA_LETTER_TEMPLATE.COMPANYID == companyId)
                .OrderBy(x => x.SYSENTRYDATE)
                .Select(x => new TaLetter()
                {
                    Id = (int)x.LETTERID,
                    Schedule = x.SCHEDULE,
                    LetterName = x.LETTERNAME,
                    ControlNumber = x.CONTROLNUMBER,
                    ControlNumberPrefix = x.CONTROLNUMBERPREF,
                });

            return await query.ToListAsync(ct);
        }

        public async Task<ISaveResult> DeleteTaLetter(int companyId, long id, CancellationToken ct = default)
        {
            using (await _synchronizationProvider.AcquireLockAsync($"TALETTER-{id}", null, ct))
            using (var tr = context.BeginTransaction())
            {
                var query = context.TA_LETTERS
                    .Where(x => x.TA_LETTER_TEMPLATE.COMPANYID == companyId && x.LETTERID == id);

                context.TA_LETTER_TEMPLATES.RemoveRange(query.Select(x => x.TA_LETTER_TEMPLATE));
                context.TA_LETTERS.RemoveRange(query);

                var rc = await context.SaveChangesAsync(ct);
                tr.Commit();
                return new SaveResult(rc);
            }
        }

        public async Task<TaLetter> GetTaLetter(int companyId, long id, CancellationToken ct = default)
        {
            var query = context.TA_LETTERS
                .Where(x => x.LETTERID == id && x.TA_LETTER_TEMPLATE.COMPANYID == companyId)
                .Select(x => new TaLetter()
                {
                    Id = (int)x.LETTERID,
                    LetterName = x.LETTERNAME,
                    Schedule = x.SCHEDULE,
                    ControlNumber = x.CONTROLNUMBER,
                    ControlNumberPrefix = x.CONTROLNUMBERPREF,
                    Bytes = x.TA_LETTER_TEMPLATE.TA_LETTER_TEMPLATE_DATA.DATA,
                    FileName = x.TA_LETTER_TEMPLATE.FILENAME,
                    ContentLength = (int)x.TA_LETTER_TEMPLATE.CONTENTLENGTH,
                    ContentType = x.TA_LETTER_TEMPLATE.CONTENTTYPE,
                });

            return await query.FirstOrDefaultAsync(ct);
        }

        public async Task<ISaveResult> RunTaLetter(int companyId, long id, DateTime date, bool isManual = false, CancellationToken ct = default)
        {
            DateTime currentDate = date.Date;
            var logger = Log.ForContext("CompanyId", companyId)
                            .ForContext("LetterId", id)
                            .ForContext("IsManual", isManual)
                            .ForContext("Date", currentDate);

            using (await _synchronizationProvider.AcquireLockAsync($"TALETTER-{id}", null, ct))
            using (var tr = context.BeginTransaction())
            {
                if (!isManual && await context.TA_LETTER_LOG.AnyAsync(
                    x => x.LETTERID == id
                      && x.RUNTYPECODE == "A"
                      && x.TA_LETTER.TA_LETTER_TEMPLATE.COMPANYID == companyId
                      && DbFunctions.TruncateTime(x.SYSENTRYDATE) == currentDate, ct))
                {
                    // Prevent scheduled runs from executing more than one time per day
                    return ResultErrorFactory.GetErrorResult("Already executed.");
                }

                // Get TA Letter definition 
                var letter = await context.TA_LETTERS
                    .FirstOrDefaultAsync(x => x.TA_LETTER_TEMPLATE.COMPANYID == companyId && x.LETTERID == id, ct);

                if (letter == null) return ResultErrorFactory.GetErrorResult("Entity was not found.");

                var templateData = letter.TA_LETTER_TEMPLATE?.TA_LETTER_TEMPLATE_DATA?.DATA;
                if (templateData == null || templateData.Length == 0) return ResultErrorFactory.GetErrorResult("TA letter template data is empty.");

                // control number
                var controlNumber = letter.CONTROLNUMBER;
                var query = context.TA_LETTER_LOG.Where(x => x.LETTERID == id);
                if (await query.AnyAsync(x => x.CONTROLNUMBER == controlNumber, ct))
                {
                    controlNumber = await query.MaxAsync(x => x.CONTROLNUMBER, ct) + 1;
                }
                letter.CONTROLNUMBER = controlNumber + 1;
                string controlNumberWithPrefix = letter.CONTROLNUMBERPREF + controlNumber;

                logger.Debug("Building merge data query...");
                var mergeDataQuery = context.BS__EMS_COMPANIES
                    .Where(x => x.COMPANYID == companyId)
                    .Select(x => new
                    {
                        company = x,
                        exercises = x.BS__EMS_OPTION_GRANT
                            .SelectMany(g => g.BS__EMS_STOCK_OPTION_EXERCISE)
                            .Where(e => DbFunctions.TruncateTime(e.EXERCISEDATE) == currentDate)
                            .Where(e => e.STATUS == "T" || e.STATUS == "S"), // Transacted, Settled
                        rsevents = x.EMS_RS_AWARD
                            .SelectMany(t => t.EMS_RS_TAXABLE_EVENT)
                            .Where(t => DbFunctions.TruncateTime(t.SYSENTRYDATE) == currentDate), // was t.EVENTDATE
                        purchases = context.ESPP_EMPLOYEE_TRANSACTIONS
                            .Where(t => t.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.COMPANYID == companyId)
                            .Where(t => t.TRANSACTIONTYPECODE == "PURCHASE")
                            .Where(t => DbFunctions.TruncateTime(t.TRANSACTIONDATE) == currentDate),
                    })
                    .Select(x => new
                    {
                        // Generic
                        ControlNumber = controlNumberWithPrefix,
                        Date = currentDate,

                        // Company
                        CompanyCUSIP = x.company.EMS_COMPANY_EXTENDED.CUSIP,
                        CompanyLogo = x.company.EMS_COMPANY_FILE.Where(f => f.TYPEID == 3) // 3 = company logo
                            .Select(f => f.EMS_COMPANY_FILE_DATA.DATA).FirstOrDefault() ?? x.company.COMPANYLOGO,

                        // Plan
                        PlanName =
                            x.exercises.Select(e => e.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.CLIENTPLANNAME
                                ?? e.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME).FirstOrDefault() ??
                            x.rsevents.Select(e => e.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.CLIENTPLANNAME
                                ?? e.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME).FirstOrDefault(),

                        EsppPlanName = x.purchases.Select(e => e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.ESPPCLIENTPLANNAME
                            ?? e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN.ESPPPLANNAME).FirstOrDefault(),

                        // Stock option exercises. See proc "SP_EMS_RPT_ACT_OPT_DTR", report code "act_opt_dtr".
                        SharesExercised = (decimal?)x.exercises.Sum(
                            e => e.SHARESEXERCISED) ?? 0,
                        SharesForTaxesOptions = (decimal?)x.exercises.Sum(
                            e => e.SHARESSWAPTOTAL + e.SHARESWHTOTAL) ?? 0,
                        NetSharesIssued = (decimal?)x.exercises.Sum(
                            e => e.BS__EMS_OPTION_GRANT.OPTIONTYPECODE == "CSAR" || e.BS__EMS_OPTION_GRANT.OPTIONTYPECODE == "SSAR"
                               ? e.SARAPPRECIATIONSHARES
                               : e.SHARESEXERCISED - e.SHARESSWAPTOTAL - e.SHARESWHTOTAL) ?? 0,
                        SettlementDate = OracleFunctions.F_EMS_GET_NEXT_AS_OF_DATE(DbFunctions.AddDays(currentDate, 1)), // T + 1

                        // RS Events. See proc "SP_EMS_RPT_ACT_RS_DTR", report code "ACT_RS_DTR".
                        SharesReleased = x.rsevents.Sum(
                            e => e.RSTAXEVENTTYPECODE == "DV" ? 0
                               : e.SHARESTAXED + OracleFunctions.F_EMS_ROUND_VALUE(e.EMS_RS_AWARD.STOCKOPTIONPLANID, 7, e.DESHARESTAXED, 0, 0)) ?? 0,
                        SharesTaxed = x.rsevents.Sum(
                            e => e.SHARESTAXED + OracleFunctions.F_EMS_ROUND_VALUE(e.EMS_RS_AWARD.STOCKOPTIONPLANID, 7, e.DESHARESTAXED, 0, 0)) ?? 0,
                        SharesForTaxesRelease = x.rsevents.Sum(
                            e => e.SHARESWITHHELDFORTAXES) ?? 0,
                        NetShares = x.rsevents.Sum(
                            e => e.RSTAXEVENTTYPECODE == "DV" || e.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE == "CPSU" || e.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE == "CRSU" ? 0
                               : e.SHARESTAXED + OracleFunctions.F_EMS_ROUND_VALUE(e.EMS_RS_AWARD.STOCKOPTIONPLANID, 7, e.DESHARESTAXED, 0, 0) - (e.SHARESWITHHELDFORTAXES ?? 0)) ?? 0,
                        TradeDate = currentDate,
                        ReleaseDate = currentDate, // TODO why do we need so many tags for currentDate? 

                        // ESPP. See proc "SP_EMS_RPT_ESPP_PURCHASES", report code "ESPP003".
                        SharesPurchased = x.purchases.Sum(t => t.TRANSACTIONSHARES) ?? 0,

                        PlanExercises = x.exercises.GroupBy(e => e.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN).Select(g => new
                        {
                            g.Key.STOCKOPTIONPLANID,
                            PlanName = g.Key.CLIENTPLANNAME ?? g.Key.STOCKOPTIONPLANNAME,
                            SharesExercised = (decimal?)g.Sum(e => e.SHARESEXERCISED) ?? 0,
                            SharesForTaxesOptions = (decimal?)g.Sum(e => e.SHARESSWAPTOTAL + e.SHARESWHTOTAL) ?? 0,
                            NetSharesIssued = (decimal?)g.Sum(
                                    e => e.BS__EMS_OPTION_GRANT.OPTIONTYPECODE == "CSAR" || e.BS__EMS_OPTION_GRANT.OPTIONTYPECODE == "SSAR"
                                       ? e.SARAPPRECIATIONSHARES
                                       : e.SHARESEXERCISED - e.SHARESSWAPTOTAL - e.SHARESWHTOTAL) ?? 0,
                        }).ToList(),

                        PlanRsEvents = x.rsevents.GroupBy(e => e.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN).Select(g => new
                        {
                            g.Key.STOCKOPTIONPLANID,
                            PlanName = g.Key.CLIENTPLANNAME ?? g.Key.STOCKOPTIONPLANNAME,
                            SharesReleased = g.Sum(
                                    e => e.RSTAXEVENTTYPECODE == "DV" ? 0
                                       : e.SHARESTAXED + OracleFunctions.F_EMS_ROUND_VALUE(e.EMS_RS_AWARD.STOCKOPTIONPLANID, 7, e.DESHARESTAXED, 0, 0)) ?? 0,
                            SharesTaxed = g.Sum(
                                    e => e.SHARESTAXED + OracleFunctions.F_EMS_ROUND_VALUE(e.EMS_RS_AWARD.STOCKOPTIONPLANID, 7, e.DESHARESTAXED, 0, 0)) ?? 0,
                            SharesForTaxesRelease = g.Sum(
                                    e => e.SHARESWITHHELDFORTAXES) ?? 0,
                            NetShares = g.Sum(
                                    e => e.RSTAXEVENTTYPECODE == "DV" || e.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE == "CPSU" || e.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE == "CRSU" ? 0
                                       : e.SHARESTAXED + OracleFunctions.F_EMS_ROUND_VALUE(e.EMS_RS_AWARD.STOCKOPTIONPLANID, 7, e.DESHARESTAXED, 0, 0) - (e.SHARESWITHHELDFORTAXES ?? 0)) ?? 0,
                        }).ToList(),

                        EsppPlanGroup = x.purchases.GroupBy(e => e.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.ESPP_PLAN).Select(g => new
                        {
                            EsppPlanName = g.Key.ESPPPLANNAME,
                            SharesPurchased = (decimal?)g.Sum(e => e.TRANSACTIONSHARES) ?? 0,
                        }).ToList(),
                    });

                // get merge data
                logger.Debug("Executing merge data query...");
                var mergeData = await mergeDataQuery.ToListAsync(ct); // slow first time only, missing indices?

                // This log record may not work because of a bug somewhere in ElasticSearch:
                // Failed to store event with template 'TA letter (ID: {LetterId}, CompanyID: {CompanyId}) merge data resolved' into Elasticsearch. Elasticsearch reports for index logs.em.diablo.eng-2024.06.02-000286 the following: {"type":"illegal_argument_exception","reason":"mapper [fields.MergeData.Plan.SharesForTaxes] cannot be changed from type [long] to [float]"}
                logger.ForContext("MergeData", mergeData, true).Debug("TA letter merge data resolved", id);

                if (mergeData.Count == 0) return ResultErrorFactory.GetErrorResult("TA letter run aborted: no data.");

                if (!isManual && !mergeData.Any(
                    x => x.SharesExercised != default || x.SharesReleased != default || x.SharesPurchased != default))
                {
                    // Do not generate scheduled TA letter when there are no transactions
                    return ResultErrorFactory.GetErrorResult("Scheduled TA letter aborted: no data.");
                }

                var planGroup = mergeData[0].PlanExercises.FullOuterJoin(
                    mergeData[0].PlanRsEvents,
                    x => x.STOCKOPTIONPLANID,
                    x => x.STOCKOPTIONPLANID,
                    (a, b, c) => new
                    {
                        // Plan
                        PlanName = a?.PlanName ?? b?.PlanName,

                        // Exercises
                        SharesExercised = a?.SharesExercised ?? 0,
                        SharesForTaxesOptions = a?.SharesForTaxesOptions ?? 0,
                        NetSharesIssued = a?.NetSharesIssued ?? 0,

                        // Rs Events
                        SharesReleased = b?.SharesReleased ?? 0,
                        SharesTaxed = b?.SharesTaxed ?? 0,
                        SharesForTaxesRelease = b?.SharesForTaxesRelease ?? 0,
                        NetShares = b?.NetShares ?? 0,
                    }).ToList();

                // process merge
                byte[] mergedDoc;
                using (MemoryStream docStream = new MemoryStream(templateData))
                {
                    // open doc template
                    var doc = new WordDocument(docStream);
                    TaLetter.ConvertTagsToMergeFields(doc);

                    // execute merge field groups
                    doc.MailMerge.ClearFields = false; // so that non-group merge fields work inside a group
                    doc.MailMerge.RemoveEmptyGroup = true;
                    doc.MailMerge.ExecuteGroup(new MailMergeDataTable("Plan", planGroup));
                    doc.MailMerge.ExecuteGroup(new MailMergeDataTable("EsppPlan", mergeData[0].EsppPlanGroup));

                    // execute merge fields
                    doc.MailMerge.ClearFields = true;
                    doc.MailMerge.Execute(mergeData);

                    // render as pdf
                    using (DocToPDFConverter converter = new DocToPDFConverter())
                    {
                        converter.Settings.UpdateDocumentFields = true;
                        converter.Settings.EmbedFonts = true;
                        using (PdfDocument pdf = converter.ConvertToPDF(doc))
                        using (MemoryStream pdfStream = new MemoryStream())
                        {
                            pdf.Save(pdfStream);
                            mergedDoc = pdfStream.ToArray();
                        }
                    }
                }

                logger.Debug("TA letter PDF document generated ({DocumentLength} B)", mergedDoc.LongLength);

                // Create history record
                var log = new TA_LETTER_LOG()
                {
                    COMPANYID = companyId,
                    CONTROLNUMBER = controlNumber,
                    CONTROLNUMBERPREF = letter.CONTROLNUMBERPREF,
                    CONTENTLENGTH = mergedDoc.LongLength,
                    CONTENTTYPE = "application/pdf",
                    TA_LETTER = letter,
                    LETTERNAME = letter.LETTERNAME,
                    RUNTYPECODE = isManual ? "M" : "A",
                    TA_LETTER_LOG_DATA = new TA_LETTER_LOG_DATA() { DATA = mergedDoc },
                };

                // Add history record
                log = context.TA_LETTER_LOG.Add(log);

                // Save changes and commit
                int rc = await context.SaveChangesAsync(ct);
                tr.Commit();

                BackgroundJob.Enqueue<ITaLetterBackgroundJobs>(x => x.UploadTaLetter(log.LOGID));

                return new SaveResult(rc, (int)log.LOGID);
            }
        }

        public async Task<(int totalCount, List<TaLetterLog> pageData)> GetTaLetterLog(
            int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken ct = default)
        {
            var f_concat = _oracleFunctions.F_CONCAT;
            var f_to_char = _oracleFunctions.F_TO_CHAR;

            // Build queries
            var baseQuery = context.TA_LETTER_LOG.AsExpandable()
                .Where(x => x.COMPANYID == companyId)
                .OrderByDescending(x => x.SYSENTRYDATE)
                .Select(x => new TaLetterLog()
                {
                    Id = (int)x.LOGID,
                    LetterName = x.LETTERNAME,
                    SentDate = x.SYSENTRYDATE,
                    ControlNumber = f_concat.Invoke(x.CONTROLNUMBERPREF, f_to_char.Invoke(x.CONTROLNUMBER, null)),
                    RunType = x.RUNTYPECODE == "M" ? "Manual" : x.RUNTYPECODE == "A" ? "Scheduled" : "Unknown",
                    StatusCode = "Success",
                });

            var filterQuery = baseQuery
                .Where(x => x.LetterName, x => x.LetterName, filters)
                .Where(x => x.ControlNumber, x => x.ControlNumber, filters)
                .Where(x => x.RunType, x => x.RunType, filters)
                .Where(x => x.StatusCode, x => x.StatusCode, filters)
                .Where(x => x.SentDate, x => x.SentDate, filters);

            var sortQuery = filterQuery.OrderByDescending(x => x.SentDate)
                .Sort(x => x.LetterName, x => x.LetterName, sort)
                .Sort(x => x.ControlNumber, x => x.ControlNumber, sort)
                .Sort(x => x.RunType, x => x.RunType, sort)
                .Sort(x => x.StatusCode, x => x.StatusCode, sort)
                .Sort(x => x.SentDate, x => x.SentDate, sort);

            var query = sortQuery.Skip((page - 1) * pageSize).Take(pageSize);

            // Execute DB requests
            var totalCount = await filterQuery.CountAsync(ct);
            var pageData = await query.ToListAsync(ct);

            return (totalCount, pageData);
        }

        public async Task<TaLetter> GetTaLetterLogFile(int companyID, long id, CancellationToken ct = default)
        {
            var query = context.TA_LETTER_LOG
                .Where(x => x.COMPANYID == companyID && x.LOGID == id)
                .Select(x => new TaLetter()
                {
                    Id = (int)x.LOGID,
                    Bytes = x.TA_LETTER_LOG_DATA.DATA,
                    LetterName = x.LETTERNAME,
                    ContentLength = x.CONTENTLENGTH,
                    ContentType = x.CONTENTTYPE,
                });

            return await query.FirstOrDefaultAsync(ct);
        }

        /// <summary>
        /// Checks if a company with the provided ID has a Transaction import configured for the NextGen broker
        /// using the BDBI connector interface.
        /// </summary>
        /// <param name="companyId">The ID of the company to check.</param>
        /// <param name="ct">A cancellation token (optional).</param>
        /// <returns>True if the company has a Transaction import configured for NextGen using BDBI, False otherwise.</returns>
        public async Task<bool> HasTransactionImport(int companyId, CancellationToken ct = default)
        {
            const int ImportTransferTypeId = 2; // Named constant for import type
            string BDBI = ConnectorEnumTranslator.TranslateConnectorInterfaceType(ConnectorInterfaceType.BDBI);

            return await context.EMS_CONNECTOR_COMPANY_FILES
                .Where(ncf => ncf.COMPANYID == companyId
                    && ncf.EMS_CONNECTOR_FILE.TRANSFERTYPEID == ImportTransferTypeId
                    && ncf.EMS_CONNECTOR_FILE.NAME.Equals("Broker Transaction")
                    && ncf.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.EMS_CONNECTOR.EMS_CONNECTOR_INTERFACE_TYPE.CONNECTORINTERFACETYPECODE.Equals(BDBI)
                    && ncf.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.EMS_CONNECTOR.EMS_CONNECTOR_COMPANY.Any(nc => nc.COMPANYID == companyId)
                    && ncf.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.EMS_CONNECTOR.BS__EMS_COMPANY.CLIENTCOMPANYID.Equals("NEXTGEN111111"))
                .AnyAsync(ct);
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
                case EquityHolderFilterLevel.RsEvents:
                    var predicateRsEvent = PredicateBuilder.True<EMS_RS_TAXABLE_EVENT>();
                    predicateRsEvent = predicateRsEvent.And(x => x.RSTAXABLEEVENTID == id);
                    if (restrictionPredicate != null)
                    {
                        predicateRsEvent = predicateRsEvent.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_RS_AWARD.EMS_EQUITYHOLDER));
                    }
                    return await context.EMS_RS_TAXABLE_EVENTS.AsExpandable().AnyAsync(predicateRsEvent);

                case EquityHolderFilterLevel.Exercise:
                    var predicateExercise = PredicateBuilder.True<BS__EMS_STOCK_OPTION_EXERCISE>();
                    predicateExercise = predicateExercise.And(x => x.EXERCISEID == id);

                    if (restrictionPredicate != null)
                    {
                        predicateExercise = predicateExercise.And(x => x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER));
                    }
                    return await context.BS__EMS_STOCK_OPTION_EXERCISES.AsExpandable().AnyAsync(predicateExercise);

                case EquityHolderFilterLevel.PIU:
                    var predicatePIU = PredicateBuilder.True<EMS_STOCK_REPURCHASE>();
                    predicatePIU = predicatePIU.And(x => x.EMS_RS_AWARD.COMPANYID == companyId);

                    if (restrictionPredicate != null)
                    {
                        predicatePIU = predicatePIU.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_RS_AWARD.EMS_EQUITYHOLDER));
                    }
                    return await context.EMS_STOCK_REPURCHASES.AsExpandable().AnyAsync(predicatePIU);

                case EquityHolderFilterLevel.SecurityTransaction:
                    var predicateSecurity = PredicateBuilder.True<BS__EMS_SECURITY_ISSUE>();
                    predicateSecurity = predicateSecurity.And(x => x.SECURITYISSUEID == id);

                    if (restrictionPredicate != null)
                    {
                        predicateSecurity = predicateSecurity.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
                    }

                    return await context.BS__EMS_SECURITY_ISSUES.AsExpandable().AnyAsync(predicateSecurity);

                case EquityHolderFilterLevel.Warrants:
                    var predicateWarrant = PredicateBuilder.True<BS__EMS_WARRANT>();
                    predicateWarrant = predicateWarrant.And(x => x.WARRANTID == id);

                    if (restrictionPredicate != null)
                    {
                        predicateWarrant = predicateWarrant.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
                    }
                    return await context.BS__EMS_WARRANTS.AsExpandable().AnyAsync(predicateWarrant);

                case EquityHolderFilterLevel.Transfers:
                    var predicateTransfer = PredicateBuilder.True<EMS_GRANT_TRANSFER>();
                    predicateTransfer = predicateTransfer.And(x => x.TRANSACTIONID == id);
                    if (restrictionPredicate != null)
                    {
                        predicateTransfer = predicateTransfer.And(x => (x.PARENTOPTIONID != null && restrictionPredicate.Invoke(x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER) ||
                        x.PARENTAWARDID != null && restrictionPredicate.Invoke(x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER)) &&
                        (x.AWARDID != null && restrictionPredicate.Invoke(x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER) ||
                        x.OPTIONID != null && restrictionPredicate.Invoke(x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER)));
                    }
                    return await context.EMS_GRANT_TRANSFERS.AsExpandable().AnyAsync(predicateTransfer);

            }
            return true;
        }

        #region Transfers

        [Trace]
        public List<TransferDetails> GetTransferGrantsForGrant(int companyId, int grantId)
        {
            var predicate = PredicateBuilder.True<EMS_GRANT_TRANSFER>();
            predicate = predicate.And(x => x.PARENTOPTIONID == grantId || x.OPTIONID == grantId || x.PARENTAWARDID == grantId || x.AWARDID == grantId);
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (restrictionPredicate != null && !(restrictionPredicate.Body is ConstantExpression constant && constant.Value is true))
            {
                predicate = predicate.And(x => (x.PARENTOPTIONID != null && restrictionPredicate.Invoke(x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER) ||
                    x.PARENTAWARDID != null && restrictionPredicate.Invoke(x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER)) &&
                    (x.AWARDID != null && restrictionPredicate.Invoke(x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER) ||
                    x.OPTIONID != null && restrictionPredicate.Invoke(x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER)));
            }
            var transferList = QueryTransfersList(companyId, 1000, 1, predicate, grantId, null, "transactionId", true);
            return transferList;
        }

        [Trace]
        public TransferDetails GetTransferDetails(int companyId, int transactionId)
        {
            var predicate = PredicateBuilder.True<EMS_GRANT_TRANSFER>();
            predicate = predicate.And(x => x.TRANSACTIONID == transactionId);
            predicate = predicate.And(x => x.COMPANYID == companyId);

            var transferDetail = QueryTransferDetails(companyId, predicate, transactionId);
            return transferDetail;
        }

        [Trace]
        public List<TransferDetails> GetTransfersList(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "TRANSFERID", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<EMS_GRANT_TRANSFER>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            if (filters != null)
            {
                var filterPredicate = BuildTransfersListFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }
            if (restrictionPredicate != null && !(restrictionPredicate.Body is ConstantExpression constant && constant.Value is true))
            {
                predicate = predicate.And(x => (x.PARENTOPTIONID != null && restrictionPredicate.Invoke(x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER) ||
                    x.PARENTAWARDID != null && restrictionPredicate.Invoke(x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER)) &&
                    (x.AWARDID != null && restrictionPredicate.Invoke(x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER) ||
                    x.OPTIONID != null && restrictionPredicate.Invoke(x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER)));
            }
            var transferDetail = QueryTransfersList(companyId, pageSize, page, predicate, null, null, sortColumn, sortDescending);
            return transferDetail;
        }

        [Trace]
        public int GetTransfersListCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<EMS_GRANT_TRANSFER>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            if (filters != null)
            {
                var filterPredicate = BuildTransfersListFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }
            if (restrictionPredicate != null && !(restrictionPredicate.Body is ConstantExpression constant && constant.Value is true))
            {
                predicate = predicate.And(x => (x.PARENTOPTIONID != null && restrictionPredicate.Invoke(x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER) ||
                    x.PARENTAWARDID != null && restrictionPredicate.Invoke(x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER)) &&
                    (x.AWARDID != null && restrictionPredicate.Invoke(x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER) ||
                    x.OPTIONID != null && restrictionPredicate.Invoke(x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER)));
            }
            var count = context.EMS_GRANT_TRANSFERS.AsExpandable().Where(predicate)
                .Select(e => true).AsEnumerable().Count();

            return count;
        }

        [Trace]
        private TransferDetails QueryTransferDetails(int companyId, Expression<Func<EMS_GRANT_TRANSFER, bool>> predicate, int? transactionId = null)
        {
            var asOfDate = DateTime.Now.Date;
            var badExerCodes = new[] { "M", "P", "C" };
            var transferDetails = new TransferDetails();

            var entities = context.EMS_GRANT_TRANSFERS
                .AsExpandable()
                .Where(predicate)
                .Include(t => t.EMS_TRANSFER_VESTING_SEGMENTS)
                .Select(x => new
                {
                    TransferId = x.TRANSFERID,
                    TransactionId = x.TRANSACTIONID,
                    SharesTransferred = x.SHARESTRANSFERRED,
                    TotalSharesTransferred = x.TOTALSHARESTRANSFERRED,
                    DividendsTransferred = x.DIVIDENDSTRANSFERRED,
                    TotalDividendsTransferred = x.TOTALDIVIDENDSTRANSFERRED,
                    TransferDate = x.TRANSFERDATE,
                    TransferReason = x.TRANSFERREASON,
                    TransferType = x.TRANSFERTYPE,
                    ParentOptionId = x.PARENTOPTIONID,
                    ChildOptionId = x.OPTIONID,
                    ParentAwardId = x.PARENTAWARDID,
                    ChildAwardId = x.AWARDID,
                    VestingSegmentTransferDetails = x.EMS_TRANSFER_VESTING_SEGMENTS,
                    ParentGrant = new AwardAndOption()
                    {
                        Id = x.PARENTOPTIONID != null
                                ? (int)x.PARENT_OPTION_GRANT.GRANTID
                                : (int)x.PARENT_AWARD_GRANT.RSAWARDID,
                        AwardType = x.PARENTOPTIONID != null
                                ? x.PARENT_OPTION_GRANT.OPTIONTYPECODE
                                : x.PARENT_AWARD_GRANT.RESTRICTEDSTOCKTYPECODE,
                        CompanyId = x.PARENTOPTIONID != null
                                ? x.PARENT_OPTION_GRANT.COMPANYID
                                : x.PARENT_AWARD_GRANT.COMPANYID,
                        AwardNumber = x.PARENTOPTIONID != null
                                ? x.PARENT_OPTION_GRANT.GRANTNUMBER
                                : x.PARENT_AWARD_GRANT.AWARDNUMBER,
                        SharesGranted = x.PARENTOPTIONID != null
                                ? x.PARENT_OPTION_GRANT.SHARESGRANTED
                                : x.PARENT_AWARD_GRANT.SHARESORUNITSISSUED,
                        ShareBalance = x.PARENTOPTIONID != null
                                ? OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.PARENTOPTIONID.Value, asOfDate)
                                : OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.PARENTAWARDID.Value, asOfDate),
                        GrantDate = x.PARENTOPTIONID != null
                                ? x.PARENT_OPTION_GRANT.GRANTDATE ?? DateTime.MinValue
                                : x.PARENT_AWARD_GRANT.AWARDDATE ?? DateTime.MinValue,
                        PerfAwardTypeCode = x.PARENTAWARDID != null
                                ? x.PARENT_AWARD_GRANT.PERFAWARDTYPEID
                                : (decimal?)null,
                        AutoGenerated = x.PARENTOPTIONID != null
                                ? false
                                : context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.PARENT_AWARD_GRANT.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "Y",
                        CancelledShares = x.PARENTOPTIONID != null
                                ? OracleFunctions.F_WRAP_OPTION_SHARES_CANCELLED(x.PARENTOPTIONID.Value, asOfDate, "ALL")
                                : OracleFunctions.F_EMS_RS_GET_SHARES_FORF(x.PARENTAWARDID.Value, x.PARENT_AWARD_GRANT.AWARDDATE.Value, asOfDate),
                        ExercisedShares = x.PARENTOPTIONID != null
                                ? (decimal?)x.PARENT_OPTION_GRANT.BS__EMS_STOCK_OPTION_EXERCISE.Where(y => !badExerCodes.Contains(y.STATUS) && y.TRANSCODE == "EXER" && y.EXERCISEDATE <= asOfDate).Sum(y => y.SHARESEXERCISED)
                                : (decimal?)null,
                        EquityHolder = x.PARENTOPTIONID != null ? new EquityHolder()
                        {
                            FirstName = x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.FIRSTNAME,
                            MiddleName = x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.MIDDLENAME,
                            LastName = x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.LASTNAME,
                            OwnerName = x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.OWNERNAME,
                            EquityHolderCode = x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                            NickName = x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.NICKNAME,
                        } : new EquityHolder()
                        {
                            FirstName = x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.FIRSTNAME,
                            MiddleName = x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.MIDDLENAME,
                            LastName = x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.LASTNAME,
                            OwnerName = x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.OWNERNAME,
                            EquityHolderCode = x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                            NickName = x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.NICKNAME,
                        }
                    },
                    ChildGrant = new AwardAndOption()
                    {
                        Id = x.OPTIONID != null
                                ? (int)x.CHILD_OPTION_GRANT.GRANTID
                                : (int)x.CHILD_AWARD_GRANT.RSAWARDID,
                        AwardType = x.OPTIONID != null
                                ? x.CHILD_OPTION_GRANT.OPTIONTYPECODE
                                : x.CHILD_AWARD_GRANT.RESTRICTEDSTOCKTYPECODE,
                        CompanyId = x.OPTIONID != null
                                ? x.CHILD_OPTION_GRANT.COMPANYID
                                : x.CHILD_AWARD_GRANT.COMPANYID,
                        AwardNumber = x.OPTIONID != null
                                ? x.CHILD_OPTION_GRANT.GRANTNUMBER :
                                x.CHILD_AWARD_GRANT.AWARDNUMBER,
                        SharesGranted = x.OPTIONID != null
                                ? x.CHILD_OPTION_GRANT.SHARESGRANTED
                                : x.CHILD_AWARD_GRANT.SHARESORUNITSISSUED,
                        ShareBalance = x.OPTIONID != null
                                ? OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.OPTIONID.Value, asOfDate)
                                : OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.AWARDID.Value, asOfDate),
                        GrantDate = x.OPTIONID != null
                                ? x.CHILD_OPTION_GRANT.GRANTDATE ?? DateTime.MinValue
                                : x.CHILD_AWARD_GRANT.AWARDDATE ?? DateTime.MinValue,
                        PerfAwardTypeCode = x.AWARDID != null
                                ? x.CHILD_AWARD_GRANT.PERFAWARDTYPEID
                                : (decimal?)null,
                        AutoGenerated = x.OPTIONID != null
                                ? false
                                : context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == x.CHILD_AWARD_GRANT.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == "Y",
                        CancelledShares = x.OPTIONID != null
                                ? OracleFunctions.F_WRAP_OPTION_SHARES_CANCELLED(x.OPTIONID.Value, asOfDate, "ALL")
                                : OracleFunctions.F_EMS_RS_GET_SHARES_FORF(x.AWARDID.Value, x.CHILD_AWARD_GRANT.AWARDDATE.Value, asOfDate),
                        ExercisedShares = x.OPTIONID != null
                                ? (decimal?)x.CHILD_OPTION_GRANT.BS__EMS_STOCK_OPTION_EXERCISE.Where(y => !badExerCodes.Contains(y.STATUS) && y.TRANSCODE == "EXER" && y.EXERCISEDATE <= asOfDate).Sum(y => y.SHARESEXERCISED)
                                : (decimal?)null,
                        EquityHolder = x.OPTIONID != null ? new EquityHolder()
                        {
                            FirstName = x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.FIRSTNAME,
                            MiddleName = x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.MIDDLENAME,
                            LastName = x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.LASTNAME,
                            OwnerName = x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.OWNERNAME,
                            EquityHolderCode = x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                            NickName = x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.NICKNAME,
                        } : new EquityHolder()
                        {
                            FirstName = x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.FIRSTNAME,
                            MiddleName = x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.MIDDLENAME,
                            LastName = x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.LASTNAME,
                            OwnerName = x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.OWNERNAME,
                            EquityHolderCode = x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                            NickName = x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.NICKNAME,
                        }
                    },
                })
                .OrderBy(x => x.TransferId);

            var materializedEntities = entities.ToList();
            var childGrants = new List<ChildTransferDetails>();
            var awardTranslator = new AwardEnumTranslator();
            var awardOptionFactory = new AwardOptionFactory();
            var baseDataEntity = materializedEntities.FirstOrDefault();
            if (baseDataEntity != null)
            {
                transferDetails.TransferId = baseDataEntity.TransferId;
                transferDetails.TransactionId = baseDataEntity.TransactionId;
                transferDetails.TransferData = new TransferData
                {
                    SharesTransferred = baseDataEntity.TotalSharesTransferred,
                    DividendsTransferred = baseDataEntity.TotalDividendsTransferred,
                    TransferDate = baseDataEntity.TransferDate,
                    TransferReason = baseDataEntity.TransferReason,
                    ParentAwardId = baseDataEntity.ParentAwardId,
                    ParentOptionId = baseDataEntity.ParentOptionId,
                    AwardId = baseDataEntity.ChildAwardId,
                    OptionId = baseDataEntity.ChildOptionId,
                    TransferType = baseDataEntity.TransferType.Trim() == "Full" ? true : false,
                };

                var parentPerfAwardType = awardTranslator.TranslatePerformanceAwardType(baseDataEntity.ParentGrant.PerfAwardTypeCode.ToInt());
                var parentAwardType = awardTranslator.TranslateAwardType(baseDataEntity.ParentGrant.AwardType);
                IAward parentAward = awardOptionFactory.Construct(parentAwardType, parentPerfAwardType, baseDataEntity.ParentGrant.AutoGenerated);

                parentAward.Id = baseDataEntity.ParentGrant.Id.ToInt();
                parentAward.AwardNumber = baseDataEntity.ParentGrant.AwardNumber;
                parentAward.CompanyId = baseDataEntity.ParentGrant.CompanyId.ToInt();
                parentAward.EquityHolder.FirstName = baseDataEntity.ParentGrant.EquityHolder.FirstName ?? "";
                parentAward.EquityHolder.MiddleName = baseDataEntity.ParentGrant.EquityHolder.MiddleName ?? "";
                parentAward.EquityHolder.LastName = baseDataEntity.ParentGrant.EquityHolder.LastName ?? "";
                parentAward.EquityHolder.EquityHolderCode = baseDataEntity.ParentGrant.EquityHolder.EquityHolderCode ?? "";
                parentAward.EquityHolder.OwnerName = baseDataEntity.ParentGrant.EquityHolder.OwnerName ?? "";
                parentAward.ShareBalance = baseDataEntity.ParentGrant.ShareBalance.ToDecimal();
                parentAward.CancelledShares = baseDataEntity.ParentGrant.CancelledShares;
                parentAward.GrantDate = baseDataEntity.ParentGrant.GrantDate;

                var stockOption = parentAward as IStockOption;
                var restrictedAward = parentAward as IRestrictedAward;
                var perfOption = parentAward as IPerformanceStockOption;
                var perfAward = parentAward as IPerformanceRestrictedAward;
                var piuAward = parentAward as IProfitInterest;
                if (stockOption != null)
                {
                    stockOption.SharesGranted = baseDataEntity.ParentGrant.SharesGranted.ToDecimal();
                    stockOption.ShareBalance = Math.Max(0, stockOption.SharesGranted - stockOption.CancelledShares - baseDataEntity.ParentGrant.ExercisedShares.ToDecimal());
                }
                if (restrictedAward != null)
                {
                    restrictedAward.SharesGranted = baseDataEntity.ParentGrant.SharesGranted.ToDecimal();
                }
                if (perfOption != null)
                {
                    perfOption.TargetSharesGranted = baseDataEntity.ParentGrant.TargetSharesGranted;
                    perfOption.ShareBalance = Math.Max(0,
                        perfOption.SharesGranted - perfOption.ExercisedShares.ToDecimal() - perfOption.CancelledShares);
                }
                if (perfAward != null)
                {
                    perfAward.TargetSharesGranted = baseDataEntity.ParentGrant.TargetSharesGranted;
                }
                if (piuAward != null)
                {
                    piuAward.PiuSharesRepurchased = baseDataEntity.ParentGrant.PiuSharesRespurchased.ToDecimal();
                }

                transferDetails.ParentGrant = parentAward;
            }

            foreach (var entity in materializedEntities)
            {
                var perfAwardType = awardTranslator.TranslatePerformanceAwardType(entity.ChildGrant.PerfAwardTypeCode.ToInt());
                var awardType = awardTranslator.TranslateAwardType(entity.ChildGrant.AwardType);
                ChildTransferDetails award = new ChildTransferDetails();

                award.Id = entity.ChildGrant.Id.ToInt();
                award.AwardNumber = entity.ChildGrant.AwardNumber;
                award.CompanyId = entity.ChildGrant.CompanyId.ToInt();
                award.EquityHolder = new EquityHolder()
                {
                    FirstName = entity.ChildGrant.EquityHolder.FirstName ?? "",
                    MiddleName = entity.ChildGrant.EquityHolder.MiddleName ?? "",
                    LastName = entity.ChildGrant.EquityHolder.LastName ?? "",
                    EquityHolderCode = entity.ChildGrant.EquityHolder.EquityHolderCode ?? "",
                    OwnerName = entity.ChildGrant.EquityHolder.OwnerName ?? ""
                };

                award.SharesVestingSchedules = new List<VestingSchedule>();
                award.DEUVestingSchedules = new List<VestingSchedule>();
                var sharesVestingSchedule = new VestingSchedule();
                var dividendsVestingSchedule = new VestingSchedule();

                foreach (var vestingSegment in entity.VestingSegmentTransferDetails)
                {
                    sharesVestingSchedule.VestingSegments.Add(new VestingScheduleSegment
                    {
                        SegmentNumber = vestingSegment.VESTINGSEGMENTID.ToInt(),
                        VestDate = vestingSegment.VESTINGDATE,
                        VestFrequency = awardTranslator.TranslateVestFrequency(vestingSegment.FREQUENCY),
                        Shares = vestingSegment.SHARESTRANSFERRED.GetValueOrDefault(),
                    });
                    dividendsVestingSchedule.VestingSegments.Add(new VestingScheduleSegment
                    {
                        SegmentNumber = vestingSegment.VESTINGSEGMENTID.ToInt(),
                        VestDate = vestingSegment.VESTINGDATE,
                        VestFrequency = awardTranslator.TranslateVestFrequency(vestingSegment.FREQUENCY),
                        Shares = vestingSegment.DIVIDENDSSHARES.GetValueOrDefault(),
                    });
                }
                award.SharesVestingSchedules.Add(sharesVestingSchedule);
                award.DEUVestingSchedules.Add(dividendsVestingSchedule);

                childGrants.Add(award);
            }
            transferDetails.ChildGrants = childGrants;

            return transferDetails;
        }

        [Trace]
        private List<TransferDetails> QueryTransfersList(int companyId, int pageSize, int page,
            Expression<Func<EMS_GRANT_TRANSFER, bool>> predicate, int? grantId = null,
            int? transactionId = null, string sortColumn = "transactionId", bool sortDescending = false)
        {
            if (restrictionPredicate != null && !(restrictionPredicate.Body is ConstantExpression constant && constant.Value is true))
            {
                predicate = predicate.And(x => (x.PARENTOPTIONID != null && restrictionPredicate.Invoke(x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER) ||
                    x.PARENTAWARDID != null && restrictionPredicate.Invoke(x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER)) &&
                    (x.AWARDID != null && restrictionPredicate.Invoke(x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER) ||
                    x.OPTIONID != null && restrictionPredicate.Invoke(x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER)));
            }
            var asOfDate = DateTime.Now.Date;
            var entities = context.EMS_GRANT_TRANSFERS
                .AsExpandable()
                .Where(predicate)
                .Select(x => new TransfersListDetails
                {
                    TransferId = x.TRANSFERID,
                    TransactionId = x.TRANSACTIONID,
                    SharesTransferred = x.SHARESTRANSFERRED,
                    TotalSharesTransferred = x.TOTALSHARESTRANSFERRED,
                    DividendsTransferred = x.DIVIDENDSTRANSFERRED,
                    TotalDividendsTransferred = x.TOTALDIVIDENDSTRANSFERRED,
                    TransferDate = x.TRANSFERDATE,
                    TransferReason = x.TRANSFERREASON,
                    ParentOptionId = x.PARENTOPTIONID,
                    ChildOptionId = x.OPTIONID,
                    ParentAwardId = x.PARENTAWARDID,
                    ChildAwardId = x.AWARDID,
                    ParentGrant = new AwardAndOption()
                    {
                        Id = x.PARENTOPTIONID != null
                                ? (int)x.PARENT_OPTION_GRANT.GRANTID
                                : (int)x.PARENT_AWARD_GRANT.RSAWARDID,
                        AwardType = x.PARENTOPTIONID != null
                                ? x.PARENT_OPTION_GRANT.OPTIONTYPECODE
                                : x.PARENT_AWARD_GRANT.RESTRICTEDSTOCKTYPECODE,
                        CompanyId = x.PARENTOPTIONID != null
                                ? x.PARENT_OPTION_GRANT.COMPANYID
                                : x.PARENT_AWARD_GRANT.COMPANYID,
                        AwardNumber = x.PARENTOPTIONID != null
                                ? x.PARENT_OPTION_GRANT.GRANTNUMBER
                                : x.PARENT_AWARD_GRANT.AWARDNUMBER,
                        ShareBalance = x.PARENTOPTIONID != null
                                ? OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.PARENT_OPTION_GRANT.GRANTID, asOfDate)
                                : OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.PARENT_AWARD_GRANT.RSAWARDID, asOfDate),
                        SharesGranted = x.PARENTOPTIONID != null
                                ? x.PARENT_OPTION_GRANT.SHARESGRANTED
                                : x.PARENT_AWARD_GRANT.SHARESORUNITSISSUED,
                        EquityHolder = x.PARENTOPTIONID != null ? new EquityHolder()
                        {
                            FirstName = x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.FIRSTNAME,
                            MiddleName = x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.MIDDLENAME,
                            LastName = x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.LASTNAME,
                            OwnerName = x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.OWNERNAME,
                            EquityHolderCode = x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                            NickName = x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.NICKNAME,
                        } : new EquityHolder()
                        {
                            FirstName = x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.FIRSTNAME,
                            MiddleName = x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.MIDDLENAME,
                            LastName = x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.LASTNAME,
                            OwnerName = x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.OWNERNAME,
                            EquityHolderCode = x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                            NickName = x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.NICKNAME,
                        }
                    },
                    ChildGrant = new AwardAndOption()
                    {
                        Id = x.OPTIONID != null
                                ? (int)x.CHILD_OPTION_GRANT.GRANTID
                                : (int)x.CHILD_AWARD_GRANT.RSAWARDID,
                        AwardType = x.OPTIONID != null
                                ? x.CHILD_OPTION_GRANT.OPTIONTYPECODE
                                : x.CHILD_AWARD_GRANT.RESTRICTEDSTOCKTYPECODE,
                        CompanyId = x.OPTIONID != null
                                ? x.CHILD_OPTION_GRANT.COMPANYID
                                : x.CHILD_AWARD_GRANT.COMPANYID,
                        AwardNumber = x.OPTIONID != null
                                ? x.CHILD_OPTION_GRANT.GRANTNUMBER :
                                x.CHILD_AWARD_GRANT.AWARDNUMBER,
                        ShareBalance = x.OPTIONID != null
                                ? OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(x.CHILD_OPTION_GRANT.GRANTID, asOfDate)
                                : OracleFunctions.F_EMS_RS_SHARE_OUTSTANDING(x.CHILD_AWARD_GRANT.RSAWARDID, asOfDate),
                        SharesGranted = x.OPTIONID != null
                                ? x.CHILD_OPTION_GRANT.SHARESGRANTED
                                : x.CHILD_AWARD_GRANT.SHARESORUNITSISSUED,
                        EquityHolder = x.OPTIONID != null ? new EquityHolder()
                        {
                            FirstName = x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.FIRSTNAME,
                            MiddleName = x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.MIDDLENAME,
                            LastName = x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.LASTNAME,
                            OwnerName = x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.OWNERNAME,
                            EquityHolderCode = x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                            NickName = x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.NICKNAME,
                        } : new EquityHolder()
                        {
                            FirstName = x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.FIRSTNAME,
                            MiddleName = x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.MIDDLENAME,
                            LastName = x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.LASTNAME,
                            OwnerName = x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.OWNERNAME,
                            EquityHolderCode = x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                            NickName = x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.NICKNAME,
                        }
                    },
                });

            entities = sortDescending
                ? entities.OrderByDescending(GetTransfersListSortExpression(sortColumn)).ThenBy(x => x.TransferId)
                : entities.OrderBy(GetTransfersListSortExpression(sortColumn)).ThenBy(x => x.TransferId);

            var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            var transferList = new List<TransferDetails>();

            foreach (var entity in materializedEntities)
            {
                var details = new TransferDetails();
                details.TransferId = entity.TransferId;
                details.TransactionId = entity.TransactionId;
                details.TransferData = new TransferData
                {
                    SharesTransferred = entity.SharesTransferred,
                    TotalSharesTransferred = entity.TotalSharesTransferred,
                    DividendsTransferred = entity.DividendsTransferred,
                    TotalDividendsTransferred = entity.TotalDividendsTransferred,
                    TransferDate = entity.TransferDate,
                    TransferReason = entity.TransferReason
                };
                details.TransferFromName = entity.ParentGrant.EquityHolder.DisplayName;
                details.TransferFromGrantNumber = entity.ParentGrant.AwardNumber;
                details.TransferFromParticipantId = entity.ParentGrant.EquityHolder.EquityHolderCode;
                details.TransferFromShares = entity.TotalSharesTransferred == 0 ? (decimal?)null : entity.TotalSharesTransferred;
                details.TransferFromDividends = entity.TotalDividendsTransferred == 0 ? (decimal?)null : entity.TotalDividendsTransferred;
                details.TransferToName = entity.ChildGrant.EquityHolder.DisplayName;
                details.TransferToGrantNumber = entity.ChildGrant.AwardNumber;
                details.TransferToParticipantId = entity.ChildGrant.EquityHolder.EquityHolderCode;
                details.TransferToShares = entity.SharesTransferred == 0 ? (decimal?)null : entity.SharesTransferred;
                details.TransferToDividends = entity.DividendsTransferred == 0 ? (decimal?)null : entity.DividendsTransferred;

                transferList.Add(details);
            }

            return transferList;
        }

        [Trace]
        private Expression<Func<EMS_GRANT_TRANSFER, bool>> BuildTransfersListFilterPredicate(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<EMS_GRANT_TRANSFER>();

            if (filters.ContainsKey("transactionId") && filters["transactionId"].Count > 0)
            {
                var searchItems = filters["transactionId"].Select(x => x.ToString()).ToList();
                predicate = predicate.And(x => searchItems.Any(searchItem => x.TRANSACTIONID.ToString().Contains(searchItem)));
            }
            if (filters.ContainsKey("transferId") && filters["transferId"].Count > 0)
            {
                var searchItems = filters["transferId"].Select(x => x.ToString()).ToList();
                predicate = predicate.And(x => searchItems.Any(searchItem => x.TRANSFERID.ToString().Contains(searchItem)));
            }
            if (filters.ContainsKey("transferFromName") && filters["transferFromName"].Count > 0)
            {
                var searchItem = filters["transferFromName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => ((string.IsNullOrEmpty(x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.OWNERNAME)
                                        && (x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem)
                                        || x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem)
                                        || x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.MIDDLENAME.ToLower().Contains(searchItem)))
                                        || (!string.IsNullOrEmpty(x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.OWNERNAME)
                                        && x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem)))
                                        || ((string.IsNullOrEmpty(x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.OWNERNAME)
                                        && (x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem)
                                        || x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem)
                                        || x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.MIDDLENAME.ToLower().Contains(searchItem)))
                                        || (!string.IsNullOrEmpty(x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.OWNERNAME)
                                        && x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem))));
            }
            if (filters.ContainsKey("transferFromParticipantId") && filters["transferFromParticipantId"].Count > 0)
            {
                var searchItem = filters["transferFromParticipantId"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => (!string.IsNullOrEmpty(x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE)
                                        && x.PARENT_AWARD_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem))
                                        || (!string.IsNullOrEmpty(x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE)
                                        && x.PARENT_OPTION_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem)));
            }
            if (filters.ContainsKey("transferFromGrantNumber") && filters["transferFromGrantNumber"].Count > 0)
            {
                var searchItem = filters["transferFromGrantNumber"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => (!string.IsNullOrEmpty(x.PARENT_AWARD_GRANT.AWARDNUMBER)
                                        && x.PARENT_AWARD_GRANT.AWARDNUMBER.ToLower().Contains(searchItem))
                                        || (!string.IsNullOrEmpty(x.PARENT_OPTION_GRANT.GRANTNUMBER)
                                        && x.PARENT_OPTION_GRANT.GRANTNUMBER.ToLower().Contains(searchItem)));
            }
            if (filters.ContainsKey("transferFromShares") && filters["transferFromShares"].Count > 0)
            {
                var searchItem = filters["transferFromShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.TOTALSHARESTRANSFERRED == searchItem);
            }
            if (filters.ContainsKey("transferFromDividends") && filters["transferFromDividends"].Count > 0)
            {
                var searchItem = filters["transferFromDividends"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.TOTALDIVIDENDSTRANSFERRED == searchItem);
            }

            if (filters.ContainsKey("transferToName") && filters["transferToName"].Count > 0)
            {
                var searchItem = filters["transferToName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => ((string.IsNullOrEmpty(x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.OWNERNAME)
                                        && (x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem)
                                        || x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem)
                                        || x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.MIDDLENAME.ToLower().Contains(searchItem)))
                                        || (!string.IsNullOrEmpty(x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.OWNERNAME)
                                        && x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem)))
                                        || ((string.IsNullOrEmpty(x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.OWNERNAME)
                                        && (x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.FIRSTNAME.ToLower().Contains(searchItem)
                                        || x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.LASTNAME.ToLower().Contains(searchItem)
                                        || x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.MIDDLENAME.ToLower().Contains(searchItem)))
                                        || (!string.IsNullOrEmpty(x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.OWNERNAME)
                                        && x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.OWNERNAME.ToLower().Contains(searchItem))));
            }
            if (filters.ContainsKey("transferToParticipantId") && filters["transferToParticipantId"].Count > 0)
            {
                var searchItem = filters["transferToParticipantId"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => (!string.IsNullOrEmpty(x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE)
                                        && x.CHILD_AWARD_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem))
                                        || (!string.IsNullOrEmpty(x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE)
                                        && x.CHILD_OPTION_GRANT.EMS_EQUITYHOLDER.EQUITYHOLDERCODE.ToLower().Contains(searchItem)));
            }
            if (filters.ContainsKey("transferToGrantNumber") && filters["transferToGrantNumber"].Count > 0)
            {
                var searchItem = filters["transferToGrantNumber"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => (!string.IsNullOrEmpty(x.CHILD_AWARD_GRANT.AWARDNUMBER)
                                        && x.CHILD_AWARD_GRANT.AWARDNUMBER.ToLower().Contains(searchItem))
                                        || (!string.IsNullOrEmpty(x.CHILD_OPTION_GRANT.GRANTNUMBER)
                                        && x.CHILD_OPTION_GRANT.GRANTNUMBER.ToLower().Contains(searchItem)));
            }
            if (filters.ContainsKey("transferToShares") && filters["transferToShares"].Count > 0)
            {
                var searchItem = filters["transferToShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.SHARESTRANSFERRED == searchItem);
            }
            if (filters.ContainsKey("transferToDividends") && filters["transferToDividends"].Count > 0)
            {
                var searchItem = filters["transferToDividends"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.DIVIDENDSTRANSFERRED == searchItem);
            }

            return predicate;
        }

        [Trace]
        private Expression<Func<TransfersListDetails, object>> GetTransfersListSortExpression(string sortCol)
        {
            Expression<Func<TransfersListDetails, object>> sortExpression = x => new { x.TransactionId };

            if (sortCol == "transactionId")
            {
                sortExpression = x => new { x.TransactionId };
            }
            if (sortCol == "transferId")
            {
                sortExpression = x => new { x.TransferId };
            }
            if (sortCol == "transferFromName")
            {
                sortExpression = x => new { x.ParentGrant.EquityHolder.LastName };
            }
            if (sortCol == "transferFromParticipantId")
            {
                sortExpression = x => new { x.ParentGrant.EquityHolder.EquityHolderCode };
            }
            if (sortCol == "transferFromGrantNumber")
            {
                sortExpression = x => new { x.ParentGrant.AwardNumber };
            }
            if (sortCol == "transferFromShares")
            {
                sortExpression = x => new { x.TotalSharesTransferred };
            }
            if (sortCol == "transferFromDividends")
            {
                sortExpression = x => new { x.TotalDividendsTransferred };
            }

            if (sortCol == "transferToName")
            {
                sortExpression = x => new { x.ChildGrant.EquityHolder.LastName };
            }
            if (sortCol == "transferToParticipantId")
            {
                sortExpression = x => new { x.ChildGrant.EquityHolder.EquityHolderCode };
            }
            if (sortCol == "transferToGrantNumber")
            {
                sortExpression = x => new { x.ChildGrant.AwardNumber };
            }
            if (sortCol == "transferToShares")
            {
                sortExpression = x => new { x.SharesTransferred };
            }
            if (sortCol == "transferToDividends")
            {
                sortExpression = x => new { x.DividendsTransferred };
            }

            return sortExpression;
        }


        #endregion
    }
}

