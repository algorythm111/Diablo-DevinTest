using EM.BusinessLogic.Communications.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Communications
{
    public class Notification : BaseEntity
    {
        public Notification()
        {
            WorkflowItem = new WorkflowItem();
        }

        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string NotificationEmailAddress { get; set; }

        public int NotificationMessageId { get; set; }
        public string FromAddress { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string EnableNotification { get; set; }
        public WorkflowItem WorkflowItem { get; set; }
        public bool DisableDaysBeforeEvent => WorkflowItem.ItemCodeTypeId != 2;
        public int DaysBeforeEvent { get; set; }

        /// <summary>
        /// Save notification
        /// </summary>
        /// <param name="communicationRepository"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult Save(ICommunicationRepository communicationRepository, int companyId, int userId)
        {
            var result = Validate();
            if (IsValid)
            {
                return communicationRepository.SaveNotification(this, companyId, userId);
            }

            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new NotificationValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}