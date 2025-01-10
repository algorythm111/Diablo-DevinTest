using Datadog.Trace.Annotations;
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
        private const string TdaDefaultUrlSection = "DefaultTDABrandingUrls";
        private const string TdaBrandingUrlsKey = "SOA_TDA_BRANDING_URLS";
        private const string SiebertBrandingUrlsKey = "SOA_SIEBERT_BRANDING_URLS";
        private const string NextGenBrandingKey = "NextGentBrand-B7DA145A-9620-4857-B0FC-CAA442D103B8";

        private static readonly ObjectCache Cache = MemoryCache.Default;

        private static readonly ILogger Logger = Log.Logger.ForContext(typeof(BrandingHelper));

        private const string CERTENT_BRAND_CLASS = "certent";
        private const string TDA_BRAND_CLASS = "tda";
        private const string BAML_BRAND_CLASS = "baml";
        private const string SIEBERT_BRAND_CLASS = "siebert";
        private const string NEXTGEN_BRAND = "nextgen";


        private static readonly object LockUrlObj = new object();
        private static readonly object LockNextGenObj = new object();

        /// <summary>
        /// Gets the brand class for the current site based on configuration. 
        /// Possible return values: certent, baml, siebert, nextgen.
        /// </summary>
        /// <remarks>
        /// <b>Important!</b> This method relies on <see cref="HttpContext"/> and should only be used where it is accessible.
        /// </remarks>
        /// <returns>The brand class string.</returns>
        [Trace]
        public static string GetBrandClass()
        {
            return IsTdaBrand() ? TDA_BRAND_CLASS :
                   IsSiebertBrand() ? SIEBERT_BRAND_CLASS :
                   ConfigurationManager.AppSettings["CompanyName"]?.ToLowerInvariant() ?? CERTENT_BRAND_CLASS;
        }

        [Trace]
        private static bool IsSiteBrandedBy(string urlsSectionForAppSettings, string brandingUrlsKey)
        {
            var isSiteBranded = false;

            try
            {
                string brandingUrlsFromAppSettings = ConfigurationManager.AppSettings.Get(urlsSectionForAppSettings);
                Logger.Verbose("[BrandingHelper] Branding Urls from AppSettings: {urls}", brandingUrlsFromAppSettings ?? "NULL");

                string brandingUrls = !string.IsNullOrEmpty(brandingUrlsFromAppSettings) ? brandingUrlsFromAppSettings : GetBrandingUrlsFromDatabase(brandingUrlsKey);
                Logger.Verbose("[BrandingHelper] Branding Urls: {brandingUrls}", brandingUrls);

                if (!string.IsNullOrEmpty(brandingUrls))
                {
                    var host = HttpContext.Current.Request.Url.Host;
                    var tdaBrandingUrlsList = brandingUrls.Split(';');

                    if (tdaBrandingUrlsList.Any(url => host.Contains(url)))
                    {
                        Logger.Verbose("[BrandingHelper] Host matched with one of the branding urls from {brandingUrlsKey}", brandingUrlsKey);
                        isSiteBranded = true;
                    }
                }
            }
            catch (Exception e)
            {
                Logger.Error(e, "[BrandingHelper] Error while request {brandingUrlsKey} Schema property", brandingUrlsKey);
            }

            return isSiteBranded;
        }

        public static bool IsTdaBrand()
        {
            return IsSiteBrandedBy(TdaDefaultUrlSection, TdaBrandingUrlsKey);
        }

        public static bool IsSiebertBrand()
        {
            return IsSiteBrandedBy(SiebertDefaultUrlSection, SiebertBrandingUrlsKey);
        }

        public static bool IsBamlBrand()
        {
            return string.Equals(BAML_BRAND_CLASS, ConfigurationManager.AppSettings["CompanyName"],
                StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsNextGenBrand()
        {
            var isNextGenBrand = false;

            try
            {
                lock (LockNextGenObj)
                {
                    var brandingValue = GetBrandingValueFromCache(NextGenBrandingKey);

                    if (string.IsNullOrEmpty(brandingValue))
                    {
                        Logger.Debug("[BrandingHelper] Reading the Branding info from DB For NextGen Brand");
                        try
                        {
                            brandingValue = DatabaseHelper.GetDbaBrand().Result;
                            Logger.Debug("[BrandingHelper] Branding read from the DB is {brandingValue}", brandingValue);
                        }
                        catch (Exception e)
                        {
                            Logger.Error(e, "[BrandingHelper] Error while getting NextGen Brand Info");
                        }

                        if (!string.IsNullOrEmpty(brandingValue))
                        {
                            Cache.Set(NextGenBrandingKey, brandingValue, new CacheItemPolicy());
                        }
                    }

                    isNextGenBrand = !string.IsNullOrEmpty(brandingValue) &&
                                     brandingValue.Equals(NEXTGEN_BRAND, StringComparison.OrdinalIgnoreCase);
                }
            }
            catch (Exception e)
            {
                Logger.Error(e, "[BrandingHelper] Error while getting NextGen Brand Info");
            }

            return isNextGenBrand;
        }

        private static string GetBrandingUrlsFromDatabase(string brandingUrlsKey)
        {
            string brandingUrls = string.Empty;

            try
            {
                lock (LockUrlObj)
                {
                    brandingUrls = GetBrandingValueFromCache(brandingUrlsKey);

                    if (string.IsNullOrEmpty(brandingUrls))
                    {
                        Logger.Debug("[BrandingHelper] Reading Branding Urls from DB for {brandingUrlsKey}", brandingUrlsKey);
                        try
                        {
                            brandingUrls = DatabaseHelper.GetSchemaPropertyAsync(brandingUrlsKey).Result;
                            Logger.Debug("[BrandingHelper] Branding Urls from DB {brandingUrls}", brandingUrls);
                        }
                        catch (Exception e)
                        {
                            Logger.Error(e, "[BrandingHelper] Error while read {brandingUrls} Schema property", brandingUrlsKey);
                        }

                        if (!string.IsNullOrEmpty(brandingUrls))
                            Cache.Set(brandingUrlsKey, brandingUrls, new CacheItemPolicy());

                        Logger.Debug("[BrandingHelper] {brandingUrls} from API: {brandingUrls}", brandingUrlsKey, brandingUrls);
                    }

                }
            }
            catch (Exception e)
            {
                Logger.Error(e, "[BrandingHelper] Error while read {brandingUrls} Schema property", brandingUrlsKey);
            }

            return brandingUrls;
        }

        [Trace]
        private static string GetBrandingValueFromCache(string brandingKey)
        {
            object cacheValue = Cache.Get(brandingKey);
            return cacheValue != null ? cacheValue.ToString() : string.Empty;
        }
    }
}