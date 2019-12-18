using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO;
using EM.DTO.Communications;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Services.Helpers;
using Newtonsoft.Json;
using EM.BusinessLogic.Communications.Validation;
using EM.BusinessLogic.DomainServices;
using System.Configuration;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Api's required for communication
    /// </summary>
    [RoutePrefix("communication")]
    public class CommunicationController : BaseController
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly ICommunicationRepository _communicationRepository;
        private readonly INotificationRepository _notificationRepository;

        /// <summary>
        /// Default ctor with DI
        /// </summary>
        /// <param name="communicationRepository"></param>
        public CommunicationController(ICommunicationRepository communicationRepository, INotificationRepository notificationRepository)
        {
            _communicationRepository = communicationRepository;
            _notificationRepository = notificationRepository;
        }

        #region online grant communication center
        /// <summary>
        /// Gets the options for rs events
        /// </summary>
        /// <returns>List of historical items</returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("ogc/options")]
        [ResponseType(typeof(GrantPackageCodeOptionDTO))]
        public HttpResponseMessage GetRestrictedAwardOptions()
        {
            var options = _communicationRepository.GetOgcOptions(SessionVars.CompanyID);
            var dto = Mapper.Map<GrantPackageCodeOptionDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Get OGC Documents based on Selected Grant Package
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("ogc/grantpackagedetails/{id}")]
        [ResponseType(typeof(GrantPackage))]
        public HttpResponseMessage GetGrantPackageDetails(int id)
        {
            var grantpackage = _communicationRepository.GetGrantPackageDetails(SessionVars.CompanyID, id);
            var dto = Mapper.Map<GrantPackageDTO>(grantpackage);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Release grant package code to all participants
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("ogc/grantpackagecode/release/{id}")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage ReleaseGrantPackageToParticipants(int id)
        {
            var result = _communicationRepository.ReleaseGrantPackageToParticipants(id, SessionVars.CompanyID, SessionVars.UserID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Unrelease grant package code to all participants
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("ogc/grantpackagecode/unrelease/{id}")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage UnreleaseGrantPackageToParticipants(int id)
        {
            var result = _communicationRepository.UnreleaseGrantPackageToParticipants(id, SessionVars.CompanyID, SessionVars.UserID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Send grant pacakge notfication
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("ogc/grantpackagecode/{id}/notification")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage SendGrantPackageNotification(OgcNotificationDTO dto, int id)
        {
            OgcNotification ogcNotification;
            var ogcNotificationValidator = new OgcNotificationValidator();
            try
            {
                ogcNotification = Mapper.Map<OgcNotification>(dto);
            }
            catch (Exception ex)
            {
                Log.Error("Error while mapping DTO to Ogc Notification Domain", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping DTO to Ogc Notification Domain");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var validateResult = ogcNotificationValidator.Validate(ogcNotification);
            if (validateResult.IsValid)
            {
                var result = _communicationRepository.SendGrantPackageNotification(SessionVars.CompanyID, id, ogcNotification);
                return Request.CreateResponse(result.Successful ? HttpStatusCode.OK : HttpStatusCode.BadRequest, result);
            }

            var errValidResult = new ResultErrorFactory();
            return Request.CreateResponse(HttpStatusCode.BadRequest, errValidResult.GetErrorResult(validateResult));
        }

        /// <summary>
        /// Reset stock option status
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("ogc/stockoption/status/{id}")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage ResetStockOptionStatus(int id)
        {
            var result = _communicationRepository.ResetStockOptionStatus(SessionVars.CompanyID, SessionVars.UserID, id);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Reset performance stock option status
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("ogc/perfoption/status/{id}")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage ResetPerformanceStockOptionStatus(int id)
        {
            var result = _communicationRepository.ResetPerformanceStockOptionStatus(SessionVars.CompanyID, SessionVars.UserID, id);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Reset restricted award status
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("ogc/rs/status/{id}")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage ResetRestrictedAwardStatus(int id)
        {
            var result = _communicationRepository.ResetRestrictedAwardStatus(SessionVars.CompanyID, SessionVars.UserID, id);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Reset performance restricted award status
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("ogc/perfrs/status/{id}")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage ResetPerformanceRestrictedAwardStatus(int id)
        {
            var result = _communicationRepository.ResetPerformanceRestrictedAwardStatus(SessionVars.CompanyID, SessionVars.UserID, id);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// Upload a document for grant package code
        /// </summary>
        /// <param name="documentId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ogc/{documentId:int}/upload")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage UpdateOgcDocument(int documentId)
        {
            var result = new SaveResult();
            if (!Request.Content.IsMimeMultipartContent())
            {
                result.Errors.Add("unsupported media");
                return Request.CreateResponse(HttpStatusCode.UnsupportedMediaType);
            }

            var document = JsonConvert.DeserializeObject<Document>(HttpContext.Current.Request.Form["model"]);
            var file = HttpContext.Current.Request.Files.Count > 0 ?
                            HttpContext.Current.Request.Files[0] : null;

            byte[] fileArr = null;
            if (file != null)
            {
                if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["ENV"]) && ConfigurationManager.AppSettings["ENV"].ToString().ToUpper() == "BAML")
                {
                    if (!FileScanner.IsValidUploadFileType(file) || !FileScanner.ScanFile(file))
                    {
                        result.Errors.Add("Invalid file upload");
                        //return Request.CreateResponse(HttpStatusCode.UnsupportedMediaType);
                        return CreateErrorResponse(result.Errors);
                    }
                }
                document.FileName = file.FileName;
                document.ContentType = file.ContentType;
                document.FileSize = file.ContentLength;
                using (var binaryReader = new BinaryReader(file.InputStream))
                {
                    fileArr = binaryReader.ReadBytes(file.ContentLength);
                }
            }

            var response = _communicationRepository.SaveAndUploadOgcDocument(SessionVars.CompanyID, SessionVars.UserID, documentId, document, fileArr);

            return Request.CreateResponse(response);
        }

        /// <summary>
        /// delete a document 
        /// </summary>
        /// <param name="documentId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("ogc/{documentId:int}")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage DeleteDocument(int documentId)
        {
            var result = _communicationRepository.DeleteOgcDocument(SessionVars.CompanyID, documentId);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// get a document 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ogc/{documentId:int}/file")]
        public HttpResponseMessage GetOgcDocument(int documentId, bool viewGrantPackage = false, int grantId = 0, string grantType = "")
        {

            // check grantType
            string[] optionGrantTypes = { "ISO", "NQSO", "CSAR", "SSAR", "PNQ" };


            var document = _communicationRepository.GetOgcDocument(SessionVars.CompanyID, documentId, viewGrantPackage, grantId, string.IsNullOrEmpty(grantType) ? null : (bool?)optionGrantTypes.Contains(grantType));

            if (viewGrantPackage && document.MergeTypeDocument)
            {

                
                var returnType = "";
                var splitFileName = document.FileName.Split('.');
                var fileExtension = splitFileName[splitFileName.Length - 1].ToLower();

                if (fileExtension.Contains("doc") || fileExtension.Contains("docx"))
                {
                    returnType = "PDF";
                    document.ContentType = "application/pdf";
                }
                else if (fileExtension.Contains("html"))
                {
                    returnType = "HTML";
                    document.ContentType = "text/html";
                }

                if (!document.GrantPackageDocument)
                {
                    if (optionGrantTypes.Contains(grantType))
                    {
                        document = _communicationRepository.GetMergeTypeDocument(returnType, fileExtension, document,
                            "o", grantId, SessionVars.CompanyID);
                    }
                    else
                    {
                        document = _communicationRepository.GetMergeTypeDocument(returnType, fileExtension, document,
                            "r", grantId, SessionVars.CompanyID);
                    }
                }

                if (document.GrantPackageDocument && string.IsNullOrEmpty(returnType))
                {
                    if (fileExtension.Contains("pdf"))
                    {
                        document.ContentType = "application/pdf";
                    }
                }

                // if it is a word document, rename it to pdf
                document.FileName = document.FileName.Replace(".docx", "pdf").Replace(".doc", "pdf");

            }

            if (document.DocumentData == null)
                return new HttpResponseMessage(HttpStatusCode.NoContent);

            var response = new HttpResponseMessage(HttpStatusCode.OK);

            var fileName = !string.IsNullOrEmpty(document.FileName) ? document.FileName.Replace(" ", "_") : "";
            var contentType = !string.IsNullOrEmpty(document.ContentType) ? document.ContentType : "application/octet-stream";

            if (!string.IsNullOrEmpty(fileName))
                contentType = $"{contentType}";

            response.Content = new ByteArrayContent(document.DocumentData);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
            response.Content.Headers.ContentDisposition.FileName = fileName;

            return response;
        }

        /// <summary>
        /// update grant action status for rs
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="specialInstructionsCode"></param>
        /// <param name="statusCode"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("ogc/rs/actionStatus/{awardId:int}")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage UpdateGrantActionStatusForRs(int awardId, Dictionary<string, string> specialInstructionsCode, int statusCode)
        {
            var translator = new AwardEnumTranslator();
            var instructionCode = translator.TranslateSpecialInstructions(translator.TranslateSpecialInstructions(specialInstructionsCode["specialInstructionsCode"]));
            var result = _communicationRepository.UpdateGrantActionStatusForRs(awardId, SessionVars.CompanyID, instructionCode, statusCode, SessionVars.UserID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// update grant action status for option
        /// </summary>
        /// <param name="grantId"></param>
        /// <param name="specialInstructionsCode"></param>
        /// <param name="statusCode"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("ogc/option/actionStatus/{grantId:int}")]
        [ResponseType(typeof(SaveResult))]
        public HttpResponseMessage UpdateGrantActionStatusForOption(int grantId, Dictionary<string, string> specialInstructionsCode, int statusCode)
        {
            var translator = new AwardEnumTranslator();
            var instructionCode = translator.TranslateSpecialInstructions(translator.TranslateSpecialInstructions(specialInstructionsCode["specialInstructionsCode"]));
            var result = _communicationRepository.UpdateGrantActionStatusForOption(grantId, SessionVars.CompanyID, instructionCode, statusCode, SessionVars.UserID);
            var response = Request.CreateResponse(result);
            return response;
        }

        /// <summary>
        /// get grant package response for View Grant Package page (rs grant)
        /// </summary>
        /// <param name="awardId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("ogc/rs/grantPackageResponse/{awardId:int}")]
        [ResponseType(typeof(GrantPackageResponseDTO))]
        public HttpResponseMessage GetGrantPackageResponseForRs(int awardId)
        {
            var grantPackageResponse = _communicationRepository.GetGrantPackageResponseForRs(SessionVars.CompanyID, awardId);
            var dto = Mapper.Map<GrantPackageResponseDTO>(grantPackageResponse);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// get grant package response for View Grant Package page (option grant)
        /// </summary>
        /// <param name="grantId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("ogc/option/grantPackageResponse/{grantId:int}")]
        [ResponseType(typeof(GrantPackageResponseDTO))]
        public HttpResponseMessage GetGrantPackageResponseForOption(int grantId)
        {
            var grantPackageResponse = _communicationRepository.GetGrantPackageResponseForOption(SessionVars.CompanyID, grantId);
            var dto = Mapper.Map<GrantPackageResponseDTO>(grantPackageResponse);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }



        #endregion online grant communication center

        #region notification center
        /// <summary>
        /// Get notificaction center options
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("notificationcenter/options")]
        [ResponseType(typeof(NotificationCenterOptionDTO))]
        public HttpResponseMessage GetNotificationCenterOptions()
        {
            var options = _communicationRepository.GetNotificationCenterOptions(SessionVars.CompanyID);
            var dto = Mapper.Map<NotificationCenterOptionDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Get all notificatons for the given company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("notificationcenter/notifications")]
        [ResponseType(typeof(MetaData<List<NotificationDTO>>))]
        public HttpResponseMessage GetNotificationMessages()
        {
            var messages = _communicationRepository.GetNotifications(SessionVars.CompanyID);
            var count = _communicationRepository.CountNotifications(SessionVars.CompanyID);
            var dtos = Mapper.Map<List<NotificationDTO>>(messages);

            var response = Request.CreateResponseMessage(dtos, count);
            return response;
        }


        /// <summary>
        /// Get all notificaton for the given company and id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("notificationcenter/notifications/{id}")]
        [ResponseType(typeof(NotificationDTO))]
        public HttpResponseMessage GetNotificationMessage(int id)
        {
            var message = _communicationRepository.GetNotification(SessionVars.CompanyID, id);
            var response = Request.CreateResponse(Mapper.Map<NotificationDTO>(message));
            return response;
        }

        /// <summary>
        /// Create a notification
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("notificationcenter/notification")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage SaveNotificationMessage(NotificationDTO dto)
        {
            Notification notification;

            try
            {
                notification = Mapper.Map<Notification>(dto);
            }
            catch (Exception ex)
            {
                Log.Error("Error while mapping notification dto to domain", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping notification dto to domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = notification.Save(_communicationRepository, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update a notification
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("notificationcenter/notification/{notificationId:int}")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage UpdateNotificationMessage(NotificationDTO dto)
        {
            Notification notification;

            try
            {
                notification = Mapper.Map<Notification>(dto);
            }
            catch (Exception ex)
            {
                Log.Error("Error while mapping notification from dto to domain", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping notification from dto to domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = notification.Save(_communicationRepository, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Delete a notification
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        [Route("notificationcenter/notification/{notificationListId:int}")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage DeleteNotificationMessagee(int notificationListId)
        {
            var result = _communicationRepository.DeleteNotification(SessionVars.CompanyID, notificationListId);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Get notification preference for a given company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpGet]
        [Route("notificationcenter/preference")]
        [ResponseType(typeof(NotificationPreferenceDTO))]
        public HttpResponseMessage GetNotificationPreference()
        {
            var preference = _communicationRepository.GetNotificationPreference(SessionVars.CompanyID, SessionVars.UserID);
            var response = Request.CreateResponse(Mapper.Map<NotificationPreferenceDTO>(preference));
            return response;
        }

        /// <summary>
        /// Add a notification preference
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("notificationcenter/preference")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage SaveNotificationPreference(NotificationPreferenceDTO dto)
        {
            NotificationPreference notificationPreference;

            try
            {
                notificationPreference = Mapper.Map<NotificationPreference>(dto);
            }
            catch (Exception ex)
            {
                Log.Error("Error while mapping notification preference dto to domain", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping notification preference  dto to domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = notificationPreference.Save(_communicationRepository, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        /// <summary>
        /// Update a notification preference
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("notificationcenter/preference")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage UpdateNotificationPreference(NotificationPreferenceDTO dto)
        {
            NotificationPreference notificationPreference;

            try
            {
                notificationPreference = Mapper.Map<NotificationPreference>(dto);
            }
            catch (Exception ex)
            {
                Log.Error("Error while mapping notification preference dto to domain", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping notification preference  dto to domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = notificationPreference.Save(_communicationRepository, SessionVars.CompanyID, SessionVars.UserID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        
        ///// <summary>
        ///// Saves the ESPP Notification Profile / Preferences
        ///// </summary>
        ///// <param name="id"></param>
        ///// <param name="model"></param>
        ///// <returns></returns>
        ///// <response code="200">OK</response>
        ///// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        //[HttpPut]
        //[Route("notifications/profile/save/{id:int}")]
        //[ResponseType(typeof(ISaveResult))]
        //public HttpResponseMessage SaveEsppNotificationProfile(int id, ESPPNotificationPreferenceDTO model)
        //{
        //    ISaveResult result;
        //    try
        //    {
        //        var esppNotifPref = Mapper.Map<ESPPNotificationPreference>(model);
        //        esppNotifPref.NotificationPreferenceId = id;
        //        result = esppNotifPref.Save(SessionVars.CompanyID, SessionVars.UserID, SessionVars.RoleID, _validationRepo, _esppNotificationPreferenceRepository);
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error("There was an unexpected error while saving the espp notification profile", ex);
        //        var errResult = new SaveResult();
        //        errResult.Errors.Add("There was an unexpected error while saving the profile.");
        //        return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
        //    }
        //    return CreateResponseFromResult(result);
        //}

        ///// <summary>
        ///// Gets the list of ESPP Notofications
        ///// </summary>
        ///// <returns></returns>
        ///// <response code="200">OK</response>
        ///// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        //[HttpGet]
        //[Route("notifications/administration/list")]
        //[ResponseType(typeof(MetaData<List<NotificationDTO>>))]
        //public HttpResponseMessage GetEsppNotifications()
        //{
        //    var messages = _communicationRepository.GetESPPNotifications(SessionVars.CompanyID);
        //    var count = _communicationRepository.CountESPPNotifications(SessionVars.CompanyID);
        //    var dtos = Mapper.Map<List<NotificationDTO>>(messages);

        //    var response = Request.CreateResponseMessage(dtos, count);
        //    return response;
        //}

        ///// <summary>
        ///// Gets the ESPP Notofication Options
        ///// </summary>
        ///// <returns></returns>
        ///// <response code="200">OK</response>
        ///// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token.</response>
        //[HttpGet]
        //[Route("notifications/administration/notification/options")]
        //[ResponseType(typeof(NotificationCenterOptionDTO))]
        //public HttpResponseMessage GetEsppNotificationOptions()
        //{
        //    var options = _communicationRepository.GetESPPNotificationCenterOptions(SessionVars.CompanyID);
        //    var dto = Mapper.Map<NotificationCenterOptionDTO>(options);
        //    var response = Request.CreateResponse(dto);
        //    return response;
        //}

        ///// <summary>
        ///// Create a notification
        ///// </summary>
        ///// <response code="200">OK</response>
        ///// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        //[HttpPut]
        //[Route("notifications/administration/notification/save/{id:int}")]
        //[ResponseType(typeof(ISaveResult))]
        //public HttpResponseMessage SaveEsppNotificationMessage(int id, NotificationDTO dto)
        //{
        //    Notification notification;

        //    try
        //    {
        //        notification = Mapper.Map<Notification>(dto);
        //    }
        //    catch (Exception ex)
        //    {
        //        log.Error("Error while mapping notification dto to domain", ex);
        //        var errResult = new SaveResult();
        //        errResult.Errors.Add("Error while mapping notification dto to domain.");
        //        return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
        //    }

        //    var result = notification.Save(_communicationRepository, SessionVars.CompanyID, SessionVars.UserID);
        //    return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        //}


        ///// <summary>
        ///// Delete a notification
        ///// </summary>
        ///// <returns></returns>
        //[HttpDelete]
        //[Route("notifications/administration/notification/delete/{id:int}")]
        //[ResponseType(typeof(ISaveResult))]
        //public HttpResponseMessage DeleteEsppNotificationMessage(int id)
        //{
        //    var result = _communicationRepository.DeleteNotification(SessionVars.CompanyID, id);
        //    return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        //}

        ///// <summary>
        ///// Gets the list of ESPP Notifications History
        ///// </summary>
        ///// <response code="200">OK</response>
        ///// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        //[HttpGet]
        //[Route("notifications/history/list")]
        //[ResponseType(typeof(MetaData<List<NotificationDTO>>))]
        //public HttpResponseMessage GetEsppWorkflowNotificationHistory(int page, int pageSize, [FromUri]string filters = "", [FromUri]string sort = "")
        //{
        //    var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
        //                              new Dictionary<string, List<string>>();

        //    var deserializedSort = JsonConvert.DeserializeObject<SortDTO>(sort) ??
        //                           new SortDTO { SortColumn = "LASTMODDATETIME", SortDescending = true };

        //    // validate paging inputs
        //    var maxPageSize = ConfigurationManager.AppSettings["MaxPageSize"].ToInt();
        //    if (page < 1) page = 1;
        //    if (pageSize > maxPageSize) pageSize = maxPageSize;

        //    var tuple = _workflowRepository.GetWorkflowEmailHistory(SessionVars.CompanyID, pageSize, page,
        //        deserializedFilters, deserializedSort.SortColumn, deserializedSort.SortDescending);

        //    var count = tuple.Item1;
        //    var workflowEmails = tuple.Item2;

        //    var dtos = Mapper.Map<List<WorkflowEmailDTO>>(workflowEmails);

        //    var response = Request.CreateResponseMessage(dtos, count);
        //    return response;
        //}
        
        #endregion notification center

        #region activation notification
        /// <summary>
        /// Get activation notification options
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("notificationcenter/activationnoticeoptions")]
        [ResponseType(typeof(ActivationNoticeOptionsDTO))]
        public HttpResponseMessage GetActivationNoticeOptions()
        {
            var options = _communicationRepository.GetActivationNoticeOptions();
            var dto = Mapper.Map<ActivationNoticeOptionsDTO>(options);
            var response = Request.CreateResponse(dto);
            return response;
        }

        /// <summary>
        /// Get activation notification recipients
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("notificationcenter/activationnoticerecipients")]
        [ResponseType(typeof(MetaData<List<ActivationNoticeRecipientsDTO>>))]
        public HttpResponseMessage GetActivationNoticeRecipients(int typeTemplateId)
        {
            var recipients = _communicationRepository.GetActivationNoticeRecipients(SessionVars.CompanyID, SessionVars.RoleID, typeTemplateId);
            var dto = Mapper.Map<List<ActivationNoticeRecipientsDTO>>(recipients);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }
        #endregion activation notification

        #region notifiactions configurations
        /// <summary>
        /// Get GetAutomated Notification Configuration Options
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("notificationcenter/notificationconfiguration")]
        [ResponseType(typeof(MetaData<AutomatedNotificationConfigDTO>))]
        public HttpResponseMessage GetAutomatedNotificationConfigurationOptions()
        {
            AutomatedNotificationConfiguration options = _notificationRepository.GetAutomatedNotificationsConfiguration(SessionVars.CompanyID);
            AutomatedNotificationConfigDTO dto = Mapper.Map<AutomatedNotificationConfigDTO>(options);
            HttpResponseMessage response = Request.CreateResponseMessage(dto);
            return response;
        }

        /// <summary>
        /// Update notifications configuration 
        /// </summary>
        /// <response code="200">OK</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPut]
        [Route("notificationcenter/notificationconfiguration")]
        [ResponseType(typeof(ISaveResult))]
        public HttpResponseMessage UpdateAutomatedNotificationConfiguration(AutomatedNotificationConfigDTO dto)
        {
            AutomatedNotificationConfiguration automatedNotificationConfiguration;

            try
            {
                automatedNotificationConfiguration = Mapper.Map<AutomatedNotificationConfiguration>(dto);
            }
            catch (Exception ex)
            {
                Log.Error("Error while mapping notification preference dto to domain", ex);
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while mapping Automated Notification Config dto to domain.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            var result = _notificationRepository.UpdateAutomatedNotificationsConfiguration(automatedNotificationConfiguration, SessionVars.CompanyID);
            return Request.CreateResponse(!result.Successful ? HttpStatusCode.BadRequest : HttpStatusCode.OK, result);
        }

        #endregion

        #region Notification Status 
        /// <summary>
        /// Get notification status
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("notificationcenter/notificationStatus")]
        [ResponseType(typeof(MetaData<List<NotificationStatusDTO>>))]
        public HttpResponseMessage GetNotificationStatus()
        {
            List<NotificationStatus> notificationStatuses = _notificationRepository.GetNotificationStatusForCompanyParticipants(SessionVars.CompanyID);
            var dto = Mapper.Map<List<NotificationStatusDTO>>(notificationStatuses);
            var response = Request.CreateResponseMessage(dto);
            return response;
        }

        #endregion
    }
}