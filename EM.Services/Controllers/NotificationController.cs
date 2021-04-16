using AutoMapper;
using Certent.EM.Correlation.Abstractions;
using Certent.EM.Logging;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Services;
using EM.DTO.Notifications;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace EM.Services.Controllers
{
    /// <summary>
    /// Notifications endpoints
    /// </summary>
    [RoutePrefix("notifications")]
    public class NotificationController : BaseController
    {
        //private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly ILogger<NotificationController> _logger;
        private readonly INotificationRepository _notificationRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly IPartnerIntegrationRepository _partnerIntegrationRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly NotificationEnumTranslator _notificationEnumTranslator;
        private readonly ISendgrid _sendgrid;
        private readonly IFeatureService _featureService;
        private readonly ICorrelationService _correlationService;
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Default ctor that requires dependencies
        /// </summary>
        public NotificationController(
            ILogger<NotificationController> logger,
            INotificationRepository notificationRepository, IFeatureRepository featureRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository, IEquityHolderRepository equityHolderRepository,
            NotificationEnumTranslator notificationEnumTranslator,
            ISendgrid sendGrid,
            IFeatureService featureService,
            INotificationService notificationService,
            ICorrelationService correlationService)
        {
            _logger = logger;
            _notificationRepository = notificationRepository;
            _featureRepository = featureRepository;
            _partnerIntegrationRepository = partnerIntegrationRepository;
            _equityHolderRepository = equityHolderRepository;
            _notificationEnumTranslator = notificationEnumTranslator;
            _sendgrid = sendGrid;
            _featureService = featureService;
            _correlationService = correlationService;
            _notificationService = notificationService;
        }

        /// <summary>
        /// Builds a pipleline for sending out notifications
        /// Might need more endpoints as more features come in, cannot re use same endpoint as it checks feature flag for company
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("queueNotifications")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage NotifyEquityHolders(int typeTemplateId, [FromBody] List<int> equityHolderIds)
        {
            ISaveResult result;

            try
            {
                IsFeatureEnabledResult featureEnabledResult = _featureRepository.IsFeatureEnabled(FeatureCode.Onboarding, SessionVars.CompanyID);

                if (featureEnabledResult.Enabled == true)
                {
                    equityHolderIds = equityHolderIds ?? new List<int>();
                    result = _notificationRepository.QueueNotifications(equityHolderIds, typeTemplateId, true, null);
                    if (!result.Successful)
                    {
                        return Request.CreateResponse(HttpStatusCode.BadRequest, result);
                    }
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There was an error while queueing notifications.");
                var errResult = new SaveResult();
                errResult.Errors.Add("There was an error while queueing notifications.");
                return Request.CreateResponse(HttpStatusCode.BadRequest, errResult);
            }

            return Request.CreateResponse(result);
        }

        /// <summary>
        /// Attempts to validate the notification token and equity holder 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("attemptNotificationToken")]
        [ResponseType(typeof(NotificationTokenAttemptResultDTO))]
        [Transaction(Web = true)]
        public HttpResponseMessage AttemptNotificationToken(NotificationTokenDTO notificationTokenDTO)
        {
            try
            {
                var status = HttpStatusCode.OK;
                var errors = new List<string>();
                var notificationToken = Mapper.Map<NotificationToken>(notificationTokenDTO);
                if (notificationToken == null)
                {
                    errors.Add("The resulting business object mapped from the DTO is null");
                    status = HttpStatusCode.BadRequest;
                }
                else
                {
                    var validationResult = notificationToken.Validate();
                    if (!validationResult.IsValid)
                    {
                        errors.AddRange(validationResult.Errors.Select(error => error.ErrorMessage));
                        status = HttpStatusCode.BadRequest;
                    }
                    var partnerId = _partnerIntegrationRepository.GetPartnerIdByUserId(SessionVars.UserID);
                    var featureIds = _notificationRepository.GetNotificationTypeFeatureIds(notificationToken.NotificationTypeCode);
                    if (featureIds != null && featureIds.Any())
                    {
                        foreach (var featureId in featureIds)
                        {
                            var isFeatureEnabledResult = _featureRepository.IsFeatureEnabled(featureId, SessionVars.CompanyID);
                            if (!isFeatureEnabledResult.Enabled)
                            {
                                errors.Add("Feature is not enabled");
                                status = HttpStatusCode.Forbidden;
                                break;
                            }
                            else if (isFeatureEnabledResult.IsPartnerFeature)
                            {
                                if (!partnerId.HasValue)
                                {
                                    errors.Add("Feature is a partner feature");
                                    status = HttpStatusCode.Forbidden;
                                    break;
                                }
                                else if (isFeatureEnabledResult.PartnerIds == null || !isFeatureEnabledResult.PartnerIds.Contains(partnerId.Value))
                                {
                                    errors.Add("Partner is not associated with the partner feature");
                                    status = HttpStatusCode.Forbidden;
                                    break;
                                }
                            }
                        }
                    }
                }
                if (status != HttpStatusCode.OK)
                {
                    _notificationRepository.IncrementNotificationTokenAttempts(notificationToken);
                    return (errors.Count > 0) ? Request.CreateErrorResponse(status, string.Join(", ", errors)) : Request.CreateErrorResponse(status, "Unknown error");
                }
                var result = _notificationRepository.AttemptNotificationToken(notificationToken);
                return Request.CreateResponse(Mapper.Map<NotificationTokenAttemptResultDTO>(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There was an error while attempting the notification token.");
                return Request.CreateResponse(HttpStatusCode.BadRequest);
            }
        }

        /// <summary>
        /// Request a two factor notification 
        /// </summary>
        /// <returns></returns>
        /// <response code="200">OK</response>
        /// <response code="400">Errors encountered.</response>
        /// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        [HttpPost]
        [Route("requestTwoFactorNotification")]
        [ResponseType(typeof(ISaveResult))]
        [Transaction(Web = true)]
        public HttpResponseMessage RequestTwoFactorNotification(int equityHolderId, [FromBody] string notificationTypeCode)
        {
            var result = new SaveResult();
            try
            {
                var status = HttpStatusCode.OK;
                if (!_equityHolderRepository.Exists(equityHolderId, SessionVars.CompanyID))
                {
                    result.Errors.Add("Equity holder not found");
                    status = HttpStatusCode.NotFound;
                }
                var partner = _partnerIntegrationRepository.GetPartnerByUserId(SessionVars.UserID);
                var code = _notificationEnumTranslator.TranslateNotificationTypeCode(notificationTypeCode);
                var featureIds = _notificationRepository.GetNotificationTypeFeatureIds(code);
                if (featureIds != null && featureIds.Any())
                {
                    foreach (var featureId in featureIds)
                    {
                        var isFeatureEnabledResult = _featureRepository.IsFeatureEnabled(featureId, SessionVars.CompanyID);
                        if (!isFeatureEnabledResult.Enabled)
                        {
                            result.Errors.Add("Feature is not enabled");
                            status = HttpStatusCode.Forbidden;
                            break;
                        }
                        else if (isFeatureEnabledResult.IsPartnerFeature)
                        {
                            if (partner == null)
                            {
                                result.Errors.Add("Feature is a partner feature");
                                status = HttpStatusCode.Forbidden;
                                break;
                            }
                            else if (isFeatureEnabledResult.PartnerIds == null || !isFeatureEnabledResult.PartnerIds.Contains(partner.Id))
                            {
                                result.Errors.Add("Partner is not associated with the partner feature");
                                status = HttpStatusCode.Forbidden;
                                break;
                            }
                        }
                    }
                }
                var typeTemplateId = _notificationRepository.GetNotificationTypeTemplate(code, SessionVars.CompanyID, partner?.Id);
                if (!typeTemplateId.HasValue)
                {
                    result.Errors.Add("Notification type template ID not found");
                    status = HttpStatusCode.NotFound;
                }
                string message;
                if (!_notificationRepository.IsParticipantOnboardingEligible(SessionVars.CompanyID, equityHolderId, partner?.CompanyId, out message))
                {
                    result.Errors.Add($"Equity holder is not on-boarding eligible: {message ?? "null"}");
                    status = HttpStatusCode.Forbidden;
                }
                if (status != HttpStatusCode.OK)
                {
                    return Request.CreateResponse(status, result);
                }
                return Request.CreateResponse(_notificationService.QuickSendNotification(equityHolderId, typeTemplateId.Value.ToInt(), false, DateTime.Now));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "There was an error while requesting the two factor notification.");
                result.Errors.Add("Unexpected exception while requesting the two factor notification");
                return Request.CreateResponse(HttpStatusCode.BadRequest, result);
            }
        }

        /// <summary>
        /// WebHook for email vendor(s)
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        [Route("webhook/email")]
        [Transaction(Web = true)]
        public HttpResponseMessage EmailStatusWebhook()
        {
            string body = Request.Content.ReadAsStringAsync().Result;
            _correlationService.CorrelateData(new CorrelatedData(true, $"{nameof(NotificationController)}.{nameof(EmailStatusWebhook)}.Body", body));

            _logger.LogDebug("Webhook received (Request URI: {AbsoluteUri})", this.Request?.RequestUri?.AbsoluteUri ?? "null");
            string sendgridWebhookKey = _notificationRepository.GetSendgridWebhookKey();
            bool auhtorized = _sendgrid.Authorize(this.Request.Headers, body, sendgridWebhookKey);
            if (auhtorized)
            {
                try
                {
                    INotificationWebHookBodyReader bodyReader = _sendgrid.GetBodyReader(body);
                    _featureService.HandleNotificationWebhook(bodyReader);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing notification webhook (Request URI: {AbsoluteUri}))", this.Request?.RequestUri?.AbsoluteUri ?? "null");
                }
                return this.Request.CreateResponse(HttpStatusCode.OK);
            }
            _logger.LogWarning("Unauthorized (Request URI: {AbsoluteUri})", this.Request?.RequestUri?.AbsoluteUri ?? "null");
            return this.Request.CreateResponse(HttpStatusCode.Unauthorized);
        }

        ///// <summary>
        ///// check if equityholder is eligible to receive onboarding notification -  used in partner integration solution
        ///// </summary>
        ///// <returns></returns>
        ///// <response code="200">OK</response>
        ///// <response code="400">Errors encountered.</response>
        ///// <response code="403">Invalid/missing authorization header. You must present a valid Bearer token</response>
        //[HttpGet]
        //[Route("isOnboardingEligible")]
        //[ResponseType(typeof(bool))]
        //public HttpResponseMessage IsOnboardingEligible(string equityHolderId, string notificationGroupCode)
        //{
        //    bool isOnboardingEligible = _notificationRepository.IsParticipantOnboardingEligible(Int32.Parse(equityHolderId), SessionVars.CompanyID, SessionVars.RoleID);
        //    return Request.CreateResponse(isOnboardingEligible);
        //}
    }
}