using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.PartnerIntegration;
using EM.BusinessLogic.Workflow.Enums;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class NotificationQualifierRepository : SessionInfoRepository, INotificationQualifierRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly AwardEnumTranslator _awardEnumTranslator;
        private readonly NotificationEnumTranslator _notificationEnumTranslator;
        private readonly INotificationQualifierDal _notificationQualifierDal;
        private readonly WorkflowEnumTranslator _workflowEnumTranslator;

        public NotificationQualifierRepository(AwardEnumTranslator awardEnumTranslator, NotificationEnumTranslator notificationEnumTranslator,
            INotificationQualifierDal notificationQualifierDal, IOracleContext oracleContext, WorkflowEnumTranslator workflowEnumTranslator) : base(oracleContext)
        {
            _awardEnumTranslator = awardEnumTranslator;
            _notificationQualifierDal = notificationQualifierDal;
            _notificationEnumTranslator = notificationEnumTranslator;
            _workflowEnumTranslator = workflowEnumTranslator;
        }

        public IEnumerable<(decimal EquityHolderId, decimal? TransactionId)> GetQualifiedEquityHolderIds(decimal companyId, decimal typeTemplateId, DateTime lastRun, Partner partner = null)
        {
            var typeCodeString = _notificationQualifierDal.GetNotificationTypeTemplateTypeCode(typeTemplateId);

            if (!_notificationEnumTranslator.TryTranslateNotificationTypeCode(typeCodeString, out NotificationTypeCode? notificationTypeCode))
            {
                Log.Error($"Unable to determine the notification type code for type template ID {typeTemplateId}. Results will be empty.");
                return Enumerable.Empty<(decimal, decimal?)>();
            }
            switch (notificationTypeCode.Value)
            {
                case NotificationTypeCode.OnBoardingIntro:
                    return GetQualifiedEquityHolderIds_OnBoardingIntro(companyId, typeTemplateId, partner);
                case NotificationTypeCode.OptionsGranted:
                    return GetQualifiedEquityHolderIds_OptionsGranted(companyId, typeTemplateId, lastRun, partner);
                case NotificationTypeCode.RSUsAwarded:
                    return GetQualifiedEquityHolderIds_RSUsAwarded(companyId, typeTemplateId, lastRun, partner);
                default:
                    Log.Error($"Qualifier not defined (Notification Type Code: {Enum.GetName(notificationTypeCode.Value.GetType(), notificationTypeCode.Value)} ({(int)notificationTypeCode})). Results will be empty.");
                    return Enumerable.Empty<(decimal, decimal?)>();
            }
        }

        private IEnumerable<(decimal EquityHolderId, decimal? TransactionId)> GetQualifiedEquityHolderIds_OnBoardingIntro(decimal companyId, decimal typeTemplateId, Partner partner)
        {
            if (partner != null)
            {
                if (_notificationEnumTranslator.TryTranslateNotificationQueueState(NotificationQueueState.Failed, out string code))
                {
                    var failedId = _notificationQualifierDal.GetNotificationQueueSateId(code);
                    if (failedId.HasValue)
                    {
                        //all qualifying equity holders which belong to current company in loop
                        var qualifyingEquityHolderIds = _notificationQualifierDal.GetEquityHolderIds_PkgNotification_SpGetValidParticipants(companyId, _notificationEnumTranslator.TranslateNotificationTypeCode(NotificationTypeCode.OnBoardingIntro));

                        //pick items that are already in queue which haven't failed in state
                        var equityHoldersIdsAlreadySentList = _notificationQualifierDal.GetEquityHolderIdsWithNotificationQueueRecordsNotInGivenState(typeTemplateId, failedId.Value);

                        //list of qualifying items that aren't already added to the queue
                        var equityHoldersIds = qualifyingEquityHolderIds.Except(equityHoldersIdsAlreadySentList);

                        //check additional criteria - if participant advisor for broker in context exists, no account number should exist : Task 41659
                        foreach (var equityHolderId in equityHoldersIds.Distinct())
                        {
                            var accountNumber = _notificationQualifierDal.GetParticipantAdvisorAccountNumber(equityHolderId, partner.CompanyId);
                            if (accountNumber == null)
                            {
                                yield return (equityHolderId, null as decimal?);
                            }
                        }
                    }
                    else
                    {
                        Log.Error($"Unable to determine the notification queue state ID for state {nameof(NotificationQueueState.Failed)}. Results will be empty.");
                    }
                }
                else
                {
                    Log.Error($"Unable to translate database code from notification queue state {nameof(NotificationQueueState.Failed)}. Results will be empty.");
                }
            }
            else
            {
                Log.Error($"Partner is required to qualify equity holders for the {nameof(NotificationTypeCode.OnBoardingIntro)} template type. Results will be empty.");
            }
        }

        private IEnumerable<(decimal EquityHolderId, decimal? TransactionId)> GetQualifiedEquityHolderIds_OptionsGranted(decimal companyId, decimal typeTemplateId, DateTime lastRun, Partner partner)
        {
            if (!_awardEnumTranslator.TryTranslateGrantStatus(GrantStatus.Active, out string grantStatus))
            {
                Log.Error($"Unable to translate database code from grant status {nameof(GrantStatus.Active)}. Results will be empty.");
                return Enumerable.Empty<(decimal, decimal?)>();
            }
            if (!_workflowEnumTranslator.TryTranslateWorkFlowItemCode(WorkFlowItemCode.OptionGranted, out string workFlowItemCode))
            {
                Log.Error($"Unable to translate database code from work flow item code {nameof(WorkFlowItemCode.OptionGranted)}. Results will be empty.");
                return Enumerable.Empty<(decimal, decimal?)>();
            }
            if(!_notificationEnumTranslator.TryTranslateNotificationQueueState(NotificationQueueState.Failed, out string notificationQueueState))
            {
                Log.Error($"Unable to translate database code from notification queue state {nameof(NotificationQueueState.Failed)}. Results will be empty.");
                return Enumerable.Empty<(decimal, decimal?)>();
            }
            return _notificationQualifierDal.GetEquityHolderIdsFromWorkFlowContainingOptionGrantedNotQueued(
                companyId, typeTemplateId, notificationQueueState, grantStatus, workFlowItemCode, lastRun);
        }

        private IEnumerable<(decimal EquityHolderId, decimal? TransactionId)> GetQualifiedEquityHolderIds_RSUsAwarded(decimal companyId, decimal typeTemplateId, DateTime lastRun, Partner partner)
        {
            if (!_awardEnumTranslator.TryTranslateAwardStatus(GrantStatus.Active, out string grantStatus))
            {
                Log.Error($"Unable to translate database code from award status {nameof(GrantStatus.Active)}. Results will be empty.");
                return Enumerable.Empty<(decimal, decimal?)>();
            }
            if (!_workflowEnumTranslator.TryTranslateWorkFlowItemCode(WorkFlowItemCode.RsAwardGranted, out string workFlowItemCode))
            {
                Log.Error($"Unable to translate database code from work flow item code {nameof(WorkFlowItemCode.RsAwardGranted)}. Results will be empty.");
                return Enumerable.Empty<(decimal, decimal?)>();
            }
            if (!_notificationEnumTranslator.TryTranslateNotificationQueueState(NotificationQueueState.Failed, out string notificationQueueState))
            {
                Log.Error($"Unable to translate database code from notification queue state {nameof(NotificationQueueState.Failed)}. Results will be empty.");
                return Enumerable.Empty<(decimal, decimal?)>();
            }
            return _notificationQualifierDal.GetEquityHolderIdsFromWorkFlowContainingRsAwardGrantedNotQueued(
                companyId, typeTemplateId, notificationQueueState, grantStatus, workFlowItemCode, lastRun);
        }
    }
}
