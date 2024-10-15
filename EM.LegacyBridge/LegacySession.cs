using System;
using System.Web;
using Datadog.Trace.Annotations;

namespace EM.LegacyBridge
{
    public class LegacySession : IDisposable
    {
        /// <summary>
        /// Returns a cookie represented as a string that represents your TripleDES SUID cookie
        /// </summary>
        /// <returns>string that is really a cookie</returns>
        [Trace]
        public HttpCookie CreateEncryptedSUIDCookie(string suid, string host)
        {
            string key = GetEncryptedSUIDCookieName();

            string value = suid;
            value = LegacyCryptoHelper.Encrypt(value);
            value = HttpUtility.UrlEncode(value);

            var cookie = new HttpCookie(key, value)
            {
                HttpOnly = false
            };

            if (!host.Equals("localhost") && !host.Equals("127.0.0.1")) cookie.Secure = true;
      
            return cookie;
        }

        [Trace]
        public static string ReadEncryptedSUIDCookie(HttpRequestBase request)
        {
            string key = GetEncryptedSUIDCookieName();
            
            HttpCookie httpCookie = null;
            if (request != null) if (key != null) httpCookie = request.Cookies[key];
            if (httpCookie != null)
            {
                string value = httpCookie.Value;
                value = HttpUtility.UrlDecode(value);
                value = LegacyCryptoHelper.Decrypt(value);
                return value;
            }
            return "";
        }


        [Trace]
        public static string ReadEncryptedSUIDCookie(string cookieValue)
        {
            string value = cookieValue;
            value = HttpUtility.UrlDecode(value);
            value = LegacyCryptoHelper.Decrypt(value);
            return value;
        }

        [Trace]
        public static string GetEncryptedSUIDCookieName()
        {
            return HttpUtility.UrlEncode(LegacyCryptoHelper.Encrypt("SUID"));
        }
   

        private bool disposed;

        [Trace]
        private void Dispose(bool disposing)
        {
            if (!disposed)
            {
                disposed = true;
                Dispose();
            }
        }

        [Trace]
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        } 
    }
}
