using EM.BusinessLogic.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface INotificationEventRepository
    {
        void HandleNotificationWebhook(INotificationWebHookBodyReader bodyReader);
    }
}
