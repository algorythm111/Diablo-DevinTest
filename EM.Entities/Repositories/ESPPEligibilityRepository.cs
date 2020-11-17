using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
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
    public class ESPPEligibilityRepository : SessionInfoRepository, IESPPEligibilityRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ESPPEligibilityRepository(IOracleContext databaseContext) : base(databaseContext) { }

        [Transaction]
        public List<ESPPEligibility> GetESPPEligibilitiesByEquityHolderId(int companyId, int equityHolderId)
        {
            var entity = context.EMS_EQUITYHOLDERS.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId);
            if (entity == null)
            {
                throw new KeyNotFoundException("Equity holder ID not found (ID: " + equityHolderId + ").");
            }
            var predicate = PredicateBuilder.True<ESPP_ELIGIBILITY>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.EQUITYHOLDERCODE == entity.EQUITYHOLDERCODE);
            return QueryESPPEligibilities(predicate);
        }

        [Transaction]
        public List<ESPPEligibilityShallow> GetESPPEligibilitiesByEquityHolderIdShallow(int companyId, int equityHolderId)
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
            var eligibiliesRaw = context.Database.SqlQuery<ESPPEligibilityRaw>(
                @"begin pkg_espp_eligibility.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var eligibilities = MapRawToBusinessObject(eligibiliesRaw);
            if (Log.IsDebugEnabled) Log.DebugFormat("Method: {0}, Execution Time: {1} Milliseconds, Record Count: {2}",
                System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, eligibilities.Count);
            return eligibilities;
        }

        [Transaction]
        public List<ESPPEligibilityShallow> GetESPPEligibilitiesByEquityHolderCode(int companyId, string equityHolderCode)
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
            var eligibiliesRaw = context.Database.SqlQuery<ESPPEligibilityRaw>(
                @"begin pkg_espp_eligibility.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholdercode => :EQUITYHOLDERCODE, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERCODE", equityHolderCode),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var eligibilities = MapRawToBusinessObject(eligibiliesRaw);
            if (Log.IsDebugEnabled) Log.DebugFormat("Method: {0}, Execution Time: {1} Milliseconds, Record Count: {2}",
                System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, eligibilities.Count);
            return eligibilities;
        }

        [Trace]
        private List<ESPPEligibilityShallow> MapRawToBusinessObject(List<ESPPEligibilityRaw> raw)
        {
            var eligibilities = new List<ESPPEligibilityShallow>();
            var transator = new ESPPEnumTranslator();
            ESPPEligibilityShallow eligibility;
            foreach (var record in raw)
            {
                eligibility = new ESPPEligibilityShallow();
                eligibility.CompanyId = record.COMPANYID.ToInt();
                eligibility.ContributionGroup = record.ESPPCONTRIBUTIONGROUP?.ToInt();
                eligibility.EligibilityDate = record.ELIGIBILITYDATE;
                eligibility.EligibilityStatus = transator.TranslateEsppEligibilityStatus(record.ELIGIBILITYSTATUS.ToInt());
                eligibility.EnrollmentNumber = record.ENROLLMENTNUMBER;
                eligibility.EnrollmentPeriodId = record.ENROLLMENTPERIODID?.ToInt();
                eligibility.EquityHolderCode = record.EQUITYHOLDERCODE;
                eligibility.EquityHolderId = record.EQUITYHOLDERID?.ToInt();
                eligibility.OfferingPeriodId = record.OFFERINGPERIODID?.ToInt();
                eligibility.Id = record.ELIGIBILITYID.ToInt();
                eligibilities.Add(eligibility);
            }
            return eligibilities;
        }

        [Trace]
        private List<ESPPEligibility> QueryESPPEligibilities(Expression<Func<ESPP_ELIGIBILITY, bool>> predicate)
        {
            var eligibilities = new List<ESPPEligibility>();
            var entities = context.ESPP_ELIGIBILITIES.AsExpandable().Where(predicate).Select(x => new
            {
                Id = x.ELIGIBILITYID,
                Status = x.ELIGIBILITYSTATUS,
                EligibilityDate = x.ELIGIBILITYDATE,
                ContributionGroup = x.ESPPCONTRIBUTIONGROUP,
                EquityHolderCode = x.EQUITYHOLDERCODE,
                EquityHolderId = context.EMS_EQUITYHOLDERS.Where(y => y.EQUITYHOLDERCODE == x.EQUITYHOLDERCODE && y.COMPANYID == x.COMPANYID).Select(y => y.EQUITYHOLDERID).FirstOrDefault(),
                EnrollmentNumber = x.ENROLLMENTNUMBER,
                EnrollmentPeriodId = x.ENROLLMENTPERIODID,
                CompanyId = x.COMPANYID
            });
            if (entities != null)
            {
                ESPP_ENROLLMENT_PERIOD enrollmentPeriod;
                foreach (var entity in entities.ToList())
                {
                    var eligibility = new ESPPEligibility();
                    eligibility.Id = entity.Id.ToInt();
                    eligibility.CompanyId = entity.CompanyId.ToInt();
                    eligibility.EligibilityStatus = (ESPPEligibilityStatus)entity.Status.ToInt();
                    eligibility.EligibilityDate = entity.EligibilityDate;
                    eligibility.ContributionGroup = (int?)entity.ContributionGroup;
                    //eligibility.EquityHolder = new EquityHolder();
                    //eligibility.EquityHolder.EquityHolderCode = entity.EquityHolderCode;
                    //if (entity.EquityHolderId > 0)
                    //{
                    //    eligibility.EquityHolder.Id = entity.EquityHolderId.ToInt();
                    //}
                    if (entity.EnrollmentNumber.HasValue)
                    {
                        enrollmentPeriod = null;
                        enrollmentPeriod = context.ESPP_ENROLLMENT_PERIODS
                            .FirstOrDefault(x => x.COMPANYID == entity.CompanyId && x.ENROLLMENTPERIODID == entity.EnrollmentPeriodId);
                        if (enrollmentPeriod != null)
                        {
                            eligibility.EnrollmentPeriod = new ESPPEnrollmentPeriod();
                            eligibility.EnrollmentPeriod.EnrollmentNumber = entity.EnrollmentNumber.ToDecimal();
                            eligibility.EnrollmentPeriod.Id = enrollmentPeriod.ENROLLMENTPERIODID.ToInt();
                            eligibility.EnrollmentPeriod.Prefix = enrollmentPeriod.PREFIX;
                            eligibility.EnrollmentPeriod.Description = enrollmentPeriod.DESCRIPTION;
                            eligibility.EnrollmentPeriod.BeginDate = enrollmentPeriod.ENROLLMENTBEGINDATE;
                            eligibility.EnrollmentPeriod.EndDate = enrollmentPeriod.ENROLLMENTENDDATE;
                            //eligibility.EnrollmentPeriod.EnrollmentNumber = enrollmentPeriod.ENROLLMENTNUMBER.ToInt();
                            eligibility.EnrollmentPeriod.CloseDayCutOffTime = enrollmentPeriod.LASTDAYTIME;
                            eligibility.EnrollmentPeriod.PurchasePeriodId = enrollmentPeriod.PURCHASEPERIODID?.ToInt();
                            eligibility.EnrollmentPeriod.OfferingPeriodId = enrollmentPeriod.OFFERINGPERIODID.ToInt();
                        }
                    }
                    eligibilities.Add(eligibility);
                }
            }
            return eligibilities;
        }
    }
}
