using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Features;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class FeatureCacheRepository
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<FeatureCacheRepository>();
        private readonly ConcurrentDictionary<decimal, Lazy<Task<List<FeatureCode>>>> _enabledFeaturesCache;
        private readonly ConcurrentDictionary<(string, decimal), Lazy<IsFeatureEnabledResult>> _isFeatureEnabledCache;

        public FeatureCacheRepository()
        {
            _enabledFeaturesCache = new ConcurrentDictionary<decimal, Lazy<Task<List<FeatureCode>>>>();
            _isFeatureEnabledCache = new ConcurrentDictionary<(string, decimal), Lazy<IsFeatureEnabledResult>>();
        }

        public Task<List<FeatureCode>> GetEnabledFeaturesFromCache(decimal companyId, Func<Task<List<FeatureCode>>> fetchEnabledFeatureCodes)
        {
            return _enabledFeaturesCache.GetOrAdd(companyId, new Lazy<Task<List<FeatureCode>>>(fetchEnabledFeatureCodes)).Value;
        }

        public IsFeatureEnabledResult GetIsFeatureEnabledFromCache(string featureCode, decimal companyId, Func<IsFeatureEnabledResult> isFeatureEnabledInternal)
        {
            return _isFeatureEnabledCache.GetOrAdd((featureCode.ToUpper(), companyId), new Lazy<IsFeatureEnabledResult>(isFeatureEnabledInternal)).Value;
        }

        public void ClearCompanyCache(decimal companyId)
        {
            _enabledFeaturesCache.TryRemove(companyId, out _);
            _isFeatureEnabledCache.Keys
                .Where(k => k.Item2 == companyId)
                .ToList()
                .ForEach(k => _isFeatureEnabledCache.TryRemove(k, out _));
        }
    }
}
