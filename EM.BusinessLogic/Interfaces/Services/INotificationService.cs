using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface INotificationService
    {
        void ProcessNotificationQueueItems(List<decimal> queueIds);
        ISaveResult QuickSendNotification(int equityHolderId, int typeTemplateId, bool isManual, DateTime? sendAfter);
        Task ProcessNotificationQueueItemsAsync(List<decimal> lists);
    }
}