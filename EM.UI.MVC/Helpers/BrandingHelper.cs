using EM.Utilities.Extensions;
using Oracle.ManagedDataAccess.Client;
using Serilog;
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

        private static readonly ObjectCache _cache = MemoryCache.Default;

        private static ILogger logger = Log.Logger.ForContext(typeof(BrandingHelper));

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
                logger.Debug("[BrandingHelper] TDA Branding Urls from AppSettings: {urls}", tdaBrandingUrlsFromAppSettings ?? "NULL");

                string tdaBrandingUrls = !string.IsNullOrEmpty(tdaBrandingUrlsFromAppSettings) ? tdaBrandingUrlsFromAppSettings : GetTDABrandingUrlsFromDatabase();
                logger.Debug("[BrandingHelper] TDA Branding Urls: {tdaBrandingUrls}", tdaBrandingUrls);

                if (!string.IsNullOrEmpty(tdaBrandingUrls))
                {
                    var host = HttpContext.Current.Request.Url.Host;
                    var tdaBrandingUrlsList = tdaBrandingUrls.Split(';');

                    if (tdaBrandingUrlsList.Any(url => host.Contains(url)))
                    {
                        logger.Debug("[BrandingHelper] Host matched with one of the TDA branding urls");
                        isTdaBrand = true;
                    }
                }
            }
            catch (Exception e)
            {
                logger.Error(e, "[BrandingHelper] Error while request SOA_TDA_BRANDING_URLS Schema property");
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
                        logger.Debug("[BrandingHelper] Reading TDA Branding Urls from DB");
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
                                            logger.Debug("[BrandingHelper] TDA Branding Urls from DB {tdaBrandingUrls}", tdaBrandingUrls);
                                        }
                                    }
                                }
                            }
                            catch (Exception e)
                            {
                                logger.Error(e, "[BrandingHelper] Error while read {TDABrandingUrlsKey} Schema property", TDABrandingUrlsKey);
                            }
                        }

                        if(!string.IsNullOrEmpty(tdaBrandingUrls))
                            _cache.Set(TDABrandingUrlsKey, tdaBrandingUrls, new CacheItemPolicy());

                        logger.Debug("[BrandingHelper] {TDABrandingUrlsKey} from API: {tdaBrandingUrls}", TDABrandingUrlsKey, tdaBrandingUrls);
                    }

                }
            }
            catch (Exception e)
            {
                logger.Error(e, "[BrandingHelper] Error while read {TDABrandingUrlsKey} Schema property", TDABrandingUrlsKey);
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