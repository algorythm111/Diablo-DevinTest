using Datadog.Trace.Annotations;
using EM.BusinessLogic.Accounting.PeriodsEndClose;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.Entities.Results;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class SessionInfoRepository : BaseRepository, ISessionInfoRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<SessionInfoRepository>();

        public SessionInfoRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        [Trace]
        public void SetSession(SessionValues sessionValues)
        {
            context.SetSession(sessionValues.SessionID, sessionValues.CompanyID, sessionValues.UserID, sessionValues.RoleID, sessionValues.IPAddress);
        }

        public async Task<ISaveResult> UpdateDbEMSessionObjectAttributes(IList<KeyValuePair<string, object>> attributes, int sessionId)
        {
            var result = new SaveResult();
            try
            {
                using (var context = new OracleContext())
                {
                    var parameters = new List<OracleParameter>();
                    var updateItems = new List<string>();
                    foreach (var attr in attributes)
                    {
                        if (attr.Key == "LogiSessionId" || attr.Key == "DataDiscoverySessionId")
                        {

                            Guid guid = Guid.Parse(attr.Value.ToString());
                            // Convert GUID to byte array
                            byte[] guidBytes = guid.ToByteArray();
                            parameters.Add(new OracleParameter(attr.Key, guidBytes));
                        }
                        else
                        {
                            parameters.Add(new OracleParameter(attr.Key, attr.Value));
                        }

                        updateItems.Add($"{attr.Key} = :{attr.Key}");
                    }
                    parameters.Add(new OracleParameter("SESSIONID", OracleDbType.Int64, sessionId, ParameterDirection.Input));
                    var updateColumnsAndValues = string.Join(",", updateItems.ToArray());
                    await context.Database.ExecuteSqlCommandAsync(
                        $"UPDATE BS__EMS_WEB_SITE_SESSION SET {updateColumnsAndValues} WHERE SESSIONID = :SESSIONID",
                        parameters.ToArray());
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error updating session attributes");
                result.Errors.Add("Error updating session attributes");
            }
            return result;
        }
    }
}