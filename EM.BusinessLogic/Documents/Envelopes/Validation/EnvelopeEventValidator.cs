using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes.Validation.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Documents.Envelopes.Validation
{
    public class EnvelopeEventValidator : AbstractValidator<EnvelopeEvent>, IEnvelopeEventValidator
    {
        public EnvelopeEventValidator(IDocumentManagementRepository documentManagementRepository, INotificationRepository notificationRepository)
        {
            RuleFor(x => x.EnvelopeId)
                .Must((e, i) =>
                {
                    return documentManagementRepository.EnvelopeExists(i, e.CompanyId);
                });

            RuleFor(x => x.NotificationQueueId)
                .NotNull()
                .Must((e, i) =>
                {
                    return i.HasValue && notificationRepository.QueueIdExists(i.Value, e.CompanyId);
                })
                .When(x => x.EventType == EnvelopeEventType.NotificationQueueIdCreated);

            RuleFor(x => x.EnvelopeRecipientId)
                .NotNull()
                .Must((e, i) =>
                {
                    return i.HasValue && documentManagementRepository.EnvelopeRecipientExists(i.Value, e.EnvelopeId, e.CompanyId);
                })
                .When(x => IsRecipientEvent(x.EventType));

            RuleFor(x => x.UserMessage).Must(m => m.Length <= 1000).When(e => e.UserMessage != null)
                .WithMessage("Event message can only have 1000 characters.");
        }

        [Transaction]
        public static bool IsRecipientEvent(EnvelopeEventType envelopeEvent)
        {
            return envelopeEvent == EnvelopeEventType.RecipientApproved
                || envelopeEvent == EnvelopeEventType.RecipientDeclined
                || envelopeEvent == EnvelopeEventType.RecipientError
                || envelopeEvent == EnvelopeEventType.RecipientSigned
                || envelopeEvent == EnvelopeEventType.RecipientValidationError
                || envelopeEvent == EnvelopeEventType.RecipientViewed;
        }
    }
}
