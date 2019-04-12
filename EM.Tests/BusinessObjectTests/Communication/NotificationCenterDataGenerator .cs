using EM.BusinessLogic.Communications;

namespace EM.Tests.BusinessObjectTests.Communication
{
    public class NotificationCenterDataGenerator 
    {
        public Notification CreateDummyNotificationMessage(int companyId)
        {
            var notification = new Notification
            {
                FromAddress = "v@k.com",
                Subject = "Test from v@k.com",
                Message = "Test Message from v@k.com",
                DaysBeforeEvent = 0
            };

            var workflowItem = new WorkflowItem
            {
                Id = 1203,
                CodeDescription = "BDBI Failure",
                ItemCodeTypeId = 1
            };

            notification.WorkflowItem = workflowItem;
            return notification;
        }

        public Notification CreateDummyNotificationMessage(int companyId, string fromAddress, int workFlowItemId,
            string codeDescription, int itemCodeTypeId, int daysBeforeEvent = 0)
        {
            var message = new Notification
            {
                FromAddress = fromAddress,
                Subject = $"Test from {fromAddress}",
                Message = $"Test Message from {fromAddress}",
                DaysBeforeEvent = daysBeforeEvent
            };

            var workflowItem = new WorkflowItem
            {
                Id = workFlowItemId,
                CodeDescription = codeDescription,
                ItemCodeTypeId = itemCodeTypeId
            };

            message.WorkflowItem = workflowItem;
            return message;
        }
    }
}