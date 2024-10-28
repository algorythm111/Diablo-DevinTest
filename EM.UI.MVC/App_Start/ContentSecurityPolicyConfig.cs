using System;
using System.Configuration;
using System.Security.Cryptography;
using Datadog.Trace.Annotations;
using EM.UI.MVC.Helpers;
using Owin;

namespace EM.UI.MVC
{
    public static class ContentSecurityPolicyConfig
    {
        private static readonly Serilog.ILogger Logger = Serilog.Log.ForContext(typeof(ContentSecurityPolicyConfig));

        [Trace]
        public static IAppBuilder AddContentSecurityPolicy(this IAppBuilder app)
        {
            bool.TryParse(ConfigurationManager.AppSettings["EnforceContentSecurityPolicy"], out bool enforceContentSecurityPolicy);
            string headerName = enforceContentSecurityPolicy
                ? "Content-Security-Policy" : "Content-Security-Policy-Report-Only";

            bool isNextGen = BrandingHelper.IsNextGenBrand();
            CSPHelper cspHelper = new CSPHelper();

            Logger.Debug("Adding CSP header configuration... headerName = {HeaderName}, isNextGen = {IsNextGen}", headerName, isNextGen);

            app.Use((context, next) =>
            {
                if (isNextGen)
                {
                    string header = cspHelper.GetCSPHeaderForNextGen();
                    context.Response.Headers.Add(headerName, new[] { header });
                }
                else
                {
                    var nonce = GenerateNonce();
                    context.Set("CSPNonce", nonce);

                    // Certain libs require the use of inline styles: JQWidgets, Syncfusion ej2, TinyMCE, Help.
                    string path = context.Request.Uri.AbsolutePath;
                    bool allowUnsafeAttributesInCsp = path.StartsWith("/em/help", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(path, "/em/Reports/Loader", StringComparison.OrdinalIgnoreCase) // JQWidgets
                        || string.Equals(path, "/em/Edit/Document", StringComparison.OrdinalIgnoreCase) // ej2
                        || string.Equals(path, "/em/Administration/FileManager/Index", StringComparison.OrdinalIgnoreCase) // ej2
                        || string.Equals(path, "/em/Administration/Communication/Index", StringComparison.OrdinalIgnoreCase); // TinyMCE

                    string header = cspHelper.GetCSPHeader(nonce, allowUnsafeAttributesInCsp);
                    context.Response.Headers.Add(headerName, new[] { header });
                }

                return next();
            });

            return app;
        }

        /// <summary>
        /// Generates a random nonce.
        /// The value has to be unique for each HTTP request.
        /// </summary>
        [Trace]
        private static string GenerateNonce()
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
    }
}