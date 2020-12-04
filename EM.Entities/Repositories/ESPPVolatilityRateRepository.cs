using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.ESPP;
using EM.BusinessLogic.Securities;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class ESPPVolatilityRateRepository : SessionInfoRepository, IESPPVolatilityRateRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public ESPPVolatilityRateRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        [Transaction]
        public ISaveResult DeleteEsppVolatilityRate(int volatilityRateId)
        {
            var result = new SaveResult();
            var volatilityrate =context.ESPP_VOLATILITY_RATES.FirstOrDefault(x => x.VOLATILITYRATEID == volatilityRateId);
            if (volatilityrate == null)
            {
                result.Errors.Add("Could not find the Volatility Rate to delete.");
                return result;
            }
            try
            {
                context.ESPP_VOLATILITY_RATES.Remove(volatilityrate);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error("There was an error deleting ESPP Forfeiture Exp Percentage with id " + volatilityRateId, ex);
                result.Errors.Add("There was an error deleting Volatility Rate.");
                return result;
            }

            return result;
        }

        [Transaction]
        public ESPPVolatilityRate GetEsppVolatilityRate(int companyId, int volatilityRateId)
        {
            return QueryVolatilityRate(companyId, volatilityRateId).FirstOrDefault();
        }

        [Transaction]
        public ESPPVolatilityRateOptions GetEsppVolatilityRateDetail(int companyId, int volatilityRateId)
        {
            return GetEsppVolatilityRateOptions(companyId, volatilityRateId);
        }

        [Transaction]
        public List<ESPPVolatilityRate> GetEsppVolatilityRates(int companyId)
        {
            return QueryVolatilityRate(companyId,null);
        }

        [Transaction]
        public ISaveResult SaveEsppVolatilityRate(int companyId, int userId,ESPPVolatilityRate volatilityRate)
        {
            return PersistEsppVolatilityRate(companyId, userId, volatilityRate, volatilityRate.Id == 0);
        }

        [Trace]
        private ISaveResult PersistEsppVolatilityRate(int companyId, int userId, ESPPVolatilityRate volatilityRate, bool createNew)
        {
            var result = new SaveVolatilityRateResult();
            using (var trans = context.Database.BeginTransaction())
            {
                Entities.ESPP.ESPP_VOLATILITY_RATE entity;
                if (createNew)
                {
                    entity = new ESPP_VOLATILITY_RATE();
                    context.ESPP_VOLATILITY_RATES.Add(entity);
                    var key = context.Database.SqlQuery<int>("select SEQ_ESPP_VOLATILITY_RATE.NEXTVAL from dual").FirstOrDefault();
                    entity.VOLATILITYRATEID = key;
                 
                }
                else
                {
                    entity = context.ESPP_VOLATILITY_RATES.FirstOrDefault(x => x.VOLATILITYRATEID == volatilityRate.VolatilityRateId);
                }
                if (entity == null)
                {
                    result.Errors.Add("unable to find the ESPP Volatility Rate to update");
                    return result;
                }
                entity.SECURITYID = volatilityRate.SecurityId;
                entity.VOLATILITYDATE = volatilityRate.VolatilityDate;
                entity.VOLATILITYRATE = volatilityRate.VolatilityRate;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.SAMPLEEXPECTEDLIFE = -1;
                if (volatilityRate.EsppPlanId.ToInt() == 0)
                    entity.ESPPPLANID = null;
                else
                    entity.ESPPPLANID = volatilityRate.EsppPlanId;
                if (volatilityRate.OfferingPeriodId.ToInt() == 0)
                    entity.OFFERINGPERIODID = null;
                else
                    entity.OFFERINGPERIODID = volatilityRate.OfferingPeriodId;
                if (volatilityRate.PurchasePeriodId.ToInt() == 0)
                    entity.PURCHASEPERIODID = null;
                else
                    entity.PURCHASEPERIODID = volatilityRate.PurchasePeriodId;

                try
                {
                    result.RecordsChanged = context.SaveChanges();
                    trans.Commit();
                    result.CreatedVolatilityRateId =entity.VOLATILITYRATEID.ToInt();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    result.Errors.Add("Database error while saving ESPP Volatility Rate");
                    Log.Error("There was an  error while saving ESPP Volatility Rate",ex);
                    return result;
                }

                return result;
            }
        }
        
        [Trace]
        private List<ESPPVolatilityRate> QueryVolatilityRate(int companyId, int? volatilityRateId)
        {
            var volatilityRates = new List<ESPPVolatilityRate>();
            var predicate = PredicateBuilder.True<ESPP_VOLATILITY_RATE>();
            predicate = predicate.And(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            if (volatilityRateId.HasValue)
            {
                predicate = predicate.And(x => x.VOLATILITYRATEID == volatilityRateId);
            }
            var entities = context.ESPP_VOLATILITY_RATES.AsExpandable().Where(predicate).Select(x => new
            {
                volatilityRateId = x.VOLATILITYRATEID,
                volatilitydate = x.VOLATILITYDATE,
                volatilityRate = x.VOLATILITYRATE,
                securityid = x.SECURITYID,
                securityname = x.BS__EMS_SECURITIES.SECURITYNAME,
                planid = x.ESPPPLANID,
                Opid = x.OFFERINGPERIODID,
                PpId = x.PURCHASEPERIODID,
                planname = x.ESPP_PLAN.ESPPPLANNAME,
                opnum = x.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM,
                opbegindate = x.ESPP_OFFERING_PERIOD.OFFERINGBEGINDATE,
                openddate = x.ESPP_OFFERING_PERIOD.OFFERINGENDDATE,
                ppnum = x.ESPP_PURCHASE_PERIOD.PURCHASEPERIODNUM,
                ppbegindate = x.ESPP_PURCHASE_PERIOD.PERIODBEGINDATE,
                ppenddate = x.ESPP_PURCHASE_PERIOD.PERIODENDDATE
            });

            foreach (var entity in entities)
            {
                var volatilityRate = new ESPPVolatilityRate();
                volatilityRate.VolatilityRateId = entity.volatilityRateId;
                volatilityRate.Id = entity.volatilityRateId.ToInt();
                volatilityRate.VolatilityDate = entity.volatilitydate;
                volatilityRate.VolatilityRate = entity.volatilityRate;
                volatilityRate.OfferingPeriodId = entity.Opid.ToInt();
                volatilityRate.PurchasePeriodId = entity.PpId.ToInt();
                volatilityRate.EsppPlanId = entity.planid.ToInt();
                volatilityRate.SecurityId = entity.securityid.ToInt();
                volatilityRate.Security = new Security { Id = entity.securityid.ToInt(), SecurityName = entity.securityname };
                volatilityRate.EsppOfferingPeriod = new ESPPOfferingPeriod { Id = entity.Opid.ToInt(), OfferingPeriodNumber = entity.opnum, OfferingPeriodID = entity.Opid.ToInt(), BeginDate = entity.opbegindate, EndDate = entity.openddate };
                volatilityRate.EsppPurchasePeriod = new ESPPPurchasePeriod { Id = entity.PpId.ToInt(), PurchasePeriodNum = entity.ppnum.ToInt(), PurchasePeriodId = entity.PpId.ToInt(), BeginDate = entity.ppbegindate, EndDate = entity.ppenddate };
                volatilityRate.EsppPlan = new ESPPPlan {Id = entity.planid.ToInt(), PlanId = entity.planid.ToInt(), PlanName = entity.planname};
                volatilityRate.StrCombine = volatilityRate.VolatilityDate.ToString("ddMMyyyy") +
                                            volatilityRate.SecurityId.ToString() +
                                            volatilityRate.EsppPlanId.ToString() +
                                            volatilityRate.OfferingPeriodId.ToString() +
                                            volatilityRate.PurchasePeriodId.ToString();
                if (volatilityRate.EsppPlanId == 0)
                {
                    volatilityRate.EsppPlanName = "ALL";
                }
                else
                {
                    volatilityRate.EsppPlanName = volatilityRate.EsppPlan.PlanName;
                }

                if (volatilityRate.OfferingPeriodId == 0)
                {
                    volatilityRate.EsppOfferingPeriodName = "ALL";
                }
                else
                {
                    volatilityRate.EsppOfferingPeriodName = volatilityRate.EsppOfferingPeriod.OfferingPeriodNumber + " (" + volatilityRate.EsppOfferingPeriod.BeginDate.ToDateTime().ToShortDateString() + "-" +volatilityRate.EsppOfferingPeriod.EndDate.ToDateTime().ToShortDateString() + ")";
                }
                if (volatilityRate.PurchasePeriodId == 0)
                {
                    volatilityRate.EsppPurchasePeriodName = "ALL";
                }
                else
                {
                    volatilityRate.EsppPurchasePeriodName = volatilityRate.EsppPurchasePeriod.PurchasePeriodNum + " (" + volatilityRate.EsppPurchasePeriod.BeginDate.ToDateTime().ToShortDateString() + "-" + volatilityRate.EsppPurchasePeriod.EndDate.ToDateTime().ToShortDateString() + ")";
                }
                volatilityRates.Add(volatilityRate);
            }
            return volatilityRates;
        }

        [Transaction]
        public ESPPVolatilityRateOptions GetEsppVolatilityRateOptions(int companyId, int volatilityRateId)
        {
            var esppVolatilityRateOptions = new ESPPVolatilityRateOptions();
            esppVolatilityRateOptions.VolatilityRate =
                QueryVolatilityRate(companyId, volatilityRateId).FirstOrDefault();

            var securitylist = new List<Dictionary<int, string>>();
            {
            var secEntities = context.BS__EMS_SECURITIES.Where(x => x.COMPANYID == companyId).Select(x=> new {x.SECURITYID, x.SECURITYNAME});
                foreach (var sec in secEntities.ToList())
                {
                    var item = new Dictionary<int, string> {{sec.SECURITYID.ToInt(), sec.SECURITYNAME } };
                    securitylist.Add(item);
                }
            }

            esppVolatilityRateOptions.SecurityList = securitylist;

            if (esppVolatilityRateOptions.VolatilityRate != null)
            { 
                var planlist = new List<Dictionary<int, string>>();
                if (esppVolatilityRateOptions.VolatilityRate.SecurityId != null)
                {
                    var planEntities = context.ESPP_PLANS.Where(x => x.SECURITYID == esppVolatilityRateOptions.VolatilityRate.SecurityId).Select(x=> new
                    { x.ESPPPLANID, x.ESPPPLANNAME});
                    foreach (var sec in planEntities.ToList())
                    {
                        var item = new Dictionary<int, string> { { sec.ESPPPLANID.ToInt(), sec.ESPPPLANNAME} };
                        planlist.Add(item);
                    }

                }
                

                esppVolatilityRateOptions.PlanList = planlist;

                var oplist = new List<Dictionary<int, string>>();
                if (esppVolatilityRateOptions.VolatilityRate.EsppPlanId != null)
                {
                    var opEntities = context.ESPP_OFFERING_PERIODS.Where(x => x.ESPPPLANID == esppVolatilityRateOptions.VolatilityRate.EsppPlanId).Select(x => new
                        { x.OFFERINGPERIODID, x.OFFERINGPERIODNUM, x.OFFERINGBEGINDATE, x.OFFERINGENDDATE });
                    foreach (var sec in opEntities.ToList())
                    {
                        var item = new Dictionary<int, string> { { sec.OFFERINGPERIODID.ToInt(), sec.OFFERINGPERIODNUM + " (" + sec.OFFERINGBEGINDATE.ToDateTime().ToString("MM/dd/yyyy") + "-" + sec.OFFERINGENDDATE.ToDateTime().ToString("MM/dd/yyyy") + ")" } };
                        oplist.Add(item);
                    }

                }
                esppVolatilityRateOptions.OpList = oplist;

                var pplist = new List<Dictionary<int, string>>();
                if (esppVolatilityRateOptions.VolatilityRate.OfferingPeriodId != null)
                {
                    var ppEntities = context.ESPP_PURCHASE_PERIODS.Where(x => x.OFFERINGPERIODID == esppVolatilityRateOptions.VolatilityRate.OfferingPeriodId).Select(x => new
                        { x.PURCHASEPERIODID, x.PURCHASEPERIODNUM, x.PERIODBEGINDATE, x.PERIODENDDATE });
                    foreach (var sec in ppEntities.ToList())
                    {
                        var item = new Dictionary<int, string> { { sec.PURCHASEPERIODID.ToInt(), sec.PURCHASEPERIODNUM + " (" + sec.PERIODBEGINDATE.ToDateTime().ToString("MM/dd/yyyy") + "-" + sec.PERIODENDDATE.ToDateTime().ToString("MM/dd/yyyy") + ")" } };
                        pplist.Add(item);
                    }

                }
                esppVolatilityRateOptions.PpList = pplist;
            }
            return esppVolatilityRateOptions;
        }
    }
}
