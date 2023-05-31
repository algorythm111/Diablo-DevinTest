using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Brokers.Enums;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Brokers;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.Entity;
using Oracle.ManagedDataAccess.Client;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class BrokerRepository : SessionInfoRepository, IBrokerRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<BrokerRepository>();

        public BrokerRepository(IOracleContext databaseContext)
            : base(databaseContext)
        {
        }

        [Transaction]
        public List<Broker> GetBrokers()
        {
            return QueryBrokers();
        }

        [Transaction]
        public List<CompanyBrokerSettings> GetAvailableBrokerSettings(int companyId, int? brokerId)
        {
            return QueryCompanyBrokers(brokerId, companyId);
        }

        [Transaction]
        public Advisor GetAdvisorById(int advisorId)
        {
            var entity = context.BS__EMS_USERS.Where(x => x.USERID == advisorId).Select(x => new
            {
                x.BS__EMS_CONTACT_INFO.FIRSTNAME,
                x.BS__EMS_CONTACT_INFO.LASTNAME,
                x.BS__EMS_CONTACT_INFO.MIDDLEINITIAL,
                x.BS__EMS_CONTACT_INFO.PROFESSIONALDESIGNATION,
                x.BS__EMS_CONTACT_INFO.OFFICEPHONE
            }).FirstOrDefault();
            var advisor = new Advisor();
            if (entity != null)
            {
                advisor.Id = advisorId;
                advisor.FirstName = entity.FIRSTNAME;
                advisor.LastName = entity.LASTNAME;
                advisor.MiddleName = entity.MIDDLEINITIAL;
                advisor.ProfessionalDesignation = entity.PROFESSIONALDESIGNATION;
                advisor.PhoneNumber = entity.OFFICEPHONE;
            }
            return advisor;
        }

        [Transaction]
        public CompanyBrokerSettings GetCompanyBrokerSettings(int brokerId, int? companyId = null, bool? forceLoad = false)
        {
            var companyBroker = QueryCompanyBrokers(brokerId, companyId).FirstOrDefault();
            if (companyBroker != null) return companyBroker;

            if (forceLoad.HasValue && forceLoad.Value)
            {
                return new CompanyBrokerSettings()
                {
                    Id = 0,
                    BrokerId = brokerId,
                    CompanyId = companyId ?? 0,
                    BrokerName =
                        context.EMS_BROKERS.Where(x => x.BROKERID == brokerId).Max(x => x.BS__EMS_COMPANY.COMPANYNAME),
                    SupportFixSellAll = true,
                    CalculateSECSection31Fee = true,
                    BrokerFees = GetTransactionFees()
                };
            }
            return new CompanyBrokerSettings();
        }

        [Transaction]
        public Broker GetBrokerById(int brokerId)
        {
            return QueryBrokers(brokerId).FirstOrDefault() ?? new Broker();
        }

        [Transaction]
        public BrokerRelation GetBrokerRelation(int companyId) //Attempt to isolate a broker ID
        {
            var relation = new BrokerRelation();
            if (companyId > 0)
            {
                var brokerIds = context.EMS_COMPANY_BROKERS.Where(x => x.COMPANYID == companyId).Select(x => x.BROKERID).Distinct().ToList();
                if (brokerIds.Count > 1)
                {
                    Log.Warning("Company has multiple broker relationships in the ems_company_broker table (CompanyId: {CompanyId})", companyId);
                }
                relation.FixBrokerId = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == companyId)?.COMPANYDEDICATEDFIXBROKER?.ToInt();
                var trans = new ConnectorEnumTranslator();
                string connectorTypeCode = trans.TranslateConnectorType(ConnectorType.Broker);
                var connectors = context.EMS_CONNECTOR_COMPANY.Where(x => (x.COMPANYID == companyId) && (x.EMS_CONNECTOR != null) && (x.EMS_CONNECTOR.CONNECTORID > 0)
                    && (x.EMS_CONNECTOR.EMS_CONNECTOR_TYPE != null) && (x.EMS_CONNECTOR.EMS_CONNECTOR_TYPE.CONNECTORTYPECODE != null)
                    && x.EMS_CONNECTOR.EMS_CONNECTOR_TYPE.CONNECTORTYPECODE.Equals(connectorTypeCode)).Select(x => x.EMS_CONNECTOR).Distinct().ToList();
                if (connectors.Count == 0)
                {
                    if (relation.FixBrokerId.HasValue)
                    {
                        if (brokerIds.Any(x => x == relation.FixBrokerId.Value))
                        {
                            //Fix broker is also in the list of brokers for ems_company_broker
                            relation.DefaultBrokerId = brokerIds.Single(x => x == relation.FixBrokerId.Value).ToInt();
                        }
                        else
                        {
                            Log.Warning("Company's dedicated fix broker is not associated to the company in the ems_company_broker table (CompanyId: {CompanyId}, CompanyDedicatedFixBroker: {CompanyDedicatedFixBrokerId}", companyId, relation.FixBrokerId.Value);
                        }
                    }
                    else if (brokerIds.Count == 1)
                    {
                        relation.DefaultBrokerId = brokerIds[0].ToInt();
                    }
                    else if (brokerIds.Count > 1)
                    {
                        throw new InvalidOperationException(
                            $"Unable to determine broker relations. Company only has relations in the ems_company_broker table and multiple relations found (CompanyId: {companyId}).");
                    }
                }
                else if (connectors.Count == 1)
                {
                    var connector = connectors[0];
                    relation.ConnectorId = connector.CONNECTORID.ToInt();
                    var connectorCompanyId = connector.COMPANYID.ToInt();
                    if (brokerIds.Contains(connectorCompanyId))
                    {
                        if (relation.FixBrokerId.HasValue)
                        {
                            if (relation.FixBrokerId.Value == connectorCompanyId)
                            {
                                //Broker connector company ID matches the fix broker ID is in the list of brokers from ems_company_broker
                                relation.DefaultBrokerId = connectorCompanyId;
                            }
                            else
                            {
                                Log.Warning("Company\'s broker connector does not match the dedicated fix broker (CompanyId: {CompanyId}, ConnectorId: {RelationConnectorId}, CompanyDedicatedFixBroker: {CompanyDedicatedFixBrokerId})", companyId, relation.ConnectorId.Value, relation.FixBrokerId.Value);
                            }
                        }
                        else
                        {
                            //Broker connector company ID is in the list of brokers from ems_company_broker
                            relation.DefaultBrokerId = connectorCompanyId;
                        }
                    }
                    else
                    {
                        Log.Warning("Company\'s broker connector is not associated to the company in the ems_company_broker table (CompanyId: {CompanyId}, ConnectorId: {RelationConnectorId}", companyId, relation.ConnectorId.Value);
                    }
                }
                else
                {
                    Log.Warning("Company has multiple broker connectors (CompanyId: {CompanyId})", companyId);
                    var intersection = brokerIds.Intersect(connectors.Select(x => x.COMPANYID)).ToList();
                    if ((intersection.Count == 1))
                    {
                        var id = intersection[0].ToInt();
                        //One record exists in common between the list of connectors and the list of brokers from ems_company_broker
                        relation.ConnectorId = connectors.FirstOrDefault(x => x.COMPANYID == id)?.CONNECTORID.ToInt();
                        if (relation.FixBrokerId.HasValue)
                        {
                            if (relation.FixBrokerId.Value == id)
                            {
                                //Broker connector company ID matches the fix broker ID is in the list of brokers from ems_company_broker
                                relation.DefaultBrokerId = id;
                            }
                            else
                            {
                                Log.Warning("Company's broker connector does not match the dedicated fix broker (CompanyId: {CompanyId}, ConnectorId: {ConnectorId}, CompanyDedicatedFixBroker: {CompanyDedicatedFixBrokerId})",
                                    companyId, relation.ConnectorId.HasValue ? relation.ConnectorId.Value.ToString() : "null", relation.FixBrokerId.Value);
                            }
                        }
                        else
                        {
                            //Broker connector company ID is in the list of brokers from ems_company_broker
                            relation.DefaultBrokerId = id;
                        }
                    }
                    else if (intersection.Count > 1)
                    {
                        if (relation.FixBrokerId.HasValue)
                        {
                            if (intersection.Contains(relation.FixBrokerId.Value))
                            {
                                //Fix broker ID is in the list of intersecting connectors and brokers from ems_company_broker
                                relation.ConnectorId = connectors.FirstOrDefault(x => x.COMPANYID == relation.FixBrokerId.Value)?.CONNECTORID.ToInt();
                                relation.DefaultBrokerId = relation.FixBrokerId.Value;
                            }
                            else
                            {
                                Log.Warning("Company's dedicated fix broker does not match any of the multiple broker connectors found (CompanyId: {CompanyId}, CompanyDedicatedFixBroker: {CompanyDedicatedFixBrokerId})",
                                    companyId, relation.FixBrokerId.Value);
                            }
                        }
                    }
                }
            }
            return relation;
        }

        [Transaction]
        public EquityHolderAccountAndAdvisorId GetAccountNumberAndAdvisorId(int brokerId, decimal equityHolderId)
        {
            // Get AccountNumber and advisorid from ems_participant_advisor
            // using brokerid and equityholderid
            var pa1 = new OracleParameter("EQUITYHOLDERID", equityHolderId);
            var pa2 = new OracleParameter("BROKERID", brokerId);
            var parameters = new object[] { pa1, pa2 };
            EquityHolderAccountAndAdvisorId account =
                context.Database.SqlQuery<EquityHolderAccountAndAdvisorId>(
                    @"select f_decrypt(pa.accountnumber) AccountNumber, AdvisorId  
                        from ems_participant_advisor pa  
                       where pa.equityholderid = :EQUITYHOLDERID 
                         and pa.brokerid = :BROKERID",
                    parameters).FirstOrDefault();

            return account ?? new EquityHolderAccountAndAdvisorId();
        }

        [Transaction]
        public int GetBrokerId(int companyId)
        {
            var brokerRelation = this.GetBrokerRelation(companyId);
            var brokerId = brokerRelation.DefaultBrokerId.GetValueOrDefault(brokerRelation.FixBrokerId.GetValueOrDefault());
            return brokerId;
        }

        [Trace]
        private List<Broker> QueryBrokers(int? brokerId = null)
        {
            var predicate = PredicateBuilder.True<EMS_BROKER>();
            if (brokerId.HasValue) predicate = predicate.And(x => x.BROKERID == brokerId.Value);

            var entities = context.EMS_BROKERS.AsExpandable().Where(predicate).Select(b => new Broker()
            {
                Id = (int)b.BROKERID,
                CorporateBrokerageId = (int)(b.CORPORATEBROKERAGEID ?? 0),
                CorporateOrBranchFlag = b.CORPORATEORBRANCHFLAG
            });
            return entities.ToList();
        }

        [Trace]
        private List<CompanyBrokerSettings> QueryCompanyBrokers(int? brokerId = null, int? companyId = null)
        {
            //setup translator
            var translator = new TierScheduleTypeEnumTranslator();
            string commisssionTierTypeString = translator.TranslateTierScheduleType(TierScheduleType.Commission);
            EMS_TIER_SCHEDULE_TYPE tierType = context.EMS_TIER_SCHEDULE_TYPES.Where(t => t.TIERTYPECODE == commisssionTierTypeString).FirstOrDefault();

            var predicate = PredicateBuilder.True<EMS_COMPANY_BROKER>();
            if (brokerId.HasValue) predicate = predicate.And(x => x.BROKERID == brokerId.Value);
            if (companyId.HasValue) predicate = predicate.And(x => x.COMPANYID == companyId.Value);

            var entities = context.EMS_COMPANY_BROKERS.AsExpandable().Where(predicate).Select(b => new
            {
                Id = b.COMPANYBROKERID,
                BrokerId = b.BROKERID,
                CompanyId = b.COMPANYID,
                BrokerName = context.BS__EMS_COMPANIES.Where(c => c.COMPANYID == b.BROKERID).Max(c => c.COMPANYNAME),
                DWACEligible = b.DWACELIGIBLEFLAG,
                DWACNumber = b.DWACNUMBER,
                DWACRequestTiming = b.DWACREQUESTTIMING,
                MaxValueAllowedForFix = b.MAXVALUEFIXTRANSACTION,
                ShareOrDollarAmountCode = b.SHAREORDOLLARAMOUNTCODE,
                CommissionBasis = b.COMMISSIONBASIS,
                ProrateCommissionOnPartialFill = b.PRORATECOMMISSIONONPARTIALFILL,
                MinimumCommissionAmount = b.MINIMUMCOMMISSIONAMOUNT,
                MaximumCommissionAmount = b.MAXIMUMCOMMISSIONAMOUNT,
                CalculateSECSection31Fee = b.SECFEEFLAG,
                GTCLimitOrderSupported = b.GTCLIMITORDERSUPPORTEDFLAG,
                DayLimitOrdersSupported = b.DAYLIMITORDERSUPPORTEDFLAG,
                GTCMonthsToExpire = b.GTCMONTHSUNTILEXPIRE,
                GTCDaysToExpire = b.GTCDAYSUNTILEXPIRE,
                SupportFixSellAll = b.SUPPORTFIXSELLALLFLAG,
                SupportFixSellRemaining = b.SUPPORTFIXSELLREMAININGFLAG,
                SupportFixSellToCover = b.SUPPORTFIXSELLTOCOVERFLAG,

                ChgMarginInterestSale = b.CHGMARGININTERESTSALEFLAG,
                ChgMarginInterestNonSale = b.CHGMARGININTERESTNONSALEFLAG,

                SupportMinPriceIncrementFlag = b.SUPPORTMINPRICEINCREMENTFLAG,
                MinPriceIncrement = b.MINPRICEINCREMENT,
                MinPriceIncrementErrorMsg = b.MINPRICEINCREMENTERRORMSG,
                FacilitationAccountNbr = b.FACILITATIONACCOUNTNBR,
                StopFixExpireLimitCancelOrdMsg = b.STOPFIXEXPIRELIMITCANCELORDMSG,

                //LimitPriceChange = b.EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD.
                NonSection16DefaultBroker = b.EMS_COMP_BROKER_REL_SETTING.Where(rs => rs.BROKERPARTICIPANTGROUPID == 1).Max(rs => rs.DEFAULTBROKER),
                NonSection16DedicatedFixBroker = b.EMS_COMP_BROKER_REL_SETTING.Where(rs => rs.BROKERPARTICIPANTGROUPID == 1).Max(rs => rs.FIXTRANSACTIONBROKER),
                NonSection16FAFacilitatesSDS = b.EMS_COMP_BROKER_REL_SETTING.Where(rs => rs.BROKERPARTICIPANTGROUPID == 1).Max(rs => rs.FAFACILITATESSDSEXERCISE),
                NonSection16FAFacilitatesNonSDS = b.EMS_COMP_BROKER_REL_SETTING.Where(rs => rs.BROKERPARTICIPANTGROUPID == 1).Max(rs => rs.FAFACILITATESNONSDSEXERCISE),
                NonSection16BrokerSDS = b.EMS_COMP_BROKER_REL_SETTING.Where(rs => rs.BROKERPARTICIPANTGROUPID == 1).Max(rs => rs.CSRFACILITATESSDSEXERCISE),
                NonSection16BrokerNonSDS = b.EMS_COMP_BROKER_REL_SETTING.Where(rs => rs.BROKERPARTICIPANTGROUPID == 1).Max(rs => rs.CSRFACILITATESNONSDSEXERCISE),

                Section16DefaultBroker = b.EMS_COMP_BROKER_REL_SETTING.Where(rs => rs.BROKERPARTICIPANTGROUPID == 2).Max(rs => rs.DEFAULTBROKER),
                Section16DedicatedFixBroker = b.EMS_COMP_BROKER_REL_SETTING.Where(rs => rs.BROKERPARTICIPANTGROUPID == 2).Max(rs => rs.FIXTRANSACTIONBROKER),
                Section16FAFacilitatesSDS = b.EMS_COMP_BROKER_REL_SETTING.Where(rs => rs.BROKERPARTICIPANTGROUPID == 2).Max(rs => rs.FAFACILITATESSDSEXERCISE),
                Section16FAFacilitatesNonSDS = b.EMS_COMP_BROKER_REL_SETTING.Where(rs => rs.BROKERPARTICIPANTGROUPID == 2).Max(rs => rs.FAFACILITATESNONSDSEXERCISE),
                Section16BrokerSDS = b.EMS_COMP_BROKER_REL_SETTING.Where(rs => rs.BROKERPARTICIPANTGROUPID == 2).Max(rs => rs.CSRFACILITATESSDSEXERCISE),
                Section16BrokerNonSDS = b.EMS_COMP_BROKER_REL_SETTING.Where(rs => rs.BROKERPARTICIPANTGROUPID == 2).Max(rs => rs.CSRFACILITATESNONSDSEXERCISE),

                StcBufferAmmount = b.STCBUFFERAMOUNT,
                RequireSamePaymentMethod = b.REQUIRESAMEPAYMENTMETHOD
            }).ToList();

            var brokers = new List<CompanyBrokerSettings>();
            foreach (var entity in entities)
            {
                var broker = new CompanyBrokerSettings
                {
                    Id = entity.Id.ToInt(),
                    BrokerId = entity.BrokerId.ToInt(),
                    CompanyId = entity.CompanyId.ToInt(),
                    BrokerName = entity.BrokerName,
                    DWACEligible = entity.DWACEligible == "Y",
                    DWACNumber = entity.DWACNumber.ToDecimal(),
                    DWACRequestTiming = entity.DWACRequestTiming.ToDecimal(),
                    MaxValueFixTransaction = entity.MaxValueAllowedForFix,
                    ShareOrDollarAmountCode = entity.ShareOrDollarAmountCode,
                    CommissionBasis = entity.CommissionBasis,
                    ProrateCommissionOnPartialFill = (entity.ProrateCommissionOnPartialFill == "N") ? false : true,
                    MinimumCommissionAmount = entity.MinimumCommissionAmount,
                    MaximumCommissionAmount = entity.MaximumCommissionAmount ?? 0,
                    CalculateSECSection31Fee = entity.CalculateSECSection31Fee == "Y",
                    GTCLimitOrderSupported = entity.GTCLimitOrderSupported == "Y",
                    DayLimitOrdersSupported = entity.DayLimitOrdersSupported == "Y",
                    GTCMonthsToExpire = entity.GTCMonthsToExpire.ToInt(),
                    GTCDaysToExpire = entity.GTCDaysToExpire.ToInt(),
                    StopFixExpireLimitCancelOrdMsg = entity.StopFixExpireLimitCancelOrdMsg == "Y",

                    SupportMinPriceIncrementFlag = entity.SupportMinPriceIncrementFlag == "Y",
                    MinPriceIncrement = entity.MinPriceIncrement,
                    MinPriceIncrementErrorMsg = entity.MinPriceIncrementErrorMsg,
                    FacilitationAccountNbr = entity.FacilitationAccountNbr == null ? string.Empty : Convert.ToBase64String(entity.FacilitationAccountNbr, 0, entity.FacilitationAccountNbr.Length).Replace("+", ""),

                    SupportFixSellAll = entity.SupportFixSellAll == "Y",
                    SupportFixSellRemaining = entity.SupportFixSellRemaining == "Y",
                    SupportFixSellToCover = entity.SupportFixSellToCover == "Y",

                    ChgMarginInterestSale = entity.ChgMarginInterestSale == "Y", 
                    ChgMarginInterestNonSale = entity.ChgMarginInterestNonSale == "Y",
                    NonSection16DefaultBroker = entity.NonSection16DefaultBroker == "Y",
                    NonSection16DedicatedFixBroker = entity.NonSection16DedicatedFixBroker == "Y",
                    NonSection16FAFacilitatesSDS = entity.NonSection16FAFacilitatesSDS == "Y",
                    NonSection16FAFacilitatesNonSDS = entity.NonSection16FAFacilitatesNonSDS == "Y",
                    NonSection16BrokerSDS = entity.NonSection16BrokerSDS == "Y",
                    NonSection16BrokerNonSDS = entity.NonSection16BrokerNonSDS == "Y",

                    Section16DefaultBroker = entity.Section16DefaultBroker == "Y",
                    Section16DedicatedFixBroker = entity.Section16DedicatedFixBroker == "Y",
                    Section16FAFacilitatesSDS = entity.Section16FAFacilitatesSDS == "Y",
                    Section16FAFacilitatesNonSDS = entity.Section16FAFacilitatesNonSDS == "Y",
                    Section16BrokerSDS = entity.Section16BrokerSDS == "Y",
                    Section16BrokerNonSDS = entity.Section16BrokerNonSDS == "Y",

                    LimitPriceChange = GetLimitPriceChange(entity.Id.ToInt()),
                    BrokerFees = GetTransactionFees(entity.Id.ToDecimal()),
                    CompanyBrokerTierSchedules = GetCompanyBrokerTierSchedules(entity.Id.ToInt(), tierType.TIERTYPEID.ToInt()),
                    StcBufferAmount = entity.StcBufferAmmount.HasValue ? (int?)entity.StcBufferAmmount.ToInt() : null,
                    RequireSamePaymentMethod = "Y".Equals(entity.RequireSamePaymentMethod, StringComparison.OrdinalIgnoreCase)
                };
                brokers.Add(broker);
            }
            return brokers;
        }

        [Trace]
        private List<CompanyBrokerTierSchedule> GetCompanyBrokerTierSchedules(int companyBrokerId, int tierTypeId)
        {
            //DEVNOTE: Logic translated from pkg_ems_broker.get_broker_tier_schedule into diablo
            EMS_COMPANY_BROKER_TIER companyBrokerTier = context.EMS_COMPANY_BROKER_TIERS
                .Where(c => c.COMPANYBROKERID == companyBrokerId && c.TIERTYPEID == tierTypeId).FirstOrDefault();

            List<CompanyBrokerTierSchedule> tierSchedulesToReturn = new List<CompanyBrokerTierSchedule>();

            if (companyBrokerTier != null)
            {
                List<EMS_TIER_SCHEDULE> tierSchedules = context.EMS_TIER_SCHEDULES
                    .Where(c => c.TIERSCHEDULEID == companyBrokerTier.TIERSCHEDULEID).ToList();

                for (int i = 0; i < tierSchedules.Count() - 1; i++)
                {

                    if (i != tierSchedules.Count() - 2)
                    {
                        var tierToAdd = new CompanyBrokerTierSchedule
                        {
                            CompanyBrokerId = companyBrokerId,
                            Cost = tierSchedules[i].COST,
                            TierLBound = tierSchedules[i].TIERLBOUND,
                            TierScheduleId = (int)tierSchedules[i].TIERSCHEDULEID,
                            TierTypeId = (int)companyBrokerTier.TIERTYPEID,
                            TierUBound = Decimal.Subtract(tierSchedules[i + 1].TIERLBOUND, GetBrokerTierIncrementCounter(companyBrokerTier.COMPANYBROKERID))
                        };
                        tierSchedulesToReturn.Add(tierToAdd);
                    }
                    else
                    {
                        var lastTier = new CompanyBrokerTierSchedule
                        {
                            CompanyBrokerId = companyBrokerId,
                            Cost = tierSchedules[i].COST,
                            TierLBound = tierSchedules[i].TIERLBOUND,
                            TierScheduleId = (int)tierSchedules[i].TIERSCHEDULEID,
                            TierTypeId = (int)companyBrokerTier.TIERTYPEID,
                            TierUBound = tierSchedules[i + 1].TIERLBOUND
                        };
                        tierSchedulesToReturn.Add(lastTier);
                    }
                }
            }
            return tierSchedulesToReturn;
        }

        [Trace]
        private decimal GetBrokerTierIncrementCounter(decimal companyBrokerId)
        {
            //setup translator
            ExerciseEnumTranslator translator = new ExerciseEnumTranslator();

            //DEVNOTE: Logic translated from pkg_ems_broker.get_broker_tier_incr_counter into diablo
            //For percentage
            decimal incrCounter = (decimal)0.01;
            string commissionBasisPerShareString = translator.TranslateCommissionBasis(CommissionBasis.PerShare);
            var companyBroker = context.EMS_COMPANY_BROKERS.FirstOrDefault(c => c.COMPANYBROKERID == companyBrokerId);
            if (companyBroker.COMMISSIONBASIS == commissionBasisPerShareString)
            {
                //for shares
                return 1;
            }
            return incrCounter;
        }

        [Trace]
        private List<CompanyBrokerFees> GetTransactionFees(decimal? companyBrokerId = null)
        {
            var entities = (from bf in context.EMS_BROKER_FEES
                            join cbf in context.EMS_COMPANY_BROKER_FEES
                                  on new { bi = bf.BROKERFEEID, cb = companyBrokerId ?? 0 }
                                  equals new { bi = (decimal)cbf.BROKERFEEID, cb = cbf.COMPANYBROKERID }
                                  into temp
                            from cbf in temp.DefaultIfEmpty()
                            select new
                            {
                                BrokerFeeId = bf.BROKERFEEID,
                                Description = bf.FEEDESCRIPTION,
#pragma warning disable CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
                                FeeAmount = cbf.FEEAMOUNT != null ? cbf.FEEAMOUNT : 0,
#pragma warning restore CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
                                ChargeParticipant = cbf.CHARGEPARTICIPANTFLAG,
                                AppliesToSameDaySale = cbf.APPLIESTOSDSORDER,
                                AppliesToNonSameDaySale = cbf.APPLIESTONONSDSORDER
                            });

            var feeTranslator = new FeeDescriptionTranslator();
            List<CompanyBrokerFees> companyTransactionFees = new List<CompanyBrokerFees>();
            foreach (var entity in entities)
            {
                var companyTransaction = new CompanyBrokerFees();
                companyTransaction.BrokerFeeId = entity.BrokerFeeId.ToInt();
                companyTransaction.Description = feeTranslator.TranslateFeeDescription(entity.Description);
                companyTransaction.FeeAmount = entity.FeeAmount;
                companyTransaction.ChargeParticipant = entity.ChargeParticipant == "Y";
                companyTransaction.AppliesToSameDaySale = entity.AppliesToSameDaySale == "Y";
                companyTransaction.AppliesToNonSameDaySale = entity.AppliesToNonSameDaySale == "Y";
                companyTransactionFees.Add(companyTransaction);
            }

            return companyTransactionFees;
        }

        [Trace]
        private Dictionary<bool, string> GetLimitPriceChange(int companyBrokerId)
        {
            var entity = (from lct in context.EMS_LIMIT_ORDER_CHANGE_TYPES
                          join lc in context.EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD
                                on new { lt = lct.LIMITORDERCHANGETYPEID, cb = companyBrokerId }
                                equals new { lt = lc.LIMITORDERCHANGETYPEID, cb = (int)lc.COMPANYBROKERID }
                                into temp
                          from lc in temp.DefaultIfEmpty()
                          select new
                          {
#pragma warning disable CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
                              Supported = lc.COMPANYBROKERID == null ? false : true,
#pragma warning restore CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
                              Value = lct.LIMITORDERCHANGETYPE
                          });
            var limitPriceChange = entity.ToDictionary(x => x.Supported, x => x.Value);

            return limitPriceChange;
        }
    }
}

