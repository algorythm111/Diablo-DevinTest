using EM.BusinessLogic.Awards;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class ESPPRepository : SessionInfoRepository, IESPPRepository
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<ESPPRepository>();

        public ESPPRepository(IOracleContext databaseContext) : base(databaseContext)
        {

        }

        [Trace]
        public ESPPData GetEsppData(ESPPDataParameters parameters)
        {
            var begin = DateTime.Now;
            var data = new ESPPData();
            int recordCount = 0;
            if (parameters.IncludeCompanyExtended)
            {
                data.CompanyExtended = parameters.CompanyRepository.GetCompanyExtendedById(parameters.CompanyId);
#if DEBUG
                recordCount += 1;
#endif
            }
            if (parameters.ById)
            {
                #region ID only
                var equityHolder = parameters.EquityHolderRepository.FindByEquityholderCode(parameters.CompanyId, parameters.EquityHolderCode);
                if (equityHolder != null && equityHolder.Id > 0)
                {
                    data.EquityHolderId = equityHolder.Id;
                    recordCount++;
                    //Parallel.Invoke(() =>
                    //{
                    if (parameters.IncludeDispositions)
                    {
                        data.Dispositions = parameters.EsppDispositionsRepository.GetEsppDispositionsByEquityHolderIdShallow(parameters.CompanyId, equityHolder.Id);
#if DEBUG
                        recordCount += data.Dispositions.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludeEligibilities)
                    {
                        data.Eligibilities = parameters.EsppEligibilityRepository.GetESPPEligibilitiesByEquityHolderIdShallow(parameters.CompanyId, equityHolder.Id);
#if DEBUG
                        recordCount += data.Eligibilities.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludeEmployeeEnrollments)
                    {
                        data.EmployeeEnrollments = parameters.EsppEnrollmentRepository.GetESPPEnrollments(parameters.CompanyId, equityHolder.Id);
#if DEBUG
                        recordCount += data.EmployeeEnrollments.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludeEmployeeTransactions)
                    {
                        data.EmployeeTransactions = parameters.EsppEmployeeTransactionRepository.GetESPPEmployeeTransactions(parameters.CompanyId, equityHolder.Id);
#if DEBUG
                        recordCount += data.EmployeeTransactions.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludeEnrollmentPeriods)
                    {
                        data.EnrollmentPeriods = parameters.EsppEnrollmentPeriodRepository.GetESPPEnrollmentPeriodsByEquityHolderIdShallow(parameters.CompanyId, equityHolder.Id);
#if DEBUG
                        recordCount += data.EnrollmentPeriods.Count;
#endif 
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludeEquityHolderData)
                    {
                        data.EquityHolderData = parameters.EquityHolderRepository.GetEquityHolderData(parameters.CompanyId, equityHolder.Id);
#if DEBUG
                        recordCount += data.EquityHolderData.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludeEquityHolderPayrollData)
                    {
                        data.EquityHolderPayrollData = parameters.EsppEquityholderPayrollDataRepository.GetEsppEquityholderPayrollData(parameters.CompanyId, equityHolder.Id);
#if DEBUG
                        recordCount += data.EquityHolderPayrollData.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludeOfferingPeriods)
                    {
                        data.OfferingPeriods = parameters.EsppOfferingPeriodsRepository.GetEsppOfferingPeriodsListByEquityHolderIdShallow(parameters.CompanyId, equityHolder.Id, parameters.IncludeResetOfferingPeriods);
#if DEBUG
                        recordCount += data.OfferingPeriods.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludePayrollElections)
                    {
                        data.PayrollElections = parameters.EsppPayrollElectionRepository.GetESPPPayrollElectionHistory(parameters.CompanyId, equityHolder.Id, parameters.IncludeDeletedPayrollElections);
#if DEBUG
                        recordCount += data.PayrollElections.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludePlans)
                    {
                        data.Plans = parameters.EsppPlansRepository.GetEsppPlansByEquityHolderIdShallow(parameters.CompanyId, equityHolder.Id);
#if DEBUG
                        recordCount += data.Plans.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludePurchasePeriods)
                    {
                        data.PurchasePeriods = parameters.EsppPurchasePeriodRepository.GetESPPPurchasePeriodsByEquityHolderId(parameters.CompanyId, equityHolder.Id);
#if DEBUG
                        recordCount += data.PurchasePeriods.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludePurchases)
                    {
                        data.Purchases = parameters.EsppPurchaseRepository.GetESPPPurchases(parameters.CompanyId, equityHolder.Id);
#if DEBUG
                        recordCount += data.Purchases.Count;
#endif
                    }
                    //});
                }
                #endregion
            }
            else
            {
                #region Code and ID (if exists)
                //Parallel.Invoke(() =>
                //{
                if (parameters.IncludeEligibilities)
                {
                    data.Eligibilities = parameters.EsppEligibilityRepository.GetESPPEligibilitiesByEquityHolderCode(parameters.CompanyId, parameters.EquityHolderCode);
#if DEBUG
                    recordCount += data.Eligibilities.Count;
#endif
                    var eligibility = data.Eligibilities.FirstOrDefault(x => x.EquityHolderId.HasValue && x.EquityHolderId.Value > 0);
                    if (eligibility != null)
                    {
                        data.EquityHolderId = eligibility.EquityHolderId;
                    }
                }
                //}, () =>
                //{
                if (parameters.IncludeEnrollmentPeriods)
                {
                    data.EnrollmentPeriods = parameters.EsppEnrollmentPeriodRepository.GetESPPEnrollmentPeriodsByEquityHolderCode(parameters.CompanyId, parameters.EquityHolderCode);
#if DEBUG
                    recordCount += data.EnrollmentPeriods.Count;
#endif
                }
                //}, () =>
                //{
                if (parameters.IncludeOfferingPeriods)
                {
                    data.OfferingPeriods = parameters.EsppOfferingPeriodsRepository.GetEsppOfferingPeriodsListByEquityHolderCode(parameters.CompanyId, parameters.EquityHolderCode, parameters.IncludeResetOfferingPeriods);
#if DEBUG
                    recordCount += data.OfferingPeriods.Count;
#endif
                }
                //}, () =>
                //{
                if (parameters.IncludePlans)
                {
                    data.Plans = parameters.EsppPlansRepository.GetEsppPlansByEquityHolderCode(parameters.CompanyId, parameters.EquityHolderCode);
#if DEBUG
                    recordCount += data.Plans.Count;
#endif
                }
                //}, () =>
                //{
                if (parameters.IncludePurchasePeriods)
                {
                    data.PurchasePeriods = parameters.EsppPurchasePeriodRepository.GetESPPPurchasePeriodsByEquityHolderCode(parameters.CompanyId, parameters.EquityHolderCode);
#if DEBUG
                    recordCount += data.PurchasePeriods.Count;
#endif
                }
                //});
                if (data.EquityHolderId.HasValue == false)
                {
                    var equityHolder = parameters.EquityHolderRepository.FindByEquityholderCode(parameters.CompanyId, parameters.EquityHolderCode);
                    if (equityHolder != null && equityHolder.Id > 0)
                    {
                        data.EquityHolderId = equityHolder.Id;
                    }
                }
                if (data.EquityHolderId.HasValue)
                {
                    //Parallel.Invoke(() =>
                    //{
                    if (parameters.IncludeDispositions)
                    {
                        data.Dispositions = parameters.EsppDispositionsRepository.GetEsppDispositionsByEquityHolderIdShallow(parameters.CompanyId, data.EquityHolderId.Value);
#if DEBUG
                        recordCount += data.Dispositions.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludeEmployeeEnrollments)
                    {
                        data.EmployeeEnrollments = parameters.EsppEnrollmentRepository.GetESPPEnrollments(parameters.CompanyId, data.EquityHolderId.Value);
#if DEBUG
                        recordCount += data.EmployeeEnrollments.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludeEmployeeTransactions)
                    {
                        data.EmployeeTransactions = parameters.EsppEmployeeTransactionRepository.GetESPPEmployeeTransactions(parameters.CompanyId, data.EquityHolderId.Value);
#if DEBUG
                        recordCount += data.EmployeeTransactions.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludeEquityHolderData)
                    {
                        data.EquityHolderData = parameters.EquityHolderRepository.GetEquityHolderData(parameters.CompanyId, data.EquityHolderId.Value);
#if DEBUG
                        recordCount += data.EquityHolderData.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludeEquityHolderPayrollData)
                    {
                        data.EquityHolderPayrollData = parameters.EsppEquityholderPayrollDataRepository.GetEsppEquityholderPayrollData(parameters.CompanyId, data.EquityHolderId.Value);
#if DEBUG
                        recordCount += data.EquityHolderPayrollData.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludePayrollElections)
                    {
                        data.PayrollElections = parameters.EsppPayrollElectionRepository.GetESPPPayrollElectionHistory(parameters.CompanyId, data.EquityHolderId.Value, parameters.IncludeDeletedPayrollElections);
#if DEBUG
                        recordCount += data.PayrollElections.Count;
#endif
                    }
                    //}, () =>
                    //{
                    if (parameters.IncludePurchases)
                    {
                        data.Purchases = parameters.EsppPurchaseRepository.GetESPPPurchases(parameters.CompanyId, data.EquityHolderId.Value);
#if DEBUG
                        recordCount += data.Purchases.Count;
#endif
                    }
                    //});
                }
                #endregion
            }
            log.Debug("Method: {MethodName}, Execution Time: {TotalMilliseconds} Milliseconds, Record Count: {RecordCount}", System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, recordCount);
            return data;
        }

        [Trace]
        public List<ESPPPlan> GetEsppPlans(int companyId)
        {
            var entities = context.ESPP_PLANS
                .Where(x => x.SECURITYID == x.BS__EMS_SECURITIES.SECURITYID
                            && x.BS__EMS_SECURITIES.COMPANYID == companyId).ToList();

            var plans = new List<ESPPPlan>();

            foreach (var entity in entities)
            {
                var p = new ESPPPlan
                {
                    PlanId = Convert.ToInt32(entity.ESPPPLANID),
                    PlanName = entity.ESPPPLANNAME,
                    PlanNumber = Convert.ToInt32(entity.ESPPPLANNUM),
                    ClientPlanID = entity.CLIENTESPPPLANID,
                    EnrollmentsRollForward = entity.ROLL_FORWARD_TO_NEW_OFFERING
                };
                if (entity.EFFECTIVEDATE != null) p.EffectiveDate = (DateTime)entity.EFFECTIVEDATE;
                if (entity.EXPIRATIONDATE != null) p.ExpirationDate = (DateTime)entity.EXPIRATIONDATE;
                p.OfferingPeriodDurationMonths = Convert.ToInt32(entity.OFFERINGDURATION);
                p.OfferingPeriodUnits = entity.OFFERINGUNITS;
                p.PurchaseDurationMonths = Convert.ToInt32(entity.PURCHASEDURATION);

                // ReSharper disable once SwitchStatementMissingSomeCases
                switch (entity.PRICEBASISCODE)
                {
                    case "P":
                        p.EsppPurchasePriceBasis = BusinessLogic.ESPP.Enums.ESPPPurchasePriceBasis.PurchaseDateFMV;
                        break;
                    case "B":
                        p.EsppPurchasePriceBasis = BusinessLogic.ESPP.Enums.ESPPPurchasePriceBasis.BeginningOfOfferingPeriodFMV;
                        break;
                    case "L":
                        p.EsppPurchasePriceBasis = BusinessLogic.ESPP.Enums.ESPPPurchasePriceBasis.LowerOfGrantDateFMVorPurchaseDateFMV;
                        break;
                }
                if (entity.DISCOUNTRATE != null) p.DiscountRate = (decimal)entity.DISCOUNTRATE;

                plans.Add(p);
            }

            return plans;
        }

        [Trace]
        public List<ESPPOfferingPeriod> GetOfferingPeriods(int companyId)
        {
            var entities = (from op in context.ESPP_OFFERING_PERIODS
                            join p in context.ESPP_PLANS on op.ESPPPLANID equals p.ESPPPLANID
                            join s in context.BS__EMS_SECURITIES on p.SECURITYID equals s.SECURITYID
                            where s.COMPANYID == companyId
                            select new
                            {
                                OfferingPeriodID = op.OFFERINGPERIODID,
                                OfferingPeriodNumber = op.OFFERINGPERIODNUM,
                                PlanId = op.ESPPPLANID,
                                BeginDate = op.OFFERINGBEGINDATE,
                                EndDate = op.OFFERINGENDDATE,
                                UseCertentForEligibility = op.USEEASIFORELIGIBILITY,
                                OfferingPeriodUserCode1 = op.USERCODE1,
                                OfferingPeriodUserCode2 = op.USERCODE2
                            }).AsEnumerable();

            var operiods = new List<ESPPOfferingPeriod>();

            foreach (var entity in entities)
            {
                var op = new ESPPOfferingPeriod
                {
                    EsppPlanId = Convert.ToInt32(entity.PlanId),
                    OfferingPeriodID = Convert.ToInt32(entity.OfferingPeriodID),
                    OfferingPeriodNumber = entity.OfferingPeriodNumber,
                    BeginDate = (DateTime)entity.BeginDate,
                    EndDate = (DateTime)entity.EndDate,
                    UseCertentForEligibility = entity.UseCertentForEligibility == "Y",
                    OfferingPeriodUserCode1 = entity.OfferingPeriodUserCode1,
                    OfferingPeriodUserCode2 = entity.OfferingPeriodUserCode2
                };
                operiods.Add(op);
            }

            return operiods;
        }

        [Trace]
        public List<ESPPPurchasePeriod> GetPurchasePeriods(int companyId)
        {
            var entities = (from pp in context.ESPP_PURCHASE_PERIODS
                            join op in context.ESPP_OFFERING_PERIODS on pp.OFFERINGPERIODID equals op.OFFERINGPERIODID
                            join p in context.ESPP_PLANS on op.ESPPPLANID equals p.ESPPPLANID
                            join s in context.BS__EMS_SECURITIES on p.SECURITYID equals s.SECURITYID
                            where s.COMPANYID == companyId
                            select new
                            {
                                PurchasePeriodId = pp.PURCHASEPERIODID,
                                PurchasePeriodNum = pp.PURCHASEPERIODNUM,
                                OfferingPerioId = pp.OFFERINGPERIODID,
                                BeginDate = pp.PERIODBEGINDATE,
                                EndDate = pp.PERIODENDDATE,
                                PurchaseDate = pp.PURCHASEDATE
                            }).AsEnumerable();

            var pperiods = new List<ESPPPurchasePeriod>();

            foreach (var entity in entities)
            {
                var pp = new ESPPPurchasePeriod
                {
                    OfferingPeriodId = Convert.ToInt32(entity.OfferingPerioId),
                    PurchasePeriodId = Convert.ToInt32(entity.PurchasePeriodId),
                    PurchasePeriodNum = entity.PurchasePeriodNum.ToInt(),
                    BeginDate = entity.BeginDate,
                    EndDate = entity.EndDate,
                    PurchaseDate = entity.PurchaseDate
                };
                pperiods.Add(pp);
            }

            return pperiods;
        }

        [Trace]
        public string OfferingPeriodNotActivatedMessage(int companyID)
        {
            string message = context.Database.SqlQuery<string>("select pkg_espp_utilities.F_GET_ESPP_WARNING_MSG(:COMPANYID) from dual", companyID).FirstOrDefault();
            return message;
        }

        [Trace]
        public string PlanTermContribUndefinedMessage(int companyID)
        {
            string message = context.Database.SqlQuery<string>("select pkg_espp_utilities.F_GET_ESPP_TERM_CONTRIB_MSG(:COMPANYID) from dual", companyID).FirstOrDefault();
            return message;
        }

        [Trace]
        public ISaveResult SubmitExport(int connectorId, int companyId, int connectorFileId, int esppPlanId, int offeringPeriodId, int purchasePeriodId, int masterPurchaseId, string destinationCode, bool exportSentItems, bool isDelta, bool forceExport)
        {
            var result = new SaveResult();

            var in_connectorid = new OracleParameter("in_connectorid", connectorId);
            var in_companyid = new OracleParameter("in_companyid", companyId);
            var in_fileid = new OracleParameter("in_fileid", connectorFileId);
            var in_planid = new OracleParameter("in_planid", esppPlanId);
            var in_offeringperiodid = new OracleParameter("in_offeringperiodid", offeringPeriodId);
            var in_purchaseperiodid = new OracleParameter("in_purchaseperiodid", purchasePeriodId);
            var in_masterpurchaseid = new OracleParameter("in_masterpurchaseid", masterPurchaseId);
            var in_destinationcode = new OracleParameter("in_destinationcode", destinationCode);
            var in_exportsentitems = new OracleParameter("in_exportsentitems", exportSentItems ? "Y" : "N");
            var in_isdelta = new OracleParameter("in_isdelta", isDelta ? "Y" : "N");
            var in_forceexport = new OracleParameter("in_forceexport", forceExport ? "Y" : "N");

            var parameters = new object[]
            {
                in_connectorid,
                in_companyid,
                in_fileid,
                in_planid,
                in_offeringperiodid,
                in_purchaseperiodid,
                in_destinationcode,
                in_exportsentitems,
                in_isdelta,
                in_forceexport,
                in_masterpurchaseid
            };

            try
            {
                context.Database.ExecuteSqlCommand("BEGIN pkg_ems_connector_interface.sp_espp_manual_export(" +
                                                   "in_connectorid => :in_connectorid," +
                                                   "in_companyid => :in_companyid," +
                                                   "in_fileid => :in_fileid," +
                                                   "in_planid => :in_planid," +
                                                   "in_offeringperiodid => :in_offeringperiodid," +
                                                   "in_purchaseperiodid => :in_purchaseperiodid," +
                                                   "in_destinationcode => :in_destinationcode," +
                                                   "in_exportsentitems => :in_exportsentitems," +
                                                   "in_isdelta => :in_isdelta," +
                                                   "in_forceexport => :in_forceexport," +
                                                   "in_masterpurchaseid => :in_masterpurchaseid); END;", parameters);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Error submitting ESPP export");
                result.AddError("Error submitting ESPP export");
            }
            return result;
        }

        [Trace]
        public List<EquityHolderESPPPurchase> GetEquityHolderEsppPurchases(int equityHolderId)
        {
            var entities = context.ESPP_EMPLOYEE_TRANSACTIONS.Where(e => e.EQUITYHOLDERID == equityHolderId && e.TRANSACTIONTYPECODE.ToUpper() == "PURCHASE").Select(x => new EquityHolderESPPPurchase()
            {
                PlanNumber = x.ESPP_PURCHASE.ESPP_PLAN.ESPPPLANNUM,
                OfferingPeriodNumber = x.ESPP_PURCHASE_PERIOD.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM,
                PurchasePeriodNumber = x.ESPP_PURCHASE_PERIOD.PURCHASEPERIODNUM,
                SharesPurchased = x.TRANSACTIONSHARES,
                PurchasePrice = x.PURCHASEPRICE,
                PurchaseDate = x.TRANSACTIONDATE,
                PurchaseDateFMV = x.ESPP_PURCHASE.FMVONPURCHDATE
            });
            return entities.ToList();
        }

    }
}
