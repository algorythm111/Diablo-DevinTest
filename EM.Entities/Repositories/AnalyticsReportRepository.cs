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
                var p4 = new OracleParameter("p_CertIssue", OracleDbType.RefCursor, ParameterDirection.Output);
                var p5 = new OracleParameter("p_Client", OracleDbType.RefCursor, ParameterDirection.Output);
                var p6 = new OracleParameter("p_ClientAff", OracleDbType.RefCursor, ParameterDirection.Output);
                var p7 = new OracleParameter("p_outcomeScenario", OracleDbType.RefCursor, ParameterDirection.Output);
                var p8 = new OracleParameter("p_osOverrides", OracleDbType.RefCursor, ParameterDirection.Output);
                var p9 = new OracleParameter("p_OSSched", OracleDbType.RefCursor, ParameterDirection.Output);
                var p10 = new OracleParameter("p_OSSeries", OracleDbType.RefCursor, ParameterDirection.Output); 
                var p11 = new OracleParameter("p_CSAdj", OracleDbType.RefCursor, ParameterDirection.Output);
                var p12 = new OracleParameter("p_debt", OracleDbType.RefCursor, ParameterDirection.Output);
                var p13 = new OracleParameter("p_debtIssue", OracleDbType.RefCursor, ParameterDirection.Output);
                var p14 = new OracleParameter("p_employee", OracleDbType.RefCursor, ParameterDirection.Output);
                var p15 = new OracleParameter("p_exTransLed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p16 = new OracleParameter("p_grIssue", OracleDbType.RefCursor, ParameterDirection.Output);
                var p17 = new OracleParameter("p_optionPlan", OracleDbType.RefCursor, ParameterDirection.Output);
                var p18 = new OracleParameter("p_preferred", OracleDbType.RefCursor, ParameterDirection.Output);
                var p19 = new OracleParameter("p_propOptPlan", OracleDbType.RefCursor, ParameterDirection.Output);
                var p20 = new OracleParameter("p_propPref", OracleDbType.RefCursor, ParameterDirection.Output);
                var p21 = new OracleParameter("p_propSecSeries", OracleDbType.RefCursor, ParameterDirection.Output);
                var p22 = new OracleParameter("p_propSAR", OracleDbType.RefCursor, ParameterDirection.Output);
                var p23 = new OracleParameter("p_propWarrant", OracleDbType.RefCursor, ParameterDirection.Output);
                var p24 = new OracleParameter("p_SARIssue", OracleDbType.RefCursor, ParameterDirection.Output);
                var p25 = new OracleParameter("p_schedule", OracleDbType.RefCursor, ParameterDirection.Output);
                var p26 = new OracleParameter("p_schedDefn", OracleDbType.RefCursor, ParameterDirection.Output);
                var p27 = new OracleParameter("p_ss", OracleDbType.RefCursor, ParameterDirection.Output);
                var p28 = new OracleParameter("p_ssched", OracleDbType.RefCursor, ParameterDirection.Output);
                var p29 = new OracleParameter("p_seriesIssue", OracleDbType.RefCursor, ParameterDirection.Output);
                var p30 = new OracleParameter("p_seriesIssLedge", OracleDbType.RefCursor, ParameterDirection.Output);
                var p31 = new OracleParameter("p_seriesIssSched", OracleDbType.RefCursor, ParameterDirection.Output);
                var p32 = new OracleParameter("p_seriesIssTrans", OracleDbType.RefCursor, ParameterDirection.Output);
                var p33 = new OracleParameter("p_SAR", OracleDbType.RefCursor, ParameterDirection.Output);
                var p34 = new OracleParameter("p_coRangesWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p35 = new OracleParameter("p_coWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p36 = new OracleParameter("p_COSSeniorWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);                
                var p37 = new OracleParameter("p_conWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p38 = new OracleParameter("p_debtWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p39 = new OracleParameter("p_divWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p40 = new OracleParameter("p_planWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p41 = new OracleParameter("p_liqWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p42 = new OracleParameter("p_prefWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p43 = new OracleParameter("p_redWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p44 = new OracleParameter("p_ssSchedWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p45 = new OracleParameter("p_ssWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p46 = new OracleParameter("p_SARWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p47 = new OracleParameter("p_warrantsWithProposed", OracleDbType.RefCursor, ParameterDirection.Output);
                var p48 = new OracleParameter("p_warrant", OracleDbType.RefCursor, ParameterDirection.Output);
                var p49 = new OracleParameter("p_SARFMV", OracleDbType.RefCursor, ParameterDirection.Output);                
                var p50 = new OracleParameter("p_optionGrantType", OracleDbType.RefCursor, ParameterDirection.Output);
                var p51 = new OracleParameter("p_seriesIssueStatus", OracleDbType.RefCursor, ParameterDirection.Output);
                var p52 = new OracleParameter("p_secIssueType", OracleDbType.RefCursor, ParameterDirection.Output);
                var p53 = new OracleParameter("p_freq", OracleDbType.RefCursor, ParameterDirection.Output);
                 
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
                command.Parameters.Add(p14);
                command.Parameters.Add(p15);
                command.Parameters.Add(p16);
                command.Parameters.Add(p17);
                command.Parameters.Add(p18);
                command.Parameters.Add(p19);
                command.Parameters.Add(p20);
                command.Parameters.Add(p21);
                command.Parameters.Add(p22);
                command.Parameters.Add(p23);
                command.Parameters.Add(p24);
                command.Parameters.Add(p25);
                command.Parameters.Add(p26);
                command.Parameters.Add(p27);
                command.Parameters.Add(p28);
                command.Parameters.Add(p29);
                command.Parameters.Add(p30);
                command.Parameters.Add(p31);
                command.Parameters.Add(p32);
                command.Parameters.Add(p33);
                command.Parameters.Add(p34);
                command.Parameters.Add(p35);
                command.Parameters.Add(p36);
                command.Parameters.Add(p37);
                command.Parameters.Add(p38);
                command.Parameters.Add(p39);
                command.Parameters.Add(p40);
                command.Parameters.Add(p41);
                command.Parameters.Add(p42);
                command.Parameters.Add(p43);
                command.Parameters.Add(p44);
                command.Parameters.Add(p45);
                command.Parameters.Add(p46);
                command.Parameters.Add(p47);
                command.Parameters.Add(p48);
                command.Parameters.Add(p49);
                command.Parameters.Add(p50);
                command.Parameters.Add(p51);
                command.Parameters.Add(p52);
                command.Parameters.Add(p53);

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
