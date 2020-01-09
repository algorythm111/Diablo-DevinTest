using EM.Utilities.Extensions;
using log4net;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.Caching;
using System.Web;

namespace EM.UI.MVC.Helpers
{
    public static class BrandingHelper
    {
        private const string TDABrandingUrlsKey = "SOA_TDA_BRANDING_URLS";

        private static readonly ILog _logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly ObjectCache _cache = MemoryCache.Default;

        public const string TDA_BRAND_CLASS = "tda";
        public const string TDA_BRAND_COMPANY = "TD Ameritrade";

        private static object lockObj = new object();

        public static string GetBrandClass(string companyName)
        {
            return IsTdaBrand() ? TDA_BRAND_CLASS : companyName;
        }

        public static bool IsTdaBrand()
        {
            var isTdaBrand = false;

            try
            {
                string tdaBrandingUrlsFromAppSettings = ConfigurationManager.AppSettings.Get("DefaultTDABrandingUrls");
                _logger.Debug($"[BrandingHelper] TDA Branding Urls from AppSettings: {tdaBrandingUrlsFromAppSettings ?? "NULL"}");

                string tdaBrandingUrls = !string.IsNullOrEmpty(tdaBrandingUrlsFromAppSettings) ? tdaBrandingUrlsFromAppSettings : GetTDABrandingUrlsFromDatabase();
                _logger.Debug($"[BrandingHelper] TDA Branding Urls: {tdaBrandingUrls}");

                if (!string.IsNullOrEmpty(tdaBrandingUrls))
                {
                    var host = HttpContext.Current.Request.Url.Host;
                    var tdaBrandingUrlsList = tdaBrandingUrls.Split(';');

                    if (tdaBrandingUrlsList.Any(url => host.Contains(url)))
                    {
                        _logger.Debug("[BrandingHelper] Host matched with one of the TDA branding urls");
                        isTdaBrand = true;
                    }
                }
            }
            catch (Exception e)
            {
                _logger.Error("[BrandingHelper] Error while request SOA_TDA_BRANDING_URLS Schema property", e);
            }

            return isTdaBrand;
        }

        private static string GetTDABrandingUrlsFromDatabase()
        {
            string tdaBrandingUrls = string.Empty;

            try
            {
                lock(lockObj) {
                    tdaBrandingUrls = GetTDABrandingUrlsFromCache();

                    if(string.IsNullOrEmpty(tdaBrandingUrls))
                    {
                        _logger.Debug("[BrandingHelper] Reading TDA Branding Urls from DB");
                        var connectionString = ConfigurationManager.ConnectionStrings["OracleContext"]?.ConnectionString;
                        if (connectionString != null)
                        {
                            var sql = $"SELECT VALUE FROM EMS_SCHEMA_PROPERTY WHERE NAME = '{TDABrandingUrlsKey}'";
                            try
                            {
                                using (var con = new OracleConnection(connectionString))
                                {
                                    con.Open();
                                    using (var cmd = new OracleCommand(sql, con))
                                    {
                                        var res = cmd.ExecuteScalar();
                                        if (res != null)
                                        {
                                            tdaBrandingUrls = res.ToString();
                                            _logger.Debug($"[BrandingHelper] TDA Branding Urls from DB {tdaBrandingUrls}");
                                        }
                                    }
                                }
                            }
                            catch (Exception e)
                            {
                                _logger.Error($"[BrandingHelper] Error while read {TDABrandingUrlsKey} Schema property", e);
                            }
                        }

                        if(!string.IsNullOrEmpty(tdaBrandingUrls))
                            _cache.Set(TDABrandingUrlsKey, tdaBrandingUrls, new CacheItemPolicy());

                        _logger.Debug($"[BrandingHelper] {TDABrandingUrlsKey} from API: {tdaBrandingUrls}");
                    }

                }
            }
            catch (Exception e)
            {
                _logger.Error($"[BrandingHelper] Error while read {TDABrandingUrlsKey} Schema property", e);
            }

            return tdaBrandingUrls;
        }

        private static string GetTDABrandingUrlsFromCache()
        {
            object cacheValue = _cache.Get(TDABrandingUrlsKey);
            return cacheValue != null ? cacheValue.ToString() : string.Empty;
        }
    }
}