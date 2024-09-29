
using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Users;
using EM.Entities.Results;
using EM.Entities.Users;
using NewRelic.Api.Agent;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;


namespace EM.Entities.Repositories.Logi
{
    public class EMSAppGlobalCacheRepository : BaseRepository, IEMSAppGlobalCacheRepository
    {
        private readonly TimeSpan _timeout = new TimeSpan(0, 50, 0);
        public EMSAppGlobalCacheRepository(IOracleContext databaseContext)
            : base(databaseContext)
        {
        }

        [Transaction]
        public List<EMSGlobalCacheDTO> GetCompanyGlobalCacheDetails(int companyId)
        {
           return context.EMS_GLOBAL_CACHE.Where(y => y.COMPANYID == companyId)
                        .Select(x => new EMSGlobalCacheDTO()
                        {
                            CacheKey = x.CACHEKEY,
                            CacheValue = x.CACHEVALUE,
                            CacheExpiry = x.CACHEEXPIRY
                        }).ToList();
        }


        [Transaction]
        public EMSGlobalCacheDTO GetGlobalCacheDetails(string cacheKey = null)
        {
            EMSGlobalCacheDTO result = null;
            var cacheItems = context.EMS_GLOBAL_CACHE
                        .Select(x => new EMSGlobalCacheDTO()
            {
                                    CacheKey = x.CACHEKEY,
                                    CacheValue = x.CACHEVALUE,
                            CacheExpiry = x.CACHEEXPIRY
                        }).AsEnumerable();

            if (!string.IsNullOrWhiteSpace(cacheKey))
            {
                result = cacheItems.Where((x) => x.CacheKey == cacheKey).FirstOrDefault();
            }
            return result;
        }

        [Transaction]
        public ISaveResult SaveNewGlobalCacheDetails(EMSGlobalCacheDTO data)
        {
            var result = new SaveResult();
            var cacheDetails = new EMS_GLOBAL_CACHE();

            cacheDetails.CACHEKEY = data.CacheKey;
            cacheDetails.CACHEVALUE = data.CacheValue;
            cacheDetails.CACHEEXPIRY = data.CacheExpiry;
            cacheDetails.COMPANYID = data.CompanyID;

            context.EMS_GLOBAL_CACHE.Add(cacheDetails);
            result.RecordsChanged += context.SaveChanges();

            return result;
        }

        [Transaction]
        public ISaveResult UpdateGlobalCacheDetails(EMSGlobalCacheDTO data)
        {
            var result = new SaveResult();

            result.RecordsChanged = context.Database.ExecuteSqlCommand("update EMS_GLOBAL_CACHE SET CACHEVALUE = :cacheValue,CACHEEXPIRY = :cacheExpiry " +
                                                                        "where CACHEKEY = :cachekey", data.CacheValue, data.CacheExpiry, data.CacheKey);

            
            return result;
        }

        [Transaction]
        public ISaveResult DeleteSelectedGlobalCacheDetails(string cachekey)
        {
            var result = new SaveResult();
            using (var newContext = new OracleContext())
            {
                var entity = newContext.EMS_GLOBAL_CACHE.FirstOrDefault(x => x.CACHEKEY == cachekey);
                try
                {
                    if (entity != null)
                    {
                        newContext.EMS_GLOBAL_CACHE.Remove(entity);
                        result.RecordsChanged += newContext.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Database error while deleting the cache: {ExceptionMessage}", ex.Message);
                    result.Errors.Add("Database error while deleting the cache");
                    throw;
                }
            }
            return result;
        }

    }
}
