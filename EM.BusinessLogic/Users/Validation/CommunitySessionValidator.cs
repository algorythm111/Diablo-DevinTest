using FluentValidation;

namespace EM.BusinessLogic.Users.Validation
{
    public class CommunitySessionValidator : AbstractValidator<CommunitySession>
    {
        public CommunitySessionValidator()
        {
            RuleFor(x => x.Session).SetValidator(new UserSessionValidator());
            RuleFor(x => x.EncryptionKey).NotEmpty();
        }
    }
}
