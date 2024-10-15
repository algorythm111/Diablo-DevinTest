using System;
using System.Data;
using System.Linq;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using Oracle.ManagedDataAccess.Client;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories
{
    public class StockLedgerRepository : IVBRepository
    {
        [Trace]
        public DataSet GetReportData(IOracleContext context, ReportResult result)
        {
            var companyId = result.Report.CompanyId ?? 0;
            var asOfDate = Convert.ToDateTime(result.Report.ReportToDate);
            var securityId = result.ReportParameters.FirstOrDefault(x => x.ParamCode == "Security")?.ParamId;
            var certificateNumber = result.ReportParameters.FirstOrDefault(x => x.ParamCode == "CertificateChainNumber")?.ParamValue;
            var certificatePrefix = result.ReportParameters.FirstOrDefault(x => x.ParamCode == "CertificateChainPrefix")?.ParamValue;
            int certnumbercheck;

            //
            if (int.TryParse(certificateNumber, out certnumbercheck))
                certificateNumber = certnumbercheck.ToString();
            else
                certificateNumber = null;

            var parameters = new object[]
            {
                new OracleParameter("p_companyid", OracleDbType.Int32, ParameterDirection.Input) { Value = companyId },
                new OracleParameter("p_asofdate", OracleDbType.Date, ParameterDirection.Input) { Value = asOfDate },
                new OracleParameter("p_securityid", OracleDbType.Int32, ParameterDirection.Input) { Value = securityId },
                new OracleParameter("p_certificatenumber", OracleDbType.Int32, ParameterDirection.Input) { Value = certificateNumber },
                //new OracleParameter("p_certificateprefix", OracleDbType.Varchar2, ParameterDirection.Input) { Value = certificateNumber == null ? "" :  certificatePrefix },
                new OracleParameter("p_certificateprefix", OracleDbType.Varchar2, ParameterDirection.Input) { Value = "" },
            };

            var sql =
                $"BEGIN SP_EMS__CREATE_STK_LEDGER_RPT(InCompanyId => :p_companyid, " +
                $"InAsOfDate => :p_asofdate, InSecurityID => :p_securityid, InCertPrefix => :p_certificateprefix, InCertNbr => :p_certificatenumber);END;";
            context.Database.ExecuteSqlCommand(sql, parameters);

            var conn = context.Database.Connection as OracleConnection;
            sql = GetSelectSql();

            var ds = new DataSet();
            var dt = new DataTable("Stock Ledger");
            dt.Columns.Add("origcert", typeof(string));
            dt.Columns.Add("OrigIssueDate", typeof(string));
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("OrigRegisteredName", typeof(string));
            dt.Columns.Add("OrigShares", typeof(string));
            dt.Columns.Add("Status", typeof(string));
            dt.Columns.Add("CancellationDate", typeof(string));
            dt.Columns.Add("NewShares", typeof(string));
            dt.Columns.Add("NewRegisterredName", typeof(string));
            dt.Columns.Add("NewCert", typeof(string));
            //extension method
            dt.SafeLoad(sql, conn);

            ds.Tables.Add(dt);
            return ds;
        }
        
        [Trace]
        private string GetSelectSql()
        {
            return
                $" select OrigCert, to_char(OrigIssueDate,F_EMS_COMPANY_DATE_FORMAT(companyid)) as OrigIssueDate, ID, OrigRegisteredName, " +
                $"        to_char(OrigShares,'999,999,990.99') as OrigShares, " +
                $"        Status, " +
                $"     decode(CancellationDate,null,' ',to_char(CancellationDate,F_EMS_COMPANY_DATE_FORMAT(companyid))) as CancellationDate," +
                $"     decode(NewShares,null,' ',to_char(NewShares,'999,999,990')) as NewShares, " +
                $"     NewRegisterredName, NewCert " +
                $" from (" +
                $" select decode(OrigPrefix,null,trim(to_char(OrigCert))," +
                $"     OrigPrefix||trim(to_char(OrigCert))) as OrigCert, ID, OrigRegisteredName, " +
                $"     OrigIssueDate, " +
                $"     decode(statuscode,'A','Active','T','Transferred','C','Cancelled','R','Repurchased'," +
                $"     'S','Split') as Status, nvl(OrigShares,0) OrigShares, " +
                $"     CancellationDate," +
                $"     decode(NewCert,null,' ',decode(NewPrefix,null,trim(to_char(NewCert))," +
                $"     NewPrefix||trim(to_char(NewCert)))) as NewCert, " +
                $"     nvl(NewRegisteredName,' ') as NewRegisterredName, NewShares, companyid " +
                $" from (" +
                $" select st.*, NVL(NVL(eq1.equityholdercode, eq2.equityholdercode),' ') ID, si1.companyid " +
                $" from ems_stock_ledger_temp st, " +
                $"      bs__ems_security_issue si1, ems_equityholder eq1," +
                $"      bs__ems_security_issue si2, ems_equityholder eq2 " +
                $" where origcert is not null " +
                $"   and si1.securityissueid (+) = st.origsecurityissueid and eq1.equityholderid (+) = si1.equityholderid" +
                $"   and si2.securityissueid (+) = st.newsecurityissueid and eq2.equityholderid (+) = si2.equityholderid " +
                $" order by origprefix,origcert " +
                $" ))";
        }
    }
}
