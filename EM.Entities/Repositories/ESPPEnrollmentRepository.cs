using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.ESPP;
using EM.Entities.Extensions;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using LinqKit;
using NewRelic.Api.Agent;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.Repositories
{
    public class ESPPEnrollmentRepository : SessionInfoRepository, IESPPEnrollmentRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<ESPPEnrollmentRepository>();

        IOracleFunctions oracleFunctions;

        public ESPPEnrollmentRepository(
            IOracleContext databaseContext,
            IOracleFunctions oracleFunctions)
            : base(databaseContext)
        {
            this.oracleFunctions = oracleFunctions;
        }

        [Transaction]
        public Tuple<int, List<ESPPEnrollmentList>> GetESPPEnrollmentList(
            int companyId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters = null,
            string sortColumn = null,
            bool sortDescending = false)
        {
            // build queries
            var query = GetESPPEnrollmentListQuery(companyId);
            var filterExpression = GetESPPEnrollmentListFilterExpression(filters);
            var filterQuery = query.Where(filterExpression);
            var orderedQuery = GetOrderedQuery(filterQuery, sortColumn, sortDescending);

            // execute database requests
            var count = query.Count();
            var list = orderedQuery.Skip(pageSize * page).Take(pageSize).ToList();

            return Tuple.Create(count, list);
        }

        [Trace]
        private IQueryable<ESPPEnrollmentList> GetESPPEnrollmentListQuery(int companyId)
        {
            var F_TO_CHAR = oracleFunctions.F_TO_CHAR;
            var F_CONCAT = oracleFunctions.F_CONCAT;

            var enrollmentStatusQuery = GetEnrollmentStatusQuery();
            var enrollmentTypeQuery = GetEnrollmentTypeQuery();
            var payrollAmountQuery = GetPayrollAmountQuery();

            var query = context.ESPP_OFFERING_PERIODS
                .Where(x => x.COMPANYID == companyId)
                .LeftJoin(context.ESPP_EMPLOYEE_ENROLLMENTS, x => x.OFFERINGPERIODID, x => x.OFFERINGPERIODID, (op, en) => new { op, en })
                .LeftJoin(context.ESPP_PAYROLL_ELECTION_HISTORY, x => x.en.ENROLLMENTID, x => x.ENROLLMENTID, (x, ele) => new { x.op, x.en, ele })
                .LeftJoin(context.ESPP_ENROLLMENT_PERIODS, x => (decimal?)x.ele.ENROLLMENTPERIODID, x => (decimal?)x.ENROLLMENTPERIODID, (x, ep) => new { x.op, x.en, x.ele, ep })
                .LeftJoin(context.ESPP_PURCHASE_PERIODS, x => x.ep.PURCHASEPERIODID, x => (decimal?)x.PURCHASEPERIODID, (x, enrollpp) => new { x.op, x.en, x.ele, x.ep, enrollpp })
                .LeftJoin(context.ESPP_PURCHASE_PERIODS, x => x.en.PURCHASEPERIODID, x => x.PURCHASEPERIODID, (x, pp) => new { x.op, x.en, x.ele, x.ep, x.enrollpp, pp })
                .LeftJoin(context.ESPP_OFFERING_PERIODS, x => x.en.ROLLFWDTOOP, x => x.OFFERINGPERIODID, (x, rop) => new { x.op, x.en, x.ele, x.ep, x.enrollpp, x.pp, rop })
                .AsExpandable()
                .Select(x => new ESPPEnrollmentList()
                {
                    ElectionDate = x.ele.ASOFDATE,
                    EnrollmentId = (int)x.en.ENROLLMENTID,
                    EnrollmentStatus = enrollmentStatusQuery.Invoke(x.ele, x.op, x.en, x.rop),
                    EnrollmentType = enrollmentTypeQuery.Invoke(x.ele),
                    Equityholdercode = x.en.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    LastModDateTime = x.en.LASTMODDATETIME,
                    Name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.en.EQUITYHOLDERID, "H", null, null),
                    OfferingPeriodID = (int)x.en.OFFERINGPERIODID,
                    OpBeginDate = DbFunctions.TruncateTime(x.en.ESPP_OFFERING_PERIOD.OFFERINGBEGINDATE),
                    OpEndDate = DbFunctions.TruncateTime(x.en.ESPP_OFFERING_PERIOD.OFFERINGENDDATE),
                    OpName = x.op.OFFERINGPERIODNUM,
                    PayrollAmount = payrollAmountQuery.Invoke(x.ele),
                    //PayrollLocation = "TODO",
                    //PayrollSiteId = "TODO",
                    PlanName = x.op.ESPP_PLAN.ESPPPLANNAME,
                    PpBeginDate = x.pp.PERIODBEGINDATE,
                    PpEndDate = x.pp.PERIODENDDATE,
                    PpName = F_TO_CHAR.Invoke(context.ESPP_PURCHASE_PERIODS.FirstOrDefault(p => p.PURCHASEPERIODID == x.en.PURCHASEPERIODID).PURCHASEPERIODNUM.Value, null),
                    //TerminationDate = x.x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Where(ehd => ehd.ASOFDATE <= x.y.ASOFDATE).OrderByDescending(ehd => ehd.ASOFDATE).First().STATUSCODE == "T" 
                    //    ? x.x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Where(ehd => ehd.ASOFDATE <= x.y.ASOFDATE).OrderByDescending(ehd => ehd.ASOFDATE).First().ASOFDATE
                    //    : null
                });

            return query;
        }

        private Expression<Func<ESPP_PAYROLL_ELECTION_HISTORY, ESPP_OFFERING_PERIOD, ESPP_EMPLOYEE_ENROLLMENT, ESPP_OFFERING_PERIOD, string>> GetEnrollmentStatusQuery()
        {
            var F_TO_CHAR = oracleFunctions.F_TO_CHAR;
            var F_CONCAT = oracleFunctions.F_CONCAT;

            return (ele, op, en, rop) => ele.WITHDRAW == "Y" ? "Withdrawn"
                            : op.ROLL_FORWARD_TO_NEW_OFFERING == "O" ? "Enrolled"
                                : !en.ROLLFWDTOOP.HasValue ? "Enrolled"
                                   : F_CONCAT.Invoke("RFwd To ", rop.OFFERINGPERIODNUM);
        }

        private Expression<Func<ESPP_PAYROLL_ELECTION_HISTORY, string>> GetEnrollmentTypeQuery()
        {
            return x => x.ELECTIONTYPE == "E" ? "Enrollment Period Change"
                       : x.ENROLLMENTTYPE == "Initial" ? "Enrollment Period Change"
                       : x.ENROLLMENTTYPE;
        }

        private Expression<Func<ESPP_PAYROLL_ELECTION_HISTORY, string>> GetPayrollAmountQuery()
        {
            var F_TO_CHAR = oracleFunctions.F_TO_CHAR;
            var F_CONCAT = oracleFunctions.F_CONCAT;

            return x => x.PERCENTORDOLLAR == "%" ? F_CONCAT.Invoke(F_TO_CHAR.Invoke(x.ELECTIONAMT.Value, null), "%")
                        : x.PERCENTORDOLLAR == "$" ? F_CONCAT.Invoke("$", F_TO_CHAR.Invoke(x.ELECTIONAMT.Value, null))
                        : x.PERCENTORDOLLAR == "L" ? F_TO_CHAR.Invoke(x.ELECTIONAMT.Value, null)
                        : "";
        }

        [Trace]
        private IQueryable<ESPPEnrollmentList> GetESPPEnrollmentListQuery0(int companyId)
        {
            var F_TO_CHAR = oracleFunctions.F_TO_CHAR;
            var F_CONCAT = oracleFunctions.F_CONCAT;

            var query = context.ESPP_EMPLOYEE_ENROLLMENTS
                .Where(x => x.ESPP_OFFERING_PERIOD.COMPANYID == companyId)
                .LeftJoin(context.ESPP_PAYROLL_ELECTION_HISTORY, x => x.ENROLLMENTID, x => x.ENROLLMENTID, (x, y) => new { x, y })
                .LeftJoin(context.ESPP_PURCHASE_PERIODS, x => x.x.PURCHASEPERIODID, x => x.PURCHASEPERIODID, (x, y) => new { x.x, x.y, z = y })
                .LeftJoin(context.ESPP_OFFERING_PERIODS, x => x.x.ROLLFWDTOOP, x => x.OFFERINGPERIODID, (x, y) => new { x.x, x.y, x.z, d = y })
                .AsExpandable()
                .Select(x => new ESPPEnrollmentList()
                {
                    ElectionDate = x.y.ASOFDATE,
                    EnrollmentId = (int)x.x.ENROLLMENTID,
                    EnrollmentStatus = x.y.WITHDRAW == "Y" ? "Withdrawn"
                                            : x.x.ESPP_OFFERING_PERIOD.ROLL_FORWARD_TO_NEW_OFFERING == "O" ? "Enrolled"
                                                : !x.x.ROLLFWDTOOP.HasValue ? "Enrolled"
                                                    : F_CONCAT.Invoke("RFwd To ", x.d.OFFERINGPERIODNUM),
                    EnrollmentType = x.y.ELECTIONTYPE == "E" ? "Enrollment Period Change"
                                   : x.y.ENROLLMENTTYPE == "Initial" ? "Enrollment Period Change"
                                   : x.y.ENROLLMENTTYPE,
                    Equityholdercode = x.x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    LastModDateTime = x.x.LASTMODDATETIME,
                    Name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.x.EQUITYHOLDERID, "H", null, null),
                    OfferingPeriodID = (int)x.x.OFFERINGPERIODID,
                    OpBeginDate = DbFunctions.TruncateTime(x.x.ESPP_OFFERING_PERIOD.OFFERINGBEGINDATE),
                    OpEndDate = DbFunctions.TruncateTime(x.x.ESPP_OFFERING_PERIOD.OFFERINGENDDATE),
                    OpName = x.x.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM,
                    PayrollAmount = x.y.PERCENTORDOLLAR == "%" ? F_CONCAT.Invoke(F_TO_CHAR.Invoke(x.y.ELECTIONAMT.Value, null), "%")
                                  : x.y.PERCENTORDOLLAR == "$" ? F_CONCAT.Invoke("$", F_TO_CHAR.Invoke(x.y.ELECTIONAMT.Value, null))
                                  : x.y.PERCENTORDOLLAR == "L" ? F_TO_CHAR.Invoke(x.y.ELECTIONAMT.Value, null)
                                  : "",
                    //PayrollLocation = "TODO",
                    //PayrollSiteId = "TODO",
                    PlanName = x.x.ESPP_OFFERING_PERIOD.ESPP_PLAN.ESPPPLANNAME,
                    PpBeginDate = x.z.PERIODBEGINDATE,
                    PpEndDate = x.z.PERIODENDDATE,
                    PpName = F_TO_CHAR.Invoke(context.ESPP_PURCHASE_PERIODS.FirstOrDefault(p => p.PURCHASEPERIODID == x.x.PURCHASEPERIODID).PURCHASEPERIODNUM.Value, null),
                    //TerminationDate = x.x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Where(ehd => ehd.ASOFDATE <= x.y.ASOFDATE).OrderByDescending(ehd => ehd.ASOFDATE).First().STATUSCODE == "T" 
                    //    ? x.x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA.Where(ehd => ehd.ASOFDATE <= x.y.ASOFDATE).OrderByDescending(ehd => ehd.ASOFDATE).First().ASOFDATE
                    //    : null
                });

            return query;
        }

        [Trace]
        private IQueryable<ESPPEnrollmentList> GetESPPEnrollmentListFilterQuery(IQueryable<ESPPEnrollmentList> query, Dictionary<string, List<string>> filters)
        {
            return query
                .Where(x => x.LastModDateTime, x => x.LastModDateTime, filters)
                .Where(x => x.ElectionDate, x => x.ElectionDate, filters)
                .Where(x => x.EnrollmentId, x => x.EnrollmentId, filters)
                .Where(x => x.EnrollmentStatus, x => x.EnrollmentStatus, filters)
                .Where(x => x.EnrollmentType, x => x.EnrollmentType, filters)
                .Where(x => x.Equityholdercode, x => x.Equityholdercode, filters)
                .Where(x => x.Name, x => x.Name, filters)
                .Where(x => x.OfferingPeriodID, x => x.OfferingPeriodID, filters)
                .Where(x => x.OpBeginDate, x => x.OpBeginDate, filters)
                .Where(x => x.OpEndDate, x => x.OpEndDate, filters)
                .Where(x => x.OpName, x => x.OpName, filters)
                .Where(x => x.PayrollAmount, x => x.PayrollAmount, filters)
                .Where(x => x.PayrollLocation, x => x.PayrollLocation, filters)
                .Where(x => x.PayrollSiteId, x => x.PayrollSiteId, filters)
                .Where(x => x.PlanName, x => x.PlanName, filters)
                .Where(x => x.PpBeginDate, x => x.PpBeginDate, filters)
                .Where(x => x.PpEndDate, x => x.PpEndDate, filters)
                .Where(x => x.PpName, x => x.PpName, filters)
                .Where(x => x.TerminationDate, x => x.TerminationDate, filters);
        }


        [Trace]
        private Expression<Func<ESPPEnrollmentList, bool>> GetESPPEnrollmentListFilterExpression(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<ESPPEnrollmentList>();

            if (filters == null) return predicate;

            if (filters.ContainsKey("equityholdercode") && filters["equityholdercode"].Count > 0)
            {
                var searchItem = filters["equityholdercode"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.Equityholdercode.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("planName") && filters["planName"].Count > 0)
            {
                var searchItems = filters["planName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => searchItems.Contains(x.PlanName));
            }

            if (filters.ContainsKey("ppBeginDate") && filters["ppBeginDate"].Count == 2)
            {
                var startDate = filters["ppBeginDate"][0].ToDateTime().Date;
                var endDate = filters["ppBeginDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.PpBeginDate >= startDate && x.PpEndDate <= endDate);
            }

            if (filters.ContainsKey("ppName") && filters["ppName"].Count > 0)
            {
                var searchItems = filters["ppName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => searchItems.Contains(x.PpName.ToLower()));
            }

            if (filters.ContainsKey("opName") && filters["opName"].Count > 0)
            {
                var searchItems = filters["opName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => searchItems.Contains(x.OpName.ToLower()));
            }

            return predicate;
        }

        private IOrderedQueryable<ESPPEnrollmentList> GetOrderedQuery(IQueryable<ESPPEnrollmentList> query, string sortColumn, bool sortDescending)
        {
            if (string.IsNullOrWhiteSpace(sortColumn))
            {
                return query.OrderBy(x => x.PlanName)
                    .ThenBy(x => x.EnrollmentId)
                    .ThenBy(x => x.Equityholdercode)
                    .ThenBy(x => x.ElectionDate);
            }

            var sortExpression = GetESPPEnrollmentListSortExpression(sortColumn);

            return sortDescending
                    ? query.OrderByDescending(sortExpression)
                    : query.OrderBy(sortExpression);
        }

        [Trace]
        private Expression<Func<ESPPEnrollmentList, object>> GetESPPEnrollmentListSortExpression(string sortCol)
        {
            switch (sortCol)
            {
                case "equityholdercode": return x => x.Equityholdercode;
                case "planName": return x => x.PlanName;
                case "ppBeginDate": return x => x.PpBeginDate;
                case "ppEndDate": return x => x.PpEndDate;
                case "ppName": return x => x.PpName;
                case "opName": return x => x.OpName;
                case "offeringPeriod": return x => x.OfferingPeriodID;
                case "enrollmentStatus": return x => x.EnrollmentStatus;
                case "electionDate": return x => x.ElectionDate;
                case "opBeginDate": return x => x.OpBeginDate;
                case "opEndDate": return x => x.OpEndDate;
                case "payrollAmount": return x => x.PayrollAmount;
                case "enrollmentType": return x => x.EnrollmentType;
                case "lastModDateTime": return x => x.LastModDateTime;
                case "terminationDate": return x => x.TerminationDate;
                case "payrollSiteId": return x => x.PayrollSiteId;
                case "payrollLocation": return x => x.PayrollLocation;
                case "name":
                default: return x => x.Name;
            }
        }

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
            Log.Debug($"Method: {System.Reflection.MethodBase.GetCurrentMethod().Name}, Execution Time: {(DateTime.Now - begin).TotalMilliseconds} Milliseconds, Record Count: {enrollments.Count}");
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
                    election.ElectionId = electionEntity.PAYROLLELECTIONID.ToInt();
                    payrollElections.Add(election);
                }
                enrollment.PayrollElections = payrollElections;
                enrollments.Add(enrollment);
            }
            return enrollments;
        }
    }
}
