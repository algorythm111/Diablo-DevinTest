using System;
using System.Collections.Generic;
using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications.Enums;
using EM.Entities;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Helpers;
using EM.Entities.Notifications;
using EM.Entities.Repositories;
using EM.Utilities.Interfaces;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class NotificationRepositoryUnitTests
    {
        private readonly ICompanyRepository _companyRepository = Substitute.For<ICompanyRepository>();
        private readonly IEmConfiguration _emConfiguration = Substitute.For<IEmConfiguration>();
        private readonly IEquityHolderRepository _equityHolderRepository = Substitute.For<IEquityHolderRepository>();
        private readonly IFeatureRepository _featureRepository = Substitute.For<IFeatureRepository>();
        private readonly IFeatureService _featureService = Substitute.For<IFeatureService>();
        private readonly ILogger<NotificationRepository> _logger = Substitute.For<ILogger<NotificationRepository>>();
        private readonly INotificationDal _notificationDal = Substitute.For<INotificationDal>();
        private readonly NotificationEnumTranslator _notificationEnumTranslator = Substitute.For<NotificationEnumTranslator>();
        private readonly INotificationQualifierRepository _notificationQualifierRepository = Substitute.For<INotificationQualifierRepository>();
        private readonly IOracleContext _oracleContext = Substitute.For<IOracleContext>();
        private readonly IPartnerIntegrationRepository _partnerIntegrationRepository = Substitute.For<IPartnerIntegrationRepository>();
        private readonly ISendgrid _sendgrid = Substitute.For<ISendgrid>();
        private readonly ITokenStoreRepository _tokenStoreRepository = Substitute.For<ITokenStoreRepository>();

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ShouldNotQueueItemsIfNotificationAutomationDisabled()
        {
            // Arrange
            const int companyId = 12345;

            PrepareNotificationAutomation(companyId, NotificationTypeCode.OptionsGranted);

            _featureRepository.IsNotificationAutomationEnabled(companyId)
                .Returns(false);

            var notificationRepository = new NotificationRepository(_oracleContext, _notificationDal, _sendgrid, _tokenStoreRepository, _equityHolderRepository, _companyRepository, _featureRepository, _partnerIntegrationRepository, _notificationQualifierRepository, _notificationEnumTranslator, _logger, _featureService, _emConfiguration);

            // Act
            notificationRepository.QueueItemsForProcessing();

            // Assert
            _oracleContext.NOTIFICATION_QUEUE.DidNotReceiveWithAnyArgs().Add(null);
            _oracleContext.DidNotReceiveWithAnyArgs().SaveChanges();
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ShouldQueueItemsIfNotificationAutomationEnabled()
        {
            // Arrange
            const int companyId = 12345;

            PrepareNotificationAutomation(companyId, NotificationTypeCode.OptionsGranted);

            _featureRepository.IsNotificationAutomationEnabled(companyId)
                .Returns(true);

            var notificationRepository = new NotificationRepository(_oracleContext, _notificationDal, _sendgrid, _tokenStoreRepository, _equityHolderRepository, _companyRepository, _featureRepository, _partnerIntegrationRepository, _notificationQualifierRepository, _notificationEnumTranslator, _logger, _featureService, _emConfiguration);

            // Act
            notificationRepository.QueueItemsForProcessing();

            // Assert
            _oracleContext.NOTIFICATION_QUEUE.ReceivedWithAnyArgs().Add(null);
            _oracleContext.ReceivedWithAnyArgs().SaveChanges();
        }

        private void PrepareNotificationAutomation(int companyId, NotificationTypeCode notificationTypeCode)
        {
            const int scheduleId = 135;

            _notificationQualifierRepository.GetNotificationTypeWithAutomationSupport()
                .Returns(new List<NotificationTypeCode> { notificationTypeCode });

            _notificationDal.GetNotificationAutomationEnabled()
                .Returns(new List<NOTIFICATION_AUTOMATION>
                {
                    new NOTIFICATION_AUTOMATION
                    {
                        COMPANYID = companyId,
                        NOTIFICATION_TYPE_TEMPLATE = new NOTIFICATION_TYPE_TEMPLATE
                        {
                            NOTIFICATION_TYPE = new NOTIFICATION_TYPE
                            {
                                TYPECODE = notificationTypeCode.ToString()
                            }
                        },
                        NOTIFICATION_SCHEDULE = new List<NOTIFICATION_SCHEDULE>
                        {
                            new NOTIFICATION_SCHEDULE
                            {
                                SCHEDULEID = scheduleId
                            }
                        }
                    }
                });

            _notificationDal.FEmsGetScheduledTime_FirstOrDefault(scheduleId)
                .Returns(DateTime.Today);

            _notificationQualifierRepository.GetQualifiedEntityIds(0, 0, default)
                .ReturnsForAnyArgs(new List<(NotificationQueueType notificationQueueType, decimal entityId)> { (notificationQueueType: NotificationQueueType.GrantId, entityId: 1) });

            _oracleContext.WithMockData(o => o.NOTIFICATION_QUEUE, new List<NOTIFICATION_QUEUE>());
            _oracleContext.WithMockData(o => o.NOTIFICATION_QUEUE_STATES, new List<NOTIFICATION_QUEUE_STATE>
            {
                new NOTIFICATION_QUEUE_STATE
                {
                    QUEUESTATEID = 10,
                    QUEUESTATECODE = NotificationQueueState.Queued.ToString()
                }
            });
        }
    }
}