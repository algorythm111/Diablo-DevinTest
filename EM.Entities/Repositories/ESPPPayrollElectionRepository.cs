using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class ESPPPayrollElectionRepository : SessionInfoRepository, IESPPPayrollElectionRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ESPPPayrollElectionRepository(IOracleContext databaseContext) : base(databaseContext) { }

        public List<ESPPPayrollElectionShallow> GetESPPPayrollElections(int companyId, int equityHolderId)
        {
            var begin = DateTime.Now;
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (equityHolderId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(equityHolderId), "Argument must be greater than zero.");
            }
            var entities = context.Database.SqlQuery<ESPPPayrollElectionRaw>(
                @"begin pkg_espp_payrollelection.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var payrollElections = new List<ESPPPayrollElectionShallow>();
            ESPPPayrollElectionShallow payrollElection;
            var translator = new ESPPEnumTranslator();
            foreach (var entity in entities)
            {
                payrollElection = new ESPPPayrollElectionShallow();
                payrollElection.AsOfDate = entity.ASOFDATE;
                payrollElection.ElectionAmount = entity.ELECTIONAMT;
                payrollElection.EnrollmentId = entity.ENROLLMENTID.ToInt();
                payrollElection.EquityHolderId = entity.EQUITYHOLDERID.ToInt();
                payrollElection.EsppPlanId = entity.ESPPPLANID.ToInt();
                payrollElection.Modification = string.IsNullOrWhiteSpace(entity.MODIFICATION) ? false : entity.MODIFICATION.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                payrollElection.PercentOrDollar = translator.TranslateElectionContributionMethod(entity.PERCENTORDOLLAR??string.Empty);
                payrollElection.Refund = string.IsNullOrWhiteSpace(entity.REFUND)? false : entity.REFUND.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                payrollElection.RefundTransactionId = entity.REFUNDTXNID?.ToInt();
                payrollElection.Suspend = string.IsNullOrWhiteSpace(entity.SUSPEND) ? false : entity.SUSPEND.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                payrollElection.SystmeEntrySource = translator.TranslateElectionSource(entity.SYSENTRYSOURCE??string.Empty);
                payrollElection.Withdraw = string.IsNullOrWhiteSpace(entity.WITHDRAW) ? false : entity.WITHDRAW.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                payrollElections.Add(payrollElection);
            }
            if (Log.IsDebugEnabled) Log.DebugFormat("Method: {0}, Execution Time: {1} Milliseconds, Record Count: {2}",
                System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, payrollElections.Count);
            return payrollElections;
        }

        public List<ESPPPayrollElectionHistoryShallow> GetESPPPayrollElectionHistory(int companyId, int equityHolderId)
        {
            var begin = DateTime.Now;
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (equityHolderId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(equityHolderId), "Argument must be greater than zero.");
            }
            var entities = context.Database.SqlQuery<ESPPPayrollElectionHistoryRaw>(
                @"begin pkg_espp_payrollelection_hist.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var payrollElections = new List<ESPPPayrollElectionHistoryShallow>();
            ESPPPayrollElectionHistoryShallow payrollElection;
            var translator = new ESPPEnumTranslator();
            foreach (var entity in entities)
            {
                payrollElection = new ESPPPayrollElectionHistoryShallow();
                payrollElection.AsOfDate = entity.ASOFDATE;
                payrollElection.CorrelationId = entity.CORRELATIONID?.ToInt();
                payrollElection.ElectionAmount = entity.ELECTIONAMT;
                payrollElection.EnrollmentId = entity.ENROLLMENTID.ToInt();
                payrollElection.EnrollmentType = entity.ENROLLMENTTYPE;
                payrollElection.EquityHolderId = entity.EQUITYHOLDERID.ToInt();
                payrollElection.EsppPlanId = entity.ESPPPLANID.ToInt();
                payrollElection.LastModDateTime = entity.LASTMODDATETIME;
                payrollElection.Modification = string.IsNullOrWhiteSpace(entity.MODIFICATION) ? false : entity.MODIFICATION.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                payrollElection.PercentOrDollar = translator.TranslateElectionContributionMethod(entity.PERCENTORDOLLAR ?? string.Empty);
                payrollElection.Refund = string.IsNullOrWhiteSpace(entity.REFUND) ? false : entity.REFUND.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                payrollElection.RefundTransactionId = entity.REFUNDTXNID?.ToInt();
                payrollElection.Suspend = string.IsNullOrWhiteSpace(entity.SUSPEND) ? false : entity.SUSPEND.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                payrollElection.SystmeEntrySource = translator.TranslateElectionSource(entity.SYSENTRYSOURCE ?? string.Empty);
                payrollElection.Withdraw = string.IsNullOrWhiteSpace(entity.WITHDRAW) ? false : entity.WITHDRAW.Equals("Y", StringComparison.InvariantCultureIgnoreCase);
                payrollElections.Add(payrollElection);
            }
            if (Log.IsDebugEnabled) Log.DebugFormat("Method: {0}, Execution Time: {1} Milliseconds, Record Count: {2}",
                System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, payrollElections.Count);
            return payrollElections;
        }
    }
}
