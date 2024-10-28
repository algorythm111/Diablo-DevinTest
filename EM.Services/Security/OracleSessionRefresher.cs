using System;
using System.Linq;
using EM.Entities;
using Datadog.Trace.Annotations;

namespace EM.Services.Security
{
    /// <summary>
    /// Used to refresh the timestamp of the old site session
    /// </summary>
    public class OracleSessionRefresher
    {
        /// <summary>
        /// Initiate a timestamp refresh. Fails silently if the SUID has already been purged from BS__EMS_WEB_SITE_SESSIONS
        /// </summary>
        /// <param name="suid"></param>
        [Trace]
        public void Refresh(string suid)
        {
            using (var context = new OracleContext())
            {
                var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                if (session == null) return; // silent fail
                session.TIMESTAMP = DateTime.Now;
                session.LASTMODDATETIME = DateTime.Now;
                if (session.LOGFLAG == "Y") session.LOGFLAG = "N";
                context.SaveChanges();
            }
        }
    }
}