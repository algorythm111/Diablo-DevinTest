using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.ESPP;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class ESPPForfeitureExpPercentRepository : SessionInfoRepository, IESPPForfeitureExpPercentRepository
    {
        private readonly ReverseLookup _reverseLookup;
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public ESPPForfeitureExpPercentRepository(IOracleContext dbContext) : base(dbContext)
        {
            _reverseLookup = new ReverseLookup(dbContext);
        }
        
        [Transaction]
        public ISaveResult DeleteEsppForfeitureExpPercent(int forfeitureExpPctId)
        {
            var result = new SaveResult();
            var forfeitureExpPct = context.ESPP_FORFEITURE_EXP_PERCENTAGES.FirstOrDefault(x => x.FORFEITUREEXPPCTID == forfeitureExpPctId);
            if (forfeitureExpPct == null)
            {
                result.Errors.Add("Could not find the Forfeiture Exp Percentage to delete.");
                return result;
            }
            try
            {
                context.ESPP_FORFEITURE_EXP_PERCENTAGES.Remove(forfeitureExpPct);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error("There was an error deleting ESPP Forfeiture Exp Percentage with id " + forfeitureExpPctId, ex);
                result.Errors.Add("There was an error deleting ESPP Forfeiture Exp Percentage.");
                return result;
            }
            return result;
        }

        [Transaction]
        public ESPPForfeitureExpPercent GetEsppForfeitureExpPercent(int companyId,int forfeitureExpPctId)
        {
            return QueryEsppForfeitureExpPercent(companyId, forfeitureExpPctId).FirstOrDefault();
        }

        [Transaction]
        public List<ESPPForfeitureExpPercent> GetEsppForfeitureExpPercents(int companyId)
        {
            return QueryEsppForfeitureExpPercent(companyId, null);
        }

        [Transaction]
        public ISaveResult SaveEsppForfeitureExpPercent(int companyId, int userId, ESPPForfeitureExpPercent forfeitureExpPercent)
        {
            return PersistForfeitureExpPercent(companyId, userId, forfeitureExpPercent, forfeitureExpPercent.Id == 0);
        }

        [Transaction]
        public ESPPForfeitureOptions GetEsppForfeitureOptions(int companyId)
        {
            var esppForfeitureOptions = new ESPPForfeitureOptions();
            var experienceGroupList = new List<Dictionary<int, string>>();
            var experienceGroupEntities = context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == 20);
            foreach (var experienceGroup in experienceGroupEntities.ToList())
            {
                var item = new Dictionary<int, string>{ {experienceGroup.LOOKUPID.ToInt(), experienceGroup.VALUE}};
                experienceGroupList.Add(item);
            }
            esppForfeitureOptions.ExperienceGroups = experienceGroupList;

            var ppMonthList = new List<Dictionary<int, string>>();
            var ppMonthEntities = context.ESPP_OFFERING_PERIODS.Where(x => x.COMPANYID == companyId).Select( x=> x.PURCHASEDURATION).Distinct();
            foreach (var ppmonth in ppMonthEntities.ToList())
            {
                var item = new Dictionary<int, string> { { ppmonth.ToInt(), ppmonth.ToString() } };
                ppMonthList.Add(item);
            }
            esppForfeitureOptions.PpMonths = ppMonthList;
            return esppForfeitureOptions;
        }

        [Trace]
        private ISaveResult PersistForfeitureExpPercent(int companyId, int userId, ESPPForfeitureExpPercent forfeitureExpPercent, bool createNew)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                Entities.ESPP.ESPP_FORFEITURE_EXP_PERCENTAGE entity;
                //int experiencegroupId = _reverseLookup.LookupUsingValue(forfeitureExpPercent.ExperienceGroup, EM.Entities.Enums.LookupCategory.ExperienceGroup, true, companyId).Select(x => x.LOOKUPID).FirstOrDefault().ToInt();
                //forfeitureExpPercent.ExperienceGroupId = experiencegroupId;
                if (createNew)
                {
                    entity = new ESPP_FORFEITURE_EXP_PERCENTAGE();
                    context.ESPP_FORFEITURE_EXP_PERCENTAGES.Add(entity);
                    var key = context.Database.SqlQuery<int>("Select SEQ_EMS_FORFEITURE_PCT.NEXTVAL from dual").FirstOrDefault();
                    entity.FORFEITUREEXPPCTID = key;
                }
                else
                {
                    entity = context.ESPP_FORFEITURE_EXP_PERCENTAGES.FirstOrDefault(x => x.FORFEITUREEXPPCTID == forfeitureExpPercent.ForfeitureExpPctId);
                }
                if (entity == null)
                {
                    result.Errors.Add("Unable to find the ESPP Forfeiture Exp Percent to udpate");
                    return result;
                }
                entity.COMPANYID = forfeitureExpPercent.CompanyId.ToInt();

                if (forfeitureExpPercent.ExperienceGroupId == 0)
                {
                    entity.ALLEXPERIENCEGROUPS = "Y";
                    entity.EXPERIENCEGROUPID = null;
                }
                else
                {
                    entity.ALLEXPERIENCEGROUPS = "N";
                    entity.EXPERIENCEGROUPID = forfeitureExpPercent.ExperienceGroupId;
                }
                if (forfeitureExpPercent.Ppmonths == 0)
                {
                    entity.ALLPPMONTHS = "Y";
                    entity.PPMONTHS = null;
                }
                else
                {
                    entity.ALLPPMONTHS = "N";
                    entity.PPMONTHS = forfeitureExpPercent.Ppmonths;
                }

                entity.ASOFDATE = forfeitureExpPercent.Asofdate;
                entity.FORFEITUREPCT = forfeitureExpPercent.ForfeiturePct;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                    result.CreatedIds = new List<int> {entity.FORFEITUREEXPPCTID.ToInt()};
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    result.Errors.Add("Database error while save ESPP Forfeiture Percentage.");
                    Log.Error("There was an error saving the ESPP Forfeiture Percentage.",ex);
                    return result;
                }
                return result;
            }
        }

        [Trace]
        private List<ESPPForfeitureExpPercent> QueryEsppForfeitureExpPercent(int companyId, int? forfeitureExpPctId)
        {
            var forfeitureExpPercents = new List<ESPPForfeitureExpPercent>();
            var predicate = PredicateBuilder.True<ESPP_FORFEITURE_EXP_PERCENTAGE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (forfeitureExpPctId.HasValue)
            {
                predicate = predicate.And(x => x.FORFEITUREEXPPCTID == forfeitureExpPctId);
            }
            var entities = context.ESPP_FORFEITURE_EXP_PERCENTAGES.AsExpandable().Where(predicate).Select(x => new
            {
                forfeiturePercentId = x.FORFEITUREEXPPCTID,
                asofdate = x.ASOFDATE,
                companyId = x.COMPANYID,
                experiencegroupid = x.EXPERIENCEGROUPID,
                ppmonths = x.PPMONTHS,
                statisticalforpct = x.STATISTICALFORFEITUREPCT,
                forfeiturePct = x.FORFEITUREPCT,
                allexperiencegroups = x.ALLEXPERIENCEGROUPS,
                allppmonths = x.ALLPPMONTHS,
                begindate = x.BEGINDATE,
                sampleyears = x.SAMPLEYEARS,
                awardid = x.AWARDID,
                awardtype = x.AWARDTYPE,
                experiencegroup = x.BS__LOOKUP_VALUE.VALUE
            });
            foreach (var entity in entities)
            {
                var forfeitureExpPct = new ESPPForfeitureExpPercent();
                forfeitureExpPct.Id = entity.forfeiturePercentId.ToInt();
                forfeitureExpPct.ForfeitureExpPctId = entity.forfeiturePercentId.ToInt();
                forfeitureExpPct.Asofdate = entity.asofdate;
                forfeitureExpPct.CompanyId = entity.companyId.ToInt();
                forfeitureExpPct.Company = new Company {Id = entity.companyId.ToInt()};
                forfeitureExpPct.ExperienceGroupId = entity.experiencegroupid.ToInt();
                forfeitureExpPct.Ppmonths = entity.ppmonths.ToInt();
                forfeitureExpPct.StatisticalForfeiturePct = entity.statisticalforpct;
                forfeitureExpPct.ForfeiturePct = entity.forfeiturePct;
                forfeitureExpPct.AllExperienceGroups = entity.allexperiencegroups;
                forfeitureExpPct.AllPpMonths = entity.allppmonths;
                forfeitureExpPct.Begindate = entity.begindate;
                forfeitureExpPct.SampleYears = entity.sampleyears;
                forfeitureExpPct.AwardId = entity.awardid;
                forfeitureExpPct.AwardType = entity.awardtype;
                if (entity.experiencegroupid == null)
                {
                    forfeitureExpPct.ExperienceGroup = "ALL"; 
                }
                else
                {
                    forfeitureExpPct.ExperienceGroup = entity.experiencegroup;
                }
                forfeitureExpPct.StrCombine =
                    forfeitureExpPct.CompanyId.ToString() + forfeitureExpPct.Asofdate.ToString("ddMMyyyy") +
                    forfeitureExpPct.ExperienceGroupId.ToString() + forfeitureExpPct.Ppmonths.ToString();
                forfeitureExpPercents.Add(forfeitureExpPct);
            }
            return forfeitureExpPercents;
        }
    }
}
