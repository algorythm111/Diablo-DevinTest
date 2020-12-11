using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.ESPP;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class ESPPEnrollmentPeriodRepository : SessionInfoRepository, IESPPEnrollmentPeriodRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ESPPEnrollmentPeriodRepository(IOracleContext databaseContext) : base(databaseContext) { }

        [Transaction]
        public List<ESPPEnrollmentPeriod> GetESPPEnrollmentPeriodsByEquityHolderCode(int companyId, string equityHolderCode)
        {
            var begin = DateTime.Now;
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (string.IsNullOrWhiteSpace(equityHolderCode))
            {
                throw new ArgumentException("Argument is null or white space.", nameof(equityHolderCode));
            }
            var enrollmentPeriodsRaw = context.Database.SqlQuery<ESPPEnrollmentPeriodRaw>(
                @"begin pkg_espp_enrollmentperiod.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholdercode => :EQUITYHOLDERCODE, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERCODE", equityHolderCode),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var enrollmentPeriods = MapRawToBusinessObject(enrollmentPeriodsRaw);
            if (Log.IsDebugEnabled) Log.DebugFormat("Method: {0}, Execution Time: {1} Milliseconds, Record Count: {2}",
                System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, enrollmentPeriods.Count);
            return enrollmentPeriods;
        }

        [Transaction]
        public List<ESPPEnrollmentPeriod> GetESPPEnrollmentPeriodsByEquityHolderId(int companyId, int equityHolderId)
        {
            HashSet<decimal> enrollmentPeriodIds = new HashSet<decimal>(
                context.ESPP_EMPLOYEE_ENROLLMENTS.Where(x => x.EQUITYHOLDERID == equityHolderId).Select(x => x.ENROLLMENTPERIODID));
            var predicate = PredicateBuilder.True<ESPP_ENROLLMENT_PERIOD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => enrollmentPeriodIds.Contains(x.ENROLLMENTPERIODID));
            return QueryESPPEnrollmentPeriods(predicate);
        }

        [Transaction]
        public List<ESPPEnrollmentPeriod> GetESPPEnrollmentPeriodsByEquityHolderIdShallow(int companyId, int equityHolderId)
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
            var enrollmentPeriodsRaw = context.Database.SqlQuery<ESPPEnrollmentPeriodRaw>(
                @"begin pkg_espp_enrollmentperiod.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var enrollmentPeriods = MapRawToBusinessObject(enrollmentPeriodsRaw);
            if (Log.IsDebugEnabled) Log.DebugFormat("Method: {0}, Execution Time: {1} Milliseconds, Record Count: {2}",
                System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, enrollmentPeriods.Count);
            return enrollmentPeriods;
        }

        [Trace]
        private List<ESPPEnrollmentPeriod> QueryESPPEnrollmentPeriods(Expression<Func<ESPP_ENROLLMENT_PERIOD, bool>> predicate)
        {
            var enrollmentPeriods = new List<ESPPEnrollmentPeriod>();

            var entities =
                context.ESPP_ENROLLMENT_PERIODS.AsExpandable().Where(predicate).Select(x => new
                {
                    Id = x.ENROLLMENTPERIODID,
                    Prefix = x.PREFIX,
                    Description = x.DESCRIPTION,
                    EnrollmentBeginDate = x.ENROLLMENTBEGINDATE,
                    EnrollmentEndDate = x.ENROLLMENTENDDATE,
                    EnrollmentNumber = x.ENROLLMENTNUMBER,
                    CloseDayCutOffTime = x.LASTDAYTIME,
                    PurchasePeriodId = x.PURCHASEPERIODID,
                    OfferingPeriodId = x.OFFERINGPERIODID
                }).OrderByDescending(x => x.EnrollmentEndDate);


            foreach (var entity in entities)
            {
                var period = new ESPPEnrollmentPeriod();
                period.Id = entity.Id.ToInt();
                period.Prefix = entity.Prefix;
                period.Description = entity.Description;
                period.BeginDate = entity.EnrollmentBeginDate;
                period.EndDate = entity.EnrollmentEndDate;
                period.EnrollmentNumber = entity.EnrollmentNumber;
                period.CloseDayCutOffTime = entity.CloseDayCutOffTime;
                period.PurchasePeriodId = entity.PurchasePeriodId?.ToInt();
                period.OfferingPeriodId = entity.OfferingPeriodId.ToInt();
                enrollmentPeriods.Add(period);
            }
            return enrollmentPeriods;
        }

        [Trace]
        private List<ESPPEnrollmentPeriod> MapRawToBusinessObject(List<ESPPEnrollmentPeriodRaw> raw)
        {
            var enrollmentPeriods = new List<ESPPEnrollmentPeriod>();
            ESPPEnrollmentPeriod enrollmentPeriod;
            var translator = new ESPPEnumTranslator();
            foreach (var record in raw)
            {
                enrollmentPeriod = new ESPPEnrollmentPeriod();
                enrollmentPeriod.BeginDate = record.ENROLLMENTBEGINDATE;
                enrollmentPeriod.CloseDayCutOffTime = record.LASTDAYTIME;
                enrollmentPeriod.Description = record.DESCRIPTION;
                enrollmentPeriod.EndDate = record.ENROLLMENTENDDATE;
                enrollmentPeriod.EnrollmentNumber = record.ENROLLMENTNUMBER;
                enrollmentPeriod.Id = record.ENROLLMENTPERIODID.ToInt();
                enrollmentPeriod.OfferingPeriodId = record.OFFERINGPERIODID.ToInt();
                enrollmentPeriod.Prefix = record.PREFIX;
                enrollmentPeriod.PurchasePeriodId = record.PURCHASEPERIODID?.ToInt();
                enrollmentPeriods.Add(enrollmentPeriod);
            }
            return enrollmentPeriods;
        }
    }
}
