using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.PartnerIntegration;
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
        private readonly NotificationEnumTranslator _notificationEnumTranslator;
        private readonly INotificationQualifierDal _notificationQualifierDal;

        public NotificationQualifierRepository(IOracleContext databaseContext, INotificationQualifierDal notificationQualifierDal, NotificationEnumTranslator notificationEnumTranslator) : base(databaseContext)
        {
            _notificationQualifierDal = notificationQualifierDal;
            _notificationEnumTranslator = notificationEnumTranslator;
        }

        public IEnumerable<decimal> GetQualifiedEquityHolderIds(decimal companyId, decimal typeTemplateId, Partner partner = null)
        {
            var typeCodeString = _notificationQualifierDal.GetNotificationTypeTemplateTypeCode(typeTemplateId);

            if (!_notificationEnumTranslator.TryTranslateNotificationTypeCode(typeCodeString, out NotificationTypeCode? notificationTypeCode))
            {
                Log.Warn($"Unable to determine the notification type code for type template ID {typeTemplateId}. Results will be empty.");
                return Enumerable.Empty<decimal>();
            }
            switch (notificationTypeCode.Value)
            {
                case NotificationTypeCode.OnBoardingIntro:
                    return GetQualifiedEquityHolderIds_OnBoardingIntro(companyId, typeTemplateId, partner);
                case NotificationTypeCode.OptionsExpiring7Days:
                    return GetQualifiedEquityHolderIds_OptionsExpiring(companyId, typeTemplateId, NotificationTypeCode.OptionsExpiring7Days, partner);
                case NotificationTypeCode.OptionsExpiring14Days:
                    return GetQualifiedEquityHolderIds_OptionsExpiring(companyId, typeTemplateId, NotificationTypeCode.OptionsExpiring14Days, partner);
                case NotificationTypeCode.OptionsExpiring30Days:
                    return GetQualifiedEquityHolderIds_OptionsExpiring(companyId, typeTemplateId, NotificationTypeCode.OptionsExpiring30Days, partner);
                case NotificationTypeCode.OptionsExpiring60Days:
                    return GetQualifiedEquityHolderIds_OptionsExpiring(companyId, typeTemplateId, NotificationTypeCode.OptionsExpiring60Days, partner);
                case NotificationTypeCode.OptionsExpiring90Days:
                    return GetQualifiedEquityHolderIds_OptionsExpiring(companyId, typeTemplateId, NotificationTypeCode.OptionsExpiring90Days, partner);
                case NotificationTypeCode.OptionsExpiring180Days:
                    return GetQualifiedEquityHolderIds_OptionsExpiring(companyId, typeTemplateId, NotificationTypeCode.OptionsExpiring180Days, partner);
                default:
                    Log.Warn($"Qualifier not defined (Notification Type Code: {Enum.GetName(notificationTypeCode.Value.GetType(), notificationTypeCode.Value)} ({(int)notificationTypeCode})).");
                    return Enumerable.Empty<decimal>();
            }
        }

        private IEnumerable<decimal> GetQualifiedEquityHolderIds_OnBoardingIntro(decimal companyId, decimal typeTemplateId, Partner partner)
        {
            if (partner != null)
            {
                var failedId =_notificationQualifierDal.GetNotificationQueueSateId(_notificationEnumTranslator.TranslateNotificationQueueState(NotificationQueueState.Failed));
                
                //all qualifying equity holders which belong to current company in loop
                var qualifyingEquityHolderIds = _notificationQualifierDal.GetEquityHolderIds_PkgNotification_SpGetValidParticipants(companyId, _notificationEnumTranslator.TranslateNotificationTypeCode(NotificationTypeCode.OnBoardingIntro));

                //pick items that are already in queue which haven't failed in state
                var equityHoldersIdsAlreadySentList = _notificationQualifierDal.GetEquityHolderIdsWithNotificationQueueRecordsNotInGivenState(typeTemplateId, failedId);

                //list of qualifying items that aren't already added to the queue
                var equityHoldersIds = qualifyingEquityHolderIds.Except(equityHoldersIdsAlreadySentList);

                //check additional criteria - if participant advisor for broker in context exists, no account number should exist : Task 41659
                foreach (var equityHolderId in equityHoldersIds.Distinct())
                {
                    var accountNumber = _notificationQualifierDal.GetParticipantAdvisorAccountNumber(equityHolderId, partner.CompanyId);
                    if (accountNumber == null)
                    {
                        yield return equityHolderId;
                    }
                }
            }
            else
            {
                Log.Warn($"Partner is required to qualify equity holders for the {nameof(NotificationTypeCode.OnBoardingIntro)} template type. Results will be empty.");
            }
        }

        private IEnumerable<decimal> GetQualifiedEquityHolderIds_OptionsExpiring(decimal companyId, decimal typeTemplateId, NotificationTypeCode notificationTypeCode, Partner partner = null)
        {
            var failedId = _notificationQualifierDal.GetNotificationQueueSateId(_notificationEnumTranslator.TranslateNotificationQueueState(NotificationQueueState.Failed));

            DateTime dateTimeNow = DateTime.Now;
            DateTime dateAfter = dateTimeNow;
            DateTime dateBefore = dateTimeNow;

            //allow for a up to 4 days of grace for any system job failures - logic ported from SP_PROCESS_WORKFLOW_DAILY
            if (notificationTypeCode == NotificationTypeCode.OptionsExpiring7Days)
            {
                dateAfter = dateTimeNow.AddDays(4);
                dateBefore = dateTimeNow.AddDays(8);
            }
            else if(notificationTypeCode == NotificationTypeCode.OptionsExpiring14Days)
            {
                dateAfter = dateTimeNow.AddDays(11);
                dateBefore = dateTimeNow.AddDays(15);
            }
            else if(notificationTypeCode == NotificationTypeCode.OptionsExpiring30Days)
            {
                dateAfter = dateTimeNow.AddDays(27);
                dateBefore = dateTimeNow.AddDays(31);
            }
            else if(notificationTypeCode == NotificationTypeCode.OptionsExpiring60Days)
            {
                dateAfter = dateTimeNow.AddDays(57);
                dateBefore = dateTimeNow.AddDays(61);
            }
            else if (notificationTypeCode == NotificationTypeCode.OptionsExpiring90Days)
            {
                dateAfter = dateTimeNow.AddDays(87);
                dateBefore = dateTimeNow.AddDays(91);
            }
            else if (notificationTypeCode == NotificationTypeCode.OptionsExpiring180Days)
            {
                dateAfter = dateTimeNow.AddDays(177);
                dateBefore = dateTimeNow.AddDays(181);
            }

            //all qualifying equity holders which belong to current company in loop
            List<decimal> qualifyingEquityHolderIds = _notificationQualifierDal.GetEquityHolderIds_OptionsExpiring(companyId,dateAfter,dateBefore).ToList();

            //pick items that are already in queue which haven't failed in state
            var equityHoldersIdsAlreadySentList = _notificationQualifierDal.GetEquityHolderIdsWithNotificationQueueRecordsNotInGivenState(typeTemplateId, failedId);

            //list of qualifying items that aren't already added to the queue
            var equityHoldersIds = qualifyingEquityHolderIds.Except(equityHoldersIdsAlreadySentList);

            return equityHoldersIds.Distinct();
        }
    }
}
