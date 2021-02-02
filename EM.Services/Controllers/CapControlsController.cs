using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.CapControls;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.CapControls.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.CapControls;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Implementation of cap table analytics api controller
    /// </summary>
    [RoutePrefix("capcontrols")]
    public class CapControlsController : BaseController
    {
        private static readonly log4net.ILog Log =
            log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly ICapControlsRepository _capControlsRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IUserRepository _userRepository;

        /// <summary>
        /// default controller for assigning dependencies
        /// </summary>
        /// <param name="capControlsRepository"></param>
        /// <param name="companyRepository"></param>
        /// <param name="userRepository"></param>
        public CapControlsController(ICapControlsRepository capControlsRepository, ICompanyRepository companyRepository, IUserRepository userRepository)
        {
            _capControlsRepository = capControlsRepository;
            _companyRepository = companyRepository;
            _userRepository = userRepository;
        }

        /// <summary>
        /// get the last update info on cap table analytics
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("lastTransferData")]
        [ResponseType(typeof(CapTableInfoDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage GetCapTableAnalyticsLastTransferData()
        {
            var bo = _capControlsRepository.GetLastUpdateInfo(SessionVars.CompanyID);
            var dto = Mapper.Map<CapTableInfoDTO>(bo);
            return Request.CreateResponseMessage(dto);
        }

        /// <summary>
        /// check if logged in user has role SA
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("isUserSA")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage IsUserSA()
        {
            SaveResult result = new SaveResult();
            var timeOut = ConfigurationManager.AppSettings["CapControlsTimeout"].ToInt();
            var bo = new CapTableUtility(timeOut);
            try
            {
                var isUserSa = bo.IsUserSAAsync(_userRepository, SessionVars.UserID);
                if (isUserSa.Result)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                result.AddError("User is not SA");
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                Log.Error("There was an error checking user SA role", ex);
                result.AddError("IsUserSA: " + ex.Message);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result));
            }
        }

        /// <summary>
        /// reset data in cap table analytics
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        [Route("resetData")]
        [ResponseType(typeof(SaveResult))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> ResetData()
        {
            SaveResult result = new SaveResult();
            var timeOut = ConfigurationManager.AppSettings["CapControlsTimeout"].ToInt();
            var bo = new CapTableUtility(timeOut);
            var resetResult = await bo.ResetSIData(_companyRepository, _capControlsRepository, SessionVars.CompanyID);
            if (resetResult)
            {
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            result.AddError("Reset Data Failed");
            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join("|", result));
        }


        /// <summary>
        /// this transfers the EM data to caps control
        /// </summary>
        /// <returns>TransferDataResultDTO[]</returns>
        [HttpPut]
        [Route("transferCapData")]
        [ResponseType(typeof(TransferDataResultDTO))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> TransferCapData()
        {
            var timeOut = ConfigurationManager.AppSettings["CapControlsTimeout"].ToInt();
            var bo = new CapTableUtility(timeOut);
            TransferDataResult result = new TransferDataResult();

            try
            {
                // load and import
                var errors = await bo.RefreshSIData(_capControlsRepository, _companyRepository, SessionVars.CompanyID, SessionVars.UserID);
                if (errors.Count > 0)
                {
                    // UI needs to know is user is SA to determine whether or not to display the errors grid
                    result.IsUserSA = await bo.IsUserSAAsync(_userRepository, SessionVars.UserID);
                    foreach (var error in errors)
                    {
                        result.AddError(error);
                    }
                    var dtoErrors = Mapper.Map<TransferDataResultDTO>(result);
                    return Request.CreateResponse(HttpStatusCode.OK, dtoErrors);
                }
                else
                {
                    bo.UpdateCapAnalyticsRunDateTimeAsync(_capControlsRepository, SessionVars.CompanyID, SessionVars.UserID);
                    // get any shares not sent
                    var sharesNotSent = bo.GetSharesNotSentAsync(_capControlsRepository, SessionVars.CompanyID);
                    // display shares not sent in UI
                    if (sharesNotSent.Result.Count > 0)
                    {
                        foreach (var share in sharesNotSent.Result)
                        {
                            result.AddShare(share);
                        }
                        var dtoTransferData = Mapper.Map<TransferDataResultDTO>(result);

                        return Request.CreateResponse(HttpStatusCode.OK, dtoTransferData);
                    }
                    // all shares sent
                    else
                    {
                        var dtoTransferData = Mapper.Map<TransferDataResultDTO>(result);
                        return Request.CreateResponse(HttpStatusCode.OK, dtoTransferData);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("There was an error transferring data", ex);
                result.AddError(ex.Message);
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        /// <summary>
        /// launches cap controls application
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("runCapTableAnalytics")]
        [ResponseType(typeof(string))]
        [Transaction(Web = true)]
        public HttpResponseMessage RunCapTableAnalytics()
        {
            try
            {
                var timeOut = ConfigurationManager.AppSettings["CapControlsTimeout"].ToInt();
                var bo = new CapTableUtility(timeOut);
                var result = bo.RunCapTableAnalytics(_capControlsRepository);
                return Request.CreateResponseMessage(result);
            }
            catch (Exception ex)
            {
                Log.Error("There was an error running Cap Table Analytics", ex);
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }

        }

        #region download
        /// <summary>
        /// this downloads Data Objects
        /// </summary>
        /// <param name="selection"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("downloadDataObjects")]
        [ResponseType(typeof(IList<DownloadDataResult>))]
        [Transaction(Web = true)]
        public async Task<HttpResponseMessage> DownloadDataObjectsAsync(string selection)
        {
            try
            {
                var timeOut = ConfigurationManager.AppSettings["CapControlsTimeout"].ToInt();
                var bo = new CapTableUtility(timeOut);

                DownloadDataResult objects = new DownloadDataResult();

                switch (selection)
                {
                    case "I":
                        var investorDataObjects = await bo.DownloadInvestorObjectsAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddInvestorList(investorDataObjects);
                        break;
                    case "CS":
                        var commonSeriesDataObjects = await bo.DownloadCommonSeriesAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddCommonSeriesList(commonSeriesDataObjects);
                        break;
                    case "CO":
                        var commonOwnershipDataObjects = await bo.DownloadCommonOwnershipAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddCommonOwnershipList(commonOwnershipDataObjects);
                        break;
                    case "PC":
                        var preferredConvertibleDataObjects = await bo.DownloadPreferredConvertibleSeriesAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddPreferredConvertibleSeriesList(preferredConvertibleDataObjects);
                        break;
                    case "PNC":
                        var preferredNonConvertibleDataObjects = await bo.DownloadPreferredNonConvertibleSeriesAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddPreferredNonConvertibleSeriesList(preferredNonConvertibleDataObjects);
                        break;
                    case "PO":
                        var preferredOwnershipDataObjects = await bo.DownloadPreferredOwnershipAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddPreferredOwnershipList(preferredOwnershipDataObjects);
                        break;
                    case "OPS":
                        var optionPlanSeriesDataObjects = await bo.DownloadOptionPlanSeriesAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddOptionPlanSeriesList(optionPlanSeriesDataObjects);
                        break;
                    case "OPO":
                        var optionPlanOwnershipDataObjects = await bo.DownloadOptionPlanOwnershipAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddOptionPlanOwnershipList(optionPlanOwnershipDataObjects);
                        break;
                    case "OPE":
                        var optionPlanExerciseDataObjects = await bo.DownloadOptionPlanExercisesAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddOptionPlanExerciseList(optionPlanExerciseDataObjects);
                        break;
                    case "WPS":
                        var warrantPlanSeriesDataObjects = await bo.DownloadWarrantSeriesAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddWarrantPlanSeriesList(warrantPlanSeriesDataObjects);
                        break;
                    case "WPO":
                        var warrantPlanOwnershipDataObjects = await bo.DownloadWarrantOwnershipAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddWarrantPlanOwnershipList(warrantPlanOwnershipDataObjects);
                        break;
                    case "WPE":
                        var warrantPlanExerciseDataObjects = await bo.DownloadWarrantExerciseAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddWarrantPlanExerciseList(warrantPlanExerciseDataObjects);
                        break;
                    case "VS":
                        var vestingScheduleDataObjects = await bo.DownloadVestingScheduleObjectsAsync(_capControlsRepository, SessionVars.CompanyID);
                        objects.AddvestingScheduleList(vestingScheduleDataObjects);
                        break;
                    default:
                        string message = "An invalid selection was made";
                        Log.Error(message);
                        return Request.CreateResponse(HttpStatusCode.BadRequest, message);
                        break;
                }

                var dto = Mapper.Map<DownloadDataResultDTO>(objects);
                return Request.CreateResponseMessage(dto);
            }
            catch (Exception ex)
            {
                Log.Error("There was an error Downloading Investor Objects", ex);
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }
        #endregion

        #region "Cap Table Analytics Reports"
        /// <summary>
        /// Run Break Point Report
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("breakpointReport")]
        [ResponseType(typeof(BreakpointReportDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage BreakpointReport(DateTime exitDate)
        {
            try
            {
                var breakPoint = _capControlsRepository.GetBreakpointReport(SessionVars.CompanyID, exitDate);

                var dtos = Mapper.Map<List<BreakpointReportDTO>>(breakPoint);

                var response = Request.CreateResponseMessage(dtos);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error("There was an error returning Breakpoint data.", ex);
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }

        }

        /// <summary>
        /// Run Personal Outcome Report
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("personalOutcomeReport")]
        [ResponseType(typeof(PersonalOutcomeReportDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage PersonalOutcomeReport(int scenarioId,bool showAll=true, List<string> investors=null)
        {
            try
            {

                var personalOutcome = _capControlsRepository.GetPersonalOutcomeReport(SessionVars.CompanyID,scenarioId,showAll,investors);

                //var dto = Mapper.Map<PersonalOutcomeReportDTO>(personalOutcome);

                var response = Request.CreateResponseMessage(personalOutcome);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error("There was an error returning Personal Outcome data.", ex);
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }

        }

        /// <summary>
        /// Outcome Scenario Report passing scenarioId
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("outcomeScenarioReport/{scenarioId:int}")]
        [ResponseType(typeof(OutcomeScenarioReportResultDTO))]
        public HttpResponseMessage OutcomeScenarioReport(int scenarioId)
        {
            try
            {
                var osCalc = _capControlsRepository.GetOutcomeScenarioReport(SessionVars.CompanyID, scenarioId);
                var dto = Mapper.Map<OutcomeScenarioReportResultDTO>(osCalc);
                var response = Request.CreateResponseMessage(dto);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error("There was an error returning outcome scenario report data.", ex);
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        /// <summary>
        /// launches cap controls application
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>        
        [HttpGet]
        [Route("outcomeScenarioReport")]
        [ResponseType(typeof(OutcomeScenarioReportResultDTO))]
        public HttpResponseMessage OutcomeScenarioReport(decimal enterpriseValue, DateTime exitDate)
        {
            try 
            {
                var osCalc = _capControlsRepository.GetOutcomeScenarioForEVReport(SessionVars.CompanyID, enterpriseValue, exitDate);
                var dto = Mapper.Map<OutcomeScenarioReportResultDTO>(osCalc);
                var response = Request.CreateResponseMessage(dto);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error("There was an error returning outcome scenario report data.", ex);
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }
        
        /// <summary>
        /// PIU Exit Report
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("PIUExitReport")]
        [ResponseType(typeof(PIUExitReportDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage PIUExitReport(IReportRequest req) //DateTime exitDate, bool summary
        {
            var report = _capControlsRepository.GetPIUExitReport(SessionVars.CompanyID, req.ExitDate, req.Summary);
            var dto = Mapper.Map<PIUExitReportDTO>(report);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        #endregion
    }
}