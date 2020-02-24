using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using System.Web.Http.Results;
using AutoMapper;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.FTP;
using EM.BusinessLogic.FTP.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.Brokers;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Services.Helpers;
using EM.Utilities.Extensions;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.Identity;
using System.Web;
using System.Configuration;
using EM.BusinessLogic.Brokers;

namespace EM.Services.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [RoutePrefix("company")]
    public class CompanyController : BaseController
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly ICompanyRepository _companyRepository;
        private readonly ISeedCapitalRepository _seedCapitalRepository;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyRepository"></param>
        public CompanyController(ICompanyRepository companyRepository, ISeedCapitalRepository seedCapitalRepository)
        {
            _companyRepository = companyRepository;
            _seedCapitalRepository = seedCapitalRepository;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors getting the company. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpGet]
        [Route("{companyId:int}")]
        [ResponseType(typeof(CompanyDTO))]
        public HttpResponseMessage GetCompany(int companyId)
        {
            if (SessionVars.CompanyID != companyId)
                return Request.CreateResponse(HttpStatusCode.Forbidden, "Not authorized");

            return GetResponseById<CompanyDTO>(_companyRepository.GetCompanyById, SessionVars.CompanyID);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{companyId:int}/options")]
        [ResponseType(typeof(CompanyOptionsDTO))]
        public HttpResponseMessage GetCompanyOptions(int companyId)
        {
            if (SessionVars.CompanyID != companyId)
                return Request.CreateResponse(HttpStatusCode.Forbidden, "Not authorized");
            bool hasSeedCapitalSetup = _seedCapitalRepository.GetSeedCapital(companyId).Count > 0;
            int? brokerId = null;
            //TODO(Dheeraj): Remove hardcoding
            if(SessionVars.RoleID == 22)
            {
                //TODO(Dheeraj): To populate with correct session var
                brokerId = SessionVars.BrokerID;
            }
            return GetResponse<CompanyOptionsDTO>(() => { return _companyRepository.GetCompanyOptions(SessionVars.CompanyID, hasSeedCapitalSetup,brokerId); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyDTO"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors creating a company. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpPost]
        [Route("")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage CreateCompany(CompanyDTO companyDTO)
        {
            Company company;
            try
            {
                company = Mapper.Map<Company>(companyDTO);
            }
            catch (Exception ex)
            {
                log.Error("Unable to map supplied company ", ex);
                var errResult = new SaveResult();
                errResult.AddError("Missing required fields");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var validationResult = company.Validate();
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(error => error.ErrorMessage).ToList();
                return CreateErrorResponse(errors);
            }

            var result = _companyRepository.Create(company, SessionVars.UserID);
            return !result.Successful
                ? CreateErrorResponse(result.Errors.ToList())
                : Request.CreateResponseMessage(result);

            //return PersistBO<Company>(_companyRepository.Create, companyDTO);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyDTO"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors updating the company. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpPut]
        [Route("")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage UpdateCompany(CompanyDTO companyDTO)
        {
            ISaveResult result = null;
            if (SessionVars.CompanyID != companyDTO.Id)
            {
                var errors = new List<string> { "Company ID mismatch" };
                    return Request.CreateResponse(HttpStatusCode.Forbidden, "Not authorized");
            }

            if(SessionVars.RoleID == 22)
            {
                if(companyDTO.CompanyBrokers.Count() == 1)
                {
                    var companyBrokerSettings = Mapper.Map<CompanyBrokerSettings>(companyDTO.CompanyBrokers.FirstOrDefault());
                    var res = _companyRepository.UpdateCompanyBroker(companyBrokerSettings, SessionVars.UserID);
                }
                var response = Request.CreateResponse(result);
                //var response = Request.CreateResponseMessage(result);
                return response;
            }
            else
            {
                var company = Mapper.Map<Company>(companyDTO);
                var validationResult = company.Validate();
                if (!validationResult.IsValid)
                {
                    var errors = validationResult.Errors.Select(error => error.ErrorMessage).ToList();
                    return CreateErrorResponse(errors);
                }

                result = _companyRepository.Update(company, SessionVars.UserID);
                if (!result.Successful)
                {
                    var errors = result.Errors.ToList();
                    return CreateErrorResponse(errors);
                }
                var response = Request.CreateResponse(result);
                //var response = Request.CreateResponseMessage(result);
                return response;

                //return PersistBO<Company>(_companyRepository.Update, companyDTO);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ftpProfile"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors testing. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpPost]
        [Route("ftptest")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage TestFtpSettings(FtpProfileDTO ftpProfile)
        {
            SaveResult response = new SaveResult();
            var ftpTester = new SFtpTester();
            var result = ftpTester.Test(ftpProfile.FtpDomain, ftpProfile.Username, ftpProfile.PasswordDBI);
            switch (result)
            {
                case ConnectionResult.Success:
                    response.Messages.Add("Ftp Connection successful");
                    break;
                case ConnectionResult.InvalidCredentials:
                    response.Errors.Add("Ftp Connection Failed: Invalid Credentials");
                    response.Messages.Add("Ftp Connection Failed: Invalid Credentials");
                    break;
                case ConnectionResult.InvalidHost:
                    response.Errors.Add("Ftp Connection Failed: Invalid Host");
                    response.Messages.Add("Ftp Connection Failed: Invalid Host");
                    break;
                default:
                    response.Errors.Add("Ftp Connection Failed: Unknown error");
                    response.Messages.Add("Ftp Connection Failed: Unknown error");
                    break;
            }
            return Request.CreateResponse(response);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("{companyId:int}/upload")]
        [ResponseType(typeof(SaveResult))]
        public async Task<HttpResponseMessage> UploadLogo(int companyId)
        {
            var result = new SaveResult();

            if (companyId != SessionVars.CompanyID)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest);
            }

            var imageAsByteArray = await Request.Content.ReadAsByteArrayAsync();

            if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["ENV"]) && ConfigurationManager.AppSettings["ENV"].ToString().ToUpper() == "BAML")
            {
                if (!FileScanner.ScanImage(imageAsByteArray))
                {
                    result.Errors.Add("Invalid file upload");
                    //return Request.CreateResponse(HttpStatusCode.UnsupportedMediaType);
                    return CreateErrorResponse(result.Errors);
                }
            }

            var response = _companyRepository.UploadLogo(SessionVars.CompanyID, SessionVars.UserID, "", imageAsByteArray);
            return Request.CreateResponse(response);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{companyId:int}/logo")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage DeleteLogo(int companyId)
        {
            if(companyId != SessionVars.CompanyID)
                return Request.CreateResponse(HttpStatusCode.BadRequest);

            var result = _companyRepository.DeleteLogo(SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(result);

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors updating the company. See validation results.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        [HttpDelete]
        [ResponseType(typeof(SaveResult))]
        [Route("{companyId:int}")]
        public HttpResponseMessage DeleteCompany(int companyId)
        {
            //if (SessionVars.CompanyID != companyId)
            //{
            //    var errors = new List<string> { "Company ID mismatch" };
            //    return CreateErrorResponse(errors);
            //}
            var result = _companyRepository.Delete(companyId);
            //var response = Request.CreateResponse(result);
            var response = Request.CreateResponseMessage(result);
            return response;
        }
    }
}
