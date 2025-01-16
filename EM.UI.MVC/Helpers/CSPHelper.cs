using System;
using System.Configuration;
using System.Text;
using Datadog.Trace.Annotations;

namespace EM.UI.MVC.Helpers
{
    public class CSPHelper
    {
        private const string wssurl = " wss://*.certent.com ";
        private const string walkmeUrls = 
            "https://playerserver.walkme.com " +
            "https://ec.walkme.com " +
            "https://cdn.walkme.com " +
            "https://papi.walkme.com " +
            "https://ec-playback.walkme.com " +
            "https://workstation.walkme.com";

        private readonly string LogiBaseUrl;

        public CSPHelper()
        {
            LogiBaseUrl = ConfigurationManager.AppSettings["LogiBaseUrl"] ?? string.Empty;
        }

        /// <summary>
        /// Get a more strict version of our Content Security Policy header.
        /// </summary>
        /// <returns>String of Content Security Policy.</returns>
        /// <remarks>This CSP is compatible with and required for BofA environments.</remarks>
        /// <seealso cref="GetRelaxedCSPHeader"/>
        [Trace]
        public string GetStrictCSPHeader(string nonce, bool allowUnsafeAttributes)
        {
            if (string.IsNullOrWhiteSpace(nonce)) throw new ArgumentException(nameof(nonce));

            nonce = "nonce-" + nonce;

            var sb = new StringBuilder();

            sb.Append("default-src 'self'; ");
            sb.Append("object-src 'self'; ");
            sb.Append("frame-src 'self'; ");
            sb.Append("base-uri 'self'; ");
            sb.Append("connect-src 'self' https://bam.nr-data.net https://acsbapp.com; ");
            sb.Append("form-action 'self' https://uschat1.contivio.com https://help.insightsoftware.com; ");
            sb.Append("font-src 'self' data: https://cdnjs.cloudflare.com https://fonts.gstatic.com https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net; ");
            sb.Append("img-src 'self' https: data: blob:; ");
            sb.AppendFormat("style-src 'self' '{0}' https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net https://font.googleapis.com 'report-sample'; ", allowUnsafeAttributes ? "unsafe-inline" : nonce);
            sb.AppendFormat("style-src-elem 'self' '{0}' https://uschat1.contivio.com https://cdnjs.cloudflare.com https://fonts.googleapis.com https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net https://font.googleapis.com; ", allowUnsafeAttributes ? "unsafe-inline" : nonce);
            sb.AppendFormat("script-src 'self' '{0}' https://tracker.totango.com https://bam.nr-data.net https://js-agent.newrelic.com https://cdn.jsdelivr.net https://font.googleapis.com 'report-sample'; ", allowUnsafeAttributes ? "unsafe-eval" : nonce);
            sb.AppendFormat("script-src-elem 'self' '{0}' https://js-agent.newrelic.com https://tracker.totango.com https://uschat1.contivio.com https://acsbap.com https://acsbapp.com https://bam.nr-data.net https://madcappulse.certent.com https://cdnjs.cloudflare.com https://cdn.jsdelivr.net https://font.googleapis.com https://acsbapp.com; ", allowUnsafeAttributes ? "unsafe-inline" : nonce);

            sb.Append("report-uri /em/api/csp/CSPErrorReport");

            return sb.ToString();
        }

        /// <summary>
        /// Gets the relaxed version of our Content Security Policy header.
        /// </summary>
        /// <returns>A <see cref="string"/> representing the relaxed CSP header value.</returns>
        /// <remarks>This CSP is compatible with EM and NextGen environments at the moment.</remarks>
        /// <seealso cref="GetStrictCSPHeader(string, bool)"/>
        [Trace]
        public string GetRelaxedCSPHeader()
        {
            var sb = new StringBuilder();
            sb.AppendFormat("default-src 'self' {0} {1}; ", wssurl, LogiBaseUrl);
            sb.AppendFormat("object-src 'self' {0} {1} {2}; ", wssurl, LogiBaseUrl, walkmeUrls);
            sb.AppendFormat("frame-src 'self' {0} {1} {2}; ", wssurl, LogiBaseUrl, walkmeUrls);
            sb.AppendFormat("frame-ancestors {0}; ", walkmeUrls);
            sb.AppendFormat("base-uri 'self' {0} {1}; ", wssurl, LogiBaseUrl);
            sb.AppendFormat("connect-src 'self' {0} {1} {1}/discovery/api/version {2} https://bam.nr-data.net https://acsbapp.com; ", wssurl, LogiBaseUrl, walkmeUrls);
            sb.AppendFormat("form-action 'self' {0} {1} https://uschat1.contivio.com https://help.insightsoftware.com; ", wssurl, LogiBaseUrl);
            sb.AppendFormat("font-src 'self' data: {0} {1} {2} https://cdnjs.cloudflare.com https://fonts.gstatic.com https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net; ", wssurl, LogiBaseUrl, walkmeUrls);
            sb.AppendFormat("img-src 'self' https: data: blob: {0} {1} {2} https://s3.walkmeusercontent.com https://d3sbxpiag177w8.cloudfront.net; ", wssurl, LogiBaseUrl, walkmeUrls);
            sb.AppendFormat("style-src 'unsafe-inline' 'self' {0} {1} {1}/discovery/embed/embed.css {2} https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net https://*.googleapis.com 'report-sample'; ", wssurl, LogiBaseUrl, walkmeUrls);
            sb.AppendFormat("style-src-elem 'unsafe-inline' 'self' {0} {1} {1}/discovery/embed/embed.css {2} https://uschat1.contivio.com https://cdnjs.cloudflare.com https://*.googleapis.com https://maxcdn.bootstrapcdn.com https://cdn.jsdelivr.net https://*.googleapis.com; ", wssurl, LogiBaseUrl, walkmeUrls);
            sb.AppendFormat("script-src 'unsafe-eval' 'unsafe-inline' 'self' {0} {1} {1}/discovery/embed/embed.js {2} https://tracker.totango.com https://bam.nr-data.net https://js-agent.newrelic.com https://cdn.jsdelivr.net https://*.googleapis.com 'report-sample'; ", wssurl, LogiBaseUrl, walkmeUrls);
            sb.AppendFormat("script-src-elem 'unsafe-inline' 'self' {0} {1} {1}/discovery/embed/embed.js {2} https://js-agent.newrelic.com https://tracker.totango.com https://uschat1.contivio.com https://acsbap.com https://acsbapp.com https://bam.nr-data.net https://madcappulse.certent.com https://cdnjs.cloudflare.com https://cdn.jsdelivr.net https://*.googleapis.com https://acsbapp.com; ", wssurl, LogiBaseUrl, walkmeUrls);
            sb.AppendFormat("worker-src 'self' {0} blob:; ", walkmeUrls);

            sb.Append("report-uri /em/api/csp/CSPErrorReport");

            return sb.ToString();
        }
    }
}
