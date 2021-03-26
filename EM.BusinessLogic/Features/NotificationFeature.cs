using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Features
{
    public class NotificationFeature : BaseFeature
    {
        private readonly INotificationEventRepository _notificationEventRepository;

        public NotificationFeature(IFeatureFilterRepository featureFilterRepository,
            INotificationEventRepository notificationEventRepository) : base(featureFilterRepository)
        {
            _notificationEventRepository = notificationEventRepository;
        }

        public override void HandleNotificationWebhook(INotificationWebHookBodyReader bodyReader)
        {
            _notificationEventRepository.HandleNotificationWebhook(bodyReader);
            base.HandleNotificationWebhook(bodyReader);
        }
    }
}
