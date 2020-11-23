using FluentValidation.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.ESPP.Validation;
using NewRelic.Api.Agent;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPNotificationPreference
    {
        public decimal NotificationPreferenceId { get; set; }
        public decimal CompanyId { get; set; }
        public decimal RoleId { get; set; }
        public bool NotificationsEnabled { get; set; }
        public string DefaultFromAddress { get; set; }
        public bool EnableSendToParticipant { get; set; }
        public bool EnableSendToRole { get; set; }
        public bool EnableSendToEmail { get; set; }

        [Transaction]
        public ISaveResult Save(int currCompanyId, int userId, int roleId, IESPPValidationRepository validatonRepo, IESPPNotificationPreferenceRepository repo)
        {
            var validationResult = Validate(validatonRepo, currCompanyId);
            if (validationResult.IsValid)
            {
                return repo.SaveESPPNotificationPreferences(this, currCompanyId, userId, roleId);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Transaction]
        public ValidationResult Validate(IESPPValidationRepository repo, int currCompanyId)
        {
            var validator = new ESPPNotificationPreferenceValidator(repo, currCompanyId);
            var validationResult = validator.Validate(this);
            return validationResult;
        }

    }
}
