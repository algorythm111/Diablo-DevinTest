using EM.BusinessLogic.Interfaces.Persistence;
using Oracle.ManagedDataAccess.Client;
using Serilog;
using System;
using System.Data;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class AnalyticsReportRepository : SessionInfoRepository, IAnalyticsReportRepository
    {
        public AnalyticsReportRepository(IOracleContext dbcontext) : base(dbcontext) { }

        [Transaction]
        public DataSet ReturnCompanyData(int companyId, string tableNames)
        {
            DataSet resultset = new DataSet();
            using (var dataCon = new OracleConnection(context.Database.Connection.ConnectionString))
            using (var command = new OracleCommand())
            {
                dataCon.Open();

                command.CommandText = "PKG_EMS_CAPCONTROLS.sp_GetCompanyData";
                command.CommandType = CommandType.StoredProcedure;
                command.Connection = dataCon;
                command.BindByName = true;

                var p1 = new OracleParameter("in_companyId", companyId);
                var p2 = new OracleParameter("in_TableNames", tableNames);
                var p3 = new OracleParameter("p_CarveOut", OracleDbType.RefCursor, ParameterDirection.Output);
                var p4 = new OracleParameter("p_Client", OracleDbType.RefCursor, ParameterDirection.Output);
                var p5 = new OracleParameter("p_outcomeScenario", OracleDbType.RefCursor, ParameterDirection.Output);
                var p6 = new OracleParameter("p_osSeries", OracleDbType.RefCursor, ParameterDirection.Output);
                var p7 = new OracleParameter("p_preferred", OracleDbType.RefCursor, ParameterDirection.Output);
                var p8 = new OracleParameter("p_ss", OracleDbType.RefCursor, ParameterDirection.Output);
                var p9 = new OracleParameter("p_coRangesWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p10 = new OracleParameter("p_coWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p11 = new OracleParameter("p_prefWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p12 = new OracleParameter("p_ssWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p13 = new OracleParameter("p_secIssueType", OracleDbType.RefCursor, ParameterDirection.Output);

                command.Parameters.Add(p1);
                command.Parameters.Add(p2);
                command.Parameters.Add(p3);
                command.Parameters.Add(p4);
                command.Parameters.Add(p5);
                command.Parameters.Add(p6);
                command.Parameters.Add(p7);
                command.Parameters.Add(p8);
                command.Parameters.Add(p9);
                command.Parameters.Add(p10);
                command.Parameters.Add(p11);
                command.Parameters.Add(p12);
                command.Parameters.Add(p13);

                try
                {
                    var da = new OracleDataAdapter();
                    da.SelectCommand = command;
                    da.Fill(resultset);
                    dataCon.Close();

                }
                catch (Exception ex)
                {
                    Log.Error("Unable to get the company data for Analytics reports", ex);
                }
            }

            return resultset;
        }
    }
}
