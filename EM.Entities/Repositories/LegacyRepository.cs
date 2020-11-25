using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Users;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class LegacyRepository : SessionInfoRepository, ILegacyRepository
    {
        public LegacyRepository(IOracleContext databaseContext) : base(databaseContext)
        {
        }

        [Transaction]
        public void RegisterMultipleSessionVars(string suid, Dictionary<string, string> vars, bool safetyCheck = true)
        {

            var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (session?.USERID == null) return;

            if (safetyCheck)
            {
                foreach (var entry in vars)
                {
                    StageSessionVarSafety(session.SESSIONID, session.USERID.Value, entry.Key, entry.Value);
                }
            }
            else
            {

                foreach (var entry in vars)
                {
                    StageSessionVar(session.SESSIONID, session.USERID.Value, entry.Key, entry.Value);
                }
            }

            context.SaveChanges();
        }

        [Transaction]
        public void RegisterMultipleSessionVars(decimal sessionId, decimal userId, Dictionary<string, string> vars, bool safetyCheck = true)
        {
            if (safetyCheck)
            {
                foreach (var entry in vars)
                {
                    StageSessionVarSafety(sessionId, userId, entry.Key, entry.Value);
                }
            }
            else
            {

                foreach (var entry in vars)
                {
                    StageSessionVar(sessionId, userId, entry.Key, entry.Value);
                }
            }

            context.SaveChanges();
        }

        [Transaction]
        public void RegisterSessionVar(string suid, string key, string value)
        {
            var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (session?.USERID == null) return;

            StageSessionVarSafety(session.SESSIONID, session.USERID.Value, key, value);

            context.SaveChanges();
        }

        [Transaction]
        public string ReadSessionVar(string suid, string key)
        {
            var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (session == null) return "";

            var existingEntry =
                context.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(
                    x => x.SESSIONID == session.SESSIONID && x.KEY == key);

            if (existingEntry != null)
            {
                string value = existingEntry.VALUE;
                return value;
            }
            return "";
        }

        [Transaction]
        public string ReadSessionVar(decimal sessionId, string key)
        {
            var existingEntry =
                context.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(
                    x => x.SESSIONID == sessionId && x.KEY == key);

            if (existingEntry != null)
            {
                string value = existingEntry.VALUE;
                return value;
            }
            return "";
        }

        [Transaction]
        public void RemoveSessionVar(string suid, string key)
        {
            bool saveFailed;

            do
            {
                saveFailed = false;

                var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                if (session == null) return;

                var existingEntry =
                    context.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(
                        x => x.SESSIONID == session.SESSIONID && x.KEY == key);

                if (existingEntry != null)
                {
                    context.BS__EMS_WEB_SITE_SESSION_VARS.Remove(existingEntry);
                    try
                    {
                        context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        if (ex.GetType() == typeof(DbUpdateConcurrencyException))
                            saveFailed = true;
                    }
                }

            } while (saveFailed);


        }

        [Transaction]
        public void RemoveSessionVar(decimal sessionId, string key)
        {
            bool saveFailed;
            do
            {
                saveFailed = false;

                var existingEntry =
                    context.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(
                        x => x.SESSIONID == sessionId && x.KEY == key);

                if (existingEntry != null)
                {
                    context.BS__EMS_WEB_SITE_SESSION_VARS.Remove(existingEntry);
                    try
                    {
                        context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        if (ex.GetType() == typeof(DbUpdateConcurrencyException))
                            saveFailed = true;
                    }
                }

            } while (saveFailed);


        }

        [Transaction]
        public void RemoveMultipleSessionVars(string suid, List<string> keys)
        {
            bool saveFailed;
            do
            {
                var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                if (session == null) return;

                var entities =
                    context.BS__EMS_WEB_SITE_SESSION_VARS.Where(
                        x => keys.Contains(x.KEY) && x.SESSIONID == session.SESSIONID);
                context.BS__EMS_WEB_SITE_SESSION_VARS.RemoveRange(entities);

                saveFailed = false;

                try
                {
                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    if (ex.GetType() == typeof(DbUpdateConcurrencyException))
                        saveFailed = true;
                }

            } while (saveFailed);

        }

        [Transaction]
        public void RemoveMultipleSessionVars(decimal sessionId, List<string> keys)
        {
            bool saveFailed;
            do
            {
                var entities =
                    context.BS__EMS_WEB_SITE_SESSION_VARS.Where(
                        x => keys.Contains(x.KEY) && x.SESSIONID == sessionId);
                context.BS__EMS_WEB_SITE_SESSION_VARS.RemoveRange(entities);

                saveFailed = false;
                try
                {
                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    if (ex.GetType() == typeof(DbUpdateConcurrencyException))
                        saveFailed = true;
                }

            } while (saveFailed);
        }

        [Transaction]
        public void ClearCompanySessionVars(decimal sessionId)
        {
            bool saveFailed;
            do
            {
                List<string> keys = new List<string>
                    {
                        "COMPANYCOUNT",
                        "COMPANYID",
                        "COMPANYCOUNTRY",
                        "ROLECOUNT",
                        "ROLEID",
                        "PARENTROLEID",
                        "USERID",
                        "EQUITYHOLDERID",
                        "RETURNURL",
                        "VALIDIPADDRESS"
                    };
                var killedVars =
                    context.BS__EMS_WEB_SITE_SESSION_VARS.Where(x =>
                        x.SESSIONID == sessionId && !keys.Contains(x.KEY));
                context.BS__EMS_WEB_SITE_SESSION_VARS.RemoveRange(killedVars);

                var killedData = context.BS__EMS_WEB_SITE_SESSION_DATA.Where(x => x.SESSIONID == sessionId);
                context.BS__EMS_WEB_SITE_SESSION_DATA.RemoveRange(killedData);

                saveFailed = false;
                try
                {
                    context.SaveChanges();
                }
                catch (Exception ex)
                {
                    if (ex.GetType() == typeof(DbUpdateConcurrencyException))
                        saveFailed = true;
                }

            } while (saveFailed);

        }

        [Transaction]
        public void ClearRoleSessionVars(decimal sessionId)
        {
            var keys = new List<string>();
            keys.Add("COMPANYID");
            keys.Add("COMPANYCOUNT");
            keys.Add("PROXY_COMPANYID");
            keys.Add("PROXY_EQUITYHOLDER_USERID");
            keys.Add("SEEN_MKTPRICE_NOTIFY");
            RemoveMultipleSessionVars(sessionId, keys);
        }

        [Trace]
        private void StageSessionVarSafety(decimal sessionId, decimal userId, string key, string value)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (string.IsNullOrEmpty(value)) return;



            // find out if this var already exists and torch it first if so, otherwise we hit a unique key constraint
            var existingEntry =
                context.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(
                    x => x.SESSIONID == sessionId && x.KEY == key);
            if (existingEntry != null)
            {
                existingEntry.LASTMODDATETIME = DateTime.Now;
                existingEntry.LASTMODUSERID = userId;
                existingEntry.VALUE = value;
                context.Entry(existingEntry).State = EntityState.Modified;
                context.BS__EMS_WEB_SITE_SESSION_VARS.Attach(existingEntry);
            }
            else
            {
                var newEntry = new BS__EMS_WEB_SITE_SESSION_VAR
                {
                    SESSIONID = sessionId,
                    KEY = key,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = userId,
                    VALUE = value
                };

                context.BS__EMS_WEB_SITE_SESSION_VARS.Add(newEntry);
            }


        }

        /// <summary>
        /// Warning - this will explode if the var already exists!
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="userId"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        [Trace]
        private void StageSessionVar(decimal sessionId, decimal userId, string key, string value)
        {
            if (string.IsNullOrEmpty(key)) return;
            if (string.IsNullOrEmpty(value)) return;

            var newEntry = new BS__EMS_WEB_SITE_SESSION_VAR
            {
                SESSIONID = sessionId,
                KEY = key,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                VALUE = value
            };

            context.BS__EMS_WEB_SITE_SESSION_VARS.Add(newEntry);
        }

    }
}
