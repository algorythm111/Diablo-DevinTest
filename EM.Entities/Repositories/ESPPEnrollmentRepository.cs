using EM.BusinessLogic.Equityholders;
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
    public class ESPPEnrollmentRepository : SessionInfoRepository, IESPPEnrollmentRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ESPPEnrollmentRepository(IOracleContext databaseContext) : base(databaseContext) { }

        [Transaction]
        public List<ESPPEmployeeEnrollmentShallow> GetESPPEnrollments(int companyId, int equityHolderId)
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
            var entities = context.Database.SqlQuery<ESPPEmployeeEnrollmentRaw>(
                @"begin pkg_espp_employeeenrollment.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var enrollments = new List<ESPPEmployeeEnrollmentShallow>();
            ESPPEmployeeEnrollmentShallow enrollment;
            var translator = new ESPPEnumTranslator();
            foreach (var entity in entities)
            {
                enrollment = new ESPPEmployeeEnrollmentShallow();
                enrollment.AsOfDate = entity.ASOFDATE;
                enrollment.EnrollmentPeriodId = entity.ENROLLMENTPERIODID.ToInt();
                enrollment.EquityHolderId = entity.EQUITYHOLDERID.ToInt();
                enrollment.FairMarketValueAtGrant = entity.FMVATGRANT;
                enrollment.GrantDate = entity.GRANTDATE;
                enrollment.Id = entity.ENROLLMENTID.ToInt();
                enrollment.OfferingPeriodId = entity.OFFERINGPERIODID.ToInt();
                enrollment.PurchasePeriodId = entity.PURCHASEPERIODID?.ToInt();
                enrollment.Status = translator.TranslateEsppEnrollmentStatus(entity.ENROLLMENTSTATUS);
                enrollment.WithrawDate = entity.WITHDRAWDATE;
                enrollments.Add(enrollment);
            }
            if (Log.IsDebugEnabled) Log.DebugFormat("Method: {0}, Execution Time: {1} Milliseconds, Record Count: {2}",
                System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, enrollments.Count);
            return enrollments;
        }

        [Transaction]
        public List<ESPPEnrollment> GetESPPEnrollmentsByEquityHolderId(int companyId, int equityHolderId)
        {
            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_ENROLLMENT>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            predicate = predicate.And(x => x.EQUITYHOLDERID == equityHolderId);
            return QueryESPPEnrollments(predicate);
        }

        [Trace]
        private List<ESPPEnrollment> QueryESPPEnrollments(Expression<Func<ESPP_EMPLOYEE_ENROLLMENT, bool>> predicate)
        {
            var enrollments = new List<ESPPEnrollment>();
            var entities = context.ESPP_EMPLOYEE_ENROLLMENTS.AsExpandable()
                .Where(predicate).ToArray()
                .GroupBy(x => new { x.EQUITYHOLDERID, x.OFFERINGPERIODID, x.ENROLLMENTID })
                .Select(x => x.OrderByDescending(y => y.ASOFDATE).FirstOrDefault())
                .Select(x => new
                {
                    Id = x.ENROLLMENTID,
                    OfferingPeriodId = x.OFFERINGPERIODID,
                    EnrollmentPeriodId = x.ENROLLMENTPERIODID,
                    AsOfDate = x.ASOFDATE,
                    GrantDate = x.GRANTDATE,
                    FairMarketValueAtGrant = x.FMVATGRANT,
                    Status = x.ENROLLMENTSTATUS,
                    PayrollElections = context.ESPP_PAYROLL_ELECTIONS
                        .Where(y => y.ENROLLMENTID == x.ENROLLMENTID && (x.ESPP_OFFERING_PERIOD.ESPPPLANID.HasValue ?
                            y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.ESPPPLANID == x.ESPP_OFFERING_PERIOD.ESPPPLANID.Value :
                            y.EQUITYHOLDERID == x.EQUITYHOLDERID))
                        .OrderBy(z => z.ASOFDATE),
                    EquityholderId = x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                    PlanId = x.ESPP_OFFERING_PERIOD.ESPPPLANID,
                    EquityholderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                    EquityholderData = x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA,
                    FractionRefund = x.FRACTIONREFUND,
                    OverlimitRefund = x.OVERLIMITREFUND
                });
            var translator = new ESPPEnumTranslator();
            var equityHolderTranslator = new EquityHolderEnumTranslator();
            foreach (var entity in entities)
            {
                var enrollment = new ESPPEnrollment();
                var payrollElections = new List<ESPPElection>();
                enrollment.Id = entity.Id.ToInt();
                enrollment.OfferingPeriodId = entity.OfferingPeriodId.ToInt();
                enrollment.EnrollmentPeriodId = entity.EnrollmentPeriodId.ToInt();
                enrollment.AsOfDate = entity.AsOfDate;
                enrollment.FairMarketValueAtGrant = entity.FairMarketValueAtGrant;
                enrollment.Status = translator.TranslateEsppEnrollmentStatus(entity.Status);
                enrollment.PlanId = entity.PlanId.ToInt();
                enrollment.FractionRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.FractionRefund == null ? "N" : entity.FractionRefund);
                enrollment.OverlimitRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.OverlimitRefund == null ? "N" : entity.OverlimitRefund);
                enrollment.Equityholder = new EquityHolder()
                {
                    Id = entity.EquityholderId.ToInt(),
                    EquityHolderCode = entity.EquityholderCode,
                    FirstName = entity.FirstName,
                    LastName = entity.LastName,
                    MiddleName = entity.MiddleName,
                    EquityHolderCompanyInfo = new EquityHolderCompanyInfo()
                    {
                        Status = equityHolderTranslator.TranslateEquityHolderStatus(entity.EquityholderData.Where(x =>
                                        x.ASOFDATE == entity.EquityholderData.Max(y => y.ASOFDATE)).Max(x => x.STATUSCODE))
                    }
                };
                foreach (var electionEntity in entity.PayrollElections)
                {
                    var election = new ESPPElection();
                    election.ElectionDate = electionEntity.ASOFDATE;
                    election.ElectionAmount = electionEntity.ELECTIONAMT;
                    election.ElectionContributionMethod = translator.TranslateElectionContributionMethod(electionEntity.PERCENTORDOLLAR);
                    election.ElectionTypes = new List<EnrollmentElectionType>();
                    if (election.ElectionContributionMethod == ElectionContributionMethod.Dollar || election.ElectionContributionMethod == ElectionContributionMethod.Percentage)
                    {
                        election.ElectionTypes.Add(EnrollmentElectionType.PayrollChange);
                    }
                    if (election.ElectionContributionMethod == ElectionContributionMethod.LumpSum)
                    {
                        election.ElectionTypes.Add(EnrollmentElectionType.LumpSum);
                    }
                    if (electionEntity.WITHDRAW == "Y")
                    {
                        election.ElectionTypes.Add(EnrollmentElectionType.Withdraw);
                    }
                    if (electionEntity.REFUND == "Y")
                    {
                        election.ElectionTypes.Add(EnrollmentElectionType.Refund);
                    }
                    if (electionEntity.SUSPEND == "Y")
                    {
                        election.ElectionTypes.Add(EnrollmentElectionType.Suspend);
                        election.EsppContributionStatus = ESPPElectionStatus.SuspendPayrollContributions;
                    }
                    else if (electionEntity.WITHDRAW == "Y")
                    {
                        election.EsppContributionStatus = ESPPElectionStatus.WithdrawFromOfferingPeriod;
                    }
                    else
                    {
                        election.EsppContributionStatus = ESPPElectionStatus.None;
                    }
                    election.ElectionSource = translator.TranslateElectionSource(electionEntity.SYSENTRYSOURCE);
                    election.EsppPlanId = enrollment.PlanId;
                    election.EnrollmentPeriodId = enrollment.EnrollmentPeriodId;
                    election.EnrollmentId = electionEntity.ENROLLMENTID.ToInt();
                    election.EquityHolderId = electionEntity.EQUITYHOLDERID.ToInt();
                    election.OfferingPeriodId = entity.OfferingPeriodId.ToInt();
                    payrollElections.Add(election);
                }
                enrollment.PayrollElections = payrollElections;
                enrollments.Add(enrollment);
            }
            return enrollments;
        }
    }
}
