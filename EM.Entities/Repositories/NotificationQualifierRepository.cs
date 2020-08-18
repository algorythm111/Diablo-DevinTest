using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.PartnerIntegration;
using EM.BusinessLogic.Workflow.Enums;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using LinqKit;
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

        public IEnumerable<(NotificationQueueType notificationQueueType, decimal entityId)> GetQualifiedEquityHolderIds(decimal companyId, decimal typeTemplateId, DateTime lastRun, Partner partner = null)
        {
            var typeCodeString = _notificationQualifierDal.GetNotificationTypeTemplateTypeCode(typeTemplateId);

            DateTime dateTimeNow = DateTime.Now;

            if (!_notificationEnumTranslator.TryTranslateNotificationTypeCode(typeCodeString, out NotificationTypeCode? notificationTypeCode))
            {
                Log.Error($"Unable to determine the notification type code for type template ID {typeTemplateId}. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
            switch (notificationTypeCode.Value)
            {
                case NotificationTypeCode.OnBoardingIntro:
                    return GetQualifiedEquityHolderIds_OnBoardingIntro(companyId, typeTemplateId, partner);
                case NotificationTypeCode.OptionsGranted:
                    return GetQualifiedEquityHolderIds_OptionsGranted(companyId, typeTemplateId, lastRun, partner);
                case NotificationTypeCode.RSUsAwarded:
                    return GetQualifiedEquityHolderIds_RSUsAwarded(companyId, typeTemplateId, lastRun, partner);
                case NotificationTypeCode.OptionsExpiring7Days:
                    return GetQualifiedEquityHolderIds_OptionsExpiring(companyId, typeTemplateId, NotificationTypeCode.OptionsExpiring7Days, partner, dateTimeNow.AddDays(4), dateTimeNow.AddDays(8));
                case NotificationTypeCode.OptionsExpiring14Days:
                    return GetQualifiedEquityHolderIds_OptionsExpiring(companyId, typeTemplateId, NotificationTypeCode.OptionsExpiring14Days, partner, dateTimeNow.AddDays(11), dateTimeNow.AddDays(15));
                case NotificationTypeCode.OptionsExpiring30Days:
                    return GetQualifiedEquityHolderIds_OptionsExpiring(companyId, typeTemplateId, NotificationTypeCode.OptionsExpiring30Days, partner, dateTimeNow.AddDays(27), dateTimeNow.AddDays(31));
                case NotificationTypeCode.OptionsExpiring60Days:
                    return GetQualifiedEquityHolderIds_OptionsExpiring(companyId, typeTemplateId, NotificationTypeCode.OptionsExpiring60Days, partner, dateTimeNow.AddDays(57), dateTimeNow.AddDays(61));
                case NotificationTypeCode.OptionsExpiring90Days:
                    return GetQualifiedEquityHolderIds_OptionsExpiring(companyId, typeTemplateId, NotificationTypeCode.OptionsExpiring90Days, partner, dateTimeNow.AddDays(87), dateTimeNow.AddDays(91));
                case NotificationTypeCode.OptionsExpiring180Days:
                    return GetQualifiedEquityHolderIds_OptionsExpiring(companyId, typeTemplateId, NotificationTypeCode.OptionsExpiring180Days, partner, dateTimeNow.AddDays(177), dateTimeNow.AddDays(181));
                default:
                    Log.Error($"Qualifier not defined (Notification Type Code: {Enum.GetName(notificationTypeCode.Value.GetType(), notificationTypeCode.Value)} ({(int)notificationTypeCode})). Results will be empty.");
                    return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
        }

        private IEnumerable<(NotificationQueueType notificationQueueType, decimal entityId)> GetQualifiedEquityHolderIds_OnBoardingIntro(decimal companyId, decimal typeTemplateId, Partner partner)
        {
            if (partner == null)
            {
                Log.Error($"Partner is required to qualify equity holders for the {nameof(NotificationTypeCode.OnBoardingIntro)} template type. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
            if (!_notificationEnumTranslator.TryTranslateNotificationQueueState(NotificationQueueState.Failed, out string code))
            {
                Log.Error($"Unable to translate database code from notification queue state {nameof(NotificationQueueState.Failed)}. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
            var failedId = _notificationQualifierDal.GetNotificationQueueSateId(code);
            if (!failedId.HasValue)
            {
                Log.Error($"Unable to determine the notification queue state ID for state {nameof(NotificationQueueState.Failed)}. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }

            //all qualifying equity holders which belong to current company in loop
            var qualifyingEquityHolderIds = _notificationQualifierDal.GetEquityHolderIds_PkgNotification_SpGetValidData(partner.CompanyId, companyId, _notificationEnumTranslator.TranslateNotificationTypeCode(NotificationTypeCode.OnBoardingIntro));

            //pick items that are already in queue which haven't failed in state
            var equityHoldersIdsAlreadySentList = _notificationQualifierDal.GetEquityHolderIdsWithNotificationQueueRecordsNotInGivenState(typeTemplateId, failedId.Value, NotificationQueueType.EquityHolderId);

            //list of qualifying items that aren't already added to the queue
            return qualifyingEquityHolderIds.Except(equityHoldersIdsAlreadySentList).Distinct().Select(x => (NotificationQueueType.EquityHolderId, x));
        }

        private IEnumerable<(NotificationQueueType notificationQueueType, decimal entityId)> GetQualifiedEquityHolderIds_OptionsGranted(decimal companyId, decimal typeTemplateId, DateTime lastRun, Partner partner)
        {
            if (!_awardEnumTranslator.TryTranslateGrantStatus(GrantStatus.Active, out string grantStatus))
            {
                Log.Error($"Unable to translate database code from grant status {nameof(GrantStatus.Active)}. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
            if (!_workflowEnumTranslator.TryTranslateWorkFlowItemCode(WorkFlowItemCode.OptionGranted, out string workFlowItemCode))
            {
                Log.Error($"Unable to translate database code from work flow item code {nameof(WorkFlowItemCode.OptionGranted)}. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
            if(!_notificationEnumTranslator.TryTranslateNotificationQueueState(NotificationQueueState.Failed, out string notificationQueueState))
            {
                Log.Error($"Unable to translate database code from notification queue state {nameof(NotificationQueueState.Failed)}. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
            return _notificationQualifierDal.GetEquityHolderIdsFromWorkFlowContainingOptionGrantedNotQueued(
                companyId, typeTemplateId, notificationQueueState, grantStatus, workFlowItemCode, lastRun);
        }

        private IEnumerable<(NotificationQueueType notificationQueueType, decimal entityId)> GetQualifiedEquityHolderIds_RSUsAwarded(decimal companyId, decimal typeTemplateId, DateTime lastRun, Partner partner)
        {
            if (!_awardEnumTranslator.TryTranslateAwardStatus(GrantStatus.Active, out string grantStatus))
            {
                Log.Error($"Unable to translate database code from award status {nameof(GrantStatus.Active)}. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
            if (!_workflowEnumTranslator.TryTranslateWorkFlowItemCode(WorkFlowItemCode.RsAwardGranted, out string workFlowItemCode))
            {
                Log.Error($"Unable to translate database code from work flow item code {nameof(WorkFlowItemCode.RsAwardGranted)}. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
            if (!_notificationEnumTranslator.TryTranslateNotificationQueueState(NotificationQueueState.Failed, out string notificationQueueState))
            {
                Log.Error($"Unable to translate database code from notification queue state {nameof(NotificationQueueState.Failed)}. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
            return _notificationQualifierDal.GetEquityHolderIdsFromWorkFlowContainingRsAwardGrantedNotQueued(
                companyId, typeTemplateId, notificationQueueState, grantStatus, workFlowItemCode, lastRun);
        }

        private IEnumerable<(NotificationQueueType notificationQueueType, decimal entityId)> GetQualifiedEquityHolderIds_OptionsExpiring(decimal companyId, decimal typeTemplateId, NotificationTypeCode notificationTypeCode, Partner partner, DateTime dateAfter, DateTime dateBefore)
        {
            if (!_notificationEnumTranslator.TryTranslateNotificationQueueState(NotificationQueueState.Failed, out string notificationQueueState))
            {
                Log.Error($"Unable to translate database code from notification queue state {nameof(NotificationQueueState.Failed)}. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
            var failedStateId = _notificationQualifierDal.GetNotificationQueueSateId(notificationQueueState);
            if (!failedStateId.HasValue)
            {
                Log.Error($"Unable to get ID for queue state {nameof(NotificationQueueState.Failed)}. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }
            if (!_awardEnumTranslator.TryTranslateGrantStatus(GrantStatus.Active, out string grantStatus))
            {
                Log.Error($"Unable to translate database code from grant status {nameof(GrantStatus.Active)}. Results will be empty.");
                return Enumerable.Empty<(NotificationQueueType notificationQueueType, decimal entityId)>();
            }

            //all qualifying equity holders which belong to current company in loop
            return _notificationQualifierDal.GetEquityHolderIds_OptionsExpiring(companyId, dateAfter, dateBefore, typeTemplateId, failedStateId.Value, grantStatus);
        }
    }
}
