using NewRelic.Api.Agent;
using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Web.Mvc;

namespace EM.UI.MVC.Helpers
{

    public class CSPHelper
    {
        public string Nonce { get; }
        public bool Active { get; }
        private const string BAML_CSP = "default-src 'self';" +
                                        "base-uri 'self';" +
                                        "connect-src 'self' https://bam.nr-data.net https://app.pendo.io https://acsbapp.com;" +
                                        "form-action 'self' https://uschat1.contivio.com https://help.insightsoftware.com;" +
                                        "font-src 'self' https://cdnjs.cloudflare.com https://fonts.gstatic.com https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net data:;" +
                                        "img-src 'self' https://sdr.totango.com https://bam.nr-data.net https://app.pendo.io https://fonts.gstatic.com https://fonts.googleapis.com data:;" +
                                        "style-src 'self' 'unsafe-inline' https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net https://fonts.googleapis.com;" +
                                        "style-src-elem 'self' 'unsafe-inline' https://uschat1.contivio.com https://cdnjs.cloudflare.com https://fonts.googleapis.com https://cdn.pendo.io https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net https://fonts.googleapis.com;" +
                                        "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdn.pendo.io https://app.pendo.io https://tracker.totango.com https://bam.nr-data.net https://js-agent.newrelic.com https://cdn.jsdelivr.net https://fonts.googleapis.com;" +
                                        "script-src-elem 'self' 'unsafe-inline' 'unsafe-eval' https://js-agent.newrelic.com https://tracker.totango.com https://uschat1.contivio.com https://cdn.pendo.io https://app.pendo.io https://acsbap.com https://acsbapp.com https://js-agent.newrelic.com https://bam.nr-data.net https://madcappulse.certent.com https://cdnjs.cloudflare.com https://cdn.jsdelivr.net https://fonts.googleapis.com https://acsbapp.com;";
        private const string RO = "report-uri /em/api/csp/CSPErrorReport;";

        /// <summary>
        /// constructor
        /// </summary>
        public CSPHelper()
        {
            Active = BrandingHelper.IsBamlBrand() || BrandingHelper.IsNextGenBrand();
            Nonce = Active ? GenerateNonce() : "";
        }

        ///<summary>
        ///Get Content Security Policy for BAML only, string empty for other branding name.
        ///</summary>
        /// <returns>String of Content Security Policy depending on branding</returns>
        [Transaction]
        public string GetCSP(bool allowUnsafeAttributesInCsp)
        {
            if (Active)
                return GetCSPWithNonce(allowUnsafeAttributesInCsp);
            return string.Empty;
        }

        ///<summary>
        ///Get Content Security Policy Report Only for BAML, string empty for other branding name.
        ///</summary>
        /// <returns>String of Content Security Policy Report Only depending on branding</returns>
        [Transaction]
        public string GetCSPRO(bool allowUnsafeAttributesInCsp)
        {
            if (Active)
                return $"{GetCSPWithNonce(allowUnsafeAttributesInCsp)}{RO}";
            return string.Empty;
        }

        /// <summary>
        /// Generates a random nonce
        /// </summary>
        /// [Transaction]
        private string GenerateNonce()
        {
            string nonce = null;
            using (var rng = RandomNumberGenerator.Create())
            {
                var nonceBytes = new byte[32];
                rng.GetBytes(nonceBytes);
                nonce = Convert.ToBase64String(nonceBytes);
            }

            return nonce;
        }

        /// <summary>
        /// Generates a random nonce
        /// </summary>
        /// [Transaction]
        private string GetCSPWithNonce(bool allowUnsafeAttributesInCsp)
        {
            string LogiBaseUrl = "";
            string unsafeInline = "'unsafe-inline'";
            string unsafeEval = "'unsafe-eval'";
            string nonce = "'nonce-" + Nonce + "'";


            string cspXML = "";

            if (BrandingHelper.IsNextGenBrand())
            {
                allowUnsafeAttributesInCsp = true;
                LogiBaseUrl = ConfigurationManager.AppSettings["LogiBaseUrl"];
                string wssurl = " wss://*.certent.com";
                cspXML = "default-src 'self' " + wssurl + LogiBaseUrl + ";" +
                   "object-src 'self' " + wssurl + LogiBaseUrl + ";" +
                   "frame-src 'self' " + wssurl + LogiBaseUrl + ";" +
                   "base-uri 'self' " + wssurl + LogiBaseUrl + ";" +
                   "connect-src 'self' " + wssurl + wssurl + LogiBaseUrl + "/discovery/api/version " + LogiBaseUrl + " https://bam.nr-data.net https://app.pendo.io https://acsbapp.com;" +
                   "form-action 'self'  " + wssurl + LogiBaseUrl + " https://uschat1.contivio.com https://help.insightsoftware.com;" +
                   "font-src 'self'  " + wssurl + LogiBaseUrl + " https://cdnjs.cloudflare.com https://fonts.gstatic.com https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net data:;" +
                   "img-src 'self'  " + wssurl + LogiBaseUrl + " https://sdr.totango.com https://bam.nr-data.net https://app.pendo.io https://fonts.gstatic.com https://*.googleapis.com data:;" +
                   "style-src " + wssurl + (allowUnsafeAttributesInCsp ? unsafeInline : nonce) + " 'self'  " + LogiBaseUrl + "/discovery/embed/embed.css " + LogiBaseUrl + " https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net https://*.googleapis.com;" +
                   "style-src-elem " + wssurl + (allowUnsafeAttributesInCsp ? unsafeInline : nonce) + " 'self' " + LogiBaseUrl + "/discovery/embed/embed.css  " + LogiBaseUrl + " https://uschat1.contivio.com https://cdnjs.cloudflare.com https://*.googleapis.com https://cdn.pendo.io https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net https://*.googleapis.com;" +
                   "script-src 'self' " + wssurl + (allowUnsafeAttributesInCsp ? unsafeEval : nonce) + " " + LogiBaseUrl + "/discovery/embed/embed.js " + LogiBaseUrl + " https://cdn.pendo.io https://app.pendo.io https://tracker.totango.com https://bam.nr-data.net https://js-agent.newrelic.com https://cdn.jsdelivr.net https://*.googleapis.com;" +
                   "script-src-elem " + wssurl + (allowUnsafeAttributesInCsp ? unsafeInline : nonce) + " 'self' " + LogiBaseUrl + "/discovery/embed/embed.js " + LogiBaseUrl + " https://js-agent.newrelic.com https://tracker.totango.com https://uschat1.contivio.com https://cdn.pendo.io https://app.pendo.io https://acsbap.com https://acsbapp.com https://bam.nr-data.net https://madcappulse.certent.com https://cdnjs.cloudflare.com https://cdn.jsdelivr.net https://*.googleapis.com https://acsbapp.com;";
            }
            else
            {
                cspXML = "default-src 'self';" +
                   "object-src 'self';" +
                   "frame-src 'self' " + LogiBaseUrl + ";" +
                   "base-uri 'self';" +
                   "connect-src 'self' https://bam.nr-data.net https://app.pendo.io https://acsbapp.com;" +
                   "form-action 'self' https://uschat1.contivio.com https://help.insightsoftware.com;" +
                   "font-src 'self' https://cdnjs.cloudflare.com https://fonts.gstatic.com https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net data:;" +
                   "img-src 'self' https://sdr.totango.com https://bam.nr-data.net https://app.pendo.io https://fonts.gstatic.com https://font.googleapis.com data:;" +
                   "style-src " + (allowUnsafeAttributesInCsp ? unsafeInline : nonce) + " 'self' https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net https://font.googleapis.com;" +
                   "style-src-elem " + (allowUnsafeAttributesInCsp ? unsafeInline : nonce) + " 'self' https://uschat1.contivio.com https://cdnjs.cloudflare.com https://fonts.googleapis.com https://cdn.pendo.io https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net https://font.googleapis.com;" +
                   "script-src 'self' " + (allowUnsafeAttributesInCsp ? unsafeEval : nonce) + " https://cdn.pendo.io https://app.pendo.io https://tracker.totango.com https://bam.nr-data.net https://js-agent.newrelic.com https://cdn.jsdelivr.net https://font.googleapis.com;" +
                   "script-src-elem " + nonce + " 'self' https://js-agent.newrelic.com https://tracker.totango.com https://uschat1.contivio.com https://cdn.pendo.io https://app.pendo.io https://acsbap.com https://acsbapp.com https://bam.nr-data.net https://madcappulse.certent.com https://cdnjs.cloudflare.com https://cdn.jsdelivr.net https://font.googleapis.com https://acsbapp.com;";
            }

            return cspXML;
        }



    }
}