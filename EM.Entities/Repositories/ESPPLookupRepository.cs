using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Lookups;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class ESPPLookupRepository : SessionInfoRepository, IESPPLookupRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public ESPPLookupRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        [Transaction]
        public ISaveResult DeleteLookup(int companyId, int lookupId)
        {
            var result = new SaveResult();
            var lookup =context.BS__LOOKUP_VALUES.FirstOrDefault(x => x.LOOKUPID == lookupId && x.COMPANYID == companyId);
            if (lookup == null)
            {
                result.Errors.Add("could not find the Lookup to delete.");
                return result;
            }
            try
            {
                context.BS__LOOKUP_VALUES.Remove(lookup);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error("There was an error deleting Lookup with id " + lookupId, ex);
                result.Errors.Add("There was an error deleting Lookup.");
                return result;
            }


            return result;
        }

        [Transaction]
        public ESPPLookup GetLookup(  int lookupId)
        {
            return QueryLookup(lookupId);
        }

        [Trace]
        private ESPPLookup QueryLookup(int lookupId)
        {
            var entity = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPID == lookupId).Select( x=> new
            {
                LookupId = x.LOOKUPID,
                value = x.VALUE,
                desc = x.DESCRIPTION,
                companyid = x.COMPANYID,
                lookupcategoryid = x.LOOKUPCATEGORYID,
                parentlookupid = x.PARENTLOOKUPID

            }).FirstOrDefault();
            var esppLookup = new ESPPLookup();
            esppLookup.CompanyId = entity.companyid.ToInt();
            esppLookup.Description = entity.desc;
            esppLookup.LookupId = entity.LookupId.ToInt();
            esppLookup.LookupCategoryId = entity.lookupcategoryid.ToInt();
            esppLookup.ParentLookupId = entity.parentlookupid.ToInt();
            esppLookup.Value = entity.value;

            return esppLookup;
        }

        [Transaction]
        public List<ESPPLookup> GetLookupbyCategoryId(int companyId, int categoryId)
        {
            var espplookups = new List<ESPPLookup>();
            var categorytype = context.EMS_LOOKUP_CATEGORY_TYPES.Where(x => x.TYPE == "ESPP").Select(x=> new
            {
             lookupid = x.LOOKUPID   
            }).ToList();
            foreach(var item in categorytype)
            {
                var entities = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == categoryId && x.COMPANYID == companyId && x.BS__LOOKUP_CATEGORY.COMPANYSPECIFICFLAG == "Y" && x.LOOKUPID == item.lookupid).Select(x => new
                {
                    LookupId = x.LOOKUPID,
                    value = x.VALUE,
                    desc = x.DESCRIPTION,
                    companyid = x.COMPANYID,
                    lookupcategoryid = x.LOOKUPCATEGORYID,
                    parentlookupid = x.PARENTLOOKUPID
                }).ToList();
                foreach (var entity in entities)
                {
                    var esppLookup = new ESPPLookup();
                    esppLookup.CompanyId = entity.companyid.ToInt();
                    esppLookup.Description = entity.desc;
                    esppLookup.LookupId = entity.LookupId.ToInt();
                    esppLookup.LookupCategoryId = entity.lookupcategoryid.ToInt();
                    esppLookup.ParentLookupId = entity.parentlookupid.ToInt();
                    esppLookup.Value = entity.value;
                    espplookups.Add(esppLookup);
                }
            }
            return espplookups;
        }

        [Transaction]
        public ESPPLookupCategories GetLookupCategories()
        {
            var esppLookupCategories = new ESPPLookupCategories();
            var categoryList = new List<Dictionary<int, string>>();
            var categoryEntities = context.BS__LOOKUP_CATEGORIES.Where(x => x.LOOKUPCATEGORYID == 29 && x.COMPANYSPECIFICFLAG =="Y");
            foreach (var category in categoryEntities)
            {
                var item = new Dictionary<int, string>{ {category.LOOKUPCATEGORYID.ToInt(), "ESPP Subscription Agreement Code" } };
                categoryList.Add(item);
            }
            esppLookupCategories.Categories = categoryList;
            return esppLookupCategories;
        }

        [Transaction]
        public ISaveResult SaveLookup(int userId, ESPPLookup lookup)
        {
            return PersistLookup(userId, lookup,lookup.Id == 0);
        }

        [Transaction]
        public ISaveResult PersistLookup(int userId, ESPPLookup lookup, bool createNew)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                BS__LOOKUP_VALUE entity;
                if (createNew)
                {
                    entity = new BS__LOOKUP_VALUE();
                    context.BS__LOOKUP_VALUES.Add(entity);
                    var key = context.Database.SqlQuery<int>("select SEQ_BS__LOOKUP_VALUE.NEXTVAL from dual").FirstOrDefault();
                    entity.LOOKUPID = key;
                    lookup.Id = key;
                    result.CreatedIds.Add(key);
                }
                else
                {
                    entity = context.BS__LOOKUP_VALUES.FirstOrDefault(x => x.LOOKUPID == lookup.LookupId);
                }
                if (entity == null)
                {
                    result.Errors.Add("Unable to find the ESPP lookup to update");
                    return result;
                }
                entity.COMPANYID = lookup.CompanyId;
                entity.DESCRIPTION = lookup.Description;
                entity.LOOKUPCATEGORYID = lookup.LookupCategoryId;
                entity.LOOKUPID = lookup.LookupId;
                entity.PARENTLOOKUPID = lookup.ParentLookupId;
                entity.VALUE = lookup.Value;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                    result.CreatedIds.Add(entity.LOOKUPID.ToInt());
                }
                catch (Exception e)
                {
                    trans.Rollback();
                    result.Errors.Add("Database error while saving Lookup.");
                    Log.Error("There was an error saving the lookup", e);
                    return result;
                }
            }
            return result;
        }
    }
}
