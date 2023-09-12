using NewRelic.Api.Agent;
using Oracle.ManagedDataAccess.Client;
using Serilog;
using System;
using System.Configuration;
using System.Linq;
using System.Runtime.Caching;
using System.Web;

namespace EM.UI.MVC.Helpers
{
    public static class BrandingHelper
    {
        private const string SiebertDefaultUrlSection = "DefaultSiebertBrandingUrls";
        private const string TDADefaultUrlSection = "DefaultTDABrandingUrls";
        private const string TDABrandingUrlsKey = "SOA_TDA_BRANDING_URLS";
        private const string SiebertBrandingUrlsKey = "SOA_SIEBERT_BRANDING_URLS";

        private static readonly ObjectCache _cache = MemoryCache.Default;

        private static ILogger logger = Log.Logger.ForContext(typeof(BrandingHelper));

        public const string TDA_BRAND_CLASS = "tda";
        public const string BAML_BRAND_CLASS = "baml";
        public const string SIEBERT_BRAND_CLASS = "siebert";
        public const string TDA_BRAND_COMPANY = "TD Ameritrade";

        private static object lockObj = new object();

        [Transaction]
        public static string GetBrandClass(string companyName)
        {
            return IsTdaBrand() ? TDA_BRAND_CLASS :
                   IsSiebertBrand() ? SIEBERT_BRAND_CLASS :
                   companyName;
        }

        [Transaction]
        public static bool IsSiteBrandedBy(string urlsSectionForAppSettings, string brandingUrlsKey)
        {
            var IsSiteBranded = false;

            try
            {
                string brandingUrlsFromAppSettings = ConfigurationManager.AppSettings.Get(urlsSectionForAppSettings);
                logger.Verbose("[BrandingHelper] Branding Urls from AppSettings: {urls}", brandingUrlsFromAppSettings ?? "NULL");

                string brandingUrls = !string.IsNullOrEmpty(brandingUrlsFromAppSettings) ? brandingUrlsFromAppSettings : GetBrandingUrlsFromDatabase(brandingUrlsKey);
                logger.Verbose("[BrandingHelper] Branding Urls: {brandingUrls}", brandingUrls);

                if (!string.IsNullOrEmpty(brandingUrls))
                {
                    var host = HttpContext.Current.Request.Url.Host;
                    var tdaBrandingUrlsList = brandingUrls.Split(';');

                    if (tdaBrandingUrlsList.Any(url => host.Contains(url)))
                    {
                        logger.Verbose("[BrandingHelper] Host matched with one of the branding urls from {brandingUrlsKey}", brandingUrlsKey);
                        IsSiteBranded = true;
                    }
                }
            }
            catch (Exception e)
            {
                logger.Error(e, "[BrandingHelper] Error while request {brandingUrlsKey} Schema property", brandingUrlsKey);
            }

            return IsSiteBranded;
        }

        public static bool IsTdaBrand()
        {
            return IsSiteBrandedBy(TDADefaultUrlSection, TDABrandingUrlsKey);
        }

        public static bool IsSiebertBrand()
        {
            return IsSiteBrandedBy(SiebertDefaultUrlSection, SiebertBrandingUrlsKey);
        }

        public static bool IsBamlBrand()
        {
            var companyName = !string.IsNullOrEmpty(ConfigurationManager.AppSettings["CompanyName"]) ? ConfigurationManager.AppSettings["CompanyName"] : string.Empty;
            return companyName.ToLower() == BAML_BRAND_CLASS;
        }

        private static string GetBrandingUrlsFromDatabase(string brandingUrlsKey)
        {
            string brandingUrls = string.Empty;

            try
            {
                lock (lockObj)
                {
                    brandingUrls = GetBrandingUrlsFromCache(brandingUrlsKey);

                    if (string.IsNullOrEmpty(brandingUrls))
                    {
                        logger.Debug("[BrandingHelper] Reading Branding Urls from DB for {brandingUrlsKey}", brandingUrlsKey);
                        var connectionString = ConfigurationManager.ConnectionStrings["OracleContext"]?.ConnectionString;
                        if (connectionString != null)
                        {
                            var sql = $"SELECT VALUE FROM EMS_SCHEMA_PROPERTY WHERE NAME = '{brandingUrlsKey}'";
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
                                            brandingUrls = res.ToString();
                                            logger.Debug("[BrandingHelper] Branding Urls from DB {brandingUrls}", brandingUrls);
                                        }
                                    }
                                }
                            }
                            catch (Exception e)
                            {
                                logger.Error(e, "[BrandingHelper] Error while read {brandingUrls} Schema property", brandingUrlsKey);
                            }
                        }

                        if (!string.IsNullOrEmpty(brandingUrls))
                            _cache.Set(brandingUrlsKey, brandingUrls, new CacheItemPolicy());

                        logger.Debug("[BrandingHelper] {brandingUrls} from API: {brandingUrls}", brandingUrlsKey, brandingUrls);
                    }

                }
            }
            catch (Exception e)
            {
                logger.Error(e, "[BrandingHelper] Error while read {brandingUrls} Schema property", brandingUrlsKey);
            }

            return brandingUrls;
        }

        [Trace]
        private static string GetBrandingUrlsFromCache(string brandingUrlsKey)
        {
            object cacheValue = _cache.Get(brandingUrlsKey);
            return cacheValue != null ? cacheValue.ToString() : string.Empty;
        }
    }
}