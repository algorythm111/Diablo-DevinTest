using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.com.netsuite.webservices;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using EM.Entities;
using EM.Entities.Repositories;
using EM.Entities.Results;
using EM.Entities.Users;
using EM.LogiServices.Common;
using Microsoft.Extensions.Caching.Memory;
using NewRelic.Api.Agent;
using Oracle.ManagedDataAccess.Client;
using Serilog;
using Superpower.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.Caching;
using System.Runtime.Remoting.Contexts;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EM.Services.Providers
{
    public class EMSAppGlobalCacheRepository : SessionInfoRepository, IEMSAppGlobalCacheRepository
    {
        private readonly IMemoryCache _memoryCache;
        private readonly TimeSpan _timeout = new TimeSpan(0, 50, 0);
        public EMSAppGlobalCacheRepository(IOracleContext databaseContext, IMemoryCache memoryCache)
            : base(databaseContext)
        {
            _memoryCache = memoryCache;
        }

        [Transaction]
        public List<EMSGlobalCacheDTO> GetCompanyGlobalCacheDetails(int companyId)
        {
            var details = context.EMS_GLOBAL_CACHE.Where(y => y.COMPANYID == companyId)
                        .Select(x => new EMSGlobalCacheDTO()
                        {
                            CacheKey = x.CACHEKEY,
                            CacheValue = x.CACHEVALUE,
                            CacheExpiry = x.CACHEEXPIRY
                        }).ToList(); ;

            List<EMSGlobalCacheDTO> cacheDataDetailsDTOs = new List<EMSGlobalCacheDTO>();

            foreach (var data in details)
            {
                EMSGlobalCacheDTO cacheDetailsDTO = new EMSGlobalCacheDTO();
                cacheDetailsDTO.CacheKey = data.CacheKey;
                cacheDetailsDTO.CacheValue = data.CacheValue;
                cacheDetailsDTO.CacheExpiry = data.CacheExpiry;

                cacheDataDetailsDTOs.Add(cacheDetailsDTO);
            }
            return cacheDataDetailsDTOs;
        }


        [Transaction]
        public List<EMSGlobalCacheDTO> GetGlobalCacheDetails()
        {
            var details = context.EMS_GLOBAL_CACHE.Where(y => y.COMPANYID == null)
                        .Select(x => new EMSGlobalCacheDTO()
                        {
                            CacheKey = x.CACHEKEY,
                            CacheValue = x.CACHEVALUE,
                            CacheExpiry = x.CACHEEXPIRY
                        }).ToList();

            List<EMSGlobalCacheDTO> cacheDataDetailsDTOs = new List<EMSGlobalCacheDTO>();

            foreach (var data in details)
            {
                EMSGlobalCacheDTO cacheDetailsDTO = new EMSGlobalCacheDTO();
                cacheDetailsDTO.CacheKey = data.CacheKey;
                cacheDetailsDTO.CacheValue = data.CacheValue;
                cacheDetailsDTO.CacheExpiry = data.CacheExpiry;

                cacheDataDetailsDTOs.Add(cacheDetailsDTO);
            }
            return cacheDataDetailsDTOs;
        }

        [Transaction]
        public ISaveResult SaveNewGlobalcacheDetails(EMSGlobalCacheDTO data)
        {
            var result = new SaveResult();
            var cacheDetails = new EMS_GLOBAL_CACHE();

            cacheDetails.CACHEKEY = data.CacheKey;
            cacheDetails.CACHEVALUE = data.CacheValue;
            cacheDetails.CACHEEXPIRY = data.CacheExpiry;
            cacheDetails.COMPANYID = data.CompanyID;

            context.EMS_GLOBAL_CACHE.Add(cacheDetails);
            result.RecordsChanged += context.SaveChanges();

            if (result.RecordsChanged > 0)
            {
                this._memoryCache.Set(data.CacheKey, data.CacheValue, _timeout);
            }

            return result;
        }

        [Transaction]
        public ISaveResult UpdateGlobalcacheDetails(EMSGlobalCacheDTO data)
        {
            var result = new SaveResult();

            result.RecordsChanged = context.Database.ExecuteSqlCommand("update EMS_GLOBAL_CACHE SET CACHEVALUE = :cacheValue,CACHEEXPIRY = :cacheExpiry " +
                                                                        "where CACHEKEY = :cachekey", data.CacheValue, data.CacheExpiry, data.CacheKey);

            if (result.RecordsChanged > 0)
            {
                this._memoryCache.Set(data.CacheKey, data.CacheValue, _timeout);
            }
            return result;
        }

        [Transaction]
        public ISaveResult DeleteSelectedGlobalcacheDetails(string cachekey)
        {
            var result = new SaveResult();
            var entity = context.EMS_GLOBAL_CACHE.FirstOrDefault(x => x.CACHEKEY == cachekey);
            try
            {
                context.EMS_GLOBAL_CACHE.Remove(entity);
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Database error while deleting the cache: {ExceptionMessage}", ex.Message);
                result.Errors.Add("Database error while deleting the cache");
                throw;
            }
            return result;
        }

    }
}
