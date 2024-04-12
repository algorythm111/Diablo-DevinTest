using NewRelic.Api.Agent;

namespace EM.UI.MVC.Helpers
{
    public class CSPHelper
    {
        private const string BAML_CSP = "default-src 'self';" +
                                        "base-uri 'self';" +
                                        "connect-src 'self' https://bam.nr-data.net https://app.pendo.io https://*.acsbapp.com;" +
                                        "form-action 'self' https://uschat1.contivio.com https://help.insightsoftware.com;" +
                                        "font-src 'self' https://cdnjs.cloudflare.com https://fonts.gstatic.com https://maxcdn.bootstrapcdn.com data:;" +
                                        "img-src 'self' https://sdr.totango.com https://bam.nr-data.net https://app.pendo.io https://fonts.gstatic.com https://*.googleapis.com data:;" +
                                        "style-src 'self' 'unsafe-inline' https://maxcdn.bootstrapcdn.com https://*.googleapis.com;" +
                                        "style-src-elem 'self' 'unsafe-inline' https://uschat1.contivio.com https://cdnjs.cloudflare.com https://fonts.googleapis.com https://cdn.pendo.io https://maxcdn.bootstrapcdn.com https://*.googleapis.com;" +
                                        "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdn.pendo.io https://app.pendo.io https://tracker.totango.com https://bam.nr-data.net https://js-agent.newrelic.com https://*.googleapis.com;" +
                                        "script-src-elem 'self' 'unsafe-inline' 'unsafe-eval' https://js-agent.newrelic.com https://tracker.totango.com https://uschat1.contivio.com https://cdn.pendo.io https://app.pendo.io https://acsbap.com https://acsbapp.com https://js-agent.newrelic.com https://bam.nr-data.net https://madcappulse.certent.com https://cdnjs.cloudflare.com https://*.googleapis.com https://*.acsbapp.com;";
        private const string RO = "report-uri /em/api/csp/CSPErrorReport;";

        ///<summary>
        ///Get Content Security Policy for BAML only, string empty for other branding name.
        ///</summary>
        /// <returns>String of Content Security Policy depending on branding</returns>
        [Transaction]
        public static string GetCSP()
        {
            if (BrandingHelper.IsBamlBrand())
                return BAML_CSP;
            return string.Empty;
        }

        ///<summary>
        ///Get Content Security Policy Report Only for BAML, string empty for other branding name.
        ///</summary>
        /// <returns>String of Content Security Policy Report Only depending on branding</returns>
        [Transaction]
        public static string GetCSPRO()
        {
            if (BrandingHelper.IsBamlBrand())
                return $"{BAML_CSP}{RO}";
            return string.Empty;
        }
    }
}