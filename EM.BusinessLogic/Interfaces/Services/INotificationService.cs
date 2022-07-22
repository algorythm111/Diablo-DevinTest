using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface INotificationService
    {
        ISaveResult QuickSendNotification(int equityHolderId, int typeTemplateId, bool isManual, DateTime? sendAfter);
        Task ProcessNotificationQueueItemsAsync(List<int> queueIds);
        void ProcessNotificationQueueItems(List<int> queueIds);
    }
}