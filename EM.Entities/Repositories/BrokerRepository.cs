using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Brokers;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using LinqKit;
using System.Collections.Generic;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class BrokerRepository : SessionInfoRepository, IBrokerRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public BrokerRepository(IOracleContext databaseContext)
            : base(databaseContext)
        {
        }

        public List<Broker> GetBrokers()
        {
            return QueryBrokers();
        }

        public List<CompanyBrokerSettings> GetAvailableBrokerSettings(int companyId)
        {
            return QueryCompanyBrokers(null, companyId);
        }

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

        public Broker GetBrokerById(int brokerId)
        {
            return QueryBrokers(brokerId).FirstOrDefault() ?? new Broker();
        }

        public CompanyBrokerSettings GetDedicatedFixBroker()
        {
            var entity = (from c in context.BS__EMS_COMPANIES
                          join b in context.EMS_BROKERS on c.BROKERID equals b.BROKERID
                          join bt in context.EMS_BROKER_ONLINE_TEXT on b.BROKERID equals bt.BROKERID
                          where b.FIXPROTOCOL != null
                          select new
                          {
                              CompanyName = c.COMPANYNAME,
                              CompanyId = c.COMPANYID
                          }).FirstOrDefault();

            var broker = new CompanyBrokerSettings
            {
                BrokerName = entity.CompanyName,
                CompanyId = entity.CompanyId.ToInt()
            };

            return broker;
        }

        private List<Broker> QueryBrokers(int? brokerId = null)
        {
            var predicate = PredicateBuilder.True<EMS_BROKER>();
            if (brokerId.HasValue) predicate = predicate.And(x => x.BROKERID == brokerId.Value);

            var entities = context.EMS_BROKERS.AsExpandable().Where(predicate).Select(b => new Broker()
            {
                Id = (int) b.BROKERID,
                CorporateBrokerageId = (int)(b.CORPORATEBROKERAGEID ?? 0)
            });
            return entities.ToList();
        }
      
        private List<CompanyBrokerSettings> QueryCompanyBrokers(int? brokerId = null, int? companyId = null)
        {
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
                //LimitPriceChange = b.EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD.
                StopFixExpireLimitCancelOrdMsg = b.STOPFIXEXPIRELIMITCANCELORDMSG,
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
                    MinimumCommissionAmount = entity.MinimumCommissionAmount,
                    MaximumCommissionAmount = entity.MaximumCommissionAmount ?? 0,
                    CalculateSECSection31Fee = entity.CalculateSECSection31Fee == "Y",
                    GTCLimitOrderSupported = entity.GTCLimitOrderSupported == "Y",
                    DayLimitOrdersSupported = entity.DayLimitOrdersSupported == "Y",
                    GTCMonthsToExpire = entity.GTCMonthsToExpire.ToInt(),
                    GTCDaysToExpire = entity.GTCDaysToExpire.ToInt(),
                    StopFixExpireLimitCancelOrdMsg = entity.StopFixExpireLimitCancelOrdMsg == "Y",

                    SupportFixSellAll = entity.SupportFixSellAll == "Y",
                    SupportFixSellRemaining = entity.SupportFixSellRemaining == "Y",
                    SupportFixSellToCover = entity.SupportFixSellToCover == "Y",

                    ChgMarginInterestSale = entity.ChgMarginInterestSale == "Y",
                    ChgMarginInterestNonSale = entity.ChgMarginInterestNonSale == "Y",
                    //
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


                    //
                    LimitPriceChange = GetLimitPriceChange(entity.Id.ToInt()),
                    BrokerFees = GetTransactionFees(entity.Id.ToDecimal())
                };
                brokers.Add(broker);
            }
            return brokers;
        }

        private List<CompanyBrokerFees> GetTransactionFees(decimal? companyBrokerId = null)
        {
            var entities = (from bf in context.EMS_BROKER_FEES
                          join cbf in context.EMS_COMPANY_BROKER_FEES
                                on new { bi = bf.BROKERFEEID, cb = companyBrokerId ?? 0} 
                                equals new { bi = (decimal)cbf.BROKERFEEID, cb = cbf.COMPANYBROKERID} 
                                into temp
                          from cbf in temp.DefaultIfEmpty()
                        select new {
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

